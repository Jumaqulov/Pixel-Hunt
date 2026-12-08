// Real WebGL controls, with a final-bead fixture only for postcard coverage.
const {withChrome}=require('./test-browser.cjs');
const assert=require('node:assert/strict'),fs=require('node:fs'),path=require('node:path');
const origin=process.env.PIXELHUNT_ORIGIN||'http://127.0.0.1:8523';
const out=process.env.PIXELHUNT_TEST_OUTPUT||fs.mkdtempSync(path.join(require('os').tmpdir(),'pixelhunt-languages-'));
fs.mkdirSync(out,{recursive:true});
const language='pixelhunt.language.v1',campaign='pixelhunt.progress.v1',settings='pixelhunt.settings.v1';
async function run(browser,width,height,locale,next){
 const touch=width<400,errors=[],initial=locale.split('-')[0];
 const p=await browser.newPage({viewport:{width,height},locale,isMobile:touch,hasTouch:touch});
 p.on('pageerror',e=>errors.push(e.message));
 p.on('console',m=>{if(m.type()==='error'||/Exception:|Invalid PixelHunt|missing from font/i.test(m.text()))errors.push(m.text())});
 const wait=t=>p.waitForTimeout(t),key=async k=>{await p.keyboard.press(k,{delay:75});await wait(160)};
 const read=k=>p.evaluate(k=>localStorage.getItem(k),k),state=async()=>JSON.parse(await read(campaign));
 const shot=async id=>{await wait(150);await p.screenshot({path:path.join(out,width+'-'+id+'.png')})};
 const ready=async()=>{await p.locator('#loader').waitFor({state:'hidden',timeout:90000});await wait(450)};
 const tap=async(x,y)=>{if(touch)await p.touchscreen.tap(x,y);else await p.mouse.click(x,y);await wait(200)};
 const fit=(w,h,x,y)=>{const s=Math.min(width/w,height/h);return tap(width/2+(x-w/2)*s,height/2+(y-h/2)*s)};
 const panel=(x,y)=>fit(360,460,x,y),album=(x,y)=>fit(360,680,x,y);
 const home=i=>touch?fit(360,620,...[[180,458],[101,541],[259,541]][i]):fit(780,460,...[[579,273],[500,355],[658,355]][i]);
 const choose=lang=>panel({uz:80,en:180,ru:278}[lang],72);
 const s=Math.min(width/358,height/692),col=Math.min(width/s-8,692*.525);
 const tool=i=>tap(width/2+(i-1.5)*col*s/4,height-29*s);
 const card=i=>tap(width/2+(i-1)*111*s,height-86.5*s);
 const check=async lang=>{
  assert.equal(await p.locator('html').getAttribute('lang'),lang);
  assert.match(await p.locator('canvas').getAttribute('aria-label'),{en:/arrow keys/,ru:/стрелки/,uz:/strelkalar/}[lang]);
  assert.match(await p.locator('#loader span').textContent(),{en:/Loading/,ru:/Загрузка/,uz:/yuklanmoqda/}[lang]);
 };
 try{
  await p.goto(origin+'/');await ready();await check(initial);await shot(initial+'-home');
  await home(2);
  for(const lang of ['uz','en','ru']){
   if(!touch&&lang==='uz')await key('Enter');else await choose(lang);
   await check(lang);assert.equal(await read(language),lang);await shot(lang+'-settings');
  }
  await choose(next);await panel(180,380);assert.equal(await read(campaign),null);
  await p.reload();await ready();await check(next);await shot(next+'-selected');
  await home(0);await shot(next+'-board');await card(1);await shot(next+'-blocked');
  await card(0);
  await p.waitForFunction(k=>JSON.parse(localStorage.getItem(k))?.trips.some(t=>t.carrying),campaign,{timeout:15000});
  await key('p');const paused=await read(campaign),prefs=await read(settings);
  assert.ok(JSON.parse(paused).undo);await shot(next+'-pause');
  await panel(180,226);await choose(initial);await check(initial);await panel(180,380);
  assert.equal(await read(campaign),paused);assert.equal(await read(settings),prefs);
  await shot(initial+'-paused-switch');await panel(180,157);await tool(3);await shot(initial+'-restart');
  await tap(width/2,height/2+4*s);await p.reload();await ready();await check(initial);await home(0);
  assert.equal((await state()).undo,JSON.parse(paused).undo);
  await tap(width/2,30*s);assert.equal((await state()).undoUsed,true);
  const last={...await state(),preferred:-1,turn:0,nextLaunch:0,trips:[],undo:'',undoUsed:false,
    delivered:Array.from({length:48},(_,i)=>i),cards:[{lane:0,seat:-1,order:0,pigment:9,size:1}]};
  await p.addInitScript(({campaign,last})=>{
   if(!sessionStorage.getItem('lastBead')){
    sessionStorage.setItem('lastBead','1');localStorage.setItem(campaign,JSON.stringify(last));
   }
  },{campaign,last});
  await p.reload();await ready();await home(0);await card(0);
  await p.waitForFunction(k=>JSON.parse(localStorage.getItem(k)).collection===1,campaign,{timeout:20000});
  await shot(initial+'-complete');await album(96,602);await shot(initial+'-album');
  await album(99,170);await shot(initial+'-detail');await album(180,600);await album(180,600);await album(180,539);
  assert.equal((await state()).level,1);await tool(0);await shot(initial+'-hint');
  assert.deepEqual(errors,[]);console.log(width,height,locale,'->',next,'->',initial,'PASS');
 }catch(e){await shot('failure');console.error(errors);throw e}
 finally{await p.context().close()}
}
async function suite(browser,width){
 for(const args of [[390,740,'ru-RU','en'],[907,510,'en-US','ru'],[320,568,'uz-UZ','ru']])
  if(!width||+width===args[0])await run(browser,...args);
 if(!width){
  // A stale preference and an unsupported browser locale must both fall back safely.
  const p=await browser.newPage({locale:'fr-FR',storageState:{cookies:[],origins:[
   {origin,localStorage:[{name:language,value:'unknown'}]}
  ]}});
  try{
   await p.goto(origin+'/');
   await p.locator('#loader').waitFor({state:'hidden',timeout:90000});
   assert.equal(await p.locator('html').getAttribute('lang'),'en');
   assert.match(await p.locator('canvas').getAttribute('aria-label'),/arrow keys/);
   console.log('Unsupported locale and invalid preference -> English PASS');
  }finally{await p.context().close()}
 }
 console.log(out);
}
module.exports=suite;
if(require.main===module)withChrome(browser=>suite(browser,...process.argv.slice(2)))
 .catch(e=>{console.error(e);process.exitCode=1});
