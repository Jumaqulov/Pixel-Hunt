'use strict';
const fs=require('node:fs'),path=require('node:path'),assert=require('node:assert/strict'),crypto=require('node:crypto');
const src=n=>fs.readFileSync(path.resolve(__dirname,'../../Unity3D/Assets/Burrow',n+'.cs'),'utf8');
const palette=src('BerryPicture').match(/Symbols\s*=\s*"([A-Z]+)"/)[1],deck=src('BerryDeck');
const block=name=>deck.match(new RegExp('\\b'+name+'\\s*=\\s*\\{([^}]+)'))[1];
const levels=Array.from(src('LevelCatalog').matchAll(/new LevelInfo\("([^"]+)", BerryDeck\.(Rows\d+), (\d+), (\d+), BerryDeck\.(Deal\d+)\)/g),
 ([,name,rows,seats,cols,deal])=>{
  const picture=Array.from(block(rows).matchAll(/"([A-Z.]+)"/g),m=>m[1]);
  const cells=[...picture.join('')].map(c=>c==='.'?-1:palette.indexOf(c));
  const ids=cells.flatMap((c,i)=>c>=0?[i]:[]);
  const cards=Array.from(block(deal).matchAll(/\((\d+), '([A-Z])', (\d+), (\d+)\)/g),
   ([,lane,c,size,order])=>({lane:+lane,pigment:palette.indexOf(c),size:+size,order:+order,seat:-1}));
  assert.equal(+seats,5);assert.equal(cards.reduce((n,c)=>n+c.size,0),ids.length);
  return {name,cols:+cols,width:picture[0].length,cells,ids,cards};
 });
