// Exercise the shipped player in isolated browser profiles. The Berry fixture is a
// real 1.1.0 save captured by time-berry.cjs. No calls into Unity's game methods.
const {chromium}=require(process.env.PLAYWRIGHT_PATH||'playwright');
const assert=require('node:assert/strict'),fs=require('fs'),path=require('path');
const origin=process.env.PIXELHUNT_ORIGIN||'http://127.0.0.1:8523';
const out=process.env.PIXELHUNT_TEST_OUTPUT||require('os').tmpdir();
const key='pixelhunt.progress.v1',berry=require('./berry-v1.json');
const daisy={version:1,level:1,unlocked:1,collection:1,preferred:-1,turn:0,fast:false,
 tutorialDone:true,nextLaunch:0,delivered:[],trips:[],
 cards:[[0,13,20,0],[0,12,2,4],[1,4,32,1],[1,11,9,3],[2,5,11,2],[2,13,16,5]]
 .map(([lane,pigment,size,order])=>({lane,pigment,size,order,seat:-1}))};
async function test(browser,width,height,seed,name,exercise){
 const touch=width<400,errors=[];
 const p=await browser.newPage({viewport:{width,height},hasTouch:touch,isMobile:touch});
 p.on('pageerror',e=>errors.push(String(e)));
 p.on('console',m=>{if(m.type()==='error'||/Invalid PixelHunt checkpoint|Exception:/.test(m.text()))errors.push(m.text())});
 await p.addInitScript(({key,seed})=>{
   if(!localStorage.getItem(key))localStorage.setItem(key,JSON.stringify(seed));
   const put=Storage.prototype.setItem;
   Storage.prototype.setItem=function(k,v){
     put.call(this,k,v);
     if(k===key&&!window.firstSave)window.firstSave=JSON.parse(v);
   };
 },{key,seed});
 const wait=t=>p.waitForTimeout(t),read=()=>p.evaluate(k=>JSON.parse(localStorage.getItem(k)),key);
 const ready=async()=>{await p.locator('#loader').waitFor({state:'hidden',timeout:90000});await wait(400);
  if(exercise!==finished && exercise!==album)await require('./enter-game.cjs')(p)};
 const reload=async()=>{await p.reload();await ready()};
 const shot=async id=>{await wait(100);await p.screenshot({path:path.join(out,width+'-'+name+'-'+id+'.png')})};
 const until=async f=>{for(let i=0;i<250;i++){const s=await read();if(f(s))return s;await wait(70)}throw Error('State timeout')};
 try{
  await p.goto(origin+'/?qa='+name);await ready();
  const b=await p.locator('canvas').boundingBox(),s=Math.min(b.width/358,b.height/692);
  const col=Math.min(b.width/s-8,692*.525),cx=b.x+b.width/2,cy=b.y+b.height/2;
  const tap=async(x,y)=>{if(touch)await p.touchscreen.tap(x,y);else await p.mouse.click(x,y);await wait(140)};
  const tool=i=>tap(cx+(i-1.5)*col*s/4,b.y+b.height-29*s);
  const card=(i,j)=>tap(cx+(i-1)*Math.min(111,(col-6)/3)*s,b.y+b.height-(58+(1.5-j)*57)*s);
  const overlay=(x,y)=>{const z=Math.min(b.width/360,b.height/680);return tap(cx+(x-180)*z,cy+(y-340)*z)};
  await exercise({p,read,wait,shot,reload,until,tool,card,overlay,resolve:yes=>tap(cx,cy+(yes?68:4)*s),
   supply:(lanes,rows,lane)=>tap(cx+(lane+.5-lanes/2)*(col-6)/lanes*s,b.y+b.height-(58+(rows-.5)*42)*s)});
  assert.deepEqual(errors,[]);console.log(width,height,name,'PASS');
 }catch(e){await shot('failure');console.error(errors);throw e}finally{await p.close()}
}
async function controls({p,read,wait,shot,reload,until,tool,card,resolve}){
 const fresh=await read();assert.equal(fresh.version,2);assert.equal(fresh.collection,1);
 await tool(0);await shot('22-of-36-capacity-20');
 // Pick the smaller of two violet cards. The larger remains the hint.
 await card(2,1);await tool(3);
 const paused=await read();assert.equal(paused.delivered.length,0);assert.ok(paused.trips.length>0);
 assert.ok(paused.cards.some(c=>c.seat>=0&&c.order===5));
 await shot('paused');await p.keyboard.press('2');await tool(1);await card(1,0);
 await wait(2300);assert.deepEqual(await read(),paused,'restart must freeze the board and ignore shortcuts and taps');
 await resolve(false);await tool(0);await shot('same-color');
 const moving=await until(s=>s.delivered.length>0);
 assert.ok(paused.trips.every(t=>moving.delivered.includes(t.target)||moving.trips.some(a=>a.target===t.target)));
 await reload();const resumed=await read();assert.ok(moving.delivered.every(id=>resumed.delivered.includes(id)));
 assert.ok(resumed.cards.some(c=>c.order===5&&c.seat>=0));
 await tool(3);const again=await read();await wait(1250);assert.deepEqual(await read(),again);
 await resolve(true);await reload();const reset=await read();
 for(const k of ['level','unlocked','collection','cards','trips','delivered'])assert.deepEqual(reset[k],fresh[k],k);
 await shot('reset');
}
async function migration({p,read,shot,reload,tool,resolve,until}){
 const s=await p.evaluate(()=>window.firstSave);
 assert.equal(s.version,2);assert.equal(s.level,5);assert.equal(s.unlocked,5);assert.equal(s.collection,7);
 assert.deepEqual(s.cards,berry.cards);assert.deepEqual(s.delivered,berry.delivered);
 assert.equal(s.trips.length,berry.trips.length);
 for(const t of berry.trips){
  const a=s.trips.find(v=>v.target===t.target);
  for(const k of ['seat','carrying','queued','path'])assert.deepEqual(a[k],t[k]);
  assert.ok(Math.abs(a.elapsed*2.10-t.elapsed*1.55)<.0001);
 }
 await reload();const live=await until(v=>v.delivered.length>berry.delivered.length);
 assert.equal(live.level,5);assert.ok(berry.trips.every(t=>live.delivered.includes(t.target)||live.trips.some(a=>a.target===t.target)));
 await shot('resumed');await tool(3);await resolve(true);await reload();
 const reset=await read();assert.equal(reset.level,5);assert.equal(reset.collection,7);assert.equal(reset.unlocked,5);
 assert.equal(reset.cards.length,70);assert.equal(reset.trips.length+reset.delivered.length,0);
}
async function homeAlbum(p){
 await p.keyboard.press('ArrowDown');await p.waitForTimeout(100);
 await p.keyboard.press('Enter');await p.waitForTimeout(180);
}
async function finished({p,read,shot,reload,overlay}){
 await reload();const s=await read();assert.equal(s.collection,39);assert.equal(s.level,5);
 await homeAlbum(p);await shot('legacy-album');await overlay(261,389);await shot('berry-detail');
 await overlay(180,600);await overlay(180,600);await require('./enter-game.cjs')(p);await reload();
 assert.equal((await read()).level,3);assert.equal((await read()).collection,39);
}
async function album({p,read,shot,overlay,reload}){
 await homeAlbum(p);await shot('six');
 assert.equal((await read()).unlocked,6);
 for(const [x,y] of [[261,279],[99,389],[261,389]]){
  await overlay(x,y);await shot('detail-'+x+'-'+y);await overlay(180,600);
 }
 await overlay(180,600);await reload();assert.equal((await read()).collection,63);
}
async function queued({p,read,until,tool,resolve,reload}){
 const first=await p.evaluate(()=>window.firstSave);
 const target=berry.trips.at(-1).target;
 assert.equal(first.trips.find(t=>t.target===target).queued,true);
 await until(s=>s.delivered.includes(target)||s.trips.some(t=>t.target===target&&!t.queued));
 await tool(3);await resolve(false);await reload();
 assert.equal((await read()).level,5);
}
// Isolate the final arrival on each bridge for a migrated player who already owns Berry.
// The full non-fixture bridge playthrough lives in check-campaign.cjs.
async function bridgeEnd({read,until,reload,overlay,supply}){
 const fish=(await read()).level===3;
 await supply(fish?4:5,fish?3:4,fish?1:0);
 await until(s=>s.collection===(fish?47:63));
 assert.equal((await read()).unlocked,fish?5:6);
 await overlay(180,539);
 if(fish){await until(s=>s.level===4);assert.equal((await read()).collection,47)}
 else{
  // Skip the previously collected Berry and open the new seventh picture.
  const s=await until(v=>v.level===6);assert.equal(s.collection,63);assert.equal(s.delivered.length,0);
 }
}
(async()=>{
 const browser=await chromium.launch({channel:'chrome',args:['--enable-gpu','--use-angle=d3d11']});
 try{
  for(const [w,h] of [[320,568],[390,740],[907,510]])await test(browser,w,h,daisy,'controls',controls);
  await test(browser,390,740,berry,'migration',migration);
  const pending=structuredClone(berry);pending.trips.at(-1).queued=true;
  await test(browser,390,740,pending,'queued',queued);
  const complete={...berry,delivered:Array.from({length:1584},(_,i)=>i),trips:[],cards:[],collection:15};
  await test(browser,907,510,complete,'legacy',finished);
  for(const [w,h] of [[390,740],[907,510]])await test(browser,w,h,{...complete,version:2,level:5,unlocked:5,collection:63},'album',album);
  for(const [level,total,lane,order,collection] of [[3,272,1,1,39],[4,480,0,0,47]]){
   await test(browser,390,740,{...complete,version:2,level,unlocked:5,collection,
    delivered:Array.from({length:total-1},(_,i)=>i+1),cards:[{lane,order,size:1,pigment:10,seat:-1}]},'bridge-'+level,bridgeEnd);
  }
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
