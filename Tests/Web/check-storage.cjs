'use strict';
const {entry,play,K,prefs,fresh,previousDeal,validatePreviousDeals,inspect,assert,fs,path,levels}=require('./player.cjs');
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
  const placed=new Set(s.cards.filter(c=>c.seat>=0).map(c=>c.order));
  for(const t of s.trips)if(s.countAtDeparture)placed.add(t.order);
  assert.equal(s.collection,1);assert.ok(s.trips.some(v=>v.carrying)&&placed.size>=2);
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
async function previousTray(browser,level){
 validatePreviousDeals();
 const before=previousDeal(level);
 // Exercise an in-progress Berry Kitty checkpoint with a card waiting in an occupied slot.
 if(level===2){
  const index=before.cards.findIndex(c=>c.lane===2);
  const [waiting]=before.cards.splice(index,1);
  before.cards.push({...waiting,seat:0});
 }
 // Fresh checkpoint serialization captures the lanes first, in column order.
 before.cards.sort((a,b)=>(a.seat>=0)-(b.seat>=0)||a.lane-b.lane);
 const openOrder=before.cards.find(c=>c.lane===0).order;
 await play(browser,`v3-2.2.4-level-${level+1}`,390,{seed:{[K.game]:before,[K.prefs]:prefs}},async t=>{
  const {tap,g,read,write,reload,key,shot,until}=t;
  assert.deepEqual(inspect(await read(),true),before);
  await tap(g.play);await shot('restored-previous-lanes');
  await tap(g.card(level,0));
  await until(s=>s.cards.some(c=>c.order===openOrder&&c.seat>=0)||s.trips.some(t=>t.order===openOrder));
  await until(s=>s.delivered.length>0);
  await key('p');const moved=inspect(await read(),true);
  await reload();assert.deepEqual(await read(),moved);
  write('previous-and-resumed',{before,moved});
 });
}
function crateFixture(){
 const level=1,s=fresh(level),board=levels[level];
 const [a,b]=s.cards.filter(c=>c.lane===0);
 const first={...a,size:2},next={...b,size:8};
 const targets=card=>board.ids.filter(id=>board.cells[id]===card.pigment).slice(0,card.size);
 const firstTargets=targets(first),nextTargets=targets(next);
 assert.equal(firstTargets.length+nextTargets.length,10);
 // High targets leave enough travel time to choose the second crate before the first ants return.
 const start=inspect({...s,fast:false,cards:[first,next],delivered:board.ids.filter(id=>!firstTargets.includes(id)&&!nextTargets.includes(id))});
 return {start,level,first,next,firstTargets};
}
const cratePrefs={...prefs,fast:false,reducedMotion:true};
function recordCrateCheckpoints(p){
 return p.addInitScript(key=>{
  const setItem=Storage.prototype.setItem;
  window.crateCheckpoints=[];
  Storage.prototype.setItem=function(k,v){
   setItem.call(this,k,v);
   if(this===localStorage&&k===key)window.crateCheckpoints.push(JSON.parse(v));
  };
 },K.game);
}
async function crateDeparture(browser){
 const {start,level,first,next,firstTargets}=crateFixture();
 const launched=s=>s.trips.filter(t=>!t.queued&&(s.countAtDeparture?t.order===first.order:t.seat===0));
 await play(browser,'crate-departure',390,{seed:{[K.game]:start,[K.prefs]:cratePrefs},init:recordCrateCheckpoints},async t=>{
  const {tap,g,read,write,reload,key,shot,until,p}=t;
  await tap(g.play);await tap(g.card(level,first.lane));
  const empty=inspect(await until(s=>launched(s).length===2));
  assert.equal(empty.delivered.length,start.delivered.length);
  assert.equal(empty.cards.some(c=>c.order===first.order),false,'the last departure must release the slot');
  assert.ok(empty.cards.some(c=>c.order===next.order&&c.seat===-1));
  const checkpoints=await p.evaluate(()=>window.crateCheckpoints);
  const reserved=checkpoints.find(s=>s.trips.some(t=>t.order===first.order&&t.queued));
  const oneLeft=checkpoints.find(s=>launched(s).length===1);
  assert.ok(reserved&&oneLeft,'reservation and first departure must each have a checkpoint');
  const crate=s=>inspect(s).cards.find(c=>c.order===first.order&&c.seat===0);
  assert.equal(crate(reserved).size,2,'reservation must leave both ants inside');
  assert.equal(crate(oneLeft).size,1,'the first departure must reduce the stock immediately');
  assert.equal(oneLeft.delivered.length,start.delivered.length);
  assert.equal(launched(oneLeft)[0].carrying,false);
  await tap(g.card(level,next.lane));
  await until(s=>s.cards.some(c=>c.order===next.order&&c.seat===0)&&launched(s).length===2);
  await key('p');const reused=inspect(await read());
  assert.ok(reused.cards.some(c=>c.order===next.order&&c.seat===0));
  assert.deepEqual(launched(reused).map(t=>t.target).sort((a,b)=>a-b),firstTargets);
  assert.ok(launched(reused).every(t=>t.seat===0),'previous ants keep their launch seat as a path origin');
  assert.equal(reused.delivered.length,start.delivered.length);
  await reload();assert.deepEqual(await read(),reused);
  await tap(g.play);await shot('reused-crate-after-reload');
  const completed=inspect(await until(s=>s.collection===2**(level+1)-1,40000));
  assert.equal(completed.delivered.length,levels[level].ids.length);
  assert.equal(completed.cards.length+completed.trips.length,0);
  assert.equal(completed.energyState.energy,5);
  write('departure-and-restore',{reserved,oneLeft,empty,reused,completed});
 });
}
function bottomRoute(board,target){
 const height=board.cells.length/board.width,goalRow=Math.floor(target/board.width),goalCol=target%board.width;
 const encode=(r,c)=>(r+1)*(board.width+2)+c+1;
 let row=height,col=Math.floor(board.width/2);
 const points=[encode(row,col)];
 while(col!==goalCol){col+=Math.sign(goalCol-col);points.push(encode(row,col))}
 while(row>goalRow+1){row--;points.push(encode(row,col))}
 return points;
}
async function legacyActive(browser){
 const {start,level,first,next,firstTargets}=crateFixture(),board=levels[level];
 // Old v3 stock included both the launched and queued worker in the same occupied crate.
 const legacy=inspect({...start,nextLaunch:.20,cards:[next,{...first,seat:0}],trips:firstTargets.map((target,index)=>({
  seat:0,target,queued:index===1,carrying:false,elapsed:index===1?0:.25,path:bottomRoute(board,target)
 }))});
 await play(browser,'legacy-active-v3',390,{seed:{[K.game]:legacy,[K.prefs]:cratePrefs},init:recordCrateCheckpoints},async t=>{
  const {tap,g,read,write,until,p}=t;
  assert.deepEqual(await read(),legacy);
  await tap(g.play);
  const launched=inspect(await until(s=>s.countAtDeparture&&s.trips.length===2&&s.trips.every(t=>!t.queued)));
  const checkpoints=await p.evaluate(()=>window.crateCheckpoints);
  const converted=checkpoints.find(s=>s.countAtDeparture&&s.trips.some(t=>t.queued));
  assert.ok(converted,'opening the saved board must capture both trip phases');
  const migrated=inspect(converted);
  assert.equal(migrated.cards.find(c=>c.seat===0).size,1);
  assert.ok(migrated.trips.every(t=>t.order===first.order));
  for(const old of legacy.trips){
   const trip=migrated.trips.find(t=>t.target===old.target);
   assert.equal(trip.queued,old.queued);assert.deepEqual(trip.path,old.path);
  }
  assert.ok(launched.cards.every(c=>c.seat!==0));
  assert.equal(launched.delivered.length,legacy.delivered.length);
  write('legacy-and-migrated',{legacy,migrated,launched});
 });
}
entry(module,async browser=>{
 for(const v of [1,2])await legacy(browser,v);
 await current(browser);await damaged(browser);
 for(const level of [2,9])await previousTray(browser,level);
 await crateDeparture(browser);await legacyActive(browser);
});
Object.assign(module.exports,{legacy,current,damaged,previousTray,crateDeparture,legacyActive});
