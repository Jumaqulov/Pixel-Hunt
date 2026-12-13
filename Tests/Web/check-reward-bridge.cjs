'use strict';
// Run the shipping WebGL bridge with an in-memory SDK. Never fetch the SDK,
// start Unity or use a browser profile. --build also checks the generated HTML.
const assert=require('node:assert/strict');
const fs=require('node:fs'),path=require('node:path'),vm=require('node:vm');
const read=file=>fs.readFileSync(path.resolve(__dirname,'../..',file),'utf8');
function bridge(file){
 const html=read(file),start=html.indexOf('const canvas ='),end=html.indexOf('      (async () => {');
 assert.ok(start>=0 && end>start);
 return html.slice(start,end).replaceAll('\r\n','\n');
}
const source=bridge('Unity3D/Assets/WebGLTemplates/MosaicBurrow/index.html');
if(process.argv.includes('--build'))assert.equal(bridge('Builds/PixelHunt-Web/index.html'),source);
const plugin=read('Unity3D/Assets/Plugins/WebGL/PixelHuntProgress.jslib');
const key='pixelhunt.progress.v3',energy='pixelhunt.energy.v1',base='{"speedBoostsLeft":0}',earned='{"speedBoostsLeft":1}';

// A preloaded SDK on loopback exercises Full ads. Only a real portal URL tests
// the shipping launch policy. local=true instead starts without an SDK.
async function fixture({local=false,portal=false,newPlayer=false,configure,query='',browserLocale='en',device={}}={}){
 const values=new Map(newPlayer?[]:[[key,base]]),messages=[],ads=[],life=[],listeners=new Map(),flags={};
 const data={
  getItem(k){
   if(flags.fail==='verify' && flags.written)throw Error('confirmation unavailable');
   if(flags.fail==='read')throw Error('offline');
   return values.get(k)??null;
  },
  setItem(k,v){
   if(flags.fail==='throw')throw Error('quota');
   if(flags.fail==='false')return false;
   if(flags.fail==='promise')return Promise.reject(Error('rejected'));
   if(flags.fail==='discard')return;
   values.set(k,v);
   flags.written=true;
  }
 };
 const sdk={
  environment:local?'local':'crazygames',async init(){life.push('init')},data,
  user:{addAuthListener(fn){flags.auth=fn}},
  game:{settings:{muteAudio:local},addSettingsChangeListener(fn){flags.settings=fn},
   loadingStart(){life.push('loadingStart')},loadingStop(){life.push('loadingStop')},
   gameplayStart(){life.push('gameplayStart')},gameplayStop(){life.push('gameplayStop')},
   happytime(){life.push('happytime')},reportGameCompletedPercentage(n){life.push('progress:'+n)}},
  ad:{requestAd(kind,callbacks){ads.push(kind);callbacks.adStarted();callbacks.adFinished()}}
 };
 const canvas={setAttribute(){},addEventListener(type,fn){listeners.set(type,fn)}};
 const loader={querySelector(){return {setAttribute(){}}}};
 const document={documentElement:{},referrer:'',querySelector:q=>q==='#unity-canvas'?canvas:loader,
  createElement:()=>({remove(){}}),head:{appendChild(script){script.onerror()}}};
 const location=new URL((portal?'https://www.crazygames.com/game/offline':'http://127.0.0.1:8523/')+query);
 location.reload=()=>{flags.reload=true};
 const window={location,localStorage:data};
 if(!local)window.CrazyGames={SDK:sdk};
 configure?.({sdk,values,window,document,flags,life});
 const js={},context={window,location,document,URL,URLSearchParams,navigator:{language:browserLocale,...device},performance,
  setTimeout,clearTimeout,mergeInto:Object.assign,LibraryManager:{library:js},UTF8ToString:s=>s};
 vm.runInNewContext(source+'\n'+plugin+'\nwindow.testDpr=pixelRatio()',context);
 const cg=window.PixelHuntCG;
 const [lang]=await Promise.all([cg.boot(),cg.boot()]);
 assert.equal(document.documentElement.lang,lang);
 assert.equal(cg.getData(key),newPlayer?null:base);
 const unity={SendMessage:(go,method,value)=>messages.push([method,value])};
 cg.attachUnity(unity);
 cg.attachUnity(unity);
 const attached=messages.splice(0);
 const save=(v,k=key)=>js.PixelHunt_WriteProgress(k,v);
 const ad=(kind='rewarded',request='7')=>js.PixelHunt_RequestAd(kind,'Lantern Glade',request);
 return {window,sdk,cg,values,flags,listeners,messages,ads,save,ad,life,lang,attached,js,
  allowed:js.PixelHunt_CanRequestRewardedAd,invalid:js.PixelHunt_StorageInvalidated};
}

