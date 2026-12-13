'use strict';
// One disposable browser, a fresh context per case, independent Windows event watchdog.
const fs=require('node:fs'),path=require('node:path'),cp=require('node:child_process');
const worker=process.argv[2]==='--worker';
// The Android WebView harness imports the same scenarios without creating
// a Desktop run directory or starting the Windows supervisor.
const dir=require.main===module ? path.resolve(worker?process.argv[3]:process.env.PIXELHUNT_TEST_OUTPUT||
 fs.mkdtempSync(path.join(require('node:os').tmpdir(),'pixelhunt-qa-'))) : null;
const run=(cmd,...args)=>cp.execFileSync(cmd,args,{stdio:'inherit',windowsHide:true});
const stamp=name=>fs.writeFileSync(path.join(dir,'stage.txt'),name);
function log(name,status,detail){
 const line=JSON.stringify({utc:new Date(),name,status,detail});
 console.log(line);fs.appendFileSync(path.join(dir,'results.jsonl'),line+'\n');
}
function cases({scoped=false}={}){
 const list=new Map(),add=(id,file,args=[],method)=>list.set(id,b=>{
  const suite=require('./check-'+file+'.cjs');return (method?suite[method]:suite)(b,...args);
 });
 for(const v of [1,2])add('legacy'+v,'storage',[v],'legacy');
 add('import','storage',[],'current');add('damaged','storage',[],'damaged');
 add('crate-departure','storage',[],'crateDeparture');
 add('legacy-active-v3','storage',[],'legacyActive');
 for(const level of [2,9])add('v3-previous-level-'+(level+1),'storage',[level],'previousTray');
 for(const check of ['atomic','hint','ads','midgame'])add('energy-'+check,'energy',[],check);
 add('hint-persistence','energy',[],'hintPersistence');
 add('hint-no-ad','energy',[],'hintNoAd');
 add('local-ad-reconnect','energy',[],'localAdReconnect');
 add('production-rewards','energy',[],'productionRewards');
 add('speed-boost','energy',[],'speedBoost');
 add('album-resume','energy',[],'albumResume');
 add('restart-airborne','energy',[],'restartAirborne');
 add('reward-save-safety','energy',[],'rewardSaveSafety');
 add('reward-finale','energy',[],'rewardFinale');
 add('speed-auto-finale','energy',[],'speedAutoFinale');
 add('no-free-rewards','energy',[],'noFreeRewards');
 add('energy-regen-during-ad','energy',[],'regenDuringAd');
 for(const w of [320,390,907])add('bonus-slots'+w,'energy',[w],'bonusSeats');
 add('local-bonus-slots','energy',[390,true],'bonusSeats');
 for(const mode of require('./check-sdk.cjs').modes)add('sdk-'+mode,'sdk',[mode]);
 add('sdk-wide-album','sdk',[],'wideAlbum');
 for(const w of [320,390,907])for(const name of ['menus','buttons'])add(name+w,name,[w]);
 add('languages','languages');
 for(const w of [390,907]){add('rules'+w,'rules',[w]);add('sheen'+w,'postcard-sheen',[w])}
 add('last-seat-no-ad','rules',[],'lastSeat');
 add('album-celebrations','rules',[],'celebrations');
 add('campaign','campaign',[3],'full');add('endings','campaign',[3],'endings');
 add('album-expansion','campaign',[],'albumExpansion');add('campaign-finale','campaign',[],'campaignFinale');
 add('album-expansion-30','campaign',[20],'albumExpansion');
 add('album-expansion-40','campaign',[30],'albumExpansion');
 add('album-expansion-50','campaign',[40],'albumExpansion');
 add('album-replay-migration','campaign',[],'albumReplayMigration');
 add('album-replay-migration-40','campaign',[30],'albumReplayMigration');
 add('album-replay-migration-50','campaign',[40],'albumReplayMigration');
 add('late-mastery','campaign',[],'lateMastery');
 add('late-mastery-50','campaign',[49],'lateMastery');
 add('expansion-five-slot-clear','campaign',[],'expansionClear');
 add('tropical-trap','campaign',[false],'tropical');add('tropical-win','campaign',[true],'tropical');
 add('energy-started','energy',[],'started');
 if(scoped){
  add('lesson-cutoff','rules',[],'guidance');
  add('desktop-rendering','rendering');
  add('berry-opening','campaign',[],'berry');
  add('late-endings','campaign',[20],'endings');
  add('level-31-to-40-endings','campaign',[30,40],'endings');
  // Include the transition from the previous campaign's final board.
  add('level-41-to-50-endings','campaign',[39],'endings');
  add('late-five-slot-clear','campaign',[20,6],'expansionClear');
 }
 return list;
}
async function main(){
 console.log('Evidence',dir);
 if(process.platform==='win32'&&!worker){
  for(const mode of ['synthetic-event','synthetic-loss','live'])run('python','-B',path.join(__dirname,'supervise.py'),mode,dir);
  return;
 }
 fs.mkdirSync(dir,{recursive:true});
 process.env.PIXELHUNT_TEST_OUTPUT=dir;
 if(worker){
  stamp('C# rules');run('powershell.exe','-NoProfile','-NonInteractive','-File','Tools/test_rules.ps1');log('C#','pass');
  require('./player.cjs').validatePreviousDeals();log('v3 card inventories','pass');
  stamp('package');run('python','-B','Tools/package_pixelhunt.py','--check','--url',process.env.PIXELHUNT_ORIGIN||'http://127.0.0.1:8523');log('package','pass');
 }
 const all=cases({scoped:!!process.env.PIXELHUNT_TEST_CASES}),failed=new Set();
 const selected=process.env.PIXELHUNT_TEST_CASES?.split(',') || [...all.keys()];
 for(const name of selected)if(!all.has(name))throw Error('Unknown case '+name);
 stamp('guarded Chrome startup');
 await require('./test-browser.cjs').withChrome(async browser=>{
  log('Chrome','pass',browser.version());
  async function one(name){
   if(!browser.isConnected())throw Error('Disconnected. No relaunch.');
   const fn=all.get(name);if(!fn)throw Error('Unknown case '+name);
   stamp(name);log(name,'start',process.env.PIXELHUNT_TEST_OUTPUT);
   try{await fn(browser);if(browser.contexts().length)throw Error('Leaked context');failed.delete(name);log(name,'pass')}
   catch(e){failed.add(name);log(name,'fail',e.stack)}
   finally{for(const c of browser.contexts())await c.close()}
  }
  for(const name of selected)await one(name);
  // Optional review of a failed assertion in the same guarded session. Only named
  // suites can be repeated. Preserve the first results in their original directory.
  if(process.env.PIXELHUNT_REVIEW==='1')for(let i=1;i<=8;i++){
   stamp('review '+i);
   const file=path.join(dir,'repeat-'+i+'.json'),until=Date.now()+480000;
   while(!fs.existsSync(file)&&!fs.existsSync(path.join(dir,'finish'))&&Date.now()<until)await new Promise(r=>setTimeout(r,500));
   if(!fs.existsSync(file))break;
   process.env.PIXELHUNT_TEST_OUTPUT=path.join(dir,'repeat-'+i);
   for(const f of Object.keys(require.cache))if(path.dirname(f)===__dirname&&/^(player|check-)/.test(path.basename(f)))delete require.cache[f];
   for(const name of JSON.parse(fs.readFileSync(file,'utf8')))await one(name);
  }
  stamp('closing Chrome');
 });
 if(worker){
  stamp('final Security check');
  const audit=require('./windows-logon-events.cjs'),end=audit.counts();
  log('end-account','read',end);audit.requireQuiet(end);
 }
 log('summary',failed.size?'fail':'pass',[...failed]);
 if(failed.size)process.exitCode=1;
}
module.exports={cases};
if(require.main===module)main().catch(e=>{console.error(e);process.exitCode=1});
