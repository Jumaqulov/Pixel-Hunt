'use strict';
// Use the actual silhouettes, including empty cells connected to the outside.
// Submit only exposed front cards. A reserved pixel opens a path only after pickup.
const {entry,play,levels,inspect,assert,K,fresh,last,prefs,fs,path}=require('./player.cjs');
function exposed(s){
 const {cells,width:w}=levels[s.level],h=cells.length/w;
 const gone=new Set([...s.delivered,...s.trips.filter(t=>t.carrying).map(t=>t.target)]);
 const busy=new Set(s.trips.map(t=>t.target)),open=new Set(),seen=new Set(),q=[[-1,-1]];
 while(q.length){
  const [x,y]=q.pop(),k=y*(w+2)+x;
  if(x< -1||x>w||y< -1||y>h||seen.has(k))continue;
  seen.add(k);const id=y*w+x;
  if(x>=0&&y>=0&&x<w&&y<h&&cells[id]>=0&&!gone.has(id)){
   if(!busy.has(id))open.add(cells[id]);continue;
  }
  q.push([x-1,y],[x+1,y],[x,y-1],[x,y+1]);
 }
 return open;
}
function traceOrders(name){
 const source=fs.readFileSync(path.join(__dirname,'../BerryTray/Verify.cs'),'utf8');
 const trace=source.match(new RegExp(`\\b${name}\\s*=\\s*\\{([^}]+)`));
 assert.ok(trace,`Missing offline trace ${name}`);
 return Array.from(trace[1].matchAll(/\d+/g),match=>Number(match[0]));
}
function settled(state){
 if(state.trips.length!==0)return false;
 const open=exposed(state);
 return state.cards.every(c=>c.seat<0||!open.has(c.pigment));
}
function delivered(state,order){
 return !state.cards.some(c=>c.order===order)&&!state.trips.some(t=>t.order===order);
}
async function playTrace(t,i,orders,{finish=false,captureAt=[]}={}){
 const {read,tap,g,shot,write,until}=t,steps=[];
 let state=inspect(await read());
 for(const order of orders){
  const lane=state.cards.find(c=>c.order===order&&c.seat<0)?.lane;
  assert.ok(lane!==undefined,`Trace order ${order} must still be in supply`);
  assert.equal(state.cards.find(c=>c.lane===lane&&c.seat<0).order,order);
  assert.ok(state.cards.filter(c=>c.seat>=0).length<5,`No slot for trace order ${order}`);
  if(captureAt.includes(order))await shot(`before-card-${order}`);
  await tap(g.card(i,lane));
  const sent=await until(s=>!s.cards.some(c=>c.order===order&&c.seat<0));
  if(captureAt.includes(order))await shot(`playing-card-${order}`);
  state=inspect(settled(sent)?sent:await until(settled,70000));
  const step={order,lane,occupiedOnSend:sent.cards.filter(c=>c.seat>=0).length,
   delivered:state.delivered.length,slots:state.cards.filter(c=>c.seat>=0)};
  steps.push(step);
  if(captureAt.includes(order)){await shot(`settled-card-${order}`);write(`state-card-${order}`,state)}
  console.log('TRACE',levels[i].name,order,step.delivered,'/',levels[i].ids.length,step.slots.length,'occupied');
  write('trace',{steps,state});
 }
 if(finish){
  assert.equal(state.collection,2**(i+1)-1);
  assert.equal(state.delivered.length,levels[i].ids.length);
  assert.equal(state.cards.length+state.trips.length,0);
  await shot('trace-complete');
 }
 return {state,steps};
}
async function berryOpening(t){
 const {read,tap,g,shot,write,until}=t, level=2;
 const yellowOrder=9,redOrder=6;
 const sent=[],lime=[];
 async function send(order){
  const next=(await read()).cards.find(c=>c.seat<0&&c.lane===0);
  assert.equal(next.order,order);
  await tap(g.card(level,0));
  sent.push(order);
  return until(s=>!s.cards.some(c=>c.order===order&&c.seat<0));
 }
 for(const order of [1,8,2,3,13,30]){
  await send(order);
  lime.push(inspect(await until(s=>delivered(s,order),45000)));
  write('berry-opening-trace',{lime});
 }
 const before=inspect(await read());
 assert.equal(before.delivered.length,137);
 const yellowSent=inspect(await send(yellowOrder));
 write('berry-opening-trace',{lime,before,yellowSent});
 const working=inspect(await until(s=>s.trips.length>0));
 await shot('berry-yellow-working');
 const waiting=inspect(await until(settled,45000));
 write('berry-opening-trace',{lime,before,yellowSent,working,waiting});
 assert.equal(waiting.delivered.length,before.delivered.length+10);
 const yellow=waiting.cards.find(c=>c.order===yellowOrder);
 assert.equal(yellow?.seat,0);assert.equal(yellow.size,2);
 assert.equal(waiting.cards.filter(c=>c.seat>=0).length,1);
 assert.equal(exposed(waiting).has(yellow.pigment),false);
 const fronts=Array.from({length:levels[level].cols},(_,lane)=>waiting.cards.find(c=>c.seat<0&&c.lane===lane));
 assert.deepEqual(fronts.filter(c=>c&&exposed(waiting).has(c.pigment)).map(c=>c.order),[redOrder]);
 const prior=await shot('berry-yellow-waiting');
 await tap(g.tool(0));assert.ok(!prior.equals(await shot('berry-red-hint')));
 const hinted=await read();
 assert.ok(hinted.nextLaunch<=waiting.nextLaunch);
 assert.deepEqual(hinted,{...waiting,nextLaunch:hinted.nextLaunch,hintsLeft:waiting.hintsLeft-1,hintUsed:true});
 const redWorking=inspect(await send(redOrder));
 assert.equal(redWorking.cards.find(c=>c.order===yellowOrder)?.seat,0);
 assert.equal(redWorking.cards.filter(c=>c.seat>=0).length,2);
 await shot('berry-red-selected');
 const resumed=inspect(await until(s=>s.trips.some(trip=>trip.seat===yellow.seat),45000));
 await shot('berry-yellow-resumed');
 const redSettled=inspect(await until(s=>delivered(s,yellowOrder)&&delivered(s,redOrder),45000));
 assert.equal(redSettled.delivered.length,before.delivered.length+44);
 write('berry-dependency',{before,working,waiting,redWorking,resumed,settled:redSettled});
 return sent;
}
async function solve(t,i){
 const {read,tap,g,shot,write,wait,dir,reload,until}=t,l=levels[i],sent=[];
 let mark=-1,lastChange=Date.now(),previous=-1,resumed=false;
 for(;;){
  const s=inspect(await read()),n=s.delivered.length;
  assert.equal(s.level,i);assert.ok(n>=previous);
  if(n>previous){previous=n;lastChange=Date.now()}
  if(n>=mark+50||mark<0){
   mark=n;console.log(l.name,n,'/',l.ids.length);
   fs.appendFileSync(path.join(dir,'milestones.jsonl'),JSON.stringify({utc:new Date(),level:i,n,active:s.trips.length})+'\n');
  }
  if(n===l.ids.length){
   assert.equal(s.collection,2**(i+1)-1);assert.equal(s.cards.length+s.trips.length,0);
   assert.equal(new Set(sent).size,l.cards.length);
   write('complete-'+i,{sent,state:s});await shot('complete-'+i);console.log('FULL',l.name,n);return;
  }
  assert.ok(Date.now()-lastChange<60000,'stalled '+JSON.stringify(s.cards));
  if(i===1&&!resumed&&n>5&&s.trips.some(t=>t.carrying)){
   await t.key('p');const before=inspect(await read());assert.ok(before.trips.some(t=>t.carrying));
   write('live-v3',before);await reload();assert.deepEqual(await read(),before);
   await tap(g.play);const after=inspect(await until(v=>v.delivered.length>before.delivered.length));
   for(const trip of before.trips)assert.ok(after.delivered.includes(trip.target)||after.trips.some(t=>t.target===trip.target));
   resumed=true;continue;
  }
  if(s.cards.filter(c=>c.seat>=0).length<5){
   const open=exposed(s),front=Array.from({length:l.cols},(_,lane)=>s.cards.find(c=>c.lane===lane&&c.seat<0));
   const c=front.filter(c=>c&&open.has(c.pigment)).sort((a,b)=>a.order-b.order)[0];
   if(c){
    await tap(g.card(i,c.lane),350);
    await until(v=>!v.cards.some(x=>x.order===c.order&&x.seat<0),3500);
    sent.push(c.order);continue;
   }
  }
  await wait(250);
 }
}
async function full(browser,count=3){
 assert.ok(count>0&&count<=levels.length);
 await play(browser,'campaign',907,{},async t=>{
  const {read,tap,g,until,shot,write}=t;
  assert.equal(await read(),null);await tap(g.play);
  await tap(g.tool(1));
  for(let i=0;i<count;i++){
   const s=inspect(await read());assert.equal(s.level,i);assert.deepEqual(s.cards,levels[i].cards);
   assert.equal(s.fast,i===0);assert.equal(s.speedBoostsLeft,0);
   assert.equal(s.delivered.length,0);await shot('opening-'+i);
   if(i===2){
    const opened=await berryOpening(t);
    const {state,steps}=await playTrace(t,i,traceOrders('BerryRemainder'),{finish:true});
    assert.ok(steps.every(step=>step.occupiedOnSend<=5));
    assert.ok(steps.some(step=>step.occupiedOnSend>=2));
    const sent=[...opened,...steps.map(s=>s.order)];
    assert.equal(new Set(sent).size,levels[i].cards.length);
    write('complete-'+i,{sent,state});await shot('complete-'+i);
   }else await solve(t,i);
   if(i+1<levels.length){await tap(g.album(180,539));await until(v=>v.level===i+1)}
  }
  await t.reload();assert.equal((await read()).collection,2**count-1);
 });
}
async function berry(browser){
 await play(browser,'berry-opening',390,{seed:{[K.game]:fresh(2),[K.prefs]:prefs}},async t=>{
  await t.tap(t.g.play);
  await t.shot('opening-2');
  await berryOpening(t);
 });
}
async function endings(browser,start=3){
 for(let i=start;i<levels.length;i++)await play(browser,'last-'+i,390,{seed:{[K.game]:last(i),[K.prefs]:prefs}},async t=>{
  const {g,tap,until,shot,read}=t;
  await tap(g.play);await tap(g.card(i,last(i).cards[0].lane));
  const s=inspect(await until(v=>v.collection===2**(i+1)-1,35000));
  assert.equal(s.delivered.length,levels[i].ids.length);await shot('postcard');await tap(g.album(180,539));
   if(i+1<levels.length){
    const next=await until(v=>v.level===i+1);assert.deepEqual(next.cards,levels[i+1].cards);
    assert.equal(next.fast,false);assert.equal(next.speedBoostsLeft,1);
   }
  else{await shot('album');await t.reload();assert.equal((await read()).collection,1023)}
  console.log('LAST ONLY',levels[i].name);
 });
}
async function tropical(browser,winning){
 const i=9,fork=traceOrders('TropicalFork');
 const route=winning?[...fork,...traceOrders('TropicalWin')]:[...fork,32,34];
 await play(browser,winning?'parrot-escape':'parrot-trap',390,{seed:{[K.game]:fresh(i),[K.prefs]:{...prefs,reducedMotion:true}}},async t=>{
  const {g,tap,until,shot,write}=t;
  await tap(g.play);await shot('opening');
  const {state,steps}=await playTrace(t,i,route,{finish:winning,captureAt:winning?[9,30]:[32]});
  assert.equal(steps[fork.length-1].slots.length,3);
  const cherry=steps[fork.length];
  assert.equal(cherry.delivered,180);
  assert.equal(cherry.slots.length,4);
  if(winning)assert.ok(steps[fork.length+1].delivered>cherry.delivered,'Sunny did not free the waiting route');
  if(!winning){
   assert.equal(state.cards.filter(c=>c.seat>=0).length,5);
   assert.deepEqual(state.trips,[]);
   const loss=inspect(await until(s=>s.energyState?.penalized===true));
   assert.equal(loss.energyState.energy,4);
   await shot('no-moves');write('loss',loss);
  }
 });
}
entry(module,async(browser,count=3)=>{await full(browser,+count);await endings(browser,+count)});
Object.assign(module.exports,{full,berry,endings,tropical});
