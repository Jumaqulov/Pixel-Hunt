/* Browser acceptance against a real release build. Only player input changes the game.
   The checkpoint is read to verify conservation across navigation, collection and reload. */
const {launchBrowser}=require('./test-browser.cjs');
const assert=require('node:assert/strict'),fs=require('node:fs'),path=require('node:path');
const origin=process.env.PIXELHUNT_ORIGIN || 'http://127.0.0.1:8523';
const out=process.env.PIXELHUNT_TEST_OUTPUT || fs.mkdtempSync(path.join(require('node:os').tmpdir(),'pixelhunt-campaign-'));
fs.mkdirSync(out,{recursive:true});
const key='pixelhunt.progress.v1';
const source=name=>fs.readFileSync(path.resolve(__dirname,'../../Unity3D/Assets/Burrow/'+name+'.cs'),'utf8');
const catalog=source('LevelCatalog'), berry=source('BerryPicture');
const symbols=berry.match(/Symbols\s*=\s*"([^"]+)"/)[1];
const boards=Array.from(catalog.matchAll(/new LevelInfo\("[^"]+", new\[\]\s*\{([^}]+)/g),m=>Array.from(m[1].matchAll(/"([A-Z]+)"/g),x=>x[1]));
boards.splice(5,0,Array.from(berry.matchAll(/"([A-Z]{36})"/g),m=>m[1]));
assert.deepEqual(boards.map(b=>b.join('').length),[49,90,132,272,480,1584,90]);
const cols=[3,3,4,4,5,5,3],seats=[2,2,3,3,3,5,2],rows=[1,2,3,3,4,4,2];
function geometry(b,level){
 const s=Math.min(b.width/358,b.height/692),W=b.width/s,H=b.height/s,total=Math.min(H,W*2.14),top=(H-total)/2,col=Math.min(W-8,total*.525);
 const n=cols[level],m=seats[level],rowH=n<=3?57:42,seatH=n<=3?52:44,py=top+total-(seatH+33+rows[level]*rowH+58);
 const xy=(x,y)=>[b.x+x*s,b.y+y*s],ss=Math.min(b.width/360,b.height/680);
 return {card:(i,j)=>xy(W/2+(i+.5-n/2)*Math.min(111,(col-6)/n),py+seatH+33+(j+.5)*rowH),
 seat:i=>xy(W/2+(i+.5-m/2)*Math.min(102,(col-6)/m),py+seatH/2),
 tool:i=>xy(W/2+((i+.5)/4-.5)*col,top+total-29),
 overlay:(x,y)=>[b.x+b.width/2+(x-180)*ss,b.y+b.height/2+(y-340)*ss],
 cardHeight:rowH*s};
}
function inspect(s){
 const board=boards[s.level],flat=board.join(''),seen=new Set(),remaining=Array(symbols.length).fill(0);
 for(const cell of flat)remaining[symbols.indexOf(cell)]++;
 for(const id of s.delivered){assert.ok(!seen.has(id) && id>=0 && id<flat.length,'duplicate delivery');seen.add(id);remaining[symbols.indexOf(flat[id])]--;}
 const consumed=[],occupied=new Map();
 for(const c of s.cards){assert.ok(c.size>0);remaining[c.pigment]-=c.size;if(c.seat>=0){assert.ok(!occupied.has(c.seat));occupied.set(c.seat,c);}}
 assert.ok(remaining.every(n=>n===0),'card and bead totals disagree '+JSON.stringify(remaining));
 for(const t of s.trips){assert.ok(!seen.has(t.target),'duplicate or already delivered target');seen.add(t.target);
  assert.equal(symbols[occupied.get(t.seat).pigment],flat[t.target]);consumed[t.seat]=(consumed[t.seat]||0)+1;assert.ok(consumed[t.seat]<=occupied.get(t.seat).size);}
 assert.ok(occupied.size<=seats[s.level] && s.level<=s.unlocked);return s;
}
function available(s){
 const rows=boards[s.level],h=rows.length,w=rows[0].length;
 const empty=new Set([...s.delivered,...s.trips.filter(t=>t.carrying).map(t=>t.target)]);
 const reserved=new Set(s.trips.map(t=>t.target)),seen=new Set(),open=new Set(),q=[[-1,-1]];
 while(q.length){
  const [y,x]=q.pop(),k=y+','+x;if(y< -1||x< -1||y>h||x>w||seen.has(k))continue;seen.add(k);
  const id=y*w+x;
  if(y>=0&&x>=0&&y<h&&x<w&&!empty.has(id)){if(!reserved.has(id))open.add(symbols.indexOf(rows[y][x]));continue;}
  q.push([y+1,x],[y-1,x],[y,x-1],[y,x+1]);
 }
 return open;
}
async function run(phone){
 const name=phone?'phone':'desktop', width=phone?390:907,height=phone?740:510;
 const browser=await launchBrowser({channel:phone?'msedge':'chrome',args:['--enable-gpu','--use-angle=d3d11']});
 const page=await browser.newPage({viewport:{width,height},hasTouch:phone,isMobile:phone});
 const errors=[];
 page.on('console',m=>{const t=m.text();if(m.type()==='error'||/Invalid PixelHunt checkpoint|Exception:|wasm abort/i.test(t)){errors.push(t);console.error(name,t.slice(0,350));}});
 page.on('response',r=>{if(r.status()>=400)errors.push(r.url()+' '+r.status())});
 page.on('pageerror',e=>{errors.push(e.message);console.error(e.message)});
 const wait=ms=>page.waitForTimeout(ms);
 const shot=async n=>{await wait(160);await page.screenshot({path:path.join(out,name+'-'+n+'.png')});};
 const click=async p=>{if(phone)await page.touchscreen.tap(...p);else await page.mouse.click(...p);await wait(130)};
 const game=phone?page:page.frameLocator('iframe');
 const canvas=game.locator('canvas');
 const state=async()=>inspect(await canvas.evaluate((_,k)=>JSON.parse(localStorage.getItem(k)),key));
 async function load(){
  await game.locator('#loader').waitFor({state:'hidden',timeout:90000});await wait(450);
  await require('./enter-game.cjs')(page,game);
  await canvas.evaluate((_,k)=>{if(!localStorage.getItem(k))throw Error('No saved campaign')},key);
 }
 async function until(predicate,timeout=65000){
  const stop=Date.now()+timeout;
  while(Date.now()<stop){let s=await state();if(predicate(s))return s;await wait(150);}
  const s=await state();throw Error('Timed out '+JSON.stringify({level:s.level,n:s.delivered.length,cards:s.cards,trips:s.trips.length}));
 }
 async function reload(){
  const before=await state();await page.reload();await load();const after=await state();
  assert.equal(after.level,before.level);assert.equal(after.collection,before.collection);
  assert.ok(before.delivered.every(id=>after.delivered.includes(id)),'lost an arrival');
  for(const trip of before.trips)assert.ok(after.delivered.includes(trip.target)||after.trips.some(t=>t.target===trip.target),'lost a trip');
  console.log(name,'resumed level',after.level+1,'delivered',after.delivered.length,'in transit',after.trips.length);
 }
 async function solve(level,layout,timeout=230000){
  const start=Date.now();let last=-1;
  while(Date.now()-start<timeout){
   const s=await state();assert.equal(s.level,level);
   if(s.delivered.length===boards[level].join('').length){assert.ok(s.collection&(1<<level));return;}
   assert.ok(s.delivered.length>=last);last=s.delivered.length;
   if(s.cards.filter(c=>c.seat>=0).length<seats[level]){
    const open=available(s),depths=Array(cols[level]).fill(0);
    const candidates=s.cards.filter(c=>c.seat<0).map(c=>({...c,depth:depths[c.lane]++})).filter(c=>c.depth<(level===6?1:4) && open.has(c.pigment)).sort((a,b)=>a.order-b.order);
    if(candidates.length){const c=candidates[0];await click(layout.card(c.lane,c.depth));await wait(220);continue;}
   }
   await wait(360);
  }
  const s=await state();throw Error('No completion '+JSON.stringify([s.level,s.delivered.length,s.cards]));
 }
 try{
  if(phone){
   await page.goto(origin+'/');
   assert.equal(page.url(),new URL('/',origin).href,'the current game should open at the root URL');
  }
  else{
   await page.route('**/campaign-embed',r=>r.fulfill({contentType:'text/html',body:'<!doctype html><style>*{margin:0}iframe{display:block;width:100vw;height:100vh;border:0}</style><iframe src="/?play=campaign"></iframe>'}));
   await page.goto(origin+'/campaign-embed');
  }
  await load();const b=await canvas.boundingBox();let l=geometry(b,0);
  const initial=await state();assert.equal(initial.level,0);assert.equal(initial.collection,0);assert.equal(initial.trips.length,0);
  if(phone)for(let i=0;i<boards.length;i++)assert.ok(geometry(b,i).cardHeight>=44);
  await shot('tutorial');await click(l.card(1,0));await shot('blocked');assert.deepEqual(await state(),initial);
  await click(l.tool(0));await shot('hint-opening');
  if(!phone){await click(l.tool(1));assert.equal((await state()).fast,true);}
  const start=Date.now();
  if(phone)await click(l.card(0,0));else {await canvas.focus();await page.keyboard.press('1');}
  await until(s=>s.trips.some(t=>!t.queued&&!t.carrying));
  if(!phone)await reload();
  await until(s=>s.trips.some(t=>t.carrying));
  if(phone)await reload();
  let live=await state();assert.equal(live.cards.filter(c=>c.seat>=0).length,1,'automatic second move');
  await click(l.tool(0));await shot('hint-live');
  await click(l.card(1,0));await until(s=>s.cards.filter(c=>c.seat>=0).length===2);
  await click(l.card(2,0));await shot('full');
  assert.ok((await state()).cards.some(c=>c.lane===2&&c.seat<0),'full seats consumed a card');
  await solve(0,l);console.log(name,'first picture elapsed ms with test interactions',Date.now()-start);await shot('postcard');
  assert.equal((await state()).unlocked,1);
  await click(l.overlay(96,602));await shot('album');await click(l.overlay(99,211));await shot('detail');
  await click(l.overlay(180,600));await click(l.overlay(180,600));await click(l.overlay(180,539));
  await until(s=>s.level===1);l=geometry(b,1);await shot('daisy');await reload();
  await click(l.tool(2));await shot('album-from-game');await click(l.overlay(180,600));
  if(!phone){
   for(let level=1;level<=4;level++){
    l=geometry(b,level);if(!(await state()).fast)await click(l.tool(1));
    await click(l.tool(0));await shot('level-'+(level+1)+'-hint');
    await solve(level,l);console.log(name,'cleared',level+1);await shot('postcard-'+(level+1));
    await click(l.overlay(180,539));await until(s=>s.level===level+1);
   }
   l=geometry(b,5);await shot('berry');assert.equal((await state()).collection,31);
   await click(l.card(0,0));await until(s=>s.delivered.length>0);await reload();
   await click(l.tool(2));await shot('five-collected');
  }
  assert.deepEqual(errors,[]);console.log(name,'PASS',out);
 }catch(e){await shot('failure').catch(()=>{});throw e;}finally{await browser.close();}
}
const which=process.argv[2];
// Separate channels need separate processes. Finish Chrome before considering Edge.
(async()=>{
 for(const phone of which?[which==='phone']:[false,true])await run(phone);
})().catch(e=>{console.error(e);process.exitCode=1});
