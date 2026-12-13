'use strict';
const {entry,play,K,prefs,fresh,last,inspect,levels,assert}=require('./player.cjs');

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

function installAds(cloud){
 const storage=cloud?sessionStorage:localStorage;
 if(cloud&&!sessionStorage.getItem('rewardFixture')){
  for(const [key,value] of Object.entries(cloud))storage.setItem(key,JSON.stringify(value));
  sessionStorage.setItem('rewardFixture','1');
 }
 window.adRequests=[];
 window.playEvents=[];
 window.CrazyGames={SDK:{
  environment:cloud?'crazygames':'local',async init(){},
  game:{settings:{},loadingStart(){},loadingStop(){},gameplayStart(){window.playEvents.push('start')},
   gameplayStop(){window.playEvents.push('stop')},happytime(){}},
  data:{getItem:k=>storage.getItem(k),setItem:(k,v)=>storage.setItem(k,v),removeItem:k=>storage.removeItem(k)},
  ad:{requestAd(kind,callbacks){
   window.adRequests.push({kind,callbacks});
   if(window.rejectNextRewardedAd){
    window.rejectNextRewardedAd=false;
    return Promise.reject(new Error('SDK rejected ad request'));
   }
  }}
 }};
}

const requests=p=>p.evaluate(()=>(window.adRequests||[]).map(r=>r.kind));
const signalAd=(p,index,method,error)=>p.evaluate(([i,m,e])=>window.adRequests[i].callbacks[m](e),[index,method,error]);

// Jump only this document's wall clock. Unity's frame time, network timeouts
// and other WebView scenarios remain on their normal clocks.
async function nextOfferWindow(t){
 await t.p.evaluate(()=>{
  const previous=Date.now;
  Date.now=()=>previous()+61000;
  // Let Unity refresh its cached per-frame offer state before the next tap.
  return new Promise(resolve=>requestAnimationFrame(()=>requestAnimationFrame(()=>resolve())));
 });
}

async function reopenEnergy(t){
 const before=await requests(t.p);
 // A cooldown expired with the dialog open. Back must still be Back.
 await t.tap(t.g.panel(180,380));
 assert.deepEqual(await requests(t.p),before);
 await t.tap(t.g.play);
}

async function assertCoolingDown(t,target){
 const before=await requests(t.p);
 await t.tap(target);
 assert.deepEqual(await requests(t.p),before);
 assert.equal(await t.p.evaluate(()=>PixelHuntCG.gameplayActive),true,
  'repeated presses during cooldown must not reopen an ad offer');
}

async function watch(t,target,expectRequest=true){
 const before=await requests(t.p);
 await t.tap(target);
 await t.p.waitForFunction(()=>!PixelHuntCG.gameplayActive,null,{timeout:5000});
 assert.deepEqual(await requests(t.p),before,'opening the offer must not request an ad');
 await t.tap(t.g.rewardOffer(true));
 // WebGL can yield several frames while saving and handing off to the SDK.
 if(expectRequest)await t.p.waitForFunction(n=>window.adRequests?.length>n,before.length,{timeout:5000});
}