assert.equal(levels.length,40);assert.equal(palette.length,16);
const K={game:'pixelhunt.progress.v3',old:'pixelhunt.progress.v1',prefs:'pixelhunt.settings.v1',lang:'pixelhunt.language.v1',energy:'pixelhunt.energy.v1'};
const prefs={version:2,fast:true,reducedMotion:false,music:2,effects:3};
const {levels:oldDeals,boardHashes}=require('./v3-2.2.4-deals.json');
const origin=process.env.PIXELHUNT_ORIGIN||'http://127.0.0.1:8523';
const sizes={320:568,390:740,907:510};
const root=process.env.PIXELHUNT_TEST_OUTPUT||fs.mkdtempSync(path.join(require('os').tmpdir(),'pixelhunt-'));
const folder=name=>{const dir=path.join(root,name);fs.mkdirSync(dir,{recursive:true});return dir};
function fresh(level){
 return {version:3,level,unlocked:level,collection:2**level-1,preferred:-1,turn:0,fast:true,tutorialDone:true,nextLaunch:0,
  delivered:[],cards:structuredClone(levels[level].cards),trips:[]};
}
function last(level){
 const s=fresh(level),l=levels[level],card=s.cards.reduce((a,b)=>a.order>b.order?a:b);
 const target=l.ids.find(i=>l.cells[i]===card.pigment);
 return {...s,delivered:l.ids.filter(i=>i!==target),cards:[{...card,size:1}]};
}
function previousDeal(level){
 const state=fresh(level);
 state.cards=oldDeals[level].map(([lane,pigment,size,order])=>({lane,pigment,size,order,seat:-1}));
 return state;
}
function validatePreviousDeals(){
 const inventory=cards=>cards.map(({order,pigment,size})=>[order,pigment,size]).sort((a,b)=>a[0]-b[0]);
 for(const i of Object.keys(oldDeals).map(Number).sort((a,b)=>a-b)){
  const old=inspect(previousDeal(i),true).cards;
  assert.deepEqual(inventory(levels[i].cards),inventory(old),`${levels[i].name} v3 card identities`);
  assert.equal(crypto.createHash('sha256').update(JSON.stringify(levels[i].cells)).digest('hex'),boardHashes[i],
   `${levels[i].name} v3 pixel identities`);
 }
}
function inspect(s,previous=false){
 assert.equal(s.version,3);
 const l=levels[s.level],seen=new Set(),occupied=new Map(),balance=Array(palette.length).fill(0);
 assert.ok(s.level<=s.unlocked&&s.unlocked<levels.length);
 for(const mask of [s.collection,s.failedMask??0])
  assert.ok(Number.isSafeInteger(mask)&&mask>=0&&mask<2**levels.length);
 const stars=s.stars??0,starsHigh=s.starsHigh??0;
 assert.ok(Number.isSafeInteger(stars)&&stars>=0&&stars<2**52);
 assert.ok(Number.isInteger(starsHigh)&&starsHigh>=0&&starsHigh<2**28);
 const bonus=s.bonusSeatMask??0;
 assert.ok(Number.isInteger(bonus)&&bonus>=0&&bonus<=(s.level>=10?3:0));
 const openSeat=seat=>seat>=0&&(seat<5||(seat<7&&!!(bonus&(1<<(seat-5)))));
 for(const i of l.ids)balance[l.cells[i]]++;
 for(const i of s.delivered){assert.ok(l.cells[i]>=0&&!seen.has(i));seen.add(i);balance[l.cells[i]]--}
 const originals=new Map(l.cards.map(card=>[card.order,card])),cards=new Map(),dispatched=new Map();
 for(const c of s.cards){
  const original=originals.get(c.order);
  const lane=previous?oldDeals[s.level].find(box=>box[3]===c.order)?.[0]:original?.lane;
  assert.ok(original&&!cards.has(c.order)&&c.lane===lane&&c.pigment===original.pigment&&c.size>0&&c.size<=original.size);
  cards.set(c.order,c);balance[c.pigment]-=c.size;
  if(c.seat>=0){assert.ok(openSeat(c.seat)&&!occupied.has(c.seat));occupied.set(c.seat,{...c})}
 }
 for(const t of s.trips){
  const pigment=l.cells[t.target];
  assert.ok(openSeat(t.seat)&&pigment>=0&&!seen.has(t.target)&&!(t.queued&&t.carrying));
  if(s.countAtDeparture&&!t.queued){
   const original=originals.get(t.order),remaining=cards.get(t.order),prior=dispatched.get(t.order);
   const launched=(prior?.launched??0)+1;
   assert.ok(original?.pigment===pigment&&(!remaining||remaining.seat===t.seat)&&(!prior||prior.seat===t.seat));
   assert.ok(launched+(remaining?.size??0)<=original.size);
   dispatched.set(t.order,{seat:t.seat,launched});balance[pigment]--;
  }else{
   const c=occupied.get(t.seat);
   assert.ok(c&&c.size>0&&c.pigment===pigment&&(!s.countAtDeparture||c.order===t.order));
   c.size--;
  }
  seen.add(t.target);
 }
 assert.ok(balance.every(n=>n===0),'colour inventory');
 return s;
}
function geometry(w,h){
 const s=Math.min(w/358,h/692),col=Math.min(w/s-8,692*.525);
 const fit=(W,H,x,y,k=Math.min(w/W,h/H),cy=h/2)=>[w/2+(x-W/2)*k,cy+(y-H/2)*k];
 const home=(x,y)=>fit(360,620,x,y,Math.min(w/360,(h-74*s)/620),(h-74*s)/2);
 return {home,play:home(180,506),gear:home(330,32),panel:(x,y)=>fit(360,500,x,y),album:(x,y)=>fit(360,680,x,y),
  restart:yes=>[w/2,h/2+s*(yes?68:4)],loss:[w/2,h/2+18*s],pause:[w/2+(30-col/2)*s,28*s],
  tool:i=>[w/2+(i-1.5)*col*s/4,h-36*s],seat:i=>[w/2+(i-2)*50*s,h-257*s],
  bonusSeat:side=>[w/2+(side===0?-3:3)*Math.min(46,(col-44)/7)*s,h-257*s],
  card:(level,i,row=0)=>{const n=levels[level].cols,dx=n===3?Math.min(68,(col-38)/n):Math.min(62,(col-16)/n);
   return [w/2+(i+.5-n/2)*dx*s,h-(193-52*row)*s]}};
}
async function play(browser,name,w,options,fn){
 const h=sizes[w],touch=w<h,dir=folder(name+'-'+w),g=geometry(w,h),errors=[];
 const p=await browser.newPage({viewport:{width:w,height:h},hasTouch:touch,isMobile:touch,locale:options.locale||'en-US',deviceScaleFactor:1});
 p.on('pageerror',e=>errors.push(e.message));
 p.on('console',m=>{
  if(options.invalidFixture && m.type()==='warning' && m.text().includes('Invalid PixelHunt checkpoint'))return;
  if(m.type()==='error'||/Invalid PixelHunt checkpoint|Exception:|wasm abort/i.test(m.text()))errors.push(m.text().slice(0,280));
 });
 const wait=n=>p.waitForTimeout(n),key=async k=>{await p.keyboard.press(k,{delay:55});await wait(160)};
 const tap=async ([x,y],ms=170)=>{if(touch)await p.touchscreen.tap(x,y);else await p.mouse.click(x,y);await wait(ms)};
 const shot=n=>p.screenshot({path:path.join(dir,n+'.png')});
 const write=(n,v)=>fs.writeFileSync(path.join(dir,n+'.json'),JSON.stringify(v,null,2));
 const raw=k=>p.evaluate(k=>localStorage.getItem(k),k);
 const read=async(k=K.game)=>JSON.parse(await raw(k));
 const ready=async()=>{await p.locator('#loader').waitFor({state:'hidden',timeout:85000});await wait(460)};
 const reload=async()=>{await p.reload();await ready()};
 const until=async(pred,timeout=18000)=>{
  const stop=Date.now()+timeout;let s;
  do{s=await read();if(s&&pred(s))return s;await wait(80)}while(Date.now()<stop);
  throw Error('State timeout '+String(pred)+' '+JSON.stringify([s?.level,s?.delivered.length,s?.cards,s?.trips.length]));
 };
 try{
  await p.route('https://sdk.crazygames.com/**',route=>route.fulfill({contentType:'application/javascript',body:''}));
  if(options.seed)await p.addInitScript(seed=>{
   if(sessionStorage.getItem('fixture'))return;
   for(const [k,v] of Object.entries(seed))localStorage.setItem(k,typeof v==='string'?v:JSON.stringify(v));
   window.beforeUnity=Object.fromEntries(Object.keys(seed).map(k=>[k,localStorage.getItem(k)]));
   sessionStorage.setItem('fixture','1');
  },options.seed);
  if(options.init)await options.init(p);
  await p.goto(origin+'/'+(options.query||''));
  if(!options.blocked)await ready();
  await fn({p,w,h,touch,g,dir,write,wait,key,tap,shot,raw,read,ready,reload,until});
  assert.deepEqual(errors,[]);console.log(name,w,h,'PASS');
 }catch(e){await shot('failure').catch(()=>{});write('errors',errors);throw e}
 finally{await p.context().close()}
}
function entry(mod,run){
 mod.exports=run;
 if(require.main===mod)require('./test-browser.cjs').withChrome(b=>run(b,...process.argv.slice(2))).catch(e=>{console.error(e);process.exitCode=1});
}
module.exports={assert,fs,path,levels,palette,K,prefs,sizes,root,folder,fresh,previousDeal,validatePreviousDeals,last,inspect,play,entry};
