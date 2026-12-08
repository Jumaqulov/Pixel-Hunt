// Make a real archived checkpoint, then give the current iframe only that
// checkpoint. Both preview servers must be running. No test hooks in the game.
const {chromium}=require(process.env.PLAYWRIGHT_PATH||'playwright');
const assert=require('node:assert/strict');
const current=process.env.PIXELHUNT_ORIGIN||'http://127.0.0.1:8523';
const old=process.env.PIXELHUNT_OLD_ORIGIN||'http://127.0.0.1:8526';
const campaign='pixelhunt.progress.v1',prefs='pixelhunt.settings.v1';
const ready=async frame=>{
 await frame.locator('#loader').waitFor({state:'hidden',timeout:90000});
 await frame.locator('canvas').focus();
};
(async()=>{
 const browser=await chromium.launch({channel:'chrome',args:['--enable-gpu','--use-angle=d3d11']});
 try{
  const legacy=await browser.newPage({viewport:{width:390,height:740}});
  await legacy.goto(old);await ready(legacy);await legacy.waitForTimeout(500);
  await require('./enter-game.cjs')(legacy);
  await legacy.mouse.click(145,710);await legacy.waitForTimeout(180);
  await legacy.keyboard.press('1');
  const snapshot=await legacy.waitForFunction(k=>{
   const v=JSON.parse(localStorage.getItem(k));
   if(v?.fast && v.trips.some(t=>t.carrying))return v;
  },campaign,{timeout:20000}).then(h=>h.jsonValue());
  await legacy.close();
  const page=await browser.newPage({viewport:{width:907,height:510},storageState:{cookies:[],origins:[
   {origin:current,localStorage:[{name:campaign,value:JSON.stringify(snapshot)}]}
  ]}});
  await page.route('**/embed',r=>r.fulfill({contentType:'text/html',body:'<style>*{margin:0;border:0}</style><iframe width="907" height="510" src="/"></iframe>'}));
  await page.goto(current+'/embed');
  const frame=page.frameLocator('iframe');
  const read=k=>page.evaluate(k=>JSON.parse(localStorage.getItem(k)),k);
  const key=async k=>{await page.keyboard.press(k);await page.waitForTimeout(200)};
  await ready(frame);await page.waitForTimeout(1000);
  assert.deepEqual(await read(campaign),snapshot);
  assert.equal((await read(prefs)).fast,true);
  await key('Enter');
  await page.waitForFunction(({campaign,n})=>JSON.parse(localStorage.getItem(campaign)).delivered.length>n,
   {campaign,n:snapshot.delivered.length},{timeout:15000});
  await key('p');const paused=await read(campaign);
  for(const t of snapshot.trips)assert.ok(paused.delivered.includes(t.target)||paused.trips.some(a=>a.target===t.target));
  await page.waitForTimeout(1300);assert.deepEqual(await read(campaign),paused);
  // Deliberately make the independent setting disagree with the legacy mirror.
  await page.evaluate(k=>localStorage.setItem(k,JSON.stringify({version:1,fast:false,reducedMotion:true})),prefs);
  await page.reload();await ready(frame);await page.waitForTimeout(450);await key('Enter');
  assert.equal((await read(campaign)).fast,false);
  assert.equal((await read(prefs)).reducedMotion,true);
  console.log(old,'cargo checkpoint, speed migration, iframe keyboard pause and independent settings precedence PASS');
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
