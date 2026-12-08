const assert=require('node:assert/strict'),path=require('node:path'),{pathToFileURL}=require('node:url');
const {chromium}=require(process.env.PLAYWRIGHT_PATH||'playwright');
(async()=>{
 const browser=await chromium.launch({channel:'chrome'});
 const out=process.env.PIXELHUNT_TEST_OUTPUT||require('fs').mkdtempSync(path.join(require('os').tmpdir(),'pixelhunt-report-'));
 require('fs').mkdirSync(out,{recursive:true});
 try{
  const page=await browser.newPage({viewport:{width:1080,height:900}});
  const errors=[];page.on('pageerror',e=>errors.push(String(e)));
  const url=process.env.PIXELHUNT_REPORT||pathToFileURL(path.resolve(__dirname,'../../Builds/Visual/compare.html')).href;
  await page.goto(url);
  const choices=page.locator('#choices button');
  for(let i=0;i<await choices.count();i++){
   await choices.nth(i).click();
   const speeds=page.locator('#speeds button');
   for(let j=0;j<Math.max(1,await speeds.count());j++){
    if(await speeds.count())await speeds.nth(j).click();
    if(i===0){
     await page.locator('#play').click();await page.waitForFunction(()=>[...document.querySelectorAll('video')].every(v=>v.currentTime>.35&&v.videoWidth===390));
     const samples=await page.locator('video').evaluateAll(vs=>vs.map(v=>{
      const c=document.createElement('canvas');c.width=39;c.height=74;const ctx=c.getContext('2d');ctx.drawImage(v,0,0,39,74);
      // Local file URLs have opaque origins. Verify actual pixel variation when serving over HTTP.
      return [v.videoWidth,v.videoHeight,v.duration,location.protocol==='file:'?null:new Set(ctx.getImageData(0,0,39,74).data).size];
     }));
     assert.ok(samples.every(([w,h,d,n])=>w===390&&h===740&&d>3&&(n===null||n>100)));console.log('Videos',samples);
     for(const [index,video] of (await page.locator('video').all()).entries()){
      await video.evaluate(async v=>{v.pause();await new Promise(resolve=>{v.onseeked=resolve;v.currentTime=1.6})});
      await video.screenshot({path:path.join(out,'video-'+index+'-'+(j+1)+'.png')});
     }
    }else{
     await page.locator('img').evaluateAll(imgs=>Promise.all(imgs.map(img=>img.decode())));
     assert.ok(await page.locator('img').evaluateAll(imgs=>imgs.every(img=>img.naturalWidth>=390)));
    }
   }
  }
  await page.setViewportSize({width:390,height:740});
  assert.ok(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth));
  assert.deepEqual(errors,[]);console.log('All paired images and videos opened.');
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
