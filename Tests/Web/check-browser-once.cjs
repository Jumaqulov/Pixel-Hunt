'use strict';
// Explicitly test ONE channel. Never fall through to another browser on failure.
const assert=require('node:assert/strict');
const {setTimeout:delay}=require('node:timers/promises');
const {launchBrowser,verifyProcess,optionsFor}=require('./test-browser.cjs');
const log=require('./windows-logon-events.cjs');
async function run(){
 const channel=process.argv[2];
 if(process.platform!=='win32'||process.argv.length!==3||!['chrome','msedge'].includes(channel))
  throw Error('On Windows specify one channel: chrome or msedge');
 const settings={channel,args:['--enable-gpu','--use-angle=d3d11']};
 const before=log.counts();
 console.log('Before',JSON.stringify(before));
 log.requireQuiet(before);
 let browser;
 try{
  browser=await launchBrowser(settings);
  const features=await verifyProcess(browser,optionsFor(settings));
  console.log(channel,browser.version(),'one merged switch, temporary profile',features.join(','));
  // No credentials, user profile, game files or external requests.
  for(const locale of ['en-US','ru-RU']){
   const ctx=await browser.newContext({locale,offline:true});
   try{
    await ctx.route('**/*',r=>r.fulfill({contentType:'text/html',body:'<title>PixelHunt test</title>'}));
    const p=await ctx.newPage();
    await p.goto('https://pixelhunt.invalid/');
    const result=await p.evaluate(()=>{
     const previous=localStorage.getItem('probe');
     localStorage.setItem('probe',navigator.language);
     return {previous,language:navigator.language,saved:localStorage.getItem('probe')};
    });
    assert.deepEqual(result,{previous:null,language:locale,saved:locale});
   }finally{await ctx.close()}
  }
  console.log('Two isolated contexts, locale and local storage PASS');
  await delay(10000);
 }finally{
  try{if(browser)await browser.close()}finally{
   await delay(10000);
   const after=log.counts();
   console.log('After',JSON.stringify(after));
   log.requireQuiet(after);
  }
 }
}
run().catch(e=>{console.error(e.message);process.exitCode=1});
