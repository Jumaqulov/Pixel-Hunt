'use strict';
const {entry,play,K,prefs,fresh,last,inspect,assert}=require('./player.cjs');
entry(module,async(browser,width)=>{
 for(const w of width?[+width]:[390,907]){
  const seed={[K.game]:fresh(2),[K.prefs]:{...prefs,reducedMotion:true},[K.energy]:{version:1,energy:1,penalized:false}};
  await play(browser,'waiting',w,{seed},async t=>{
   const {tap,g,key,read,shot,wait,reload,until}=t;
   await tap(g.play);const start=inspect(await read());
   // The opening and the only exposed lane at four occupied seats are lessons.
   // Asking again must not count as a paid hint or lose the three-star bonus.
   assert.equal(start.hintsLeft,3);assert.equal(start.hintUsed,false);
   await shot('opening-lesson');await tap(g.tool(0));await wait(320);
   assert.deepEqual(await read(),start);
   await tap(g.card(2,2,1));assert.deepEqual(await read(),start);
   for(let i=0;i<5;i++){
    if(w===907)await key('3');else await tap(g.card(2,2));
    const s=inspect(await until(v=>v.cards.filter(c=>c.seat>=0).length===i+1));
    assert.equal(s.trips.length+s.delivered.length,0);
    if(i===3){
     await tap(g.tool(0));await shot('last-seat-lesson');
     assert.deepEqual(await read(),s);
     assert.equal(s.hintsLeft,3);assert.equal(s.hintUsed,false);
    }
    if(i===0){
     await wait(400);await shot('waiting');await tap(g.seat(0));
     assert.deepEqual(await read(),s);assert.equal((await read()).energyState.energy,1);
    }
   }
   await wait(450);await shot('blocked');const loss=await read();
   assert.deepEqual(loss.energyState,{version:1,energy:0,penalized:true});
   await reload();assert.deepEqual(await read(),loss);
   await tap(g.play);await shot('energy');await tap(g.panel(180,300));
   assert.equal((await read()).energyState.energy,1);
   const reset=inspect(await read());assert.equal(reset.level,2);assert.equal(reset.collection,3);
   assert.equal(reset.hintsLeft,3);assert.equal(reset.hintUsed,false);
   assert.ok(reset.cards.every(c=>c.seat<0));await shot('free-retry');
   await reload();assert.deepEqual((await read()).energyState,{version:1,energy:1,penalized:false});
  });
 }
});

// The gold heading is shared by all languages. Look only at the top of
// the notice, away from the cards, counters and single-line feedback.
async function hasLesson({p,g}){
 const clip={...g.notice,height:Math.floor(g.notice.height/2)};
 const png=await p.screenshot({clip});
 return p.evaluate(async url=>{
  const img=new Image();img.src=url;await img.decode();
  const canvas=document.createElement('canvas');
  canvas.width=img.width;canvas.height=img.height;
  const ctx=canvas.getContext('2d');ctx.drawImage(img,0,0);
  const data=ctx.getImageData(0,0,img.width,img.height).data;
  let gold=0;
  for(let i=0;i<data.length;i+=4)
   if(data[i]>225 && data[i+1]>150 && data[i+2]<100)gold++;
  return gold>15;
 },'data:image/png;base64,'+png.toString('base64'));
}

// Compare the same moving ant across v3 checkpoints. A hidden speed-up
// used to leave both the toolbar and the saved manual boost flag unchanged.
function observeFullDock(key){
 const set=Storage.prototype.setItem;
 const samples=window.fullDockSamples=[];
 Storage.prototype.setItem=function(k,v){
  const result=set.call(this,k,v);
  if(this===localStorage && k===key){
   const s=JSON.parse(v);
   if(s.cards.filter(c=>c.seat>=0).length===5 && s.cards.some(c=>c.seat<0))
    samples.push({at:performance.now(),trips:s.trips.filter(t=>!t.queued)});
  }
  return result;
 };
}

function fullDockSpeed(samples){
 const end=samples.at(-1);
 assert.ok(end && end.at-samples[0].at>3500,'expected a sustained full dock');
 for(const start of samples){
  const seconds=(end.at-start.at)/1000;
  if(seconds<0.5)break;
  for(const trip of start.trips){
   const next=end.trips.find(t=>t.target===trip.target);
   // Checkpoints store distance at the old walking speed, before the 5% adjustment.
   if(next)return (next.elapsed-trip.elapsed)/(1.05*seconds);
  }
 }
 throw Error('no worker common to the full-dock checkpoints');
}
module.exports.fullDockSpeed=fullDockSpeed;

