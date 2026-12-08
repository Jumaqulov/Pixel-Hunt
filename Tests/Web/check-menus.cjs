// Exercise normal Unity controls. Read the browser's two persisted records, never
// call game methods. All screenshots come from clean, isolated Chrome contexts.
const {chromium}=require(process.env.PLAYWRIGHT_PATH||'playwright');
const assert=require('node:assert/strict'),fs=require('node:fs'),path=require('node:path');
const origin=process.env.PIXELHUNT_ORIGIN||'http://127.0.0.1:8523';
const out=process.env.PIXELHUNT_MENU_OUTPUT||fs.mkdtempSync(path.join(require('os').tmpdir(),'pixelhunt-menus-'));
fs.mkdirSync(out,{recursive:true});
const campaign='pixelhunt.progress.v1',prefs='pixelhunt.settings.v1';
async function run(browser,w,h){
 const phone=w<h,errors=[];
 const p=await browser.newPage({viewport:{width:w,height:h},isMobile:phone,hasTouch:phone,deviceScaleFactor:phone?2:1});
 p.on('pageerror',e=>errors.push(e.message));
 p.on('console',m=>{if(m.type()==='error'||/Invalid PixelHunt checkpoint|Exception:|wasm abort/i.test(m.text()))errors.push(m.text())});
 const wait=ms=>p.waitForTimeout(ms);
 const read=(key=campaign)=>p.evaluate(k=>JSON.parse(localStorage.getItem(k)),key);
 const shot=async id=>{await wait(170);return p.screenshot({scale:'css',path:path.join(out,w+'-'+id+'.png')})};
 const key=async k=>{await p.keyboard.press(k);await wait(160)};
 const ready=async()=>{await p.locator('#loader').waitFor({state:'hidden',timeout:120000});await wait(480)};
 const reload=async()=>{await p.reload();await ready()};
 const tap=async(x,y)=>{if(phone)await p.touchscreen.tap(x,y);else await p.mouse.click(x,y);await wait(175)};
 const fit=(W,H,x,y)=>{const s=Math.min(w/W,h/H);return tap(w/2+(x-W/2)*s,h/2+(y-H/2)*s)};
 const home=i=>phone?fit(360,620,...[[180,458],[101,541],[259,541]][i]):
                       fit(780,460,...[[579,273],[500,355],[658,355]][i]);
 const panel=(x,y)=>fit(360,460,x,y);
 const s=Math.min(w/358,h/692),col=Math.min(w/s-8,692*.525);
 const pause=()=>tap(w/2-col*s/2+56*s,30*s);
 const until=async pred=>{for(let i=0;i<180;i++){const v=await read();if(v&&pred(v))return v;await wait(85)}
  throw Error('Checkpoint timeout '+JSON.stringify(await read()))};
 const inventory=v=>({cards:v.cards,delivered:v.delivered,trips:v.trips,nextLaunch:v.nextLaunch,turn:v.turn});
 try{
  await p.goto(origin+'/?play=menus');await ready();
  assert.equal(await read(),null);
  const first=await shot('home');
  await home(1);await fit(360,680,180,600);
  assert.equal(await read(),null);
  if(phone)await home(2);
  else {await key('Shift+Tab');await key('Enter')}
  await panel(279,104);await panel(180,285);
  assert.deepEqual(await read(prefs),{version:2,fast:true,reducedMotion:true,music:2,effects:3});
  assert.equal(await read(),null);
  await panel(180,364);await reload();
  assert.equal(await read(),null);
  await home(2);await shot('settings');
  await panel(180,285);assert.equal((await read(prefs)).reducedMotion,false);
  await panel(180,285);
  await panel(179,104);assert.equal((await read(prefs)).fast,false);
  assert.equal((await read(prefs)).reducedMotion,true);
  if(phone)await panel(180,364);else await key('Escape');
  if(phone)await home(0);else await key('Enter');
  const start=await until(v=>v.cards.length===3);
  assert.equal(start.trips.length,0);
  // Album entered from the board must return to that board.
  await tap(w/2+col*s/8,h-29*s);await fit(360,680,180,600);
  await tap(w/2-111*s,h-86.5*s);
  await until(v=>v.trips.some(t=>t.carrying));
  if(phone)await pause();else await key('Escape');
  const frozen=await read();assert.ok(frozen.trips.some(t=>t.carrying));
  await shot('pause');await wait(1150);assert.deepEqual(await read(),frozen);
  if(phone)await panel(180,226);
  else {await key('ArrowDown');await shot('focus');await key('Space')}
  await wait(1200);await panel(279,104);
  const changed=await read();assert.equal(changed.fast,true);
  assert.deepEqual(inventory(changed),inventory(frozen),'board moved inside nested settings');
  await panel(180,364);await panel(180,295);
  await tap(w/2,h/2+4*s); // cancel confirmation back to pause
  await wait(1050);assert.deepEqual(await read(),changed);
  await panel(180,364);const homeSave=await read();
  assert.deepEqual(inventory(homeSave),inventory(frozen));
  await reload();await wait(1100);assert.deepEqual(await read(),homeSave);
  assert.deepEqual(await read(prefs),{version:2,fast:true,reducedMotion:true,music:2,effects:3});
  const returning=await shot('continue');assert.ok(!returning.equals(first));
  await home(0);
  const resumed=await until(v=>v.delivered.length>homeSave.delivered.length);
  for(const t of frozen.trips)assert.ok(resumed.delivered.includes(t.target)||resumed.trips.some(u=>u.target===t.target&&u.seat===t.seat));
  assert.equal(resumed.delivered.length+resumed.cards.reduce((n,c)=>n+c.size,0),49);
  await pause();
  if(phone)await panel(180,157);else await key('Enter');
  const n=(await read()).delivered.length;
  await until(v=>v.delivered.length>n);
  await pause();await panel(180,295);await tap(w/2,h/2+68*s);
  await reload();await home(0);
  const reset=await read();assert.deepEqual(inventory(reset),inventory(start));assert.ok(reset.fast);
  assert.deepEqual(errors,[]);
  console.log(w,h,'PASS, paused with',frozen.trips.length,'trips and',frozen.trips.filter(t=>t.carrying).length,'loads');
 }catch(e){await shot('failure').catch(()=>{});console.error(errors);throw e}
 finally{await p.close()}
}
(async()=>{
 const browser=await chromium.launch({channel:'chrome',args:['--enable-gpu','--use-angle=d3d11']});
 try{for(const [w,h] of [[390,740],[320,568],[907,510]])
  if(!process.argv[2]||Number(process.argv[2])===w)await run(browser,w,h);
  console.log(out);
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
