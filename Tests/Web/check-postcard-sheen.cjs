// Observe real Unity frames before WebGL discards its back buffer. No game clock
// overrides. The first win and replay use the full board. Later cases start at 48.
const {withChrome}=require('./test-browser.cjs');
const fs=require('node:fs'),path=require('node:path'),assert=require('node:assert/strict');
const origin=process.env.PIXELHUNT_ORIGIN||'http://127.0.0.1:8523/';
const root=process.env.PIXELHUNT_TEST_OUTPUT||fs.mkdtempSync(path.join(require('os').tmpdir(),'postcard-'));
const save='pixelhunt.progress.v1',prefs='pixelhunt.settings.v1';

function recorder(key){
 const raf=window.requestAnimationFrame.bind(window);
 const copy=document.createElement('canvas'),ctx=copy.getContext('2d',{willReadFrequently:true});
 let prev=-1;
 window.arm=onWin=>window.recording={onWin,zero:onWin?null:performance.now(),frames:[],up:null};
 addEventListener('pointerup',()=>{
  const r=window.recording;
  if(r?.zero!=null&&r.up==null)r.up=performance.now()-r.zero;
 },true);
 window.requestAnimationFrame=fn=>raf(t=>{
  fn(t);
  const r=window.recording;
  if(!r||prev===t)return;
  const state=JSON.parse(localStorage.getItem(key)),n=state?.delivered.length;
  if(r.onWin&&n<48)return;
  const canvas=document.querySelector('canvas');
  if(!canvas?.width)return;
  if(copy.width!==canvas.width||copy.height!==canvas.height){
   copy.width=canvas.width;copy.height=canvas.height;
  }
  ctx.clearRect(0,0,copy.width,copy.height);
  ctx.drawImage(canvas,0,0);
  if(ctx.getImageData(2,2,1,1).data[0]<10)return;
  prev=t;
  const now=performance.now();
  if(r.zero==null&&n===49&&state.collection===1)r.zero=now;
  if(r.zero!=null&&now-r.zero>1100)return;
  r.frames.push({now,n,loaded:state?.trips.some(v=>v.carrying),png:copy.toDataURL()});
  if(r.zero==null&&r.frames.length>20)r.frames.shift();
 });
}