async function noFreeRewards(browser){
 const init=p=>p.addInitScript(installAds);
 const basic=stage=>({query:'?cgBasic=1',init,seed:{[K.game]:stage,[K.prefs]:settings}});
 function checkpoint(index,delivered){
  const level=levels[index];
  const stage={...fresh(index),delivered,fast:false,speedBoostsLeft:0,hintsLeft:0,bonusSeatMask:0};
  // Preserve exposed front crates by debiting delivered colours from the back.
  const spent=new Map();
  for(const id of delivered){
   const colour=level.cells[id];
   spent.set(colour,(spent.get(colour)||0)+1);
  }
  for(const box of [...stage.cards].reverse()){
   const outstanding=spent.get(box.pigment)||0,take=Math.min(outstanding,box.size);
   spent.set(box.pigment,outstanding-take);
   box.size-=take;
  }
  stage.cards=stage.cards.filter(c=>c.size>0);
  return inspect(stage);
 }
 // Cross the actual threshold with an ant. A replay after collecting the
 // third postcard must not bring back the tutorial or refill spent stock.
 for(const [i,replay] of [[2,false],[2,true],[10,false]]){
  const tutorial=i===2&&!replay,ids=levels[i].ids;
  for(const q of replay?[1]:[1,2,3]){
   const mark=Math.ceil(ids.length*q/4),stage=checkpoint(i,ids.slice(0,mark-1));
   if(replay)Object.assign(stage,{unlocked:3,collection:7});
   await play(browser,`milestone-${i+1}-${replay?'replay-':''}${25*q}`,390,basic(stage),async t=>{
    const {p,g,tap,read,until,key}=t;
    await tap(g.play);
    assert.equal(await p.evaluate(()=>PixelHuntCG.canRequestAd('rewarded')),false);
    await tap(g.card(i,stage.cards[0].lane));
    const crossed=inspect(await until(s=>s.delivered.length>=mark));
    assert.equal(crossed.hintsLeft,tutorial?1:0);
    assert.equal(crossed.speedBoostsLeft,tutorial&&q===1?1:0);
    if(i===10){
     for(const target of [g.tool(0),g.tool(1),g.bonusSeat(0),g.bonusSeat(1)])await assertCoolingDown(t,target);
     await key('q');await key('w');
     const played=inspect(await read());
     assert.equal(played.bonusSeatMask,0);
     assert.equal(played.hintsLeft+played.speedBoostsLeft,0);
     assert.equal(played.fast,false);
     await t.shot('five-seats');
    }
    if(q===1){
     await tap(g.tool(3));await tap(g.restart(true));
     const reset=inspect(await until(s=>s.delivered.length===0));
     assert.equal(reset.hintsLeft,tutorial?3:0);
     assert.equal(reset.speedBoostsLeft,tutorial?1:0);
     assert.equal(reset.bonusSeatMask,0);
    }
    assert.deepEqual(await requests(p),[]);
   });
  }
 }
 // Spend the tutorial stock before the final delivery. Starting the fourth
 // picture and choosing the first from the album must both preserve zero.
 const finish={...last(2),fast:false,hintsLeft:0,speedBoostsLeft:0};
 await play(browser,'tutorial-stock-cutoff',390,basic(finish),async t=>{
  const {g,tap,until,read}=t;
  await tap(g.play);await tap(g.card(2,finish.cards[0].lane));
  await until(s=>s.collection===7,35000);
  await tap(g.album(180,539));
  const fourth=inspect(await until(s=>s.level===3));
  assert.equal(fourth.speedBoostsLeft+fourth.hintsLeft,0);
  await tap(g.tool(2));await tap(g.albumCard(0));await tap(g.album(180,539));
  const first=inspect(await until(s=>s.level===0));
  assert.equal(first.speedBoostsLeft+first.hintsLeft,0);
  await tap(g.tool(0));await tap(g.tool(1));
  const replay=inspect(await read());
  assert.equal(replay.hintUsed,false);
  assert.equal(replay.fast,false);
  assert.deepEqual(await requests(t.p),[]);
 });
 // A previously unlocked slot stays usable, but no neighbouring slot is free.
 const index=10,level=levels[index],half=level.ids.slice(0,Math.ceil(level.ids.length/2));
 const saved=checkpoint(index,half);
 await play(browser,'basic-restored-seat',390,basic({...saved,bonusSeatMask:2}),async t=>{
  await t.tap(t.g.play);
  await t.tap(t.g.bonusSeat(0));
  await t.tap(t.g.bonusSeat(1));
  assert.equal((await t.until(s=>s.preferred===6)).bonusSeatMask,2);
  assert.deepEqual(await requests(t.p),[]);
 });
 await play(browser,'halfway-ad-seat',390,{init,seed:{[K.game]:saved,[K.prefs]:settings}},async t=>{
  await t.tap(t.g.play);
  await watch(t,t.g.bonusSeat(0));
  assert.deepEqual(await requests(t.p),['rewarded']);
  assert.equal((await t.read()).bonusSeatMask,0);
  await signalAd(t.p,0,'adStarted');
  await signalAd(t.p,0,'adFinished');
  await t.until(s=>s.bonusSeatMask===1);
 });
 // At 50% an unavailable bonus must no longer prevent a loss. Keep all
 // neighbours of the five blocked pigments intact so no worker can move.
 const w=level.width,edge=new Set(level.ids.filter(i=>i<w||i>=level.cells.length-w||i%w===0||i%w===w-1)
  .map(i=>level.cells[i]));
 const blocked=level.cards.filter(c=>!edge.has(c.pigment)).slice(0,5);
 assert.equal(blocked.length,5);
 const sealed=new Set(blocked.map(c=>c.pigment));
 const stalled=checkpoint(index,level.ids.filter(i=>![i,i-1,i+1,i-w,i+w].some(id=>sealed.has(level.cells[id])))
  .slice(0,half.length));
 assert.equal(stalled.delivered.length,half.length);
 blocked.forEach((c,seat)=>{stalled.cards.find(box=>box.order===c.order).seat=seat});
 await play(browser,'basic-no-free-rescue',390,basic(inspect(stalled)),async t=>{
  await t.tap(t.g.play);
  const loss=inspect(await t.until(s=>s.energyState?.penalized));
  assert.deepEqual(loss.energyState,energy(4,true));
  assert.equal(occupied(loss),5);
  assert.equal(loss.trips.length,0);
  assert.equal(loss.bonusSeatMask,0);
  await t.shot('lost-with-five');
  assert.deepEqual(await requests(t.p),[]);
  await t.reload();await t.tap(t.g.play);
  assert.deepEqual((await t.read()).energyState,loss.energyState);
 });
}

