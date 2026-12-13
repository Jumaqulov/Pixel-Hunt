'use strict';
// Reuse the WebGL scenarios inside the dedicated Android test application.
// No desktop browser, Android browser app or personal WebView is launched.
const assert=require('node:assert/strict');
const cp=require('node:child_process'),fs=require('node:fs'),os=require('node:os'),path=require('node:path');
const origin='http://127.0.0.1:8592',pkg='test.pixelhunt.preview';
const pause=ms=>new Promise(resolve=>setTimeout(resolve,ms));

async function capture(page,options={}){
 // WebView compositor screenshots can contain only the CSS background.
 // Read the Unity frame before its drawing buffer is cleared on presentation.
 if(!await page.evaluate(()=>!!window.PixelHuntCG?.unity))return page.screenshot(options);
 const png=await page.evaluate(clip=>new Promise((resolve,reject)=>{
  const canvas=document.querySelector('#unity-canvas'),rect=canvas.getBoundingClientRect();
  const {x,y,width,height}=clip||rect;
  const scale=canvas.width/rect.width;
  const copy=document.createElement('canvas'),ctx=copy.getContext('2d',{willReadFrequently:true});
  copy.width=Math.round(width*scale);copy.height=Math.round(height*scale);
  let tries=0;
  function draw(){
   ctx.clearRect(0,0,copy.width,copy.height);
   ctx.drawImage(canvas,Math.round((x-rect.x)*scale),Math.round((y-rect.y)*scale),
    copy.width,copy.height,0,0,copy.width,copy.height);
   if(ctx.getImageData(1,1,1,1).data[3])resolve(copy.toDataURL());
   else if(++tries>=12)reject(Error('Unity canvas did not present a frame'));
   else requestAnimationFrame(draw);
  }
  requestAnimationFrame(draw);
 }),options.clip);
 const data=Buffer.from(png.split(',')[1],'base64');
 if(options.path)fs.writeFileSync(options.path,data);
 return data;
}

async function webViewHarness(page){
 const client=await page.context().newCDPSession(page);
 const agent=await page.evaluate(()=>navigator.userAgent);
 const resetUrl=origin+'/__isolated_qa__.html';
 const blank=route=>route.fulfill({contentType:'text/html',body:'<!doctype html><link rel="icon" href="data:,"><title>Test</title>'});
 let active=false;
 async function localBlank(){
  await page.route(resetUrl,blank);
  try{await page.goto(resetUrl)}
  finally{await page.unroute(resetUrl,blank)}
  assert.equal(await page.evaluate(()=>location.origin),origin);
 }
 async function tap(x,y){
  // Measure the press from dispatch, without adding the round trip to the
  // emulator. The CDP connection preserves the order of the two events.
  await Promise.all([
   client.send('Input.dispatchTouchEvent',{type:'touchStart',touchPoints:[{x,y}]}),
   pause(48).then(()=>client.send('Input.dispatchTouchEvent',{type:'touchEnd',touchPoints:[]}))
  ]);
 }
 return {androidWebView:true,async newPage({viewport,hasTouch,isMobile,locale,deviceScaleFactor}){
  assert.ok(!active,'Previous WebView case did not close');
  await client.send('Emulation.setDeviceMetricsOverride',{...viewport,mobile:isMobile,deviceScaleFactor});
  await client.send('Emulation.setTouchEmulationEnabled',{enabled:hasTouch});
  await client.send('Network.setUserAgentOverride',{userAgent:agent,acceptLanguage:locale});
  // The app owns one page. Reset only this loopback origin in this app.
  await localBlank();
  await page.evaluate(()=>{localStorage.clear();sessionStorage.clear()});
  active=true;
  const listeners=[],scripts=[];
  async function close(){
   for(const [name,fn] of listeners)page.off(name,fn);
   for(const script of scripts)await script.dispose();
   await page.unrouteAll({behavior:'wait'});
   await localBlank();
   active=false;
  }
  // Keep the normal Page interface for shared tests. The lifetime of the
  // owning Activity, unlike a Playwright browser context, spans all cases.
  const overrides={
   on(name,fn){listeners.push([name,fn]);page.on(name,fn)},
   async addInitScript(...args){scripts.push(await page.addInitScript(...args))},
   touchscreen:{tap},context:()=>({close,newCDPSession:async()=>client}),
   screenshot:options=>capture(page,options)
  };
  return new Proxy(overrides,{get(target,key){
   if(key in target)return target[key];
   const value=page[key];
   return typeof value==='function'?value.bind(page):value;
  }});
 }};
}

async function main(){
 const serial=process.argv[2];
 if(!/^emulator-\d+$/.test(serial||''))throw Error('Pass the serial of a dedicated Android emulator as the first argument.');
 const adb=(...args)=>cp.execFileSync('adb',['-s',serial,'shell',...args],
  {encoding:'utf8',windowsHide:true,timeout:15000}).trim();
 assert.ok(adb('getprop','ro.kernel.qemu')==='1'||adb('getprop','ro.boot.qemu')==='1','Use an Android emulator');
 assert.equal(adb('am','get-current-user'),'0','Use the primary user of a fresh test emulator');
 const pid=adb('pidof','-s',pkg);
 assert.match(pid,/^\d+$/,'Start the PixelHunt test app first');
 const dir=path.resolve(process.env.PIXELHUNT_TEST_OUTPUT||fs.mkdtempSync(path.join(os.tmpdir(),'pixelhunt-android-')));
 fs.mkdirSync(dir,{recursive:true});
 process.env.PIXELHUNT_TEST_OUTPUT=dir;
 process.env.PIXELHUNT_ORIGIN=origin;
 const all=require('./check-regressions.cjs').cases({scoped:!!process.env.PIXELHUNT_TEST_CASES});
 const selected=process.env.PIXELHUNT_TEST_CASES?.split(',')||[...all.keys()];
 for(const name of selected)assert.ok(all.has(name),'Unknown case '+name);
 // The wall-clock fixture is context-wide, so run it last on this WebView.
 const clockCase='energy-regen-during-ad';
 selected.sort((a,b)=>Number(a===clockCase)-Number(b===clockCase));
 const log=(name,result,error)=>{
  const line=JSON.stringify({utc:new Date(),name,result,message:error?.stack});
  console.log(line);
  fs.appendFileSync(path.join(dir,'result.jsonl'),line+'\n');
 };
 const targets=await require(process.env.PLAYWRIGHT_PATH||'playwright')._android.devices({omitDriverInstall:true});
 try{
  const device=targets.find(target=>target.serial()===serial);
  assert.ok(device,'Android test device not found');
  const view=await device.webView({socketName:'webview_devtools_remote_'+pid},{timeout:15000});
  assert.equal(adb('pidof','-s',pkg),pid,'The test app restarted');
  const page=await view.page();
  const harness=await webViewHarness(page);
  console.log('Android WebView evidence',dir,await page.evaluate(()=>navigator.userAgent));
  let errors=0;
  for(const name of selected){
   if(page.isClosed())throw Error('Android test app disconnected');
   log(name,'start');
   try{await all.get(name)(harness);log(name,'pass')}
   catch(e){errors++;log(name,'fail',e)}
  }
  if(errors)throw Error(errors+' Android WebView cases failed');
 }finally{for(const target of targets)await target.close()}
}

if(require.main===module)main().catch(e=>{console.error(e);process.exitCode=1});
