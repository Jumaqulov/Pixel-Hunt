'use strict';
const {entry,play,K,prefs,fresh,last,assert}=require('./player.cjs');

const energy=(amount,penalized=false)=>({version:1,energy:amount,penalized});
const settings={...prefs,reducedMotion:true};
const occupied=s=>s.cards.filter(c=>c.seat>=0).length;

async function atomic(browser){
 await play(browser,'energy-atomic',390,{seed:{
  [K.game]:fresh(2),[K.prefs]:settings,[K.energy]:energy(3)
 }},async t=>{
  await t.tap(t.g.play);
  for(let i=0;i<5;i++)await t.tap(t.g.card(2,2));
  const loss=await t.until(s=>s.energyState?.penalized===true);
  assert.equal(occupied(loss),5);
  assert.deepEqual(loss.energyState,energy(2,true));
  await t.p.evaluate(key=>{
   const set=Storage.prototype.setItem;
   window.failedCampaignWrites=0;
   Storage.prototype.setItem=function(k,v){
    if(this===localStorage && k===key){
     window.failedCampaignWrites++;
     throw new DOMException('Rejected checkpoint','QuotaExceededError');
    }
    return set.call(this,k,v);
   };
  },K.game);
  await t.tap(t.g.loss);
  assert.ok(await t.p.evaluate(()=>window.failedCampaignWrites>0));
  assert.deepEqual(await t.read(),loss);
  assert.deepEqual(await t.read(K.energy),energy(3));
  await t.shot('restart-write-rejected');
  await t.reload();await t.tap(t.g.play);
  assert.deepEqual(await t.read(),loss);
  await t.tap(t.g.loss);
  const restart=await t.until(s=>occupied(s)===0);
  assert.deepEqual(restart.energyState,energy(2));
  for(let i=0;i<5;i++)await t.tap(t.g.card(2,2));
  const nextLoss=await t.until(s=>s.energyState?.penalized===true);
  assert.deepEqual(nextLoss.energyState,energy(1,true));
  t.write('loss-and-restart',{loss:loss.energyState,restart:restart.energyState,nextLoss:nextLoss.energyState});
 });
}

async function hint(browser){
 await play(browser,'full-slot-hint',390,{seed:{
  [K.game]:fresh(1),[K.prefs]:settings
 }},async t=>{
  await t.tap(t.g.play);
  await t.shot('front-crates');
  for(let i=0;i<5;i++)await t.tap(t.g.card(1,2),150);
  const busy=await t.until(s=>occupied(s)===5 && s.trips.length>0);
  await t.tap(t.g.tool(0));
  assert.equal(occupied(await t.read()),occupied(busy));
  await t.shot('wait-for-free-slot');
 });
}

function installAds(){
 window.adRequests=[];
 window.CrazyGames={SDK:{
  environment:'local',async init(){},
  game:{settings:{},loadingStart(){},loadingStop(){},gameplayStart(){},gameplayStop(){},happytime(){}},
  data:{getItem:k=>localStorage.getItem(k),setItem:(k,v)=>localStorage.setItem(k,v),removeItem:k=>localStorage.removeItem(k)},
  ad:{requestAd:(kind,callbacks)=>window.adRequests.push({kind,callbacks})}
 }};
}

async function hintPersistence(browser){
 await play(browser,'hint-persistence',390,{seed:{
  [K.game]:fresh(1),[K.prefs]:settings
 },init:p=>p.addInitScript(installAds)},async t=>{
  const {g,tap,read,reload,p,shot}=t;
  await tap(g.play);
  assert.equal((await read()).hintsLeft,3,'a v3 checkpoint without a Hint count starts at three');
  for(const remaining of [2,1,0]){
   await tap(g.tool(0));
   const used=await read();
   assert.equal(used.hintsLeft,remaining);
   assert.equal(used.hintUsed,true);
   // Reload directly without pausing or moving a card to write a separate checkpoint.
   await reload();
   await tap(g.play);
   const resumed=await read();
   assert.equal(resumed.hintsLeft,remaining);
   assert.equal(resumed.hintUsed,true);
  }
  await shot('exhausted-after-reload');
  await tap(g.tool(0));
  assert.deepEqual(await p.evaluate(()=>window.adRequests.map(r=>r.kind)),['rewarded']);
  await p.evaluate(()=>{
   window.adRequests[0].callbacks.adStarted();
   window.adRequests[0].callbacks.adFinished();
  });
  await t.until(s=>s.hintsLeft===1);
  await reload();
  await tap(g.play);
  assert.equal((await read()).hintsLeft,1,'the remaining rewarded Hint survives reload');
  await shot('rewarded-hint-after-reload');
 });
}