async function platform(){
 const t=await fixture({portal:true,configure({sdk}){
  sdk.user={isUserAccountAvailable:false,systemInfo:{locale:'ru-RU'},addAuthListener(){throw Error('accounts unavailable')}};
  sdk.game.settings.muteAudio=true;
 }});
 assert.equal(t.lang,'ru');
 assert.equal(t.js.PixelHunt_InitialLanguage(),2);
 assert.equal(t.save(earned),1,'embedded Data works without accounts');
 assert.deepEqual(t.attached,[['OnPlatformMuteChanged',1]]);
 t.flags.settings({disableChat:true});
 assert.equal(t.js.PixelHunt_IsPlatformMuted(),1);
 t.flags.settings({muteAudio:false});
 assert.deepEqual(t.messages,[['OnPlatformMuteChanged',0]]);
 assert.equal(t.js.PixelHunt_IsPlatformMuted(),0);
 t.js.PixelHunt_GameplayStop();
 for(let i=0;i<2;i++)t.js.PixelHunt_GameplayStart();
 for(let i=0;i<2;i++)t.js.PixelHunt_GameplayStop();
 assert.deepEqual(t.life,['init','loadingStart','loadingStop','gameplayStart','gameplayStop']);
 delete t.window.CrazyGames;
 t.cg.gameplayStart();t.cg.gameplayStop();t.cg.happytime();
 assert.equal(t.life.length,5);
 const forced=await fixture({query:'?lang=uz&muteAudio=true',configure({sdk}){
  sdk.user.systemInfo={locale:'ru_RU'};
 }});
 assert.equal(forced.lang,'uz');
 forced.flags.settings({muteAudio:false});
 assert.equal(forced.js.PixelHunt_IsPlatformMuted(),1);
 const saved=await fixture({portal:true,query:'?lang=ru',configure({values}){values.set('pixelhunt.language.v1','uz')}});
 assert.equal(saved.lang,'uz');
 for(const locale of ['fr-FR',undefined]){
  const fallback=await fixture({portal:true,browserLocale:'ru-RU',configure({sdk}){sdk.user.systemInfo={locale}}});
  assert.equal(fallback.lang,'en','unsupported or missing SDK locale uses English on the portal');
 }
 assert.equal((await fixture({local:true,browserLocale:'ru-RU'})).lang,'ru');
}

async function basicLaunch(){
 for(const options of [
  {portal:true,query:'?cgMock=1&cgBasic=0&lang=uz'},
  {configure({document}){document.referrer='https://www.crazygames.com/preview'}},
  {query:'?cgBasic=1'}
 ]){
  const t=await fixture(options);
  assert.equal(t.allowed(),0);
  assert.equal(t.ad(),0);
  assert.equal(t.ad('midgame'),0);
  assert.deepEqual(t.ads,[],'the first ad must also be suppressed');
  assert.equal(t.save(earned),1);
  if(options.portal)assert.equal(t.lang,'en');
  for(const n of [0,80,100])t.js.PixelHunt_ReportCompletion(n);
  assert.deepEqual(t.life.slice(-3),['progress:0','progress:80','progress:100']);
  t.flags.auth();
  t.js.PixelHunt_ReportCompletion(0);
  assert.equal(t.life.at(-1),'progress:100','ignore stale reports after account switch');
 }
 const t=await fixture({portal:true});
 t.sdk.game.reportGameCompletedPercentage=()=>Promise.reject(Error('unavailable'));
 t.js.PixelHunt_ReportCompletion(2);
 delete t.sdk.game.reportGameCompletedPercentage;
 t.js.PixelHunt_ReportCompletion(4);
 assert.equal(t.save(earned),1);
}

