'use strict';
// Use the actual silhouettes, including empty cells connected to the outside.
// Submit only exposed front cards. A reserved pixel opens a path only after pickup.
const {entry,play,levels,inspect,assert,K,last,prefs,fs,path}=require('./player.cjs');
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
  const {read,tap,g,until,shot}=t;
  assert.equal(await read(),null);await tap(g.play);
  await tap(g.tool(1));assert.equal((await read()).fast,true);
  for(let i=0;i<count;i++){
   const s=inspect(await read());assert.equal(s.level,i);assert.deepEqual(s.cards,levels[i].cards);
   assert.equal(s.delivered.length,0);await shot('opening-'+i);
   await solve(t,i);
   if(i+1<levels.length){await tap(g.album(180,539));await until(v=>v.level===i+1)}
  }
  await t.reload();assert.equal((await read()).collection,2**count-1);
 });
}
async function endings(browser,start=3){
 for(let i=start;i<levels.length;i++)await play(browser,'last-'+i,390,{seed:{[K.game]:last(i),[K.prefs]:prefs}},async t=>{
  const {g,tap,until,shot,read}=t;
  await tap(g.play);await tap(g.card(i,last(i).cards[0].lane));
  const s=inspect(await until(v=>v.collection===2**(i+1)-1,35000));
  assert.equal(s.delivered.length,levels[i].ids.length);await shot('postcard');await tap(g.album(180,539));
  if(i+1<levels.length){const next=await until(v=>v.level===i+1);assert.deepEqual(next.cards,levels[i+1].cards)}
  else{await shot('album');await t.reload();assert.equal((await read()).collection,1023)}
  console.log('LAST ONLY',levels[i].name);
 });
}
entry(module,async(browser,count=3)=>{await full(browser,+count);await endings(browser,+count)});
Object.assign(module.exports,{full,endings});
