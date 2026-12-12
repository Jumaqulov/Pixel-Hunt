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

// With only one seat left, a free lesson or an unsolvable turn must never
// prompt for a rewarded Hint. A real offer would stop gameplay immediately.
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
   assert.deepEqual(await p.evaluate(()=>[PixelHuntCG.gameplayActive,window.adRequests]),[true,0]);
   if(name==='one-open'){
    await tap(g.card(6,3));
    assert.ok((await until(s=>s.delivered.length>0)).delivered.length>0);
   }
  });
 }
};

module.exports.celebrations=async browser=>{
 for(const [level,replay,expected] of [[0,false,1],[1,false,0],[9,false,1],[9,true,0],[39,false,1]]){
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
