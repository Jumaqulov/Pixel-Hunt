'use strict';
const {createRequire}=require('node:module');
const fs=require('node:fs');
const path=require('node:path');
const {guardedStart}=require('./launch-lock.cjs');
const disable='--disable-features=';
const blocked=['AutofillAiWalletPrivatePasses','AutofillAmbientAutofill'];
const allowed=new Set(['--enable-gpu','--use-angle=d3d11','--disable-background-timer-throttling',
 '--disable-renderer-backgrounding','--autoplay-policy=user-gesture-required']);

// Resolve the exact core used by PLAYWRIGHT_PATH, including a non-local install.
// Playwright has no public default-args API. Fail before spawning on an unknown
// layout instead of hardcoding a stale list or dropping all default switches.
let builder;
function argumentBuilder(){
 if(builder)return builder;
 const pw=createRequire(require.resolve(process.env.PLAYWRIGHT_PATH||'playwright'));
 const core=path.dirname(pw.resolve('playwright-core/package.json'));
 const legacy=path.join(core,'lib/server/chromium/chromiumSwitches.js');
 if(fs.existsSync(legacy)){
  // Unbundled Playwright (1.58.2).
  const {chromiumSwitches}=require(legacy);
  const {Chromium}=require(path.join(core,'lib/server/chromium/chromium.js'));
  builder={switches:channel=>chromiumSwitches(undefined,channel),chromium:Chromium.prototype};
 }else{
  // The bundled server exposes its argument builder without starting Chromium.
  const {server}=pw('playwright-core/lib/coreBundle');
  const {chromium}=server.createPlaywright({sdkLanguage:'javascript'});
  if(typeof chromium._innerDefaultArgs!=='function'||typeof chromium.defaultArgs!=='function')
   throw Error('Unsupported Playwright layout. Run npm ci --prefix Tests/Web. No browser started.');
  builder={switches:channel=>chromium._innerDefaultArgs({channel,headless:true}),chromium};
 }
 return builder;
}
function defaults(channel){return argumentBuilder().switches(channel)}
function defaultArgs(options,profile){
 return argumentBuilder().chromium.defaultArgs({...options,headless:true},false,profile);
}
function optionsFor({channel='chrome',args=[],...extra}={},platform=process.platform,readDefaults=defaults){
 if(!['chrome','msedge'].includes(channel)||Object.keys(extra).length ||
    !Array.isArray(args)||args.some(a=>!allowed.has(a)&&!/^--disable-features=[\w.,:<\/-]+$/.test(a)))
  throw Error('Unsupported PixelHunt browser option');
 if(platform!=='win32')return {channel,args};
 const switches=readDefaults(channel);
 const original=switches.filter(a=>a.startsWith(disable));
 if(!original.length || original.some(a=>a.length===disable.length))
  throw Error('Cannot determine Playwright disabled features. No browser started.');
 const features=[...original,...args.filter(a=>a.startsWith(disable))]
  .flatMap(a=>a.slice(disable.length).split(',')).filter(Boolean);
 const merged=disable+[...new Set([...features,...blocked])].join(',');
 const rest=args.filter(a=>!a.startsWith(disable));
 // Browser.getBrowserCommandLine requires this flag even when Playwright omits it.
 if(!switches.includes('--enable-automation'))rest.push('--enable-automation');
 // Playwright filters by exact string after adding our args. If a future
 // default already equals the merged flag, keep that one in place.
 if(original.filter(a=>a===merged).length>1)throw Error('Ambiguous Playwright feature defaults');
 const ignoreDefaultArgs=original.filter(a=>a!==merged);
 if(!original.includes(merged))rest.push(merged);
 return {channel,ignoreDefaultArgs,args:rest};
}

async function verifyProcess(browser,options){
 const session=await browser.newBrowserCDPSession();
 try{
  const {arguments:argv}=await session.send('Browser.getBrowserCommandLine');
  const actual=argv.filter(a=>a.startsWith(disable));
  const profiles=argv.filter(a=>a.startsWith('--user-data-dir='));
  const expected=defaults(options.channel).concat(options.args)
   .filter(a=>a.startsWith(disable)&&!options.ignoreDefaultArgs.includes(a));
  if(actual.length!==1 || expected.length!==1 || expected[0]!==actual[0] || profiles.length!==1 ||
     !/^playwright_chromiumdev_profile-/i.test(path.basename(profiles[0].slice('--user-data-dir='.length))) ||
     !options.args.every(a=>argv.includes(a)))
   throw Error('Unexpected Chromium switches or profile. Stop browser tests.');
  return actual[0].slice(disable.length).split(',');
 }finally{await session.detach()}
}

let stopped=false;
async function launchBrowser(input){
 const options=optionsFor(input);
 const {chromium}=require(process.env.PLAYWRIGHT_PATH||'playwright');
 if(process.platform!=='win32')return chromium.launch(options);
 if(stopped || process.env.SELENIUM_REMOTE_URL || process.env.PW_TEST_CONNECT_WS_ENDPOINT)
  throw Error('Browser launch blocked after a failure or with remote browser settings');
 let browser;
 try{
  return await guardedStart(async()=>{
   if(stopped)throw Error('Previous browser launch failed');
   // launch() owns a disposable profile. Never attach to a personal browser.
   browser=await chromium.launch(options);
   await verifyProcess(browser,options);
   return browser;
  });
 }catch(error){
  stopped=true;
  if(browser)await browser.close();
  throw error;
 }
}
async function withChrome(run){
 const browser=await launchBrowser({channel:'chrome',args:['--enable-gpu','--use-angle=d3d11']});
 try{await run(browser)}finally{await browser.close()}
}
module.exports={launchBrowser,withChrome,optionsFor,defaults,defaultArgs,verifyProcess};
