const {chromium}=require(process.env.PLAYWRIGHT_PATH||'playwright'), assert=require('node:assert/strict'),path=require('node:path');
const origin=process.env.PIXELHUNT_ORIGIN||'http://127.0.0.1:8523',out=process.env.PIXELHUNT_TEST_OUTPUT||require('node:os').tmpdir();
const key='pixelhunt.progress.v1';
(async()=>{
 const browser=await chromium.launch({channel:'chrome',args:['--enable-gpu','--use-angle=d3d11']});
 try{
  const open=async page=>{await page.goto(origin+'/?play=checkpoint-test');await page.locator('#loader').waitFor({state:'hidden',timeout:90000});await page.waitForTimeout(600)};
  // Deliberately isolated synthetic boundary case. Actual campaign progression is exercised by check-campaign.cjs.
  const page=await browser.newPage({viewport:{width:390,height:740}});
  await page.addInitScript(({key})=>{
   if(!localStorage.getItem(key))localStorage.setItem(key,JSON.stringify({
    version:1,level:3,unlocked:3,collection:7,preferred:-1,turn:0,fast:true,tutorialDone:true,nextLaunch:0,
    delivered:Array.from({length:1583},(_,i)=>i+1),cards:[{lane:1,pigment:9,size:1,order:1,seat:-1}],trips:[]
   }));
  },{key});
  await open(page);await require('./enter-game.cjs')(page);const read=()=>page.evaluate(k=>JSON.parse(localStorage.getItem(k)),key);
  assert.equal((await read()).delivered.length,1583);
  assert.equal((await read()).version,2);assert.equal((await read()).level,5);
  await page.mouse.click(119,521);
  await page.waitForTimeout(600);
  if(!(await read()).trips.length)throw Error('Final card was not selected');
  await page.waitForFunction(k=>JSON.parse(localStorage.getItem(k)).collection===39,key,{timeout:50000});
  const final=await read();assert.equal(final.delivered.length,1584);assert.equal(new Set(final.delivered).size,1584);assert.equal(final.cards.length,0);
  await page.screenshot({path:path.join(out,'fixture-final.png')});
  await page.mouse.click(102,654);await page.waitForTimeout(500);await page.screenshot({path:path.join(out,'fixture-album.png')});
  await page.mouse.click(195,649);await page.waitForTimeout(200);
  // The finished postcard has its own route home. Its primary action should
  // continue at the first missing picture, including after reloading the page.
  await page.mouse.click(93,31);await page.waitForTimeout(350);
  await page.screenshot({path:path.join(out,'fixture-home-next.png')});
  assert.equal((await read()).level,5);
  await page.reload();await page.locator('#loader').waitFor({state:'hidden',timeout:90000});await page.waitForTimeout(500);
  assert.equal((await read()).collection,39);
  await require('./enter-game.cjs')(page);
  assert.equal((await read()).level,3);assert.equal((await read()).collection,39);
  await page.close();
  const denied=await browser.newPage({viewport:{width:390,height:740}});
  await denied.addInitScript(()=>{Object.defineProperty(Storage.prototype,'setItem',{value(){throw new DOMException('Quota','QuotaExceededError')}})});
  await open(denied);await require('./enter-game.cjs')(denied);await denied.mouse.click(75,648);await denied.waitForTimeout(3200);
  await denied.screenshot({path:path.join(out,'quota.png')});assert.equal(await denied.evaluate(k=>localStorage.getItem(k),key),null);
  console.log('Passed isolated last-bead checkpoint and reload. Quota-denied play screenshot captured.');
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