async function ads(browser){
 await play(browser,'energy-ad-watchdog',390,{seed:{
  [K.game]:{...fresh(2),energyState:energy(0)},[K.prefs]:settings
 },init:p=>p.addInitScript(installAds)},async t=>{
  const {p,g,tap,read,wait,until,shot}=t;
  const clickAd=()=>tap(g.panel(180,368));
  const calls=()=>p.evaluate(()=>window.adRequests.map(r=>r.kind));
  const callback=(index,method)=>p.evaluate(([i,m])=>window.adRequests[i].callbacks[m](),[index,method]);
  await tap(g.play);
  await clickAd();
  assert.deepEqual(await calls(),['rewarded']);
  await shot('request-in-flight');
  await wait(15800);
  await clickAd();
  assert.deepEqual(await calls(),['rewarded','rewarded']);
  await callback(0,'adFinished');
  assert.deepEqual((await read()).energyState,energy(0));
  await callback(1,'adStarted');
  await callback(1,'adError');
  assert.deepEqual((await read()).energyState,energy(0));
  await shot('free-retry-still-offered');
  await clickAd();
  await callback(2,'adStarted');
  await callback(2,'adFinished');
  await until(s=>s.energyState?.energy===2);
  await callback(2,'adFinished');
  assert.deepEqual((await read()).energyState,energy(2));
 });
}

async function regenDuringAd(browser){
 const anchor=1700000000;
 const time=elapsedSeconds=>(anchor+elapsedSeconds)*1000;
 await play(browser,'energy-regen-during-ad',390,{seed:{
  [K.game]:{...fresh(1),energyState:energy(0),energyAnchorUtc:anchor},[K.prefs]:settings
 },init:async p=>{
  await p.clock.setFixedTime(time(599));
  await p.addInitScript(installAds);
 }},async t=>{
  const {p,g,tap,read,wait,until,write}=t;
  await tap(g.play);
  await tap(g.panel(180,368));
  assert.deepEqual(await p.evaluate(()=>window.adRequests.map(r=>r.kind)),['rewarded']);
  const before=(await read()).energyState;
  assert.deepEqual(before,energy(0));
  await p.evaluate(()=>window.adRequests[0].callbacks.adStarted());
  // Change only the browser wall time. Unity's next regen tick runs during the active ad.
  await p.clock.setFixedTime(time(607));
  const regenerated=await until(s=>s.energyState?.energy===1);
  assert.equal(regenerated.energyAnchorUtc,anchor+600);
  const finish=()=>p.evaluate(()=>window.adRequests[0].callbacks.adFinished());
  await finish();
  const rewarded=await until(s=>s.energyState?.energy===3);
  assert.equal(rewarded.energyAnchorUtc,regenerated.energyAnchorUtc);
  await finish();
  await wait(300);
  const duplicate=(await read()).energyState;
  assert.deepEqual(duplicate,energy(3));
  write('reward-balances',{before,regenerated:regenerated.energyState,rewarded:rewarded.energyState,duplicate});
 });
}

async function midgame(browser){
 await play(browser,'midgame-ad-watchdog',907,{seed:{
  [K.game]:last(0),[K.prefs]:settings
 },init:p=>p.addInitScript(installAds)},async t=>{
  await t.tap(t.g.play);
  const start=await t.read(), lane=start.cards[0].lane;
  await t.tap(t.g.card(0,lane));
  await t.until(s=>s.collection===1 && s.cards.length===0);
  await t.tap(t.g.album(180,539));
  assert.deepEqual(await t.p.evaluate(()=>window.adRequests.map(r=>r.kind)),['midgame']);
  const next=await t.until(s=>s.level===1,22000);
  assert.equal(next.collection,1);
  await t.p.evaluate(()=>window.adRequests[0].callbacks.adFinished());
  assert.equal((await t.read()).level,1);
 });
}

async function started(browser){
 await play(browser,'started-ad-watchdog',390,{seed:{
  [K.game]:{...fresh(2),energyState:energy(0)},[K.prefs]:settings
 },init:p=>p.addInitScript(installAds)},async t=>{
  await t.tap(t.g.play);
  await t.tap(t.g.panel(180,368));
  await t.p.evaluate(()=>window.adRequests[0].callbacks.adStarted());
  await t.shot('started');
  await t.wait(121000);
  assert.deepEqual((await t.read()).energyState,energy(0));
  await t.shot('timed-out');
  await t.tap(t.g.panel(180,300));
  assert.deepEqual((await t.read()).energyState,energy(1));
  await t.p.evaluate(()=>window.adRequests[0].callbacks.adFinished());
  assert.deepEqual((await t.read()).energyState,energy(1));
 });
}

entry(module,async b=>{
 for(const suite of [atomic,hint,hintPersistence,ads,regenDuringAd,midgame,started])await suite(b);
});
Object.assign(module.exports,{atomic,hint,hintPersistence,ads,regenDuringAd,midgame,started});
