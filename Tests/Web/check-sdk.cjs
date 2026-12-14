'use strict';
// Isolate mock accounts from raw localStorage and record attempts to touch player keys.
const {entry,play,K,prefs,fresh,last,assert,inspect}=require('./player.cjs');
function install({K,mode,cloud}){
 const ss=sessionStorage;
 if(!ss.account){ss.account='A';ss.cloud=JSON.stringify({A:cloud,B:{}});ss.trace='[]'}
 const log=(...a)=>{const lines=JSON.parse(ss.trace);lines.push(a);ss.trace=JSON.stringify(lines)};
 const raw=localStorage;
 for(const op of ['getItem','setItem','removeItem']){
  const fn=Storage.prototype[op];
  Storage.prototype[op]=function(k,...args){if(this===raw&&Object.values(K).includes(k))log('raw',op,k);return fn.call(this,k,...args)};
 }
 const read=k=>{log('get',ss.account,k);if(mode==='read-error'&&k===K.game)throw Error('read denied');
  return JSON.parse(ss.cloud)[ss.account][k]??null};
 const write=(k,v)=>{
  log('set',ss.account,k);
  if(mode==='throw')throw Error('quota');
  if(mode==='reject')return Promise.reject(Error('write rejected'));
  if(mode==='false')return false;
  const db=JSON.parse(ss.cloud);if(v===null)delete db[ss.account][k];else db[ss.account][k]=v;ss.cloud=JSON.stringify(db);
 };
 let auth;
 window.switchAccount=()=>{
  ss.account='B';
  auth({username:'B'});
  // The portal reloads the game after login when Data Module is in use.
  // An earlier iframe reload would cancel this task and skip the trace.
  log('auth',window.PixelHuntCG.storageInvalidated,window.PixelHuntCG.setData(K.lang,'ru'));
  setTimeout(()=>{log('portal','reload');location.reload()},100);
 };
 window.CrazyGames={SDK:{
  environment:'crazygames',init:async()=>{log('sdk','init');if(mode==='init-error')throw Error('offline')},
  user:{isUserAccountAvailable:mode!=='embedded',systemInfo:{locale:mode==='embedded'?'ru-RU':'en-US'},
   addAuthListener(fn){if(mode==='embedded')throw Error('accounts unavailable');auth=fn}},
  data:mode==='no-module'?undefined:{getItem:read,setItem:write,removeItem:k=>write(k,null)},
  game:{settings:{muteAudio:false},loadingStart(){log('sdk','loadingStart')},loadingStop(){log('sdk','loadingStop')},
   reportGameCompletedPercentage(n){log('progress',ss.account,n)},
   gameplayStart(){log('sdk','gameplayStart')},gameplayStop(){log('sdk','gameplayStop')},happytime(){log('sdk','happytime')}}
 }};
}
const stale={[K.game]:JSON.stringify(fresh(5)),[K.old]:JSON.stringify(fresh(3)),[K.lang]:'ru',
 [K.prefs]:JSON.stringify({...prefs,music:-4}),[K.energy]:JSON.stringify({version:1,energy:0,penalized:false})};
