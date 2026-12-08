const fs=require('fs'),path=require('path'),assert=require('assert/strict');
const {chromium}=require(process.env.PLAYWRIGHT_PATH||'playwright');
const [tag='after',mode='cycle',reps='3']=process.argv.slice(2);
const out=path.resolve(__dirname,'../../Builds/Visual',tag);
fs.mkdirSync(out,{recursive:true});
const origin=process.env.PIXELHUNT_ORIGIN||'http://127.0.0.1:8523';
const key='pixelhunt.progress.v1',seed=require('./visual-berry.json');
const save=(name,data)=>fs.writeFileSync(path.join(out,name+'.json'),JSON.stringify(data,null,2));
async function run(browser,width,berry,fast,trial){
 const height=width===390?740:510,phone=width===390,errors=[];
 const p=await browser.newPage({viewport:{width,height},hasTouch:phone,isMobile:phone,deviceScaleFactor:1});
 const prefix=(berry?'berry':'heart')+'-'+width+'-'+(fast?2:1)+'x';
 p.on('pageerror',e=>errors.push(String(e)));
 p.on('console',m=>{if(m.type()==='error'||/Invalid PixelHunt checkpoint|Exception:|shader.*unsupported/i.test(m.text()))errors.push(m.text())});
 await p.addInitScript(({key,seed,perf,cycle})=>{
  if(seed&&!localStorage.getItem(key))localStorage.setItem(key,JSON.stringify(seed));
  window.frames=[];window.readyAt=0;window.historyFrames=[];
  new MutationObserver(()=>{if(!window.readyAt&&document.querySelector('#loader')?.hidden)window.readyAt=performance.now()}).observe(document,{subtree:true,attributes:true,childList:true});
  // Count browser animation intervals containing a WebGL clear, not idle rAF callbacks.
  if(perf){
   let drew=false;for(const method of ['clear','clearBufferfv']){
    const gl=WebGL2RenderingContext.prototype,original=gl[method];
    gl[method]=function(...args){drew=true;return original.apply(this,args)};
   }
   function tick(t){if(drew)window.frames.push(t);drew=false;requestAnimationFrame(tick)}
   requestAnimationFrame(tick);
  }
  // Read the real canvas after Unity's animation callback. Used only for phase
  // captures, never for timing. No changes to the game clock or checkpoint.
  if(cycle){
   const getContext=HTMLCanvasElement.prototype.getContext;
   HTMLCanvasElement.prototype.getContext=function(type,opts,...args){
    return getContext.call(this,type,/^webgl/.test(type)?{...opts,preserveDrawingBuffer:true}:opts,...args);
   };
   const raf=requestAnimationFrame.bind(window);window.shots={};let first=-1,grabAt=0,started=0;
   window.requestAnimationFrame=fn=>raf(t=>{
    fn(t);
    const canvas=document.querySelector('canvas'),raw=localStorage.getItem(key);
    if(!canvas||!raw||window.shots.delivery)return;
    const s=JSON.parse(raw);if(first<0&&s.trips.length){first=s.trips[0].target;started=t;}
    if(first<0)return;
    const trip=s.trips.find(v=>v.target===first);
    let phase;
    if(s.delivered.includes(first))phase='delivery';
    else if(trip?.carrying){
     if(!grabAt)grabAt=t;
     phase=t-grabAt>310/(s.fast?2:1)?'carry':t-grabAt>95/(s.fast?2:1)?'lift':'pickup';
    }else if(t-started>350/(s.fast?2:1))phase='walk';
    else if(t-started>35)phase='press';
    if(phase&&!window.shots[phase])window.shots[phase]={png:canvas.toDataURL(),ms:t-started,target:first,carrying:!!trip?.carrying,delivered:s.delivered.length};
   });
  }
 },{key,seed:berry?seed:null,perf:mode==='bench',cycle:mode==='cycle'});
 const wait=ms=>p.waitForTimeout(ms),read=()=>p.evaluate(k=>JSON.parse(localStorage.getItem(k)),key);
 const ready=async()=>{await p.locator('#loader').waitFor({state:'hidden',timeout:90000});await wait(400);await require('./enter-game.cjs')(p)};
 const shot=id=>p.screenshot({path:path.join(out,prefix+'-'+id+'.png')});
 try{
  await p.goto(origin+'/?'+(process.env.PIXELHUNT_VIEW||'play=visual'));await ready();
  const b=await p.locator('canvas').boundingBox(),s=Math.min(b.width/358,b.height/692),cx=b.x+b.width/2,bottom=b.y+b.height;
  const col=Math.min(b.width/s-8,692*.525);
  const tap=async(x,y)=>phone?p.touchscreen.tap(x,y):p.mouse.click(x,y);
  const tool=i=>tap(cx+(i-1.5)*col*s/4,bottom-29*s);
  const card=()=>tap(cx-111*s,bottom-86.5*s);
  if(mode==='bench'){
   if(!berry)await card();
   await wait(3300);
   const initial=await read();
   const start=await p.evaluate(()=>performance.now());await wait(8000);
   const v=await p.evaluate(t=>{
    const gl=document.querySelector('canvas').getContext('webgl2'),ext=gl.getExtension('WEBGL_debug_renderer_info');
    return {load:window.readyAt,frames:window.frames.filter(f=>f>=t),gpu:ext&&gl.getParameter(ext.UNMASKED_RENDERER_WEBGL)};
   },start);
   const end=await read(),frames=v.frames,dt=frames.slice(1).map((t,i)=>t-frames[i]).sort((a,b)=>a-b);
   assert.ok(dt.length>10&&v.load>0&&end.delivered.length>initial.delivered.length);
   const result={trial,browser:browser.version(),gpu:v.gpu,load:v.load,fps:1000*dt.length/(frames.at(-1)-frames[0]),p95:dt[Math.floor(.95*dt.length)],over33:dt.filter(d=>d>33.5).length,workers:[initial.trips.length,end.trips.length],delivered:[initial.delivered.length,end.delivered.length],frames:dt.length};
   console.log(prefix,result);save(prefix+'-bench-'+trial,result);
  }else if(berry){
   await tool(0);await wait(300);
   // The exposed edge can change while Chromium encodes a screenshot. Only
   // compare a frame to a checkpoint when its missing cells stayed identical.
   const empty=s=>[...s.delivered,...s.trips.filter(t=>t.carrying).map(t=>t.target)].sort().join(',');
   let a,stable=false;
   for(let i=0;i<12&&!stable;i++){
    const before=await read();await shot('hint');a=await read();stable=empty(before)===empty(a);
   }
   assert.ok(stable,'No stable edge during the hint capture');
   assert.equal(a.level,5);assert.ok(a.cards.filter(c=>c.seat>=0).length===4);
   await wait(2550);await shot('busy');const live=await read();assert.ok(live.trips.length>=16);
   if(tag!=='before'){
    const x=cx,y=b.y+height*.26;
    if(phone){
     const cdp=await p.context().newCDPSession(p);
     await cdp.send('Input.dispatchTouchEvent',{type:'touchStart',touchPoints:[{x,y}]});
     await wait(250);await shot('lens');
     await cdp.send('Input.dispatchTouchEvent',{type:'touchEnd',touchPoints:[]});
    }else{
     await p.mouse.move(x,y);await p.mouse.down();await wait(250);await shot('lens');await p.mouse.up();
    }
    await wait(100);await shot('released');
   }
   await p.reload();await ready();const recovered=await read();
   assert.ok(live.delivered.every(id=>recovered.delivered.includes(id)));
   assert.ok(live.trips.every(t=>recovered.delivered.includes(t.target)||recovered.trips.some(v=>v.target===t.target)));
   await shot('reload');save(prefix+'-state',{hint:a,busy:live,recovered});
  }else{
   if(fast){await tool(1);await wait(160)}
   await shot('board');await card();
   await p.waitForFunction(k=>JSON.parse(localStorage.getItem(k)).delivered.length>0,key,{timeout:15000});
   await wait(80);await shot('arrived');
   const shots=await p.evaluate(()=>window.shots);
   for(const [id,data] of Object.entries(shots)){
    fs.writeFileSync(path.join(out,prefix+'-'+id+'.png'),Buffer.from(data.png.split(',')[1],'base64'));delete data.png;
   }
   save(prefix+'-cycle',shots);console.log(prefix,shots);
   assert.ok(shots.walk&&shots.pickup?.carrying&&shots.carry?.carrying&&shots.delivery?.delivered===1);
   await tool(0);await wait(220);await shot('live-hint');
   await p.waitForFunction(k=>JSON.parse(localStorage.getItem(k)).trips.some(t=>t.carrying&&t.path.length>2),key,{timeout:30000});
   const live=await read();await p.reload();await ready();const after=await read();
   assert.ok(live.trips.every(t=>after.delivered.includes(t.target)||after.trips.some(v=>v.target===t.target)));
   await shot('restore');
  }
  assert.deepEqual(errors,[]);
 }finally{await p.close()}
}
(async()=>{
 const browser=await chromium.launch({channel:'chrome',args:['--enable-gpu','--use-angle=d3d11','--disable-background-timer-throttling']});
 try{
  if(mode==='bench')for(let i=1;i<=Number(reps);i++)for(const [w,b] of [[390,false],[390,true],[907,true]])await run(browser,w,b,false,i);
  else if(mode==='berry')for(const w of [390,907])await run(browser,w,true,false);
  else for(const fast of [false,true])await run(browser,390,false,fast);
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