async function bonusSeats(browser,w,localPreview=false){
 const index=10,level=levels[index];
 const init=p=>localPreview
  ?p.route('https://sdk.crazygames.com/crazygames-sdk-v3.js',route=>route.fulfill({
    contentType:'application/javascript',
    body:`(${installAds.toString()})(); window.CrazyGames.SDK.data=undefined;`
   }))
  :p.addInitScript(installAds);
 await play(browser,localPreview?'local-bonus-seats':'bonus-seats',w,{
  seed:{[K.game]:{...fresh(index),fast:false,speedBoostsLeft:1},[K.prefs]:settings},init
 },async t=>{
  const {p,g,tap,read,wait,until,reload,shot}=t;
  await tap(g.play);
  const initial=inspect(await read());
  assert.equal(initial.bonusSeatMask,0);
  assert.equal(await p.evaluate(()=>PixelHuntCG.canRequestAd('midgame')),!localPreview);
  await shot('both-locked');
  await tap(g.bonusSeat(1));
  await shot('slot-offer');
  await tap(g.rewardOffer(false));
  assert.deepEqual(await requests(p),[]);
  assert.deepEqual(await read(),initial);
  await assertCoolingDown(t,g.bonusSeat(1));
  await nextOfferWindow(t);
  await watch(t,g.bonusSeat(1));
  assert.deepEqual(await requests(p),['rewarded']);
  await signalAd(p,0,'adStarted');
  await signalAd(p,0,'adError');
  await wait(400);
  assert.equal((await read()).bonusSeatMask,0);
  assert.deepEqual(await p.evaluate(()=>window.playEvents),['start','stop','start','stop','start'],
   'one stop per offer, one resume on cancellation or failed ad');

  await assertCoolingDown(t,g.bonusSeat(0));
  await nextOfferWindow(t);
  await watch(t,g.bonusSeat(1));
  assert.deepEqual(await requests(p),['rewarded','rewarded']);
  await signalAd(p,0,'adFinished');
  assert.equal((await read()).bonusSeatMask,0);
  await signalAd(p,1,'adStarted');
  await signalAd(p,1,'adFinished');
  await until(s=>s.bonusSeatMask===2);
  await signalAd(p,1,'adFinished');
  await shot('right-only');
  await tap(g.bonusSeat(1));
  assert.equal((await until(s=>s.preferred===6)).bonusSeatMask,2);
  assert.deepEqual(await requests(p),['rewarded','rewarded']);

  const edge=new Set(level.ids.filter(id=>id<level.width||id>=level.cells.length-level.width||
   id%level.width===0||id%level.width===level.width-1).map(id=>level.cells[id]));
  const heads=Array.from({length:level.cols},(_,lane)=>initial.cards.find(c=>c.lane===lane));
  const front=heads.find(c=>c&&edge.has(c.pigment));
  assert.ok(front,`No exposed opening box for ${level.name}`);
  await tap(g.card(index,front.lane));
  const launched=inspect(await until(s=>s.trips.some(trip=>trip.seat===6&&!trip.queued)));
  assert.equal(launched.bonusSeatMask,2);
  await tap(g.pause);
  await p.waitForFunction(()=>!PixelHuntCG.gameplayActive,null,{timeout:5000});
  const saved=inspect(await read());
  assert.ok(saved.cards.some(c=>c.seat===6)||saved.trips.some(trip=>trip.seat===6));
  await shot('right-in-use');
  await reload();
  assert.deepEqual(await read(),saved);
  await tap(g.play);
  await until(s=>s.delivered.length>saved.delivered.length);
  await watch(t,g.bonusSeat(0));
  assert.deepEqual(await requests(p),['rewarded']);
  await signalAd(p,0,'adStarted');
  await signalAd(p,0,'adFinished');
  const both=inspect(await until(s=>s.bonusSeatMask===3));
  await tap(g.bonusSeat(0));
  assert.equal((await until(s=>s.preferred===5)).bonusSeatMask,3);
  await shot('both-open');
  await tap(g.tool(3));
  await tap(g.restart(true));
  const restarted=inspect(await until(s=>s.bonusSeatMask===0));
  assert.deepEqual(restarted.cards,initial.cards);
  assert.equal(restarted.delivered.length,0);
  assert.equal(restarted.energyState.energy,both.energyState.energy);
  await shot('reset-locked');
  if(w===390&&!localPreview){
   // Basic Launch has no rewarded or interstitial ads for the rest of this session.
   const count=(await requests(p)).length;
   await nextOfferWindow(t);
   await watch(t,g.bonusSeat(0));
   await signalAd(p,count,'adError',{code:'adsDisabled'});
   await signalAd(p,count,'adFinished');
   await wait(240);
   assert.equal(await p.evaluate(()=>PixelHuntCG.canRequestAd('rewarded')||PixelHuntCG.canRequestAd('midgame')),false);
   assert.equal((await read()).bonusSeatMask,0);
   await shot('no-more-ad-offers');
   await tap(g.bonusSeat(0));
   await tap(g.tool(1));
   await until(s=>s.fast);
   assert.equal((await requests(p)).length,count+1,'an unavailable slot must not reopen a confirmation');
  }
 });
}