async function test(browser,w,h){
 const touch=w<h,dir=path.join(root,String(w)),errors=[];
 fs.mkdirSync(dir,{recursive:true});
 const p=await browser.newPage({viewport:{width:w,height:h},locale:'uz-UZ',hasTouch:touch,isMobile:touch,deviceScaleFactor:1});
 p.on('pageerror',e=>errors.push(e.message));
 p.on('console',m=>{if(m.type()==='error'||/Exception:|Invalid PixelHunt/.test(m.text()))errors.push(m.text())});
 await p.addInitScript(recorder,save);
 const wait=ms=>p.waitForTimeout(ms),read=(k=save)=>p.evaluate(k=>JSON.parse(localStorage.getItem(k)),k);
 const ready=async()=>{await p.locator('#loader').waitFor({state:'hidden',timeout:90000});await wait(400)};
 const tap=async([x,y],delay=180)=>{if(touch)await p.touchscreen.tap(x,y);else await p.mouse.click(x,y);await wait(delay)};
 const fit=(W,H,x,y)=>[w/2+(x-W/2)*Math.min(w/W,h/H),h/2+(y-H/2)*Math.min(w/W,h/H)];
 const card=(x,y)=>fit(360,680,x,y),panel=(x,y)=>fit(360,460,x,y);
 const home=i=>touch?fit(360,620,...[[180,458],[101,541],[259,541]][i]):fit(780,460,...[[579,273],[500,355],[658,355]][i]);
 const arm=(win=true)=>p.evaluate(win=>{window.arm(win)},win);
 const waitWin=()=>p.waitForFunction(()=>window.recording?.zero!=null&&performance.now()-window.recording.zero>95,null,{timeout:90000});
 const shot=name=>p.screenshot({path:path.join(dir,name+'.png')});
 async function dump(name){
  const data=await p.evaluate(()=>{const r=window.recording;window.recording=null;return r});
  assert.ok(data.frames.length>=4,name+' too few frames');
  const list=data.frames.map(({now,n,loaded,png},i)=>{
   const file=name+'-'+String(i).padStart(3,'0')+'.png';
   fs.writeFileSync(path.join(dir,file),Buffer.from(png.split(',')[1],'base64'));
   return {ms:Math.round(now-data.zero),n,loaded,file};
  });
  fs.writeFileSync(path.join(dir,name+'.json'),JSON.stringify({up:data.up,frames:list},null,2));
  console.log(w,name,list.length,'frames',data.up==null?'':'release '+Math.round(data.up)+' ms');
  return data.up;
 }
 async function full(){
  assert.equal((await read()).delivered.length,0);
  await arm();
  await p.keyboard.press('1',{delay:80});
  // Wait for the first card to empty so both inner colors have a free slot.
  await p.waitForFunction(k=>JSON.parse(localStorage.getItem(k)).delivered.length===31,save,{timeout:90000});
  await p.keyboard.press('2',{delay:80});await wait(220);await p.keyboard.press('3',{delay:80});
  await waitWin();
 }
 async function lastBead(){
  const v={version:2,level:0,unlocked:1,collection:1,preferred:-1,turn:0,fast:true,tutorialDone:true,nextLaunch:0,
   trips:[],delivered:Array.from({length:48},(_,i)=>i),cards:[{lane:0,seat:-1,order:0,pigment:9,size:1}]};
  // Install on the new document, after the outgoing player's final save.
  await p.evaluate(v=>sessionStorage.setItem('seed',JSON.stringify(v)),v);
  await p.reload();await ready();await tap(home(0));
  assert.equal((await read()).delivered.length,48);
  await arm();await p.keyboard.press('1',{delay:80});await waitWin();
 }
 try{
  await p.addInitScript(k=>{
   const seed=sessionStorage.getItem('seed');
   if(seed){localStorage.setItem(k,seed);sessionStorage.removeItem('seed')}
  },save);
  await p.goto(origin);await ready();await tap(home(2));await tap(panel(276,125));await tap(panel(180,380));
  assert.equal((await read(prefs)).fast,true);
  await tap(home(0));await full();await wait(1100);await dump('win');
  assert.equal((await read()).delivered.length,49);await shot('settled');
  await tap(card(264,602));await full();await tap(card(96,602));await wait(400);
  const albumUp=await dump('replay');assert.ok(albumUp>0&&albumUp<320);
  await shot('album');await arm(false);await tap(card(99,170));await wait(450);await dump('detail');
  await tap(card(180,600));await arm(false);await tap(card(180,600));await wait(450);await dump('back');
  await p.reload();await ready();assert.equal((await read()).delivered.length,49);
  await tap(home(1));await arm(false);await tap(card(99,170));await wait(450);await dump('reload');
  await lastBead();await tap(card(180,539));await wait(400);
  const nextUp=await dump('next');assert.ok(nextUp>0&&nextUp<320);assert.equal((await read()).level,1);
  await shot('next-board');
  await p.reload();await ready();await tap(home(2));await tap(panel(180,290));
  assert.equal((await read(prefs)).reducedMotion,true);await shot('reduced-settings');await tap(panel(180,380));
  await lastBead();await wait(1000);await dump('reduced');await shot('reduced-result');
  assert.deepEqual(errors,[]);console.log(w,h,'controls PASS',dir);
 }catch(e){await shot('failure');console.error(errors,await read());throw e}
 finally{await p.context().close()}
}
async function suite(browser,width){
 console.log(root);
 for(const [w,h] of [[390,740],[907,510]])
  if(!width||+width===w)await test(browser,w,h);
}
module.exports=suite;
if(require.main===module)withChrome(browser=>suite(browser,...process.argv.slice(2)))
 .catch(e=>{console.error(e);process.exitCode=1});
