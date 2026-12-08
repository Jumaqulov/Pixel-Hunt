// Record the real WebGL canvas, including the original timings and rendered UI.
const {chromium}=require(process.env.PLAYWRIGHT_PATH||'playwright');
const fs=require('fs'),path=require('path'),assert=require('assert/strict');
const tag=process.argv[2]||'after',out=path.resolve(__dirname,'../../Builds/Visual',tag);
const origin=process.env.PIXELHUNT_ORIGIN||'http://127.0.0.1:8523',key='pixelhunt.progress.v1';
(async()=>{
 const browser=await chromium.launch({channel:'chrome',args:['--enable-gpu','--use-angle=d3d11']});
 try{
 for(const speed of [1,2]){
  const p=await browser.newPage({viewport:{width:390,height:740},deviceScaleFactor:1,hasTouch:true,isMobile:true});
  const wait=t=>p.waitForTimeout(t),shot=id=>p.screenshot({path:path.join(out,'heart-'+speed+'x-'+id+'.png')});
  const ready=async()=>{await p.locator('#loader').waitFor({state:'hidden',timeout:90000});await wait(180);await require('./enter-game.cjs')(p)};
  await p.goto(origin+'/?play=record');await ready();
  if(speed===2){await p.touchscreen.tap(145,710);await wait(200)}
  await p.evaluate(()=>{
    const canvas=document.querySelector('canvas'),stream=canvas.captureStream(60);
    const type=['video/mp4;codecs=avc1.42001f','video/webm;codecs=vp9'].find(MediaRecorder.isTypeSupported);
    const r=new MediaRecorder(stream,{mimeType:type,videoBitsPerSecond:4000000}),chunks=[];
    r.ondataavailable=e=>chunks.push(e.data);
    window.finish=()=>new Promise(resolve=>{r.onstop=()=>{
      const reader=new FileReader();reader.onload=()=>resolve([type,reader.result.split(',')[1]]);
      reader.readAsDataURL(new Blob(chunks,{type}));stream.getTracks().forEach(t=>t.stop());
    };r.stop()});r.start();
  });
  await wait(520);await p.mouse.move(77,647);await p.mouse.down();await wait(135);await shot('held');await p.mouse.up();
  await wait(6900/speed);await shot('moving');
  const [type,bytes]=await p.evaluate(()=>window.finish()),ext=type.includes('mp4')?'mp4':'webm';
  const data=Buffer.from(bytes,'base64');assert.ok(data.length>10000);
  fs.writeFileSync(path.join(out,'heart-'+speed+'x.'+ext),data);
  const state=()=>p.evaluate(k=>JSON.parse(localStorage.getItem(k)),key);
  assert.ok((await state()).delivered.length>0);assert.equal((await state()).fast,speed===2);
  // Reload with a long return in progress. Match the very same target after reload.
  await p.waitForFunction(k=>JSON.parse(localStorage.getItem(k)).trips.some(t=>t.carrying&&t.path.length>=4),key,{timeout:40000});
  const before=await state();await p.reload();await ready();const after=await state();
  const resumed=before.trips.filter(t=>t.carrying&&after.trips.some(a=>a.carrying&&a.target===t.target&&a.seat===t.seat));
  assert.ok(resumed.length>0);await shot('loaded-reload');
  console.log(speed,type,data.length,'restored cargo',resumed.map(t=>t.target));
  await p.close();
 }
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
