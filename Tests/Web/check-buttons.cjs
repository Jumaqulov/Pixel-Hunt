// Capture actual pressed states, including a finger held on the canvas. No
// Unity test hooks. A final-bead save makes the postcard controls repeatable.
const {chromium}=require(process.env.PLAYWRIGHT_PATH||'playwright');
const assert=require('node:assert/strict'),fs=require('fs'),path=require('path');
const origin=process.env.PIXELHUNT_ORIGIN||'http://127.0.0.1:8523';
const out=process.env.PIXELHUNT_BUTTON_OUTPUT||fs.mkdtempSync(path.join(require('os').tmpdir(),'pixelhunt-keys-'));
fs.mkdirSync(out,{recursive:true});
async function run(browser,w,h){
 const touch=w<h, errors=[],key='pixelhunt.progress.v1';
 const page=await browser.newPage({viewport:{width:w,height:h},isMobile:touch,hasTouch:touch,deviceScaleFactor:touch?2:1});
 page.on('pageerror',e=>errors.push(e.message));
 page.on('console',m=>{if(m.type()==='error'||/Exception:|Shader error|shader is not supported/i.test(m.text()))errors.push(m.text())});
 const cdp=await page.context().newCDPSession(page),wait=ms=>page.waitForTimeout(ms);
 const read=()=>page.evaluate(k=>JSON.parse(localStorage.getItem(k)),key);
 const ready=async()=>{await page.locator('#loader').waitFor({state:'hidden',timeout:90000});await wait(600)};
 const shot=async id=>{await wait(180);return page.screenshot({scale:'css',path:path.join(out,w+'-'+id+'.png')})};
 const finger=(type,x,y)=>cdp.send('Input.dispatchTouchEvent',{type,touchPoints:type==='touchEnd'?[]:[{x,y}]});
 const down=async([x,y])=>{if(touch)await finger('touchStart',x,y);else{await page.mouse.move(x,y);await page.mouse.down()}};
 const up=async()=>{if(touch)await finger('touchEnd');else await page.mouse.up();await wait(230)};
 const tap=async([x,y])=>{if(touch)await page.touchscreen.tap(x,y);else await page.mouse.click(x,y);await wait(230)};
 const fit=(W,H,x,y)=>[w/2+(x-W/2)*Math.min(w/W,h/H),h/2+(y-H/2)*Math.min(w/W,h/H)];
 const panel=(x,y)=>fit(360,460,x,y),album=(x,y)=>fit(360,680,x,y);
 const play=touch?fit(360,620,180,458):fit(780,460,579,273);
 const settings=touch?fit(360,620,259,541):fit(780,460,658,355);
 const s=Math.min(w/358,h/692),col=Math.min(w/s-8,692*.525),card=[w/2-111*s,h-86.5*s];
 const tool=i=>[w/2+(i-1.5)*col*s/4,h-29*s];
 try{
  await page.goto(origin+'/?play=buttons');await ready();
  const idle=await shot('home');
  await down(play);const held=await shot('held');
  assert.ok(!idle.equals(held),'no visible press');
  assert.equal(await read(),null,'activated on press');
  if(touch)await finger('touchMove',8,8);else await page.mouse.move(8,8);
  await wait(130);await up();assert.equal(await read(),null,'drag outside must cancel');
  await tap(settings);await shot('settings');
  await down(panel(229,164));await shot('volume-held');await up();
  assert.equal(await page.evaluate(()=>JSON.parse(localStorage.getItem('pixelhunt.settings.v1')).music),-2);
  await tap(panel(229,164));await tap(panel(180,378));
  if(touch)await tap(play);
  else{
   await page.keyboard.down('Enter');await shot('keyboard-held');
   assert.equal(await read(),null);await page.keyboard.up('Enter');await wait(230);
  }
  const start=await read();assert.equal(start.cards.length,3);
  await shot('board');
  // Taking a screenshot can outlast the hold threshold on a busy browser.
  // Exercise preview deliberately, then use a separate short tap to send.
  await down(card);await wait(550);await shot('card-held');assert.equal((await read()).trips.length,0);await up();
  assert.deepEqual(await read(),start,'preview changed the board');
  await tap(card);
  assert.ok((await read()).trips.length);
  await down(tool(0));await shot('tool-held');await up();
  await tap([w/2-col*s/2+56*s,30*s]);await shot('pause');
  await tap(panel(180,295));await shot('restart');
  await tap([w/2,h/2+4*s]);await tap(panel(180,157));
  const last={...start,delivered:Array.from({length:48},(_,i)=>i),cards:[{...start.cards.find(c=>c.lane===0),size:1}]};
  await page.addInitScript(([k,v])=>localStorage.setItem(k,JSON.stringify(v)),[key,last]);
  await page.reload();await ready();await tap(play);await tap(card);
  await page.waitForFunction(k=>JSON.parse(localStorage.getItem(k)).collection===1,key,{timeout:20000});
  await shot('complete');await tap(album(96,600));await shot('album');
  await down(album(98,180));await shot('postcard-held');await up();
  await tap(album(180,600));await tap(album(180,600));await tap(album(180,539));
  assert.equal((await read()).level,1);
  assert.deepEqual(errors,[]);
  console.log(w,h,'press, cancel, release, settings, play, restart, album and next PASS',out);
 }catch(e){await shot('failure');console.error(errors.slice(0,5));throw e}
 finally{await page.close()}
}
(async()=>{
 const browser=await chromium.launch({channel:'chrome',args:['--enable-gpu','--use-angle=d3d11']});
 try{for(const [w,h] of [[390,740],[320,568],[907,510]])if(!process.argv[2]||+process.argv[2]===w)await run(browser,w,h)}
 finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