async function startup(){
 let attempts=0;
 const retry=await fixture({portal:true,configure({sdk,window,document}){
  delete window.CrazyGames;
  document.head.appendChild=s=>{
   if(++attempts===1){s.onerror();return}
   window.CrazyGames={SDK:sdk};s.onload();
  };
 }});
 assert.equal(attempts,2);
 assert.deepEqual(retry.life,['init','loadingStart','loadingStop']);
 // A slow but healthy request should finish once without duplicate SDK execution.
 let pending=0;
 const slow=await fixture({portal:true,configure({sdk,window,document}){
  delete window.CrazyGames;
  document.head.appendChild=s=>{
   pending++;
   setTimeout(()=>{window.CrazyGames={SDK:sdk};s.onload()},3150);
  };
 }});
 assert.equal(pending,1);
 assert.deepEqual(slow.life,retry.life);
 for(const reason of ['script','init','data']){
  let state,rawCalls=0;
  await assert.rejects(fixture({portal:true,configure(args){
   state=args;
   args.window.localStorage={getItem(){rawCalls++;return null},setItem(){rawCalls++}};
   if(reason==='script')delete args.window.CrazyGames;
   if(reason==='init')args.sdk.init=async()=>{throw Error('network')};
   if(reason==='data')args.sdk.data.getItem=()=>{throw {code:'dataModuleDisabled'}};
  }}));
  assert.equal(rawCalls,0);
  assert.equal(state.window.PixelHuntCG.setData(key,'blank'),0);
  assert.equal(state.window.PixelHuntCG.canRequestAd('rewarded'),false);
  assert.ok(!state.life.includes('loadingStart'),'no Unity loading events on failed preflight');
  assert.equal(state.flags.settings,undefined);
  assert.equal(state.values.get(key),base);
 }
}

async function adLifecycle(){
 const offline=await fixture({configure({sdk}){sdk.game.isOfflineMode=true}});
 assert.equal(offline.ad('midgame'),0);
 assert.equal(offline.ad(),1);
 assert.deepEqual(offline.ads,['rewarded']);
 for(const [code,method] of [['adsDisabled','OnSdkAdsDisabled'],['adsDisabledBasicLaunch','OnSdkAdsDisabled'],['adblock','OnSdkAdBlocked']]){
  const t=await fixture();
  let calls=0;
  t.sdk.ad.requestAd=(kind,cb)=>{
   calls++;
   cb.adError(code==='adsDisabledBasicLaunch'?code:{code});
   cb.adFinished();cb.adError();cb.adStarted();
  };
  assert.equal(t.ad(code==='adsDisabled'?'midgame':'rewarded'),1);
  assert.deepEqual(t.messages,[[method,'7']]);
  assert.equal(t.allowed(),0);
  assert.equal(t.ad(),0);
  assert.equal(t.ad('midgame'),0);
  assert.equal(calls,1,'do not prompt again after a session-wide refusal');
  assert.equal(t.save(earned),1,'disabled ads must not disable saving');
 }
 const t=await fixture();
 t.sdk.ad.requestAd=()=>{throw {code:'unfilled'}};
 assert.equal(t.ad(),1);
 t.sdk.ad.requestAd=()=>Promise.reject({code:'adCooldown'});
 assert.equal(t.ad('midgame','8'),1);
 await new Promise(resolve=>setImmediate(resolve));
 assert.deepEqual(t.messages,[['OnSdkAdError','7'],['OnSdkAdError','8']]);
 assert.equal(t.allowed(),1);
 const callbacks=[];
 t.sdk.ad.requestAd=(kind,cb)=>{callbacks.push(cb)};
 t.ad('rewarded','9');t.ad('rewarded','10');
 callbacks[0].adError({code:'adsDisabled'});
 callbacks[0].adFinished();
 callbacks[1].adStarted();callbacks[1].adStarted();
 callbacks[1].adFinished();callbacks[1].adFinished();
 callbacks[1].adError({code:'adblock'});
 assert.deepEqual(t.messages.slice(2),[['OnSdkAdStarted','10'],['OnSdkAdFinished','10']]);
 assert.equal(t.allowed(),1);
 t.ad('rewarded','11');
 t.flags.auth();
 callbacks[2].adFinished();
 assert.equal(t.messages.length,4,'do not apply an old account reward after auth');
}

async function rendering(){
 for(const [ua,platform,points,fine,w,h,mobile,dpr] of [
  ['Android','Linux',5,false,390,844,1,1.125],
  ['iPhone','iPhone',5,false,844,390,1,1.125],
  ['Safari','MacIntel',5,true,1024,768,1,Math.sqrt(560000/(1024*768))],
  ['Safari','MacIntel',0,true,1440,900,0,Math.sqrt(2073600/(1440*900))],
  ['Chrome','Win32',0,true,1920,1080,0,1],
  ['Chrome','Win32',0,true,2560,1440,0,1],
  ['Chrome','Win32',10,true,1280,720,0,1.5],
  ['Chrome','Win32',10,true,907,510,0,1.5],
  ['Chrome','Linux',5,false,1280,1024,1,.75],
  ['Chrome','Linux',0,true,360,720,0,1.5]
 ]){
  const x=await fixture({local:true,device:{userAgent:ua,platform,maxTouchPoints:points},
   configure:({window})=>Object.assign(window,{innerWidth:w,innerHeight:h,devicePixelRatio:3,matchMedia:()=>({matches:fine})})});
  assert.equal(x.js.PixelHunt_MobileRendering(),mobile);
  assert.equal(x.window.testDpr,dpr);
 }
 const low=await fixture({local:true,device:{userAgent:'Android'},configure:({window})=>window.devicePixelRatio=1});
 assert.equal(low.window.testDpr,1);
}

