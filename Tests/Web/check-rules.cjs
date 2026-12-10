'use strict';
const {entry,play,K,prefs,fresh,inspect,assert}=require('./player.cjs');
entry(module,async(browser,width)=>{
 for(const w of width?[+width]:[390,907]){
  const seed={[K.game]:fresh(2),[K.prefs]:{...prefs,reducedMotion:true},[K.energy]:{version:1,energy:1,penalized:false}};
  await play(browser,'waiting',w,{seed},async t=>{
   const {tap,g,key,read,shot,wait,reload,until}=t;
   await tap(g.play);const start=inspect(await read());
   const prior=await shot('before-hint');await tap(g.tool(0));await wait(320);
   assert.ok(!prior.equals(await shot('hint')));
   const hinted={...start,hintsLeft:start.hintsLeft-1,hintUsed:true};
   assert.deepEqual(await read(),hinted);
   await tap(g.card(2,2,1));assert.deepEqual(await read(),hinted);
   for(let i=0;i<5;i++){
    if(w===907)await key('3');else await tap(g.card(2,2));
    const s=inspect(await until(v=>v.cards.filter(c=>c.seat>=0).length===i+1));
    assert.equal(s.trips.length+s.delivered.length,0);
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