async function albumResume(browser){
 const index=10,failedMask=2**index;
 const retry={...fresh(index),fast:false,hintsLeft:3,speedBoostsLeft:1,bonusSeatMask:2,failedMask,energyState:energy(4)};
 await play(browser,'album-resume',390,{seed:{[K.game]:retry,[K.prefs]:settings}},async t=>{
  const {g,tap,read,reload,until}=t;
  await tap(g.play);
  await tap(g.tool(1));
  await tap(g.tool(0));
  const before=inspect(await until(s=>s.fast&&s.hintUsed));
  assert.equal(before.speedBoostsLeft,0);
  assert.equal(before.hintsLeft,2);
  assert.equal(before.failedMask,failedMask);
  assert.equal(before.bonusSeatMask,2);

  // Other pictures remain viewable, but their Replay target cannot discard
  // the active round's power-ups before the first delivery.
  await tap(g.tool(2));
  await tap(g.albumPrev);
  await tap(g.albumCard(0));
  await tap(g.album(180,539));
  assert.deepEqual(await read(),before);
  await tap(g.album(180,606));
  await tap(g.albumNext);
  await tap(g.albumCard(10,true));
  assert.deepEqual(await read(),before);
  await tap(g.bonusSeat(1));
  const resumed=await until(s=>s.preferred===6);
  assert.deepEqual(resumed,{...before,preferred:6});
  await reload();
  await tap(g.play);
  assert.deepEqual(await read(),resumed);

  // Even before moving a card, cancelling restart keeps the spent boost and seat.
  await tap(g.tool(3));
  await t.shot('protected-benefits');
  await tap(g.restart(false));
  assert.deepEqual(await read(),resumed);
  await tap(g.tool(3));
  await tap(g.restart(true));
  const reset=await until(s=>!s.fast&&!s.hintUsed);
  assert.equal(reset.speedBoostsLeft,0);
  assert.equal(reset.hintsLeft,2);
  assert.equal(reset.bonusSeatMask,0);
  assert.equal(reset.failedMask,failedMask);
  assert.deepEqual(reset.energyState,before.energyState);
 });
}

async function restartAirborne(browser){
 // Put an exposed single-bead crate first in its original lane. The seat
 // vacates at departure, before the first delivery changes the counter.
 const level=7,state={...fresh(level),fast:false};
 const [box]=state.cards.splice(state.cards.findIndex(c=>c.order===36),1);
 assert.equal(box.size,1);
 state.cards.unshift(box);
 await play(browser,'restart-airborne',390,{seed:{[K.game]:inspect(state),[K.prefs]:settings}},async t=>{
  const {tap,g,read,until,wait,shot}=t;
  await tap(g.play);
  await tap(g.card(level,box.lane),50);
  await until(s=>s.trips.some(trip=>!trip.queued));
  await tap(g.tool(3));
  const frozen=inspect(await read());
  assert.equal(occupied(frozen)+frozen.delivered.length,0);
  assert.equal(frozen.trips.length,1,'restart must wait for confirmation while the ant is away');
  await wait(350);
  assert.deepEqual(await read(),frozen);
  await shot('confirm-before-first-delivery');
  await tap(g.restart(false));
  await until(s=>s.delivered.includes(frozen.trips[0].target));
 });
}

async function rewardSaveSafety(browser){
 const state={...fresh(10),fast:false,hintsLeft:0,speedBoostsLeft:0};
 await play(browser,'reward-save-safety',390,{seed:{[K.game]:state,[K.prefs]:settings},
  init:p=>p.addInitScript(installAds)},async t=>{
  const {p,g,tap,key,read,until,reload,shot}=t;
  await tap(g.play);
  const before=await read();
  await p.evaluate(k=>{
   const data=CrazyGames.SDK.data,write=data.setItem;
   window.rejectWrites=true;
   window.rejections=0;
   data.setItem=(key,value)=>{
    if(key===k && window.rejectWrites){
     window.rejections++;
     throw new DOMException('Rejected checkpoint','QuotaExceededError');
    }
    return write(key,value);
   };
  },K.game);
  await watch(t,g.tool(0),false);
  assert.deepEqual(await requests(p),[],'reject the ad if the initial checkpoint fails');
  assert.deepEqual(await read(),before);
  assert.ok(await p.evaluate(()=>window.rejections>0 && !PixelHuntCG.canRequestAd('rewarded')));
  await shot('declined-before-ad');
  await p.evaluate(()=>{window.rejectWrites=false});
  await p.waitForFunction(()=>PixelHuntCG.canRequestAd('rewarded'),null,{timeout:8000});

  await key('f');await key('Enter');
  assert.deepEqual(await requests(p),[],'Enter defaults to cancelling an offer');
  await assertCoolingDown(t,g.tool(1));
  await nextOfferWindow(t);
  await key('f');await key('ArrowUp');await key('Enter');
  assert.deepEqual(await requests(p),['rewarded']);
  await signalAd(p,0,'adStarted');
  await p.evaluate(()=>{window.rejectWrites=true;window.rejections=0});
  await signalAd(p,0,'adFinished');
  await signalAd(p,0,'adFinished');
  await p.waitForFunction(()=>window.rejections>0);
  assert.deepEqual(await read(),before);
  assert.equal(await p.evaluate(()=>PixelHuntCG.canRequestAd('rewarded')),false);
  await shot('reward-pending-save');
  await p.evaluate(()=>{window.rejectWrites=false});
  // The idle board must retry without another tap, pause, blur or ad.
  const recovered=await until(s=>s.speedBoostsLeft===1,8000);
  assert.deepEqual(recovered,{...before,speedBoostsLeft:1});
  assert.deepEqual(await requests(p),['rewarded']);
  await reload();
  assert.deepEqual(await read(),recovered);

  // A foreign update while the offer is open must survive both confirmation
  // and focus loss, even though the SDK itself can still show an ad.
  await tap(g.play);
  await tap(g.bonusSeat(0));
  const foreign={...recovered,hintsLeft:2};
  await p.evaluate(([k,v])=>localStorage.setItem(k,JSON.stringify(v)),[K.game,foreign]);
  await tap(g.rewardOffer(true));
  assert.deepEqual(await requests(p),[]);
  assert.equal(await p.evaluate(()=>PixelHuntCG.storageInvalidated),true);
  await tap(g.pause);
  assert.deepEqual(await read(),foreign);
  await reload();
  assert.deepEqual(await read(),foreign);
 });
}

