'use strict';
const {entry,play,sizes,assert,levels}=require('./player.cjs');
entry(module,async(browser,width)=>{
 for(const w of width?[+width]:Object.keys(sizes).map(Number))await play(browser,'buttons',w,{},async t=>{
  const {p,touch,g,shot,tap,read,wait,until}=t;
  const cdp=touch?await p.context().newCDPSession(p):null;
  async function pointer(type,[x,y]){
   if(touch)await cdp.send('Input.dispatchTouchEvent',{type:'touch'+type,touchPoints:type==='End'?[]:[{x,y}]});
   else{await p.mouse.move(x,y);if(type==='Start')await p.mouse.down();if(type==='End')await p.mouse.up()}
   await wait(140);
  }
  const cancel=async()=>{await pointer('Move',[5,5]);await pointer('End',[5,5])};
  const idle=await shot('home');await pointer('Start',g.play);
  assert.ok(!idle.equals(await shot('held')));assert.equal(await read(),null);
  await cancel();assert.equal(await read(),null);
  await tap(g.play);const start=await read();assert.deepEqual(start.cards,levels[0].cards);
  await shot('three-rows');
  for(const row of [1,2]){await tap(g.card(0,0,row));assert.deepEqual(await read(),start)}
  await pointer('Start',g.card(0,0));await wait(600);assert.deepEqual(await read(),start);await cancel();
  assert.deepEqual(await read(),start);
  await tap(g.card(0,0));const active=await until(s=>s.trips.length>0);
  assert.ok(active.cards.some(c=>c.order===0&&c.seat===0));
  await wait(310);await shot('promoted');
  await tap(g.card(0,0));assert.ok((await read()).cards.some(c=>c.order===3&&c.seat>=0));
  // Continue from the active card while the first workers are in flight.
  await tap(g.tool(2));await shot('album');await tap(g.albumCard(0,true));
  await tap(g.tool(1));const boosted=await read();
  assert.equal(boosted.fast,true);assert.equal(boosted.speedBoostsLeft,0);
  for(const order of [0,3])assert.ok(boosted.cards.some(c=>c.order===order&&c.seat>=0),
   'Continuing a picture from its album card must keep the placed crates');
 });
});
