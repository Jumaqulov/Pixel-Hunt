// Compare both releases with one real Berry checkpoint and identical controls.
const fs=require('node:fs'),path=require('node:path'),assert=require('node:assert/strict');
const {launchBrowser}=require('./test-browser.cjs');
const seed=require('./visual-berry.json'),enter=require('./enter-game.cjs');
const key='pixelhunt.progress.v1',root=path.resolve(__dirname,'../../Builds/Glade');
const current=process.env.PIXELHUNT_ORIGIN||'http://127.0.0.1:8523/';
const old=process.env.PIXELHUNT_OLD_ORIGIN||'http://127.0.0.1:8531/';
const mode=process.argv[2]||'after';
async function run(browser,tag,w,h,lang,berry,trial=0){
 const dir=path.join(root,tag),touch=w<h,errors=[],id=(berry?'berry':'heart')+'-'+w+'-'+lang;
 fs.mkdirSync(dir,{recursive:true});
 const p=await browser.newPage({viewport:{width:w,height:h},locale:lang,hasTouch:touch,isMobile:touch,deviceScaleFactor:1});
 p.on('pageerror',e=>errors.push(e.message));
 p.on('console',m=>{if(m.type()==='error'||/Exception:|Invalid PixelHunt|missing from font/i.test(m.text()))errors.push(m.text())});
 await p.addInitScript(({key,seed,bench})=>{
  if(seed)localStorage.setItem(key,JSON.stringify(seed));
  if(!bench){
   if(!seed)return;
   // Save the rendered frame and its checkpoint together, before WebGL swaps
   // buffers. Never enable readback in the frame-rate trials.
   const raf=window.requestAnimationFrame.bind(window);
   window.requestAnimationFrame=fn=>raf(t=>{
    fn(t);
    if(window.busy)return;
    const state=JSON.parse(localStorage.getItem(key));
    if(state.delivered.length<23)return;
    const canvas=document.querySelector('canvas'),copy=document.createElement('canvas');
    copy.width=canvas.width;copy.height=canvas.height;
    const ctx=copy.getContext('2d');ctx.drawImage(canvas,0,0);
    if(ctx.getImageData(2,2,1,1).data[0]<10)return;
    window.busy={state,png:copy.toDataURL()};
   });
   return;
  }
  let drew=false;window.times=[];
  for(const name of ['clear','clearBufferfv']){
   const gl=WebGL2RenderingContext.prototype,fn=gl[name];
   gl[name]=function(...args){drew=true;return fn.apply(this,args)};
  }
  requestAnimationFrame(function tick(t){if(drew)times.push(t);drew=false;requestAnimationFrame(tick)});
 },{key,seed:berry?seed:null,bench:!!trial});
 const wait=t=>p.waitForTimeout(t),read=()=>p.evaluate(k=>JSON.parse(localStorage.getItem(k)),key);
 const shot=tag=>p.screenshot({path:path.join(dir,id+tag+'.png')});
 const tap=(x,y)=>touch?p.touchscreen.tap(x,y):p.mouse.click(x,y);
 const save=(name,data)=>fs.writeFileSync(path.join(dir,name+'.json'),JSON.stringify(data,null,2));
 try{
  await p.goto(tag==='before'?old:current);await p.locator('#loader').waitFor({state:'hidden',timeout:90000});await wait(420);
  assert.equal(await p.locator('html').getAttribute('lang'),lang);
  await enter(p);await wait(200);
  if(trial){
   await wait(3000);const a=await read(),start=await p.evaluate(()=>performance.now());await wait(8000);
   const {times,gpu}=await p.evaluate(start=>{
    const gl=document.querySelector('canvas').getContext('webgl2'),ext=gl.getExtension('WEBGL_debug_renderer_info');
    return {times:window.times.filter(t=>t>=start),gpu:ext&&gl.getParameter(ext.UNMASKED_RENDERER_WEBGL)};
   },start);
   const b=await read(),dt=times.slice(1).map((t,i)=>t-times[i]).sort((a,b)=>a-b);
   assert.ok(dt.length>20&&b.delivered.length>a.delivered.length);
   const stats={trial,browser:browser.version(),gpu,fps:1000*dt.length/(times.at(-1)-times[0]),p95ms:dt[Math.floor(.95*dt.length)],
    frames:dt.length+1,workers:[a.trips.length,b.trips.length],delivered:[a.delivered.length,b.delivered.length]};
   save('fps-'+trial,stats);console.log(tag,stats);
  }else if(berry){
   await p.waitForFunction(()=>!!window.busy,null,{timeout:30000});
   const {state:a,png}=await p.evaluate(()=>window.busy);
   fs.writeFileSync(path.join(dir,id+'.png'),Buffer.from(png.split(',')[1],'base64'));
   assert.equal(a.level,5);assert.ok(a.trips.some(t=>t.carrying));
   const stats={delivered:a.delivered.length,workers:a.trips.length,loaded:a.trips.filter(t=>t.carrying).length};
   save(id,stats);console.log(tag,id,stats);
   const s=Math.min(w/358,h/692),col=Math.min(w/s-8,692*.525);
   await tap(w/2-1.5*col*s/4,h-29*s);await wait(230);await shot('-hint');
  }else{
   await shot('');await p.keyboard.press('1',{delay:80});
   await p.waitForFunction(k=>JSON.parse(localStorage.getItem(k)).trips.some(t=>t.carrying),key,{timeout:20000});
   await wait(280);await shot('-carry');console.log(tag,id);
  }
  assert.deepEqual(errors,[]);
 }finally{await p.context().close()}
}
(async()=>{
 const browser=await launchBrowser({channel:'chrome',args:['--enable-gpu','--use-angle=d3d11','--disable-background-timer-throttling']});
 try{
  if(mode==='bench'){
   for(let i=1;i<=3;i++)for(const tag of i%2?['before','after']:['after','before'])await run(browser,tag,390,740,'uz',true,i);
  }else{
   const sizes=mode==='before'||process.argv[3]==='quick'?[[390,740]]:[[390,740],[320,568],[907,510]];
   for(const [w,h] of sizes)for(const lang of sizes.length===1?['uz']:['uz','en','ru'])
    for(const berry of [false,true])await run(browser,mode,w,h,lang,berry);
  }
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
