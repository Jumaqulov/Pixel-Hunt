'use strict';
const {assert,entry,fresh,K,play}=require('./player.cjs');

// Measure submitted WebGL work separately from the machine's refresh rate.
// The monitor lives only in the disposable test page.
function instrument(){
 const gl=WebGL2RenderingContext.prototype;
 let calls=0,triangles=0,previous=0;
 const samples=[];
 for(const key of ['drawElements','drawArrays','drawElementsInstanced','drawArraysInstanced']){
  const original=gl[key],indexed=key.startsWith('drawElements'),instanced=key.endsWith('Instanced');
  gl[key]=function(mode,a,b,c,d){
   calls++;
   if(mode===gl.TRIANGLES)triangles+=(indexed?a:b)*(instanced?(indexed?d:c):1)/3;
   return original.apply(this,arguments);
  };
 }
 function frame(now){
  if(calls && previous)samples.push({calls,triangles,ms:now-previous});
  previous=now;calls=triangles=0;
  requestAnimationFrame(frame);
 }
 requestAnimationFrame(frame);
 window.renderSample=()=>{
  const batch=samples.splice(0);
  const peak=k=>Math.max(0,...batch.map(f=>f[k]));
  const times=batch.map(f=>f.ms).sort((a,b)=>a-b);
  return {frames:batch.length,calls:peak('calls'),triangles:peak('triangles'),p95:times[Math.floor(times.length*.95)]};
 };
}

function checkBudget(sample){
 assert.ok(sample.frames>0 && sample.calls>0 && sample.triangles>0,'missing active WebGL frames');
 // Separate the compact board and single worker mesh from the old 2M+
 // triangles and over 1,500 draws. Leave headroom for different drivers.
 assert.ok(sample.calls<600,'worker draw calls: '+sample.calls);
 assert.ok(sample.triangles<650000,'visible board and worker triangles: '+sample.triangles);
}

entry(module,async browser=>{
 const level=49,s={...fresh(level),fast:false,countAtDeparture:true,hintsLeft:3,speedBoostsLeft:1};
 await play(browser,'desktop-rendering',907,{seed:{[K.game]:s},query:'?cgBasic=1&lang=en',
  init:p=>p.addInitScript(instrument)},async({g,tap,p,until,wait,write})=>{
  await tap(g.play,550);
  for(const card of [...s.cards].sort((a,b)=>a.order-b.order).slice(0,5))
   await tap(g.card(level,card.lane),275);
  await until(v=>v.level===level && v.trips.length>=10);
  await p.evaluate(()=>window.renderSample());
  await wait(2000);
  const result=await p.evaluate(()=>window.renderSample());
  write('active',result);
  checkBudget(result);
 });
});
module.exports.instrument=instrument;
module.exports.checkBudget=checkBudget;