async function scenario(browser,mode){
 const anchor=Math.floor(Date.now()/1000)-594;
 const idleSave={...fresh(1),fast:false,countAtDeparture:true,hintsLeft:2,speedBoostsLeft:0,
  energyState:{version:1,energy:3,penalized:false},energyAnchorUtc:anchor};
 const blocked=['read-error','init-error','no-module','missing-script'].includes(mode);
 const cloud=mode==='success'?{[K.old]:JSON.stringify(fresh(1)),[K.lang]:'uz',[K.prefs]:JSON.stringify(prefs)}:
  mode==='idle'?{[K.game]:JSON.stringify(idleSave)}:
  mode==='stale-settings'?{[K.game]:JSON.stringify(fresh(1)),[K.prefs]:JSON.stringify(prefs)}:
  mode==='read-error'?{[K.game]:JSON.stringify(fresh(3))}:{};
 await play(browser,'sdk-'+mode,390,{blocked,query:mode==='missing-script'?'?useLocalSdk=true':'',init:async p=>{
  await p.addInitScript(seed=>{for(const [k,v] of Object.entries(seed))localStorage[k]=v},stale);
  if(mode==='missing-script')await p.route('https://sdk.crazygames.com/**',r=>r.fulfill({contentType:'application/javascript',body:'/* unavailable */'}));
  else await p.addInitScript(install,{K,mode,cloud});
 }},async t=>{
  const {p,shot,tap,g,ready,reload,write,wait}=t;
  const db=()=>p.evaluate(()=>JSON.parse(sessionStorage.cloud||'{}'));
  const trace=()=>p.evaluate(()=>JSON.parse(sessionStorage.trace||'[]'));
  const lang=()=>p.locator('html').getAttribute('lang');
  const put=(k,v)=>p.evaluate(([k,v])=>PixelHuntCG.setData(k,v),[k,v]);
  if(blocked){
   await p.locator('#loader button').waitFor({timeout:12000});await shot('retry');
   assert.equal(await p.evaluate(()=>!!PixelHuntCG.unity),false);
   assert.deepEqual(await p.locator('#loader button').evaluate(button=>({
    focused:document.activeElement===button,
    keys:['Tab',' ','ArrowDown'].map(key=>button.dispatchEvent(
     new KeyboardEvent('keydown',{key,bubbles:true,cancelable:true})))
   })),{focused:true,keys:[true,true,true]});
   assert.equal(await put(K.game,'blank'),0);
   assert.ok(!(await trace()).some(e=>e[0]==='progress'||e[0]==='set'||e[1]==='loadingStart'));
   if(mode!=='missing-script')assert.deepEqual((await db()).A,cloud);
  }else if(mode==='success'){
   assert.equal(await lang(),'uz');assert.deepEqual(JSON.parse((await db()).A[K.game]),fresh(1));
   const shortcuts=(await p.locator('canvas').getAttribute('aria-keyshortcuts')).split(' ');
   for(const key of ['1','5','H','F','A','R','E','Q','W','P','Escape'])assert.ok(shortcuts.includes(key));
   await tap(g.gear);await tap(g.panel(232,220));await tap(g.panel(280,95));await tap(g.panel(180,430));
   await tap(g.play);await tap(g.card(1,0));await wait(600);await t.key('p');
   const a=(await db()).A;assert.equal(a[K.old],cloud[K.old]);assert.equal(a[K.lang],'ru');
   assert.equal(JSON.parse(a[K.prefs]).music,-2);assert.ok(inspect(JSON.parse(a[K.game])).trips.length);
   await reload();assert.equal(await lang(),'ru');assert.deepEqual((await db()).A,a);
   await Promise.all([p.waitForEvent('load'),p.evaluate(()=>window.switchAccount())]);await ready();
   assert.deepEqual((await trace()).filter(e=>e[0]==='auth'||e[0]==='portal'),[
    ['auth',true,0],['portal','reload']
   ],'freeze the old session and let the portal perform the login reload');
   assert.equal(await lang(),'en');assert.deepEqual((await db()).B,{});
   await tap(g.play);assert.equal(JSON.parse((await db()).B[K.game]).level,0);
   assert.deepEqual((await db()).A,a);await shot('account-b');
   assert.deepEqual((await trace()).filter(e=>e[0]==='progress'),[
    ['progress','A',2],['progress','A',2],['progress','B',0]
   ],'publish the active account album once per load');
  }else if(mode==='embedded'){
   assert.equal(await lang(),'ru');
   const events=async()=>(await trace()).filter(e=>e[0]==='sdk').map(e=>e[1]);
   const boot=['init','loadingStart','loadingStop'];
   assert.deepEqual(await events(),boot);
   await tap(g.play);await t.key('p');
   assert.equal(JSON.parse((await db()).A[K.game]).level,0);
   assert.deepEqual(await events(),[...boot,'gameplayStart','gameplayStop']);
   // In-app SDK insets can be different on every side, including in an iframe.
   await p.evaluate(()=>{
    for(const [side,n] of Object.entries({left:23,right:7,top:34,bottom:12}))
     document.documentElement.style.setProperty('--safe-area-inset-'+side,n+'px');
   });
   await p.waitForFunction(()=>{
    const r=document.querySelector('#unity-canvas').getBoundingClientRect();
    return Math.abs(r.x-23)<1 && Math.abs(r.y-34)<1 && Math.abs(innerWidth-r.right-7)<1 && Math.abs(innerHeight-r.bottom-12)<1;
   });
   await wait(200);await shot('safe-area-paused');
  }else if(mode==='idle'){
   // A restored tab can have stale SDK data even when getItem still returns its
   // original snapshot. Neither missing settings nor an inactive wallet owns a write.
   const unchanged=async()=>{
    assert.deepEqual((await trace()).filter(e=>e[0]==='set'),[],'idle tab attempted a save');
    assert.deepEqual((await db()).A,cloud);
   };
   await unchanged();
   // Let the wallet tick without jumping the browser clock during touch input.
   await wait(Math.max(1250,(anchor+602)*1000-Date.now()));
   await unchanged();
   await tap(g.albumTab);await shot('idle-album');await tap(g.albumBack);
   await p.evaluate(()=>window.dispatchEvent(new Event('blur')));
   await wait(300);
   await p.evaluate(()=>window.dispatchEvent(new Event('focus')));
   await wait(300);
   await unchanged();
   await tap(g.play);
   await p.waitForFunction(()=>PixelHuntCG.gameplayActive);
   await tap(g.card(1,0));
   await p.waitForFunction(k=>JSON.parse(JSON.parse(sessionStorage.cloud).A[k]).cards.some(c=>c.seat>=0),K.game);
   const resumed=inspect(JSON.parse((await db()).A[K.game]));
   assert.equal(resumed.level,idleSave.level);
   assert.equal(resumed.energyState.energy,4);
   assert.equal(resumed.energyAnchorUtc,anchor+600);
   assert.equal(resumed.hintsLeft,idleSave.hintsLeft);
   assert.equal(resumed.speedBoostsLeft,idleSave.speedBoostsLeft);
  }else if(mode==='stale-settings'){
   // A setting changes a different key but still submits the same SDK data.
   // A newer campaign must stop both that write and all subsequent saves.
   const newer={...cloud,[K.game]:JSON.stringify(fresh(3))};
   await p.evaluate(next=>{const db=JSON.parse(sessionStorage.cloud);db.A=next;sessionStorage.cloud=JSON.stringify(db)},newer);
   assert.equal(await put(K.prefs,JSON.stringify({...prefs,music:-2})),0);
   assert.equal(await p.evaluate(()=>PixelHuntCG.storageInvalidated),true);
   assert.equal(await put(K.lang,'ru'),0);
   assert.equal(await put(K.game,cloud[K.game]),0);
   assert.deepEqual((await trace()).filter(e=>e[0]==='set'),[]);
   assert.deepEqual((await db()).A,newer);
  }else if(mode==='stale'){
   // A write before any successful read is rejected. A foreign checkpoint appearing
   // after a successful null read also survives focus saves and the next reload.
   assert.equal(await put('unread','unverified'),0);
   await p.evaluate(([k,s])=>{const x=JSON.parse(sessionStorage.cloud);x.A[k]=s;sessionStorage.cloud=JSON.stringify(x)},[K.game,JSON.stringify(fresh(2))]);
   await tap(g.play);await t.key('p');
   assert.deepEqual(JSON.parse((await db()).A[K.game]),fresh(2));await reload();
   await tap(g.play);assert.equal(JSON.parse((await db()).A[K.game]).level,2);
  }else if(mode==='vanish'){
   // Persist non-default settings and real cargo before disconnecting.
   await tap(g.gear);await tap(g.panel(280,342));await tap(g.panel(180,430));
   await tap(g.play);await tap(g.card(0,0));
   await p.waitForFunction(k=>JSON.parse(JSON.parse(sessionStorage.cloud).A[k]).delivered.length>0,K.game);
   await t.key('p');const before=await db();
   assert.ok(JSON.parse(before.A[K.game]).trips.length);
   await p.evaluate(()=>{window.savedModule=window.CrazyGames.SDK.data;window.CrazyGames.SDK.data=undefined});
   await t.key('p');await tap(g.card(0,1));await t.key('p');assert.deepEqual(await db(),before);
   assert.equal(await put(K.game,'blank'),0);
   await p.evaluate(()=>{window.CrazyGames.SDK.data=window.savedModule});
   assert.equal(await put(K.game,'stale-before-reload'),0);
   await reload();assert.deepEqual(await db(),before);
   // With a valid cloud save, a rejected write must leave the last successful
   // checkpoint authoritative even if an unrelated raw save is present.
   await p.evaluate(()=>{window.CrazyGames.SDK.data.setItem=()=>{throw Error('offline')}});
   assert.equal(await put(K.game,'rejected'),0);
   assert.equal(await p.evaluate(k=>PixelHuntCG.getData(k),K.game),before.A[K.game]);
   await reload();assert.deepEqual(await db(),before);
   write('preserved',before);
  }else{
   assert.equal(await lang(),'en');
   assert.equal(await p.evaluate(k=>PixelHuntCG.getData(k),K.game),null);
   assert.equal(await put(K.game,'rejected'),0);
   await tap(g.gear);await tap(g.panel(232,220));await tap(g.panel(280,95));await shot('settings-error');
   await tap(g.panel(180,430));await tap(g.play);await tap(g.card(0,0));await shot('not-saved');
   assert.deepEqual((await db()).A,{});await reload();assert.equal(await lang(),'en');
   for(const k of [K.game,K.prefs,K.lang])assert.ok((await trace()).some(e=>e[0]==='set'&&e[2]===k));
  }
  const events=await trace();write('calls',events);write('cloud',await db());
  assert.ok(!events.some(e=>e[0]==='raw'),'raw storage accessed');
  assert.deepEqual(await p.evaluate(keys=>Object.fromEntries(keys.map(k=>[k,localStorage[k]])),Object.keys(stale)),stale);
 });
}
const modes=['success','embedded','throw','false','reject','idle','stale-settings','stale','vanish','read-error','no-module','init-error','missing-script'];
entry(module,async(browser,mode)=>{for(const m of mode?[mode]:modes)await scenario(browser,m)});
async function wideAlbum(browser){
 const index=49,fullAlbum=2**50-1;
 const seed={...last(index),fast:false,stars:2**52-1,starsHigh:2**46-1,failedMask:2**48+2**32};
 const cloud={[K.game]:JSON.stringify(seed),[K.prefs]:JSON.stringify({...prefs,reducedMotion:true})};
 await play(browser,'sdk-wide-album',390,{init:p=>p.addInitScript(install,{K,mode:'success',cloud})},async t=>{
  const {p,g,tap,reload,shot}=t;
  const checkpoint=()=>p.evaluate(key=>JSON.parse(JSON.parse(sessionStorage.cloud).A[key]),K.game);
  assert.deepEqual(await checkpoint(),seed);
  await tap(g.play);
  await tap(g.card(index,seed.cards[0].lane));
  await p.waitForFunction(([key,count])=>JSON.parse(JSON.parse(sessionStorage.cloud).A[key]).collection===count,
   [K.game,fullAlbum],{timeout:35000});
  const completed=inspect(await checkpoint());
  assert.equal(completed.stars,seed.stars);
  assert.equal(completed.starsHigh,2**48-1);
  assert.equal(completed.failedMask,seed.failedMask);
  await tap(g.album(180,539));
  await shot('fifty-postcards');
  await reload();
  await tap(g.play);
  await p.waitForFunction(key=>JSON.parse(JSON.parse(sessionStorage.cloud).A[key]).delivered.length===0,K.game);
  const restored=inspect(await checkpoint());
  assert.equal(restored.level,index);
  for(const field of ['collection','stars','starsHigh','failedMask'])assert.equal(restored[field],completed[field]);
  const trace=await p.evaluate(()=>JSON.parse(sessionStorage.trace));
  assert.ok(trace.some(event=>event[0]==='set'&&event[2]===K.game));
  assert.ok(!trace.some(event=>event[0]==='raw'));
  assert.deepEqual(trace.filter(e=>e[0]==='progress').map(e=>e[2]),[98,100,100],
   'track collected postcards on load, completion and reload, not stars or replays');
 });
}

Object.assign(module.exports,{modes,wideAlbum});
