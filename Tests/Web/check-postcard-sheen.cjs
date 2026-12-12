const {entry,play,K,last,prefs,levels,assert,fs,path}=require('./player.cjs');
function recorder({key,total}){
 const raf=window.requestAnimationFrame.bind(window);
 // Several callbacks may share a timestamp. Some run before Unity draws
 // and see an empty buffer. Keep snapshots on the GPU until the sweep
 // ends, then select the first nonempty frame per timestamp.
 const copy=new OffscreenCanvas(1,1),ctx=copy.getContext('2d');
 window.arm=onWin=>window.recording={onWin,zero:onWin?null:performance.now(),frames:[],up:null};
 addEventListener('pointerup',()=>{
  const r=window.recording;
  if(r?.zero!=null&&r.up==null)r.up=performance.now()-r.zero;
 },true);
 window.requestAnimationFrame=fn=>raf(t=>{
  fn(t);
  const r=window.recording;
  if(!r)return;
  // On an album tap, allow a full observation window after pointer-up.
  // On a win, all timing checks still start at the final delivery.
  const end=r.onWin?1100:(r.up??Infinity)+1100;
  if(r.zero!=null&&performance.now()-r.zero>end)return;
  const state=JSON.parse(localStorage.getItem(key)),n=state?.delivered.length;
  if(r.onWin&&n<total-1)return;
  const canvas=document.querySelector('canvas');
  if(!canvas?.width)return;
  if(copy.width!==canvas.width||copy.height!==canvas.height){
   copy.width=canvas.width;copy.height=canvas.height;
  }
  ctx.clearRect(0,0,copy.width,copy.height);
  ctx.drawImage(canvas,0,0);
  const now=performance.now();
  if(r.zero==null&&n===total&&state.collection===1)r.zero=now;
  const bitmap=copy.transferToImageBitmap();
  r.frames.push({now,t,n,loaded:state?.trips.some(v=>v.carrying),bitmap});
  if(r.zero==null&&r.frames.length>40)r.frames.shift().bitmap.close();
 });
}


async function test(browser,w){
 const total=levels[0].ids.length;
 await play(browser,'sheen',w,{locale:'uz',seed:{[K.game]:last(0),[K.prefs]:prefs},init:async p=>{
  await p.addInitScript(recorder,{key:K.game,total});
  await p.addInitScript(k=>{
   const seed=sessionStorage.getItem('next-fixture');
   if(seed){localStorage.setItem(k,seed);sessionStorage.removeItem('next-fixture')}
  },K.game);
 }},async t=>{
  const {p,dir,g,tap,read,wait,shot,reload,write}=t;
  const arm=on=>p.evaluate(on=>window.arm(on),on);
  async function dump(name){
   const r=await p.evaluate(()=>{
    const recording=window.recording;window.recording=null;
    const output=document.createElement('canvas'),ctx=output.getContext('2d',{willReadFrequently:true});
    const frames=[];let prev=-1;
    for(const {t,bitmap,...frame} of recording.frames){
     if(t===prev){bitmap.close();continue}
     if(output.width!==bitmap.width||output.height!==bitmap.height){
      output.width=bitmap.width;output.height=bitmap.height;
     }
     ctx.clearRect(0,0,output.width,output.height);
     ctx.drawImage(bitmap,0,0);bitmap.close();
     if(ctx.getImageData(2,2,1,1).data[0]<10)continue;
     prev=t;frames.push({...frame,png:output.toDataURL()});
    }
    return {zero:recording.zero,up:recording.up,frames};
   });
   assert.ok(r.frames.length>=4&&r.zero!=null);
   const frames=r.frames.map(({now,n,loaded,png},i)=>{
    const file=name+'-'+String(i).padStart(3,'0')+'.png';
    fs.writeFileSync(path.join(dir,file),Buffer.from(png.split(',')[1],'base64'));
    return {ms:Math.round(now-r.zero),n,loaded,file};
   });
   write(name,{total,up:r.up,frames});console.log(w,name,frames.length,'frames',r.up);
  }
  async function albumTap(point,name){
   await arm(false);await tap(point);await wait(1100);await dump(name);
  }
  async function win(replay){
   if(replay){
    await p.evaluate(s=>sessionStorage.setItem('next-fixture',JSON.stringify(s)),{...last(0),collection:1,unlocked:1});
    await reload();
   }
   await tap(g.play);await arm(true);await tap(g.card(0,last(0).cards[0].lane));
   // WebView receives a real press/release pair through ADB. Start the
   // touch on delivery so the release lands while the highlight is visible.
   // The frame checker verifies both the actual release time and the light.
   const delay=browser.androidWebView&&t.touch?0:85;
   await p.waitForFunction(delay=>window.recording?.zero!=null&&performance.now()-window.recording.zero>=delay,delay,{timeout:30000,polling:'raf'});
  }
  await win(false);await wait(1060);await dump('win');await shot('settled');
  await win(true);await tap(g.album(96,602));await wait(420);await dump('replay');
  await albumTap(g.albumCard(0),'detail');
  await tap(g.album(180,600));await albumTap(g.albumBack,'back');
  await reload();
  await tap(g.albumTab);
  await albumTap(g.albumCard(0),'reload');
  await win(true);await tap(g.album(180,539));await wait(420);await dump('next');assert.equal((await read()).level,1);
  await reload();await tap(g.gear);await tap(g.panel(280,342));assert.equal((await read(K.prefs)).reducedMotion,true);
  await win(true);await wait(1050);await dump('reduced');
 });
 const py=require('child_process');
 py.execFileSync('python',['-B',path.join(__dirname,'check-postcard-frames.py'),path.dirname(require('./player.cjs').folder('sheen-'+w)),'--width',String(w)],{stdio:'inherit',windowsHide:true});
}
entry(module,async(browser,width)=>{for(const w of width?[+width]:[390,907])await test(browser,w)});
