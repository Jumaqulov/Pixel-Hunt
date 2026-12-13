'use strict';
// Use the actual silhouettes, including empty cells connected to the outside.
// A front card may need to wait in a slot. A reserved pixel opens a path only after pickup.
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
function readyForBox(state){
 if(state.trips.some(t=>!t.carrying))return false;
 const open=exposed(state);
 return state.cards.every(c=>c.seat<0||!open.has(c.pigment));
}
const settled=state=>state.trips.length===0&&readyForBox(state);
function delivered(state,order){
 return !state.cards.some(c=>c.order===order)&&!state.trips.some(t=>t.order===order);
}
async function playTrace(t,i,orders,{finish=false,captureAt=[],overlapReturns=false}={}){
 const {read,tap,g,shot,write,until}=t,steps=[];
 const canContinue=overlapReturns?readyForBox:settled;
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
  let lastDelivery=sent.delivered.length,lastChange=Date.now();
  try{
   state=inspect(canContinue(sent)?sent:await until(s=>{
    if(s.delivered.length>lastDelivery){lastDelivery=s.delivered.length;lastChange=Date.now()}
    assert.ok(Date.now()-lastChange<90000,`No deliveries after box ${order}`);
    return canContinue(s);
   },overlapReturns?240000:70000));
  }catch(error){write('stalled',{order,state:await read()});throw error}
  const step={order,lane,occupiedOnSend:sent.cards.filter(c=>c.seat>=0).length,
   delivered:state.delivered.length,slots:state.cards.filter(c=>c.seat>=0)};
  steps.push(step);
  if(captureAt.includes(order)){await shot(`settled-card-${order}`);write(`state-card-${order}`,state)}
  console.log('TRACE',levels[i].name,order,step.delivered,'/',levels[i].ids.length,step.slots.length,'occupied');
  write('trace',{steps,state});
 }
 if(finish){
  if(!settled(state))state=inspect(await until(settled,70000));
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
 // Sweet Strawberry needs a waiting green box to uncover the brown one behind it.
 // Follow the same settled turns as the C# solution, including moves with no exposed target.
 const route=i===1?traceOrders('StrawberryTrace'):null;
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
   if(route){
    assert.ok(resumed,'Sweet Strawberry must resume with deliveries in flight');
    assert.deepEqual(sent,route);
   }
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
  if(s.cards.filter(c=>c.seat>=0).length<5&&(!route||settled(s))){
   const front=Array.from({length:l.cols},(_,lane)=>s.cards.find(c=>c.lane===lane&&c.seat<0)).filter(Boolean);
   let c;
   if(route){
    const order=route[sent.length];
    c=front.find(card=>card.order===order);
    assert.ok(c,`Expected front card ${order} on ${l.name} after ${n} deliveries`);
   }else{
    const open=exposed(s);
    c=front.filter(card=>open.has(card.pigment)).sort((a,b)=>a.order-b.order)[0];
   }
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
   assert.equal(s.fast,i===0);assert.equal(s.speedBoostsLeft,i===0?0:1);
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
async function endings(browser,start=3,end=levels.length){
 for(let i=start;i<end;i++)await play(browser,'last-'+i,390,{seed:{[K.game]:last(i),[K.prefs]:prefs}},async t=>{
  const {g,tap,until,shot,read}=t;
  await tap(g.play);await tap(g.card(i,last(i).cards[0].lane));
  const s=inspect(await until(v=>v.collection===2**(i+1)-1,35000));
  assert.equal(s.unlocked,Math.min(i+1,levels.length-1));
  if(i>=26)assert.equal(s.starsHigh,3*4**(i-26));
  assert.equal(s.bonusSeatMask,0);
  assert.equal(s.energyState.energy,5);
  assert.equal(s.delivered.length,levels[i].ids.length);await shot('postcard');await tap(g.album(180,539));
   if(i+1<levels.length){
    const next=await until(v=>v.level===i+1);assert.deepEqual(next.cards,levels[i+1].cards);
    assert.equal(next.fast,false);
    assert.equal(next.speedBoostsLeft,i<3?1:0);
    assert.equal(next.hintsLeft,i<3?3:0);
    await shot('next-board');
   }
  else{await shot('album');await t.reload();assert.equal((await read()).collection,2**levels.length-1)}
  console.log('LAST ONLY',levels[i].name);
 });
}
async function tropical(browser,winning){
 const i=9,fork=traceOrders('TropicalFork');
 const route=winning?[...fork,...traceOrders('TropicalWin')]:[...fork,32];
 await play(browser,winning?'parrot-escape':'parrot-trap',390,{seed:{[K.game]:{...fresh(i),hintsLeft:3},[K.prefs]:{...prefs,reducedMotion:true}}},async t=>{
  const {g,tap,until,shot,write,read,p}=t;
  await tap(g.play);await shot('opening');
  const {state,steps}=await playTrace(t,i,route,{finish:winning,captureAt:winning?[9,30]:[32]});
  assert.equal(steps[fork.length-1].slots.length,3);
  const cherry=steps[fork.length];
  assert.equal(cherry.delivered,180);
  assert.equal(cherry.slots.length,4);
  if(winning)assert.ok(steps[fork.length+1].delivered>cherry.delivered,'Sunny did not free the waiting route');
  if(!winning){
   // Every remaining choice loses. Hint must show a notice without debiting stock or mastery.
   assert.equal(state.hintsLeft,3);
   assert.equal(state.hintUsed,false);
   const notice=()=>p.screenshot({clip:g.notice});
   const before=await notice();
   await tap(g.tool(0));
   assert.ok(!before.equals(await notice()),'Hint must explain why it cannot recommend a safe move');
   await shot('no-safe-hint');
   assert.deepEqual(await read(),state);
   assert.equal(state.cards.find(c=>c.lane===0&&c.seat<0).order,34);
   await tap(g.card(i,0));
   const loss=inspect(await until(s=>s.energyState?.penalized===true));
   assert.equal(loss.cards.filter(c=>c.seat>=0).length,5);
   assert.deepEqual(loss.trips,[]);
   assert.equal(loss.hintsLeft,state.hintsLeft);
   assert.equal(loss.hintUsed,false);
   assert.equal(loss.energyState.energy,4);
   await shot('no-moves');write('loss',loss);
  }
 });
}

async function albumExpansion(browser,oldSize=10){
 const oldLevel=oldSize-1,oldCollection=2**oldSize-1;
 const stars=oldLevel<26?2*4**oldLevel+3:3,starsHigh=oldLevel<26?0:2*4**(oldLevel-26);
 const completed={...fresh(oldLevel),collection:oldCollection,stars,delivered:[...levels[oldLevel].ids],cards:[],fast:false};
 if(starsHigh)completed.starsHigh=starsHigh;
 await play(browser,`album-after-${oldSize}`,390,{seed:{[K.game]:completed,[K.prefs]:{...prefs,reducedMotion:true}}},async t=>{
  const {g,tap,read,until,shot}=t;
  assert.deepEqual(await read(),completed);
  await tap(g.play);
  const next=inspect(await until(s=>s.level===oldSize));
  assert.equal(next.unlocked,oldSize);
  assert.equal(next.collection,oldCollection);
  assert.equal(next.stars,stars);
  assert.equal(next.starsHigh,starsHigh);
  assert.equal(next.bonusSeatMask,0);
  assert.deepEqual(next.cards,levels[oldSize].cards);
  await shot(`level-${oldSize+1}-from-v3`);
  await tap(g.tool(2));
  const newPage=await shot(`album-${oldSize+1}-to-${oldSize+10}`);
  await tap(g.albumPrev);
  const oldPage=await shot(`album-${oldSize-9}-to-${oldSize}`);
  assert.ok(!oldPage.equals(newPage));
  await tap(g.albumCard(oldLevel));
  assert.ok(!(await shot('old-level-detail')).equals(oldPage));
  await tap(g.album(180,606));
  await tap(g.albumNext);
  const playPage=await shot(`album-play-level-${oldSize+1}`);
  await tap(g.albumCard(oldSize,true));
  assert.equal((await read()).level,oldSize);
  assert.ok(!(await shot(`back-on-level-${oldSize+1}`)).equals(playPage));
 });
}

async function albumReplayMigration(browser,oldSize=20){
 const index=oldSize>=30?oldSize-3:9,oldLast=oldSize-1,collection=2**oldSize-1;
 const stars=oldLast<26?3*4**oldLast+2*4**index+1:1;
 const starsHigh=oldLast<26?0:3*4**(oldLast-26)+2*4**(index-26);
 // The completed 40-picture album can be saved partway through a replay.
 const round=oldSize===40?{...last(index),hintsLeft:1,hintUsed:true,speedBoostsLeft:0,
  bonusSeatMask:2,failedMask:2**index}:{...fresh(index),fast:false};
 const earlierReplay={...round,unlocked:oldLast,collection,stars};
 if(starsHigh)earlierReplay.starsHigh=starsHigh;
 await play(browser,`album-replay-migration-${oldSize}`,390,{seed:{[K.game]:earlierReplay,[K.prefs]:prefs}},async t=>{
  const {g,tap,until,reload,read}=t;
  await tap(g.play);
  const saved=inspect(await until(s=>s.unlocked===oldSize));
  assert.equal(saved.level,index);
  assert.equal(saved.collection,collection);
  assert.equal(saved.stars,stars);
  assert.equal(saved.starsHigh,starsHigh);
  assert.deepEqual(new Set(saved.delivered),new Set(round.delivered));
  for(const field of ['cards','fast','hintsLeft','hintUsed','speedBoostsLeft','bonusSeatMask','failedMask'])
   if(field in round)assert.deepEqual(saved[field],round[field],field);
  await reload();
  assert.deepEqual(await read(),saved);
 });
}

async function campaignFinale(browser){
 const index=levels.length-1,stars=2**52-1,starsHigh=2**((index-26)*2)-1;
 const finish={...last(index),stars,starsHigh,fast:false};
 for(const [width,lang] of [[390,'en'],[907,'uz']])await play(browser,'campaign-finale',width,{
  seed:{[K.game]:finish,[K.lang]:lang,[K.prefs]:{...prefs,reducedMotion:true}}
 },async t=>{
  const {p,g,tap,until,reload,shot}=t;
  assert.equal(await p.locator('html').getAttribute('lang'),lang);
  await tap(g.play);
  await tap(g.card(index,finish.cards[0].lane));
  const won=inspect(await until(s=>s.collection===2**levels.length-1,35000));
  assert.equal(won.stars,stars);
  assert.equal(won.starsHigh,2**48-1);
  assert.equal(won.delivered.length,levels[index].ids.length);
  assert.equal(won.bonusSeatMask,0);
  await shot('campaign-complete');
  await tap(g.album(180,539));
  let preceding;
  for(let page=Math.ceil(levels.length/10);page>=1;page--){
   const picture=await shot(`complete-album-page-${page}`);
   if(preceding)assert.ok(!picture.equals(preceding));
   preceding=picture;
   if(page>1)await tap(g.albumPrev);
  }
  await reload();
  await tap(g.play);
  const replay=inspect(await until(s=>s.delivered.length===0));
  assert.equal(replay.level,index);
  assert.equal(replay.collection,won.collection);
  assert.equal(replay.stars,won.stars);
  assert.equal(replay.starsHigh,won.starsHigh);
  await shot('replay-final-board');
  // Verify that the first tile on the last page actually opens its own level.
  const first=index-index%10;
  await tap(g.tool(2));
  await tap(g.albumCard(first));
  await shot('first-postcard-on-last-page');
  await tap(g.album(180,539));
  const chosen=inspect(await until(s=>s.level===first));
  assert.deepEqual(chosen.cards,levels[first].cards);
  assert.equal(chosen.starsHigh,won.starsHigh);
  await shot('replay-first-board-on-last-page');
 });
}

async function lateMastery(browser,index=39){
 const earlierFailure=2**31,finalFailure=2**index;
 const blocked={...fresh(index),fast:false,failedMask:earlierFailure};
 const open=exposed(blocked);
 const stuck=blocked.cards.filter(card=>!open.has(card.pigment)).slice(0,5);
 assert.equal(stuck.length,5);
 blocked.cards=blocked.cards.filter(card=>!stuck.includes(card))
  .concat(stuck.map((card,seat)=>({...card,seat})));
 let recordedFailure;
 await play(browser,`wide-failure-${index+1}`,390,{seed:{[K.game]:blocked,[K.prefs]:prefs}},async t=>{
  const {g,tap,until,reload,read,shot}=t;
  await tap(g.play);
  const loss=inspect(await until(s=>s.energyState?.penalized===true));
  assert.equal(loss.failedMask,earlierFailure+finalFailure);
  assert.equal(loss.energyState.energy,4);
  await shot(`level-${index+1}-no-moves`);
  await reload();
  const saved=inspect(await read());
  assert.deepEqual(saved.energyState,loss.energyState);
  assert.equal(saved.failedMask,loss.failedMask);
  recordedFailure=saved.failedMask;
 });
 const olderStars=3*4**4+2*4**5;
 const nearlyDone={...last(index),fast:false,stars:3,starsHigh:olderStars,failedMask:recordedFailure,hintUsed:true,
  energyState:{version:1,energy:4,penalized:false}};
 await play(browser,`wide-mastery-${index+1}`,390,{seed:{[K.game]:nearlyDone,[K.prefs]:prefs}},async t=>{
  const {g,tap,until}=t;
  await tap(g.play);
  await tap(g.card(index,nearlyDone.cards[0].lane));
  const won=inspect(await until(s=>s.collection===2**(index+1)-1,35000));
  assert.equal(won.failedMask,earlierFailure);
  assert.equal(won.stars,3);
  assert.equal(won.starsHigh,olderStars+4**(index-26));
  assert.equal(won.energyState.energy,4);
 });
}

function installReplayClock(){
 const now=performance.now.bind(performance),nativeFrame=requestAnimationFrame.bind(window);
 const NativeDate=Date,wall=Date.now(),first=now();
 let rate=1,base=first,anchor=first;
 const playback=()=>base+(now()-anchor)*rate;
 const wallTime=()=>Math.floor(wall+playback()-first);
 function ReplayDate(...args){
  if(!new.target)return new NativeDate(wallTime()).toString();
  return Reflect.construct(NativeDate,args.length?args:[wallTime()],new.target);
 }
 ReplayDate.prototype=NativeDate.prototype;
 Object.setPrototypeOf(ReplayDate,NativeDate);
 ReplayDate.now=wallTime;
 window.Date=ReplayDate;
 Object.defineProperty(performance,'now',{value:playback,configurable:true});
 window.requestAnimationFrame=fn=>nativeFrame(()=>fn(playback()));
 window.setPixelHuntPlaybackRate=next=>{base=playback();anchor=now();rate=next};
}

async function expansionClear(browser,index=10,clockRate=1){
 const level=levels[index],orders=level.cards.map(c=>c.order).sort((a,b)=>a-b);
 const checkpoint={...fresh(index),fast:false,speedBoostsLeft:1};
 const init=clockRate>1?p=>p.addInitScript(installReplayClock):undefined;
 await play(browser,`five-slot-level-${index+1}`,390,{init,seed:{[K.game]:checkpoint,[K.prefs]:{...prefs,reducedMotion:true}}},async t=>{
  const {p,g,tap,until,shot}=t;
  await tap(g.play);
  await tap(g.tool(1));
  await until(s=>s.fast&&s.speedBoostsLeft===0);
  if(clockRate>1)await p.evaluate(rate=>window.setPixelHuntPlaybackRate(rate),clockRate);
  await shot('five-slot-opening');
  const {state,steps}=await playTrace(t,index,orders,{finish:true,overlapReturns:true});
  assert.equal(state.bonusSeatMask,0);
  assert.equal(state.speedBoostsLeft,0);
  assert.equal(state.hintsLeft,0);
  assert.equal(state.energyState.energy,5);
  assert.equal(state.stars,index<26?3*4**index:0);
  assert.equal(state.starsHigh,index<26?0:3*4**(index-26));
  assert.ok(steps.some(step=>step.occupiedOnSend===5));
 });
}

entry(module,async(browser,count=3)=>{await full(browser,+count);await endings(browser,+count)});
Object.assign(module.exports,{full,berry,endings,tropical,albumExpansion,albumReplayMigration,campaignFinale,lateMastery,expansionClear});