async function main(){
 await rendering();
 await platform();
 await basicLaunch();
 await startup();
 await adLifecycle();
 for(const fail of ['read','throw','false','promise','discard']){
  const t=await fixture();
  assert.equal(t.save(base),1);
  t.flags.fail=fail;
  assert.equal(t.save(earned),0);
  assert.equal(t.values.get(key),base);
  assert.equal(t.invalid(),0);
  assert.equal(t.allowed(),0);
  assert.equal(t.ad(),0);
  assert.deepEqual(t.ads,[]);
  t.flags.fail=null;
  assert.equal(t.save('preferences','pixelhunt.settings.v1'),1);
  assert.equal(t.allowed(),0,'an unrelated write cannot release the reward gate');
  assert.equal(t.save(earned),1);
  assert.equal(t.values.get(key),earned);
  assert.equal(t.allowed(),1);
  assert.equal(t.ad(),1);
  assert.deepEqual(t.ads,['rewarded']);
  assert.deepEqual(t.messages,[['OnSdkAdStarted','7'],['OnSdkAdFinished','7']]);
 }
 for(const foreign of [false,true]){
  const t=await fixture();
  t.flags.fail='verify';
  assert.equal(t.save(earned),0);
  assert.equal(t.ad(),0);
  assert.equal(t.values.get(key),earned);
  if(foreign)t.values.set(key,'another tab');
  t.flags.fail=null;
  assert.equal(t.save(base),foreign?0:1);
  assert.equal(t.invalid(),foreign?1:0);
  assert.equal(t.values.get(key),foreign?'another tab':base);
 }
 for(const fault of ['changed','detached','account']){
  const t=await fixture(),data=t.sdk.data;
  if(fault==='changed')t.values.set(key,'from another session');
  if(fault==='detached')delete t.sdk.data;
  if(fault==='account'){t.flags.auth();assert.equal(t.flags.reload,true)}
  assert.equal(t.save(earned),0);
  t.sdk.data=data;
  assert.equal(t.invalid(),1);
  assert.equal(t.save(earned),0);
  assert.equal(t.values.get(key),fault==='changed'?'from another session':base);
  assert.equal(t.allowed(),0);
  assert.equal(t.ad(),0);
  assert.deepEqual(t.ads,[]);
 }
 for(const [foreign,write] of [[key,energy],[energy,key],['pixelhunt.progress.v1',key]]){
  const t=await fixture({newPlayer:true});
  t.values.set(foreign,'another tab');
  assert.equal(t.save('stale first play',write),0);
  assert.equal(t.values.get(foreign),'another tab');
  assert.equal(t.values.has(write),false);
  assert.equal(t.invalid(),1);
  assert.equal(t.ad(),0);
 }
 const player=await fixture({newPlayer:true});
 player.flags.fail='throw';
 assert.equal(player.save('{"energy":0}',energy),0);
 assert.equal(player.allowed(),0);
 player.flags.fail=null;
 assert.equal(player.save('{"energy":2}',energy),1);
 assert.equal(player.allowed(),1);
 assert.equal(player.values.has(key),false,'a wallet-only save must not start the first round');
 const t=await fixture({local:true});
 assert.equal(t.cg.ready,false);
 assert.equal(t.allowed(),1,'local demo ads can reconnect');
 t.window.CrazyGames={SDK:t.sdk};
 assert.equal(t.ad(),1);
 await new Promise(resolve=>setImmediate(resolve));
 assert.deepEqual(t.messages,[['OnPlatformMuteChanged',1],['OnSdkAdStarted','7'],['OnSdkAdFinished','7']]);
 t.flags.settings({muteAudio:false});
 assert.deepEqual(t.messages.at(-1),['OnPlatformMuteChanged',0]);
 for(const [kind,event,expected] of [['keydown',{key:'Tab'},true],['keydown',{key:'ArrowLeft'},true],
  ['keydown',{key:' ',ctrlKey:true},false],['wheel',{ctrlKey:true},false],['wheel',{},true],['contextmenu',{},true]]){
  let prevented=false;
  t.listeners.get(kind)({...event,preventDefault(){prevented=true}});
  assert.equal(prevented,expected);
 }
 console.log('Reward bridge PASS: Basic Launch, SDK startup retry, lifecycle, progress, locale, mute, embedded Data, ads, conflicts, account isolation, canvas controls');
}
main().catch(error=>{console.error(error);process.exitCode=1});
