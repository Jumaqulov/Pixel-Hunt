'use strict';
// Run the shipping WebGL bridge with an in-memory SDK. Never fetch the SDK,
// start Unity or use a browser profile. --build also checks the generated HTML.
const assert=require('node:assert/strict');
const fs=require('node:fs'),path=require('node:path'),vm=require('node:vm');
const read=file=>fs.readFileSync(path.resolve(__dirname,'../..',file),'utf8');
function bridge(file){
 const html=read(file),start=html.indexOf('const canvas ='),end=html.indexOf('window.pixelHuntLanguage(params.');
 assert.ok(start>=0 && end>start);
 return html.slice(start,end).replaceAll('\r\n','\n');
}
const source=bridge('Unity3D/Assets/WebGLTemplates/MosaicBurrow/index.html');
if(process.argv.includes('--build'))assert.equal(bridge('Builds/PixelHunt-Web/index.html'),source);
const plugin=read('Unity3D/Assets/Plugins/WebGL/PixelHuntProgress.jslib');
const key='pixelhunt.progress.v3',energy='pixelhunt.energy.v1',base='{"speedBoostsLeft":0}',earned='{"speedBoostsLeft":1}';

async function fixture({local=false,newPlayer=false}={}){
 const values=new Map(newPlayer?[]:[[key,base]]),messages=[],ads=[],listeners=new Map(),flags={};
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
  environment:local?'local':'crazygames',async init(){},data,
  user:{addAuthListener(fn){flags.auth=fn}},
  game:{settings:{muteAudio:local},loadingStart(){},addSettingsChangeListener(fn){flags.settings=fn}},
  ad:{requestAd(kind,callbacks){ads.push(kind);callbacks.adStarted();callbacks.adFinished()}}
 };
 const canvas={setAttribute(){},addEventListener(type,fn){listeners.set(type,fn)}};
 const loader={querySelector(){return {setAttribute(){}}}};
 const document={documentElement:{},referrer:'',querySelector:q=>q==='#unity-canvas'?canvas:loader,
  createElement:()=>({remove(){}}),head:{appendChild(script){script.onerror()}}};
 const location=new URL(local?'http://127.0.0.1:8523/':'https://www.crazygames.com/game/offline');
 location.reload=()=>{flags.reload=true};
 const window={location,localStorage:data};
 if(!local)window.CrazyGames={SDK:sdk};
 const js={},context={window,location,document,URL,URLSearchParams,navigator:{language:'en'},performance,
  setTimeout,clearTimeout,mergeInto:Object.assign,LibraryManager:{library:js},UTF8ToString:s=>s};
 vm.runInNewContext(source+'\n'+plugin,context);
 const cg=window.PixelHuntCG;
 await cg.boot();
 assert.equal(cg.getData(key),newPlayer?null:base);
 cg.unity={SendMessage:(go,method,value)=>messages.push([method,value])};
 const save=(v,k=key)=>js.PixelHunt_WriteProgress(k,v);
 const ad=()=>js.PixelHunt_RequestAd('rewarded','Lantern Glade','7');
 return {window,sdk,cg,values,flags,listeners,messages,ads,save,ad,
  allowed:js.PixelHunt_CanRequestRewardedAd,invalid:js.PixelHunt_StorageInvalidated};
}

async function main(){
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
 console.log('Reward bridge PASS: retry, conflicts, account isolation, reconnect mute, canvas controls');
}
main().catch(error=>{console.error(error);process.exitCode=1});