async function rewardFinale(browser){
 const level=10,state={...last(level),fast:false,hintsLeft:0,speedBoostsLeft:0};
 await play(browser,'reward-finale',390,{seed:{[K.game]:state,[K.prefs]:settings},
  init:p=>p.addInitScript(installAds)},async t=>{
  const {p,g,tap,read,until,shot}=t;
  await tap(g.play);
  await tap(g.card(level,state.cards[0].lane),40);
  await until(s=>!s.cards.length && s.trips.some(trip=>!trip.queued));
  await tap(g.tool(0),65);
  await tap(g.bonusSeat(0),65);
  assert.deepEqual(await requests(p),[]);
  await watch(t,g.tool(1));
  assert.deepEqual(await requests(p),['rewarded']);
  await signalAd(p,0,'adStarted');
  await signalAd(p,0,'adFinished');
  const earned=await until(s=>s.speedBoostsLeft===1);
  assert.equal(earned.bonusSeatMask+earned.hintsLeft,0);
  await until(s=>s.collection===2**(level+1)-1);
  await tap(g.album(180,539));
  const next=await until(s=>s.level===level+1);
  assert.equal(next.speedBoostsLeft,1);
  assert.equal(next.bonusSeatMask,0);
  assert.equal(next.hintsLeft,0);
  assert.equal((await read()).fast,false);
  await shot('next-round-stock');
 });
}

async function hintPersistence(browser){
 await play(browser,'hint-persistence',390,{seed:{
  [K.game]:fresh(1),[K.prefs]:settings
 },init:p=>p.addInitScript(installAds)},async t=>{
  const {g,tap,read,reload,p,shot,until}=t;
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
  await shot('plus-after-reload');
  await tap(g.tool(0));
  await shot('hint-offer');
  await t.key('Escape');
  assert.deepEqual(await requests(p),[]);
  await assertCoolingDown(t,g.tool(0));
  await nextOfferWindow(t);
  await watch(t,g.tool(0));
  assert.deepEqual(await requests(p),['rewarded']);
  await signalAd(p,0,'adStarted');
  await signalAd(p,0,'adError');
  await signalAd(p,0,'adFinished');
  assert.equal((await read()).hintsLeft,0,'a failed request cannot grant a Hint');
  await nextOfferWindow(t);
  await watch(t,g.tool(0));
  assert.deepEqual(await requests(p),['rewarded','rewarded']);
  await signalAd(p,1,'adStarted');
  await t.wait(90);
  await shot('hint-reward-overlay');
  await signalAd(p,1,'adFinished');
  await until(s=>s.hintsLeft===1);
  await signalAd(p,1,'adFinished');
  assert.equal((await read()).hintsLeft,1,'a duplicate callback cannot grant another Hint');
  await shot('one-rewarded-hint');
  await tap(g.tool(0));
  assert.equal((await read()).hintsLeft,0,'the first press after the ad uses the banked Hint');
  await shot('plus-after-using-rewarded-hint');

  // A successful reward must not be immediately followed by another offer.
  await assertCoolingDown(t,g.tool(0));
  await nextOfferWindow(t);
  await watch(t,g.tool(0));
  assert.deepEqual(await requests(p),['rewarded','rewarded','rewarded']);
  await signalAd(p,2,'adStarted');
  await signalAd(p,2,'adFinished');
  await until(s=>s.hintsLeft===1);
  await reload();
  await tap(g.play);
  assert.equal((await read()).hintsLeft,1,'the remaining rewarded Hint survives reload');
  await shot('rewarded-hint-after-reload');

  // The reduced-motion supply row is static. An unsuccessful ad longer than
  // the six-second hint timer must return the player to the same highlight.
  const [x,y]=g.card(1,0),[right]=g.card(1,levels[1].cols-1);
  const row=()=>p.screenshot({clip:{x:Math.round(x)-28,y:Math.round(y)-20,width:Math.round(right-x)+56,height:40}});
  const plain=await row();
  await tap(g.tool(0));
  const highlighted=await row();
  assert.ok(!plain.equals(highlighted),'the paid hint must mark a front card');
  await watch(t,g.tool(0));
  assert.deepEqual(await requests(p),['rewarded']);
  await signalAd(p,0,'adStarted');
  await t.wait(6500);
  await signalAd(p,0,'adError',{code:'unfilled'});
  await t.wait(300);
  assert.equal((await read()).hintsLeft,0);
  assert.ok(highlighted.equals(await row()),'time spent in an ad must not consume the hint highlight');
  await shot('hint-resumed-after-ad');
 });
}