module.exports.guidance=async browser=>{
 for(const w of [390,907])for(const replay of [false,true]){
  const s={...fresh(2),fast:false,tutorialDone:false,hintsLeft:3,hintUsed:false};
  if(replay){s.unlocked=3;s.collection=7;s.hintsLeft=0}
  const seed={[K.game]:s,[K.prefs]:{...prefs,reducedMotion:true}};
  await play(browser,'lesson-'+(replay?'replay':'first'),w,{seed,query:'?cgBasic=1'},async t=>{
   const {tap,g,until,read,reload}=t;
   await tap(g.play,450);
   assert.equal(await hasLesson(t),!replay,'opening prompt');
   for(let i=0;i<4;i++)await tap(g.card(2,2),260);
   const before=await until(v=>v.cards.filter(c=>c.seat>=0).length===4);
   assert.equal(before.trips.length,0);
   assert.equal(await hasLesson(t),!replay,'last slot');
   await tap(g.tool(0));
   assert.equal(before.hintsLeft,replay?0:3);
   assert.deepEqual(await read(),before,'the opening lesson and an empty replay must both keep their stock');
   assert.equal(await hasLesson(t),!replay,'requesting a hint');
   await reload();await tap(g.play,450);
   assert.equal(await hasLesson(t),!replay,'restored last slot');
  });
 }
 // Check both the notice and the clock after the former acceleration window.
 const s={...fresh(3),fast:false,countAtDeparture:true};
 const first=[...s.cards].sort((a,b)=>a.order-b.order).slice(0,5);
 await play(browser,'lesson-level-four',907,{seed:{[K.game]:s},
  init:p=>p.addInitScript(observeFullDock,K.game)},async t=>{
  const {tap,g,until,wait,read}=t;
  const busy=(v,n)=>v.trips.length>0 && v.cards.filter(c=>c.seat>=0).length===n;
  await tap(g.play,450);
  for(const c of first.slice(0,4))await tap(g.card(3,c.lane),260);
  await until(v=>busy(v,4));
  assert.equal(await hasLesson(t),false,'no last-slot banner on level four');
  await tap(g.card(3,first[4].lane));
  await until(v=>busy(v,5));
  await wait(4100);
  assert.ok(busy(await read(),5),'five occupied slots with boxes still queued');
  assert.equal(await hasLesson(t),false,'no speed-up banner on level four');
  await tap(g.pause);
  const speed=fullDockSpeed(await t.p.evaluate(()=>window.fullDockSamples));
  assert.ok(speed>0.8 && speed<1.2,'expected 1x with a full dock, got '+speed);
  const paused=await read();
  assert.equal(paused.fast,false);
  assert.equal(paused.speedBoostsLeft,0);
  assert.equal(paused.hintsLeft,0);
 });
};

// Beyond the tutorial a solvable last slot may offer a rewarded hint.
// An unsolvable turn must never prompt for an ad.
module.exports.lastSeat=async browser=>{
 for(const [name,lane] of [['blocked',4],['one-open',3]]){
  const seed={[K.game]:{...fresh(6),hintsLeft:0},[K.prefs]:{...prefs,reducedMotion:true}};
  await play(browser,'last-seat-'+name,390,{seed,init:p=>p.addInitScript(()=>{
   window.adRequests=0;
   window.pixelHuntRewardedAd=()=>{window.adRequests++};
  })},async t=>{
   const {p,g,tap,until,shot,read}=t;
   await tap(g.play);
   for(const col of [0,0,1,lane])await tap(g.card(6,col));
   const before=inspect(await until(s=>s.cards.filter(c=>c.seat>=0).length===4));
   assert.equal(before.delivered.length+before.trips.length,0);
   assert.equal(before.hintsLeft,0);
   assert.ok(await p.evaluate(()=>PixelHuntCG.canRequestAd('rewarded')));
   await tap(g.tool(0));await shot('after-hint');
   assert.deepEqual(await read(),before);
   assert.deepEqual(await p.evaluate(()=>[PixelHuntCG.gameplayActive,window.adRequests]),[name==='blocked',0]);
   if(name==='one-open'){
    await tap(g.rewardOffer(false));
    assert.deepEqual(await p.evaluate(()=>[PixelHuntCG.gameplayActive,window.adRequests]),[true,0]);
    assert.deepEqual(await read(),before);
    await tap(g.card(6,3));
    assert.ok((await until(s=>s.delivered.length>0)).delivered.length>0);
   }
  });
 }
};

module.exports.celebrations=async browser=>{
 for(const [level,replay,expected] of [[0,false,1],[1,false,0],[9,false,1],[9,true,0],[39,false,1],[49,false,1]]){
  const state=last(level);
  if(replay){state.collection=2**(level+1)-1;state.unlocked=level+1}
  await play(browser,'celebrate-'+level+(replay?'-replay':''),390,{query:'?cgMock=1',init:p=>
   p.addInitScript(([key,seed])=>sessionStorage.setItem('mock.'+key,JSON.stringify(seed)),[K.game,state])
  },async t=>{
   const {p,g,tap}=t;
   await tap(g.play);await tap(g.card(level,state.cards[0].lane));
   await p.waitForFunction(key=>{
    const s=JSON.parse(sessionStorage.getItem('mock.'+key));
    return !s.cards.length&&!s.trips.length&&!PixelHuntCG.gameplayActive;
   },K.game,{timeout:35000});
   const log=await p.evaluate(()=>window.__pixelHuntCGLog);
   assert.equal(log.filter(e=>e==='happytime').length,expected);
   assert.deepEqual(log.filter(e=>e.startsWith('gameplay')),['gameplayStart','gameplayStop']);
  });
 }
};
