// Record a short silent demonstration directly from the release canvas.
const {chromium}=require(process.env.PLAYWRIGHT_PATH||'playwright');
const fs=require('fs'),path=require('path'),assert=require('assert/strict');
const out=process.env.PIXELHUNT_BUTTON_OUTPUT||require('os').tmpdir();
(async()=>{
 const browser=await chromium.launch({channel:'chrome',args:['--enable-gpu','--use-angle=d3d11']});
 try{
  const p=await browser.newPage({viewport:{width:390,height:740},hasTouch:true,isMobile:true});
  const cdp=await p.context().newCDPSession(p),wait=n=>p.waitForTimeout(n);
  const touch=(type,x,y)=>cdp.send('Input.dispatchTouchEvent',{type,touchPoints:type==='touchEnd'?[]:[{x,y}]});
  const press=async(x,y)=>{await touch('touchStart',x,y);await wait(440);await touch('touchEnd');await wait(580)};
  await p.goto((process.env.PIXELHUNT_ORIGIN||'http://127.0.0.1:8523')+'/?play=buttons');
  await p.locator('#loader').waitFor({state:'hidden',timeout:90000});await wait(550);
  await p.evaluate(()=>{
   const stream=document.querySelector('canvas').captureStream(30);
   const mimeType='video/mp4;codecs=avc1.42001f';
   const recorder=new MediaRecorder(stream,{mimeType,videoBitsPerSecond:2500000}),parts=[];
   recorder.ondataavailable=e=>parts.push(e.data);
   window.finish=()=>new Promise(resolve=>{
    recorder.onstop=()=>{
     const reader=new FileReader();
     reader.onload=()=>resolve(reader.result.split(',')[1]);
     reader.readAsDataURL(new Blob(parts,{type:mimeType}));
     stream.getTracks().forEach(t=>t.stop());
    };
    recorder.stop();
   });
   recorder.start();
  });
  await wait(750);
  await touch('touchStart',195,530);await wait(680);
  await touch('touchMove',15,440);await wait(340);await touch('touchEnd');await wait(380);
  await press(280,619);await press(302,234);await press(195,531);
  await press(195,530);await press(76,648);await wait(950);
  await press(50,32);await press(195,291);await wait(600);
  assert.ok(await p.evaluate(()=>JSON.parse(localStorage.getItem('pixelhunt.progress.v1')).delivered.length>0));
  const data=Buffer.from(await p.evaluate(()=>window.finish()),'base64');
  fs.mkdirSync(out,{recursive:true});
  const file=path.join(out,'press.mp4');fs.writeFileSync(file,data);
  const v=await browser.newPage();await v.goto(require('url').pathToFileURL(file).href);
  await v.waitForFunction(()=>document.querySelector('video')?.readyState>=2);
  const info=await v.locator('video').evaluate(async video=>{
   video.muted=true;await video.play();
   return [video.videoWidth,video.videoHeight,video.duration];
  });
  await v.waitForFunction(()=>document.querySelector('video').currentTime>.3);
  assert.ok(info[0]>=390 && info[2]>8);console.log(file,info);
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