async function hintNoAd(browser){
 await play(browser,'hint-no-ad',390,{locale:'ru-RU',seed:{
  [K.game]:{...fresh(1),fast:false,hintsLeft:0,speedBoostsLeft:0},[K.prefs]:settings
 }},async t=>{
  const {g,tap,read,p,shot,wait}=t;
  await tap(g.play);
  assert.equal(await p.evaluate(()=>window.PixelHuntCG.sdkAds('rewarded')),null);
  // Check the failure result on a stationary board with reduced motion.
  const notice=()=>p.screenshot({clip:g.notice});
  const before=await notice(),state=await read();
  assert.equal(state.hintsLeft+state.speedBoostsLeft,0);
  for(const tool of [0,1]){
   if(tool===1)await nextOfferWindow(t);
   await watch(t,g.tool(tool),false);
   await wait(200);
   assert.ok(!before.equals(await notice()),'a failed reload should show an ad error');
   assert.deepEqual(await read(),state);
  }
  await shot('zero-stock-ad-unavailable');
 });
}

async function localAdReconnect(browser){
 let sdkLoads=0;
 await play(browser,'local-ad-reconnect',390,{seed:{
  [K.game]:{...fresh(1),fast:true,speedBoostsLeft:0},[K.prefs]:settings
 },init:p=>p.route('https://sdk.crazygames.com/crazygames-sdk-v3.js',route=>route.fulfill({
  contentType:'application/javascript',
  body:++sdkLoads===1?'':`(${installAds.toString()})(); window.CrazyGames.SDK.data=undefined;
    window.CrazyGames.SDK.game.settings.muteAudio=true;`
 }))},async t=>{
  const {p,g,tap,read,until,reload,shot}=t;
  await tap(g.play);
  assert.equal(sdkLoads,1);
  assert.equal(await p.evaluate(()=>!!window.CrazyGames),false);
  await watch(t,g.tool(1));
  await p.waitForFunction(()=>window.adRequests?.length===1);
  assert.equal(sdkLoads,2);
  assert.equal(await p.evaluate(()=>PixelHuntCG.platformMuted),true);
  assert.deepEqual(await requests(p),['rewarded']);
  assert.equal((await read()).speedBoostsLeft,0);
  await signalAd(p,0,'adStarted');
  await signalAd(p,0,'adFinished');
  const earned=await until(s=>s.speedBoostsLeft===1);
  assert.equal(earned.fast,true);
  await shot('2x-refilled');
  await reload();
  assert.deepEqual(await read(),earned);
 });
}

async function productionRewards(browser){
 const level=10,decoy=fresh(5);
 const cloud={[K.game]:{...fresh(level),fast:false,speedBoostsLeft:0,hintsLeft:0,energyState:energy(0)},
  [K.prefs]:settings};
 // Use the SDK's production data path on loopback. A CrazyGames referrer
 // deliberately enforces the shipped Basic Launch build's no-ad policy.
 const init=save=>p=>p.addInitScript(installAds,save);
 const checkpoint=p=>p.evaluate(k=>JSON.parse(sessionStorage.getItem(k)),K.game);
 await play(browser,'production-reward-callbacks',390,{seed:{[K.game]:decoy},init:init(cloud)},async t=>{
  const {p,g,tap,read,reload,shot,wait}=t;
  const readCloud=()=>checkpoint(p);
  const begin=async click=>{
   const index=(await requests(p)).length;
   await click();
   assert.deepEqual((await requests(p)).slice(index),['rewarded']);
   return index;
  };
  async function reward(click,key,expected,rejectPromise=false){
   if((await requests(p)).length){
    await nextOfferWindow(t);
    // The long sequence crosses a 10-minute regeneration boundary.
    await wait(1100);
   }
   const prior=await readCloud();
   if(rejectPromise)await p.evaluate(()=>{window.rejectNextRewardedAd=true});
   const failed=await begin(click);
   if(!rejectPromise)await signalAd(p,failed,'adError');
   await wait(240);
   const checked=await readCloud();
   // The first energy preflight can normalize a legacy v3 fixture.
   if(key==='energyState'){
    assert.deepEqual(checked.energyState,prior.energyState);
    assert.equal(checked.collection,prior.collection);
    assert.deepEqual(checked.cards,prior.cards);
   }else assert.deepEqual(checked,prior);
   await nextOfferWindow(t);
   if(key==='energyState')await reopenEnergy(t);
   const accepted=await begin(click);
   await signalAd(p,failed,'adFinished');
   await signalAd(p,accepted,'adStarted');
   assert.deepEqual(await readCloud(),checked);
   await signalAd(p,accepted,'adFinished');
   await p.waitForFunction(([k,field,value])=>{
    const state=JSON.parse(sessionStorage.getItem(k));
    return JSON.stringify(state[field])===JSON.stringify(value);
   },[K.game,key,expected]);
   const earned=await readCloud();
   await signalAd(p,accepted,'adFinished');
   assert.deepEqual(await readCloud(),earned);
  }
  assert.equal(await p.evaluate(()=>CrazyGames.SDK.environment),'crazygames');
  await tap(g.play);
  await reward(()=>tap(g.panel(180,368)),'energyState',energy(2));
  await tap(g.play);
  await reward(()=>watch(t,g.tool(1)),'speedBoostsLeft',1,true);
  assert.equal((await readCloud()).fast,false);
  await tap(g.tool(1));
  assert.equal((await readCloud()).fast,true);
  await reward(()=>watch(t,g.tool(1)),'speedBoostsLeft',1);
  await reward(()=>watch(t,g.tool(0)),'hintsLeft',1);
  await reward(()=>watch(t,g.bonusSeat(1)),'bonusSeatMask',2);
  await reward(()=>watch(t,g.bonusSeat(0)),'bonusSeatMask',3);
  const earned=inspect(await readCloud());
  await shot('all-rewarded-placements');
  await reload();
  assert.deepEqual(await readCloud(),earned);
  assert.deepEqual(await read(),decoy);
 });

 const lossLevel=2,lossCloud={[K.game]:{...fresh(lossLevel),fast:false,hintsLeft:0,energyState:energy(1)},[K.prefs]:settings};
 await play(browser,'production-free-loss-retry',390,{init:init(lossCloud)},async t=>{
  const {p,g,tap,shot}=t;
  await tap(g.play);
  // The free opening and last-seat lessons must not solicit a rewarded hint
  // when stock is empty. A stray confirmation would block the next card.
  for(let i=0;i<5;i++){
   if(i===0||i===4)await tap(g.tool(0));
   await tap(g.card(lossLevel,2));
  }
  await p.waitForFunction(k=>JSON.parse(sessionStorage.getItem(k)).energyState?.penalized,K.game);
  const lost=await checkpoint(p);
  assert.deepEqual(await requests(p),[]);
  assert.equal(lost.hintsLeft,0);
  assert.equal(lost.hintUsed,false);
  assert.deepEqual(lost.energyState,energy(0,true));
  for(let attempt=0;attempt<2;attempt++){
   await shot('no-ad-on-loss-'+attempt);
   await tap(g.loss);
   await p.waitForFunction(k=>JSON.parse(sessionStorage.getItem(k)).energyState?.energy===1,K.game);
   const reset=await checkpoint(p);
   assert.deepEqual(reset.energyState,energy(1));
   assert.equal(occupied(reset),0);
   assert.deepEqual(await requests(p),[]);
   if(attempt===0){
    for(let i=0;i<5;i++)await tap(g.card(lossLevel,2));
    await p.waitForFunction(k=>JSON.parse(sessionStorage.getItem(k)).energyState?.penalized,K.game);
   }
  }
  await shot('loss-recovered');
 });
}

