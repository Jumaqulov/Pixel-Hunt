'use strict';
const {entry,play,sizes,K,assert,inspect}=require('./player.cjs');
entry(module,async(browser,width)=>{
 for(const w of width?[+width]:Object.keys(sizes).map(Number))await play(browser,'menus',w,{},async t=>{
  const {tap,key,read,shot,g,reload,wait,until}=t;
  await shot('home');assert.equal(await read(),null);
  await tap(g.gear);await tap(g.panel(279,158));await tap(g.panel(280,342));
  await tap(g.panel(232,220));await tap(g.panel(232,282));await shot('settings');
  const prefs=await read(K.prefs);
  assert.deepEqual(prefs,{version:2,fast:false,reducedMotion:true,music:-2,effects:-3});
  await tap(g.panel(180,430));await reload();assert.equal(await read(),null);
  // A new player can enter the first picture from the album without making
  // browsing itself create a campaign.
  await tap(g.albumTab);await shot('first-album');assert.equal(await read(),null);
  await tap(g.albumCard(0,true));const initial=inspect(await read());
  assert.equal(initial.level,0);
  assert.equal(initial.fast,false);assert.equal(initial.speedBoostsLeft,1);
  if(w===907)await key('1');else await tap(g.card(0,0));
  await until(s=>s.trips.some(t=>t.carrying));
  if(w===907)await key('p');else await tap(g.pause);
  const frozen=inspect(await read());assert.ok(frozen.trips.some(t=>t.carrying));
  await shot('pause');await wait(700);assert.deepEqual(await read(),frozen);
  await tap(g.panel(180,235));await wait(750);assert.deepEqual(await read(),frozen);
  await tap(g.panel(180,430));await tap(g.panel(180,305));await shot('confirm');
  await tap(g.restart(false));await wait(500);assert.deepEqual(await read(),frozen);
  await tap(g.panel(180,375));await shot('continue');await reload();
  assert.deepEqual(await read(K.prefs),prefs);assert.deepEqual(await read(),frozen);
  await tap(g.play);await until(s=>s.delivered.length>frozen.delivered.length);
  await tap(g.tool(3));await tap(g.restart(true));await reload();
  const reset=inspect(await read());assert.deepEqual(reset.cards,initial.cards);
  assert.equal(reset.delivered.length+reset.trips.length,0);assert.deepEqual(await read(K.prefs),prefs);
 });
});
