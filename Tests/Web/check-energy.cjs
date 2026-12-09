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

entry(module,async b=>{for(const suite of [atomic,hint,ads,midgame,started])await suite(b)});
Object.assign(module.exports,{atomic,hint,ads,midgame,started});