async function speedBoost(browser){
 await play(browser,'first-picture-no-ad',390,{init:p=>p.addInitScript(installAds)},async t=>{
  await t.tap(t.g.play);
  await t.key('f');
  await t.key('f');
  assert.equal(await t.p.evaluate(()=>PixelHuntCG.gameplayActive),true,
   'two speed presses must not open a reward dialog on a fresh campaign');
  await t.tap(t.g.card(0,0));
  await t.until(s=>s.trips.length>0);
  assert.deepEqual(await requests(t.p),[]);
 });
 const level=2,readyToFinish={...last(level),fast:false,speedBoostsLeft:1,hintsLeft:1};
 await play(browser,'speed-boost',390,{seed:{
  [K.game]:readyToFinish,[K.prefs]:settings
 },init:p=>p.addInitScript(installAds)},async t=>{
  const {g,tap,read,reload,p,shot,until}=t;
  const state=async(fast,count)=>{
   const saved=await until(s=>s.fast===fast && s.speedBoostsLeft===count,5000);
   assert.equal(saved.fast,fast,'current round speed');
   assert.equal(saved.speedBoostsLeft,count,'campaign boost stock');
   return saved;
  };
  await tap(g.play);
  await state(false,1); // The legacy global fast setting is true in this fixture.
  await shot('normal-with-one-boost');
  await tap(g.tool(1));
  await state(true,0);
  await shot('fast-with-plus');
  await watch(t,g.tool(1));
  assert.deepEqual(await requests(p),['rewarded']);
  await signalAd(p,0,'adStarted');
  await t.wait(90);
  await shot('speed-reward-overlay');
  await signalAd(p,0,'adFinished');
  await until(s=>s.speedBoostsLeft===1);
  await signalAd(p,0,'adFinished');
  await state(true,1);
  await tap(g.tool(1));
  await state(true,1);
  assert.deepEqual(await requests(p),['rewarded']);

  // A stale global 1× preference must not cancel a live boost on reload.
  await p.evaluate(([k,v])=>localStorage.setItem(k,JSON.stringify(v)),[K.prefs,{...settings,fast:false}]);
  await reload();await tap(g.play);
  await state(true,1);
  await tap(g.card(level,readyToFinish.cards[0].lane));
  await until(s=>s.collection===2**(level+1)-1);
  await tap(g.album(180,539));
  // The reload starts a new SDK session, so the normal midgame ad can run.
  if((await read()).level===level){
   assert.deepEqual(await requests(p),['midgame']);
   await signalAd(p,0,'adStarted');
   await signalAd(p,0,'adFinished');
  }
  await until(s=>s.level===level+1);
  assert.equal((await state(false,1)).hintsLeft,1,'unused hints carry into level four');
  await shot('next-round-normal-with-stock');

  await tap(g.tool(1));await state(true,0);
  await tap(g.tool(3));await state(true,0);
  await tap(g.restart(true));await state(false,0);
  const ad=(await requests(p)).length;
  await nextOfferWindow(t);
  await watch(t,g.tool(1));
  assert.equal((await requests(p))[ad],'rewarded');
  await signalAd(p,ad,'adStarted');
  await signalAd(p,ad,'adError');
  await signalAd(p,ad,'adFinished');
  await state(false,0);
  await nextOfferWindow(t);
  await watch(t,g.tool(1));
  assert.equal((await requests(p))[ad+1],'rewarded');
  await signalAd(p,ad+1,'adStarted');
  await signalAd(p,ad+1,'adFinished');
  await until(s=>s.speedBoostsLeft===1);
  await state(false,1);
  await tap(g.tool(1));await state(true,0);
 });
}

