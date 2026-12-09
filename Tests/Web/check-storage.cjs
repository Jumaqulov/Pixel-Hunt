'use strict';
const {entry,play,K,prefs,fresh,inspect,assert,fs,path}=require('./player.cjs');
const crypto=require('node:crypto');
const hash=s=>crypto.createHash('sha256').update(s,'utf8').digest('hex');
async function legacy(browser,version){
 const original=fs.readFileSync(path.join(__dirname,version===1?'berry-v1.json':'visual-berry.json'),'utf8');
 assert.equal(JSON.parse(original).version,version);assert.ok(JSON.parse(original).collection>0);
 const seed={[K.old]:original,[K.prefs]:{...prefs,music:-2,effects:1},[K.lang]:version===1?'uz':'ru',
  [K.energy]:{version:1,energy:3,penalized:false}};
 await play(browser,'legacy-v'+version,version===1?320:907,{seed},async t=>{
  const {tap,g,raw,read,shot,write,reload,until,key,p}=t,proof={input:hash(original)};
  proof.beforeUnity=hash(await p.evaluate(k=>window.beforeUnity[k],K.old));
  assert.equal(proof.beforeUnity,proof.input);
  async function intact(stage){
   const value=await raw(K.old);assert.equal(value,original);proof[stage]=hash(value);
   for(const k of [K.prefs,K.energy])assert.deepEqual(await read(k),seed[k]);
   assert.equal(await raw(K.lang),seed[K.lang]);assert.equal(await p.locator('html').getAttribute('lang'),seed[K.lang]);
  }
  await intact('afterBoot');assert.equal(await raw(K.game),null);await shot('notice');
  await tap(g.play);const start=inspect(await read());assert.equal(start.level+start.collection,0);
  assert.deepEqual(start.energyState,seed[K.energy]);
  await tap(g.card(0,0));await until(s=>s.delivered.length>0);await key('p');
  const live=inspect(await read());await intact('afterMove');await reload();await intact('afterReload');
  assert.deepEqual(await read(),live);await shot('continue');write('bytes',proof);
 });
}
async function current(browser){
 let source;
 await play(browser,'v3-source',390,{seed:{[K.game]:fresh(1),[K.prefs]:prefs}},async t=>{
  await t.tap(t.g.play);await t.tap(t.g.card(1,0));await t.tap(t.g.card(1,1));
  await t.until(s=>s.delivered.length>0&&s.trips.some(v=>v.carrying));await t.key('p');
  source=await t.raw(K.game);const s=inspect(JSON.parse(source));
  assert.equal(s.collection,1);assert.ok(s.trips.some(v=>v.carrying)&&s.cards.filter(c=>c.seat>=0).length>=2);
  t.write('checkpoint',s);
 });
 await play(browser,'v3-import',390,{seed:{[K.old]:source}},async t=>{
  const {raw,read,write,reload,tap,g,key,shot,until}=t;
  const before=JSON.parse(source),proof={input:hash(source)};
  proof.beforeUnity=hash(await t.p.evaluate(k=>window.beforeUnity[k],K.old));
  assert.equal(proof.beforeUnity,proof.input);
  assert.equal(await raw(K.game),source);assert.equal(await raw(K.old),source);proof.import=hash(await raw(K.old));
  await tap(g.play);await shot('cargo');
  const s=inspect(await until(v=>v.delivered.length>before.delivered.length));
  for(const v of before.trips)assert.ok(s.delivered.includes(v.target)||s.trips.some(t=>t.target===v.target));
  await key('p');const moved=inspect(await read());
  assert.equal(await raw(K.old),source);proof.move=hash(await raw(K.old));
  await reload();assert.deepEqual(await read(),moved);assert.equal(await raw(K.old),source);
  proof.reload=hash(await raw(K.old));write('bytes',proof);write('resumed',moved);
 });
}
async function damaged(browser){
 const bad=JSON.stringify({...fresh(1),cards:[]});
 await play(browser,'unknown-save',320,{invalidFixture:true,seed:{[K.game]:bad,[K.old]:fresh(2)}},async t=>{
  await t.tap(t.g.play);await t.tap(t.g.card(0,0));await t.key('p');await t.reload();
  assert.equal(await t.raw(K.game),bad);await t.shot('protected');
 });
}
entry(module,async browser=>{for(const v of [1,2])await legacy(browser,v);await current(browser);await damaged(browser)});
Object.assign(module.exports,{legacy,current,damaged});
