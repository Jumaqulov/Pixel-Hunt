// Release-player acceptance. Seed only the starting checkpoint. All moves use the canvas.
// node Tests/Web/check-rules.cjs [rocket|daisy|ruby|stuck|queued] [390|907]
const {chromium}=require(process.env.PLAYWRIGHT_PATH||'playwright');
const fs=require('fs'),path=require('path'),assert=require('node:assert/strict');
const enter=require('./enter-game.cjs'),key='pixelhunt.progress.v1';
const out=process.env.PIXELHUNT_TEST_OUTPUT||require('os').tmpdir();
fs.mkdirSync(out,{recursive:true});
const catalog=fs.readFileSync(path.join(__dirname,'../../Unity3D/Assets/Burrow/LevelCatalog.cs'),'utf8');
function seed(level,name){
 const deal=catalog.split('new LevelInfo("'+name+'"')[1].split('new LevelInfo(')[0];
 const cards=Array.from(deal.matchAll(/\((\d), '(\w)', (\d+), (\d+)\)/g),
 ([,l,p,n,o])=>({lane:+l,pigment:'KRPBIHONMTDGLVF'.indexOf(p),size:+n,order:+o,seat:-1})).sort((a,b)=>a.lane-b.lane);
 return {version:2,level,unlocked:level,collection:(1<<level)-1,preferred:-1,turn:0,fast:true,
 tutorialDone:true,nextLaunch:0,delivered:[],trips:[],cards};
}
function fixture(name){
 if(name==='rocket')return seed(4,'Star Rocket');
 if(name==='daisy'||name==='queued')return seed(1,'Sunny Daisy');
 if(name==='ruby')return {...seed(5,'Berry Swirl'),collection:63,delivered:Array.from({length:1584},(_,i)=>i)};
 // Synthetic endgame. A returned white remainder hides the only black card
 // in that same column. Ten black cells enclose six white stem cells.
 const s=seed(6,'Ruby Cap'),keep=[0,57,58,59,65,66,67,68,69,74,75,76,77,78,84,85,86];
 s.delivered=Array.from({length:90},(_,i)=>i).filter(i=>!keep.includes(i));
 s.cards=[0,4,1].map((o,i)=>({...s.cards.find(c=>c.order===o),size:[1,6,10][i]}));
 return s;
}
function exact(a,b){
 for(const k of ['level','unlocked','collection','preferred','turn','tutorialDone','cards'])assert.deepEqual(a[k],b[k],k);
 assert.deepEqual([...a.delivered].sort(),[...b.delivered].sort());
 assert.ok(Math.abs(a.nextLaunch-b.nextLaunch)<.0001);
 assert.equal(a.trips.length,b.trips.length);
 a.trips.forEach(({elapsed,...t},i)=>{
   const {elapsed:e,...u}=b.trips[i];assert.deepEqual(t,u);assert.ok(Math.abs(e-elapsed)<.0001);
 });
}
async function run(browser,name,width){
 const height=width===390?740:510,touch=width===390,errors=[];
 const p=await browser.newPage({viewport:{width,height},hasTouch:touch,isMobile:touch});
 p.on('pageerror',e=>errors.push(String(e)));
 p.on('console',m=>{if(m.type()==='error'||/Invalid PixelHunt|Exception:|Discarding invalid/.test(m.text()))errors.push(m.text())});
 await p.addInitScript(({key,initial})=>{
  const pending=sessionStorage.getItem('fixture');
  if(pending||!localStorage.getItem(key))localStorage.setItem(key,pending||JSON.stringify(initial));
  sessionStorage.removeItem('fixture');
  const put=Storage.prototype.setItem;
  Storage.prototype.setItem=function(k,v){
   put.call(this,k,v);
   if(k===key){const s=JSON.parse(v);if(s.undoUsed&&!window.restored)window.restored=s;}
  };
 },{key,initial:fixture(name)});
 const wait=t=>p.waitForTimeout(t),read=()=>p.evaluate(k=>JSON.parse(localStorage.getItem(k)),key);
 const shot=async id=>{await wait(105);await p.screenshot({path:path.join(out,width+'-'+name+'-'+id+'.png')})};
 async function ready(){await p.locator('#loader').waitFor({state:'hidden',timeout:90000});await wait(420);await enter(p)}
 async function reload(){await p.reload();await ready()}
 async function until(f,ms=60000){
  let a;for(let end=Date.now()+ms;Date.now()<end;){a=await read();if(f(a))return a;await wait(65)}
  throw Error('Timeout '+f+' '+JSON.stringify([a.level,a.delivered.length,a.trips.length,a.cards.filter(c=>c.seat>=0),errors]));
 }
 const tap=async(x,y)=>{if(touch)await p.touchscreen.tap(x,y);else await p.mouse.click(x,y);await wait(145)};
 const s=height/692,cx=width/2,col=Math.min(width/s-8,692*.525),big=name==='rocket';
 const tool=i=>tap(cx+(i-1.5)*col*s/4,height-29*s);
 const point=(i,j=0)=>[cx+(i-(big?2:1))*Math.min(111,(col-6)/(big?5:3))*s,height-(58+((big?4:2)-j-.5)*(big?42:57))*s];
 const card=(...a)=>tap(...point(...a)),undo=()=>tap(cx,30*s);
 const overlay=(x,y)=>{const z=Math.min(width/360,height/680);return tap(cx+(x-180)*z,height/2+(y-340)*z)};
 const press=async k=>{await p.keyboard.press(k,{delay:70});await wait(135)};
 const active=o=>until(a=>a.cards.some(c=>c.order===o&&c.seat>=0),3000);
 const idle=()=>until(a=>!a.trips.length);
 async function enableReducedMotion(){
  const z=Math.min(width/360,height/460),panel=y=>tap(cx,height/2+(y-230)*z);
  await press('p');await panel(226);await panel(285);
  assert.equal(await p.evaluate(()=>JSON.parse(localStorage.getItem('pixelhunt.settings.v1')).reducedMotion),true);
  await shot('reduced');await panel(364);await panel(157);
 }
 // Keep the same pointer down across the preview, including on touch screens.
 async function pointer(){
  const session=touch?await p.context().newCDPSession(p):null;
  const finger=(type,points)=>session.send('Input.dispatchTouchEvent',{type,touchPoints:points});
  return {
   async down([x,y]){if(touch)await finger('touchStart',[{x,y}]);else{await p.mouse.move(x,y);await p.mouse.down()}},
   async move(x,y){if(touch)await finger('touchMove',[{x,y}]);else await p.mouse.move(x,y)},
   async up(){if(touch)await finger('touchEnd',[]);else await p.mouse.up();await wait(180)},
   async close(){if(session)await session.detach()}
  };
 }
 async function checkControls(){
  await enableReducedMotion();
  const input=await pointer(),initial=await read();
  await shot('counts');
  await input.down(point(2));await input.move(...point(1));await input.up();
  assert.deepEqual(await read(),initial,'release over another card must cancel');
  await input.down(point(2));await press('p');await input.up();await press('Escape');
  assert.deepEqual(await read(),initial,'opening pause must cancel the press');
  await input.down(point(2));await wait(1050);await shot('preview');
  assert.deepEqual(await read(),initial,'preview must not reserve or send');
  await input.up();await shot('released');
  assert.deepEqual(await read(),initial,'lifting over the original card must not send after a hold');
  await card(2);await active(2);await shot('working');
  const gold=await idle();assert.equal(gold.delivered.length,2);
  const yellow=gold.cards.find(c=>c.order===2);
  assert.ok(yellow.seat>=0&&yellow.size===9&&gold.undo);
  await shot('nine-waiting');
  // With a real undo checkpoint present, preview a playable second card.
  await input.down(point(1));await wait(650);await input.up();
  assert.deepEqual(await read(),gold,'hold changed the last successful move or reservations');
  await input.close();
  if(touch)await card(1);else await press('2');
  await active(1);await shot('mixed');
  const resumed=await until(a=>a.trips.some(t=>t.seat===yellow.seat));
  await shot('resumed');
  await until(a=>a.cards.some(c=>c.order===2&&c.size<9));
  console.log(width,'hold >1s, cancel, undo preserved, gold 11 -> 9 waiting -> active at',resumed.delivered.length,'deliveries');
  await restart();
 }
 async function restart(){await tool(3);await tap(cx,height/2+68*s);await until(a=>!a.trips.length&&!a.delivered.length&&!a.undo&&!a.undoUsed,4000)}
 try{
  await p.goto((process.env.PIXELHUNT_ORIGIN||'http://127.0.0.1:8523')+'/?rules='+name);await ready();
  if(!(await read()).fast)await tool(1);
  if(name==='rocket'){
   for(const [i,o] of [[0,0],[1,13],[3,11],[4,14]]){
    await card(i);await active(o);if(!i)await shot('working');
    console.log(width,name,o,(await idle()).delivered.length);
   }
   const a=await read();assert.equal(a.cards.filter(c=>c.seat>=0).length,3);
   assert.ok(a.cards.some(c=>c.order===14&&c.seat===2));
   await tool(0);await shot('return');
   await tap(cx+102*s,height-281*s);await shot('shift');
   const b=await read();assert.equal(b.cards.filter(c=>c.lane===4&&c.seat<0)[2].order,8);
   await card(4,2);await active(8);await until(v=>v.delivered.length>a.delivered.length);
   await shot('resumed');
  }
  if(name==='daisy'||name==='queued'){
   if(name==='daisy')await checkControls();
   await card(0);await active(0);
   if(name==='queued'){
    // Stress restore with multiple reservations waiting for dispatch, using
    // paths and targets obtained from this same player, never private Unity APIs.
    const a=await until(v=>v.trips.filter(t=>!t.carrying).length>=4);
    for(const t of a.trips)if(!t.carrying){t.queued=true;t.elapsed=0}
    a.nextLaunch=.32;
    await p.evaluate(v=>sessionStorage.setItem('fixture',JSON.stringify(v)),a);await reload();
   }else await until(a=>a.trips.some(t=>t.carrying)&&a.delivered.length>0);
   await card(2,1);const sent=await active(5),before=JSON.parse(sent.undo);
   assert.ok(before.trips.some(t=>name==='queued'?t.queued:t.carrying));
   console.log(width,name,'saved',before.delivered.length,'trips',before.trips.length,'loaded',before.trips.filter(t=>t.carrying).length,'queued',before.trips.filter(t=>t.queued).length);
   await card(1);await tool(0);await press('p');await press('Escape');
   await tool(3);await tap(cx,height/2+4*s);await tool(1);
   const fast=(await read()).fast;assert.equal((await read()).undo,sent.undo);
   await reload();assert.equal((await read()).undo,sent.undo);
   if(touch)await undo();else await press('z');
   await until(a=>a.undoUsed,4000);
   const restored=await p.evaluate(()=>window.restored);
   exact(restored,before);assert.equal(restored.fast,fast);assert.ok(!restored.undo);
   await shot('restored');await reload();assert.equal((await read()).undoUsed,true);
   await card(2,1);await active(5);await undo();await press('z');
   const used=await read();assert.ok(used.undoUsed&&!used.undo&&used.cards.some(c=>c.order===5&&c.seat>=0));
   await restart();await card(0);assert.ok((await active(0)).undo);
  }
  if(name==='ruby'){
   const start=await read();assert.equal(start.level,6);assert.equal(start.collection,63);assert.equal(start.unlocked,6);
   await shot('opening');await card(0,1);assert.deepEqual((await read()).cards,start.cards);assert.ok(!(await read()).undo);
   await shot('blocked');
   for(const [i,o] of [[0,0],[1,1],[0,2],[2,3],[1,4]]){
    if(touch)await card(i);else await press(String(i+1));
    await active(o);const a=await idle();assert.ok(!a.undoUsed);
    console.log(width,name,o,a.delivered.length);if(o===0)await shot('promoted');
   }
   const won=await read();assert.equal(won.collection,127);assert.equal(new Set(won.delivered).size,90);
   await shot('complete');await overlay(180,539);await shot('album');await overlay(180,500);await shot('detail');
   await overlay(180,600);await overlay(180,600);await overlay(180,602);
   await tool(0);await shot('hint-replay');await reload();assert.equal((await read()).collection,127);
  }
  if(name==='stuck'){
   const a=await read();assert.equal(a.delivered.length,73);
   await card(0);await until(v=>v.delivered.length===74);await shot('undo');
   const middle=(64+692-52-33-114-58-1)/2;
   await tap(cx,middle*s);await until(v=>v.undoUsed,3000);exact(await read(),a);
   await card(0);await until(v=>v.delivered.length===74);await shot('spent');
   await tap(cx,(middle+28)*s);await tap(cx,height/2+68*s);
   await until(v=>!v.delivered.length&&!v.undoUsed,3000);
  }
  assert.deepEqual(errors,[]);console.log(width,height,name,'PASS');
 }catch(e){await shot('failure').catch(()=>{});console.error(errors);throw e}
 finally{await p.context().close()}
}
(async()=>{
 const b=await chromium.launch({channel:'chrome',args:['--enable-gpu','--use-angle=d3d11']});
 try{
  for(const name of process.argv[2]?[process.argv[2]]:['rocket','daisy','ruby','stuck','queued'])
   for(const w of process.argv[3]?[+process.argv[3]]:[390,907])await run(b,name,w);
 }finally{await b.close()}
})().catch(e=>{console.error(e);process.exitCode=1});

