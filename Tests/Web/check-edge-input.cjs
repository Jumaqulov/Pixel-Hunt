/* Quick regression for the current opening board. Use a fresh browser context per run. */
const {chromium}=require(process.env.PLAYWRIGHT_PATH || 'playwright');
const assert=require('node:assert/strict'),path=require('node:path'),fs=require('node:fs');
const origin=process.env.PIXELHUNT_ORIGIN || 'http://127.0.0.1:8523';
const out=process.env.PIXELHUNT_TEST_OUTPUT || fs.mkdtempSync(path.join(require('node:os').tmpdir(),'pixelhunt-edge-'));
fs.mkdirSync(out,{recursive:true});
const sleep=(page,ms)=>page.waitForTimeout(ms);
async function run(){
 const browser=await chromium.launch({channel:'chrome',args:['--enable-gpu','--use-angle=d3d11']});
 try{
  const page=await browser.newPage({viewport:{width:907,height:510}}),errors=[];
  page.on('pageerror',e=>errors.push(e.message));page.on('console',m=>{if(m.type()==='error')errors.push(m.text())});
  const key='pixelhunt.progress.v1';
  const ready=async()=>{await page.locator('#loader').waitFor({state:'hidden',timeout:90000});await sleep(page,450);await require('./enter-game.cjs')(page);};
  await page.goto(origin+'/?play=edge-check');await ready();
  const b=await page.locator('canvas').boundingBox(), s=Math.min(b.width/358,b.height/692);
  assert.ok(Math.abs(b.x+b.width/2-453.5)<2 && b.width<=907);
  const cx=b.x+b.width/2, bottom=b.y+b.height,col=Math.min(b.width/s-8,b.height/s*.525);
  const hit=async(x,y)=>{await page.mouse.click(cx+x*s,bottom-y*s);await sleep(page,160)};
  const tool=i=>hit((i-1.5)*col/4,29);
  const restart=async()=>{await tool(3);await hit(0,b.height/(2*s)-68)};
  const read=()=>page.evaluate(k=>JSON.parse(localStorage.getItem(k)),key);
  async function until(f){const end=Date.now()+20000;while(Date.now()<end){let a=await read();if(f(a))return a;await sleep(page,50);}throw Error('Timed out waiting for checkpoint');}
  const empty=await read();assert.equal(empty.cards.length,3);assert.equal(empty.trips.length,0);
  await hit(51,174);assert.equal((await read()).preferred,1);
  await page.keyboard.press('2');await sleep(page,250);
  assert.deepEqual((await read()).cards,empty.cards);assert.equal((await read()).trips.length,0);
  await page.keyboard.press('1');await until(a=>a.trips.length>0);
  assert.ok((await read()).cards.some(c=>c.seat===1));
  await hit(51,174);const recalled=await read();
  assert.ok(recalled.cards.some(c=>c.lane===0&&c.seat===-1&&c.size<31));
  await page.reload();await ready();
  await until(a=>a.trips.length===0);
  const settled=await read();
  assert.equal(settled.delivered.length+settled.cards.reduce((n,c)=>n+c.size,0),49);
  assert.ok(settled.cards.every(c=>c.seat<0));
  await restart();assert.deepEqual((await read()).cards,empty.cards);
  async function measure(fast){
   if(fast)await tool(1);
   const start=Date.now();await hit(-111,86.5);await until(a=>a.delivered.length>0);
   const elapsed=Date.now()-start;await restart();assert.equal((await read()).delivered.length,0);
   return elapsed;
  }
  const normal=await measure(false),fast=await measure(true);
  assert.ok(normal>1.40*fast,'unexpected speed ratio '+normal+'/'+fast);
  console.log('Preferred seat, blocked keyboard selection, recall across reload, reset, first delivery at 1x and 2x (ms)',normal,fast);
  assert.deepEqual(errors,[]);
 }finally{await browser.close();}
}
run().catch(e=>{console.error(e);process.exitCode=1});