async function speedAutoFinale(browser){
 await checkAutoFinale(browser,5,1);
 await checkAutoFinale(browser,49,0);
}
async function checkAutoFinale(browser,level,stock){
 const finish={...last(level),fast:false,speedBoostsLeft:stock};
 const name=stock?'speed-auto-finale':'speed-auto-finale-empty';
 await play(browser,name,390,{query:'?cgBasic=1',seed:{[K.game]:finish,[K.prefs]:settings},init:p=>p.addInitScript(key=>{
  const set=Storage.prototype.setItem;
  window.finaleSamples=[];
  Storage.prototype.setItem=function(k,v){
   const result=set.call(this,k,v);
   if(this===localStorage&&k===key){
    const trip=JSON.parse(v).trips.find(t=>!t.queued);
    if(trip)window.finaleSamples.push({at:performance.now(),elapsed:trip.elapsed,carrying:trip.carrying});
   }
   return result;
  };
 },K.game)},async t=>{
  const {g,tap,read,p,shot,until,write}=t;
  await tap(g.play);
  assert.equal((await read()).fast,false);
  await tap(g.card(level,finish.cards[0].lane));
  await until(s=>s.trips.some(k=>!k.queued));
  await shot(stock?'free-auto-finale-with-stock':'free-auto-finale-empty');
  await tap(g.tool(1));
  await until(s=>s.trips.some(k=>k.carrying));
  const {spawned,picked}=await p.evaluate(()=>({spawned:window.finaleSamples[0],picked:window.finaleSamples.find(s=>s.carrying)}));
  // V3 stores route distance at CheckpointWalkSpeed. Normal play is 5% faster.
  const pace=(picked.elapsed-spawned.elapsed)*1000/((picked.at-spawned.at)*1.05);
  assert.ok(pace>1.64&&pace<2.36,'automatic finale pace: '+pace);
  const cleared=await until(s=>s.collection===2**(level+1)-1);
  assert.equal(cleared.fast,false);
  assert.equal(cleared.speedBoostsLeft,stock,'automatic speed must not change stock');
  write('auto-speed',{spawned,picked,pace,fast:cleared.fast,speedBoostsLeft:cleared.speedBoostsLeft});
 });
}

async function ads(browser){
 await play(browser,'energy-ad-blocked',390,{seed:{
  [K.game]:{...fresh(2),energyState:energy(0)},[K.prefs]:settings
 },init:p=>p.addInitScript(installAds)},async t=>{
  const {p,g,tap,read,until,wait,shot}=t;
  await tap(g.play);
  await tap(g.panel(180,368));
  await signalAd(p,0,'adError',{code:'adblock'});
  await signalAd(p,0,'adFinished');
  await wait(240);
  assert.deepEqual((await read()).energyState,energy(0));
  assert.equal(await p.evaluate(()=>PixelHuntCG.canRequestAd('rewarded')),false);
  await shot('ad-blocker-free-retry');
  await tap(g.panel(180,315));
  await until(s=>s.energyState?.energy===1);
  assert.deepEqual(await requests(p),['rewarded']);
 });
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
  await nextOfferWindow(t);
  await reopenEnergy(t);
  await clickAd();
  assert.deepEqual(await calls(),['rewarded','rewarded']);
  await callback(0,'adFinished');
  assert.deepEqual((await read()).energyState,energy(0));
  await callback(1,'adStarted');
  await callback(1,'adError');
  assert.deepEqual((await read()).energyState,energy(0));
  await shot('free-retry-still-offered');
  await nextOfferWindow(t);
  await reopenEnergy(t);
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
 for(const suite of [atomic,hint,noFreeRewards,albumResume,restartAirborne,rewardSaveSafety,rewardFinale,
  hintPersistence,hintNoAd,speedBoost,speedAutoFinale,ads,regenDuringAd,midgame,started])await suite(b);
});
Object.assign(module.exports,{atomic,hint,noFreeRewards,albumResume,restartAirborne,rewardSaveSafety,rewardFinale,
 hintPersistence,hintNoAd,localAdReconnect,productionRewards,
 speedBoost,speedAutoFinale,ads,regenDuringAd,midgame,started,bonusSeats});
