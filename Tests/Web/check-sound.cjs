// Observe the actual Web Audio signal after Unity's gain controls. The analyser
// is a parallel tap, with no changes to the original destination or game clock.
const {chromium}=require(process.env.PLAYWRIGHT_PATH||'playwright');
const assert=require('node:assert/strict'),path=require('node:path'),fs=require('node:fs');
const origin=process.env.PIXELHUNT_ORIGIN||'http://127.0.0.1:8523';
const out=process.env.PIXELHUNT_TEST_OUTPUT||require('os').tmpdir();
const prefs='pixelhunt.settings.v1',campaign='pixelhunt.progress.v1';
fs.mkdirSync(out,{recursive:true});
function observe(){
 const connect=AudioNode.prototype.connect,start=AudioBufferSourceNode.prototype.start;
 const taps=new Map(),sources=new Map(),records=[];
 window.soundLog=records;
 AudioNode.prototype.connect=function(target,...rest){
  const result=connect.call(this,target,...rest);
  if(this instanceof AudioBufferSourceNode)sources.set(this,target);
  if(target===this.context.destination){
   const meter=taps.get(this)||this.context.createAnalyser();meter.fftSize=4096;
   connect.call(this,meter);taps.set(this,meter);
  }
  return result;
 };
 const live=new Map();
 AudioBufferSourceNode.prototype.start=function(...args){
  const r={duration:this.buffer?.duration,loop:this.loop,peak:0,recent:0,at:performance.now()};
  records.push(r);live.set(this,r);
  this.addEventListener('ended',()=>live.delete(this));
  return start.apply(this,args);
 };
 const samples=new Float32Array(4096);
 setInterval(()=>{
  for(const [src,r] of live){
   const meter=taps.get(sources.get(src));if(!meter)continue;
   meter.getFloatTimeDomainData(samples);
   let peak=0;for(const x of samples)peak=Math.max(peak,Math.abs(x));
   r.peak=Math.max(r.peak,peak);r.recent=peak;r.gain=sources.get(src).gain.value;
   r.clock=src.context.currentTime;
  }
 },20);
}
async function run(browser){
 const p=await browser.newPage({viewport:{width:390,height:740},isMobile:true,hasTouch:true});
 const errors=[];
 p.on('pageerror',e=>errors.push(e.message));
 p.on('console',m=>{if(m.type()==='error'||/Exception:|Failed to load|Invalid PixelHunt/.test(m.text()))errors.push(m.text())});
 await p.addInitScript(observe);
 const wait=n=>p.waitForTimeout(n),read=k=>p.evaluate(k=>JSON.parse(localStorage.getItem(k)),k);
 const log=()=>p.evaluate(()=>window.soundLog);
 const tap=async(x,y)=>{await p.touchscreen.tap(x,y);await wait(220)};
 const panel=(x,y)=>tap(195+(x-180)*390/360,370+(y-230)*390/360);
 const ready=async()=>{await p.locator('#loader').waitFor({state:'hidden',timeout:90000});await wait(480)};
 const reload=async()=>{await p.reload();await ready()};
 const settings=()=>tap(281,620),play=()=>tap(195,530),card=()=>tap(77,647);
 const complete=()=>p.waitForFunction(k=>JSON.parse(localStorage.getItem(k))?.collection===1,campaign,{timeout:18000});
 try{
  await p.goto(origin+'/?play=sound');await ready();
  await settings();await wait(1600);
  const music=(await log()).find(r=>r.loop);
  assert.ok(music?.duration>38 && music.peak>.001,'music did not reach the output');
  await panel(298,164);await wait(400);
  assert.ok((await log()).find(r=>r.loop).gain>music.gain);
  await panel(229,164);await wait(400);
  assert.equal((await log()).find(r=>r.loop).recent,0);
  await panel(160,224);await wait(350);
  assert.ok((await log()).some(r=>!r.loop&&r.peak>.001),'missing effects preview');
  await panel(229,224);
  assert.equal(await read(campaign),null);
  assert.deepEqual(await read(prefs),{version:2,fast:false,reducedMotion:false,music:-3,effects:-2});
  await reload();await settings();await wait(500);
  assert.equal((await log()).find(r=>r.loop).recent,0);
  await panel(229,164);await wait(500);
  assert.equal((await read(prefs)).music,3);
  assert.ok((await log()).find(r=>r.loop).peak>.001);
  await panel(180,378);await play();await card();
  await p.waitForFunction(k=>JSON.parse(localStorage.getItem(k)).delivered.length>0,campaign);
  assert.equal((await log()).filter(r=>r.duration<3 && r.peak>0).length,0,'muted effects played');
  console.log('Music, preview, gain, independent mute and restored levels PASS');

  // Isolate the final bead on Candy Heart. Use the real card and real trip.
  const save=await read(campaign);
  const last={...save,undo:'',undoUsed:false,preferred:-1,turn:0,nextLaunch:0,trips:[],delivered:Array.from({length:48},(_,i)=>i),
   cards:[{lane:0,seat:-1,order:0,pigment:9,size:1}]};
  // Install the fixture on the next load, after the outgoing live board has
  // finished writing its checkpoint. Later reloads must keep the real win.
  await p.addInitScript(({campaign,last,prefs})=>{
   if(sessionStorage.getItem('soundFinalLoaded'))return;
   sessionStorage.setItem('soundFinalLoaded','1');
   localStorage.setItem(campaign,JSON.stringify(last));
   localStorage.setItem(prefs,JSON.stringify({version:2,fast:false,reducedMotion:true,music:-3,effects:2}));
  },{campaign,last,prefs});
  await reload();assert.deepEqual((await read(campaign)).delivered,last.delivered);
  await play();await card();await complete();await wait(1300);
  const events=await log(),fx=events.filter(r=>r.duration<3 && r.peak>0);
  assert.equal(events.find(r=>r.loop).peak,0);
  assert.equal(fx.length,3);
  for(const [i,d] of [.145,.245,2.28].entries()){
   assert.ok(Math.abs(fx[i].duration-d)<.085 && fx[i].peak>.001,JSON.stringify(fx[i]));
  }
  assert.ok(fx[0].at<fx[1].at && Math.abs(fx[2].at-fx[1].at)<120);
  console.log('Final lift, delivery and postcard output peaks',fx.map(r=>r.peak.toFixed(4)));
  await reload();await settings();await wait(400);
  assert.ok((await log()).every(r=>r.duration>38 || r.peak===0),'completed board replayed its jingle');
  await panel(229,164);
  await p.waitForFunction(()=>window.soundLog.some(r=>r.loop&&r.clock>r.duration+1&&r.recent>.002),
   null,{timeout:55000});
  console.log('Music still audible after the loop boundary');
  assert.deepEqual(errors,[]);
 }catch(e){
  console.error(errors,await log(),await read(prefs));
  await p.screenshot({path:path.join(out,'sound-failure.png')});throw e;
 }finally{await p.close()}
}
(async()=>{
 const browser=await chromium.launch({channel:'chrome',args:['--enable-gpu','--use-angle=d3d11','--autoplay-policy=user-gesture-required']});
 try{await run(browser)}finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
