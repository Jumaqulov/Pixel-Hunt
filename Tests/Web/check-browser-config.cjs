'use strict';
// Offline checks only. Use the installed Playwright argument builder without
// creating a profile, spawning a browser, or reading the Windows event log.
const assert=require('node:assert/strict');
const fs=require('node:fs'),path=require('node:path');
const {optionsFor,defaults,defaultArgs}=require('./test-browser.cjs');
const {requireQuiet}=require('./windows-logon-events.cjs');
const prefix='--disable-features=';
const guard=['AutofillAiWalletPrivatePasses','AutofillAmbientAutofill'];
const gpu=['--enable-gpu','--use-angle=d3d11'];
function effective(defaults,opts){
 return [...defaults,...opts.args].filter(a=>!opts.ignoreDefaultArgs.includes(a));
}
async function check(){
 for(const channel of ['chrome','msedge']){
  const original=defaults(channel);
  const features=original.filter(a=>a.startsWith(prefix)).flatMap(a=>a.slice(prefix.length).split(','));
  assert.ok(features.length);
  for(const args of [[],gpu,[...gpu,'--autoplay-policy=user-gesture-required'],
   [...gpu,'--disable-background-timer-throttling','--disable-renderer-backgrounding']]){
   const options=optionsFor({channel,args},'win32');
   assert.equal(options.channel,channel);
   const raw=await defaultArgs(options,'TEMP_PROFILE');
   const actual=raw.filter(a=>!options.ignoreDefaultArgs.includes(a));
   assert.equal(actual.filter(a=>a==='--enable-automation').length,1,'CDP command-line check needs automation');
   assert.deepEqual(actual.filter(a=>a.startsWith(prefix)),[prefix+[...new Set([...features,...guard])].join(',')]);
   assert.deepEqual(actual.filter(a=>a.startsWith('--user-data-dir=')),['--user-data-dir=TEMP_PROFILE']);
   for(const a of [...original,...args])if(a&&!a.startsWith(prefix))assert.ok(actual.includes(a),a);
  }
  console.log(channel,features.length,'Playwright defaults retained, both guards present once');
 }
 const extra=['--enable-automation',prefix+'A,B',prefix+'B,C'];
 const mixed=optionsFor({args:[...gpu,prefix+'C,D',prefix+'D']},'win32',()=>extra);
 assert.deepEqual(effective(extra,mixed),['--enable-automation',...gpu,prefix+['A','B','C','D',...guard].join(',')]);
 const guarded=[prefix+guard.join(',')];
 assert.deepEqual(effective(guarded,optionsFor({},'win32',()=>guarded)),[...guarded,'--enable-automation']);
 assert.throws(()=>optionsFor({},'win32',()=>[]));
 assert.throws(()=>optionsFor({ignoreDefaultArgs:true},'win32'));
 assert.throws(()=>optionsFor({args:['--user-data-dir=personal']},'win32'));
 assert.throws(()=>optionsFor({args:['--enable-features='+guard[0]]},'win32'));
 assert.deepEqual(optionsFor({channel:'msedge',args:gpu},'linux'),{channel:'msedge',args:gpu});
 requireQuiet({failed:0,locked:0});
 for(const counts of [{failed:1,locked:0},{failed:0,locked:1},{}])assert.throws(()=>requireQuiet(counts));
 for(const name of fs.readdirSync(__dirname).filter(n=>n.endsWith('.cjs')&&n!=='test-browser.cjs')){
  const source=fs.readFileSync(path.join(__dirname,name),'utf8');
  assert.doesNotMatch(source,/\.\s*(?:launch|launchServer|launchPersistentContext|connectOverCDP)\s*\(/,name);
 }
 console.log('Feature merging, profile restrictions, log gate and entry point scan PASS');
}
check().catch(e=>{console.error(e);process.exitCode=1});
