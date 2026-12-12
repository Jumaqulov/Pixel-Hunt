/* Two release builds, identical 2x input schedule. Seed only an untouched unlocked
   board. All 70 selections go through Chrome's normal mouse input. */
const fs=require('fs'),path=require('path'),assert=require('assert/strict');
const file=n=>fs.readFileSync(path.join(__dirname,'../../Unity3D/Assets/Burrow',n+'.cs'),'utf8');
const palette=file('BerryPicture').match(/Symbols = "(\w+)"/)[1];
const cells=[...file('BerryPicture').matchAll(/"([A-Z]{36})"/g)].map(m=>m[1]).join('');
const cards=[...file('BerryDeck').matchAll(/\((\d+), '(.)', (\d+), (\d+)\)/g)].map(([,l,c,n,i])=>({lane:+l,pigment:palette.indexOf(c),size:+n,order:+i,seat:-1}));
if(cells.length!==36*44 || cards.length!==70){
 console.error('Historical 1.1.0 / 1.1.1 timing fixture requires the original 36x44 berry and 70 cards. For the current catalog use Tools/test_rules.ps1 -Pace.');
 process.exit(2);
}
const {launchBrowser}=require('./test-browser.cjs');
const key='pixelhunt.progress.v1',old=process.argv[2]==='old',name=old?'old':'new';
const url=process.env.PIXELHUNT_ORIGIN||'http://127.0.0.1:'+(old?8524:8523);
const out=process.env.PIXELHUNT_TEST_OUTPUT||require('os').tmpdir();
const save=(id,v)=>fs.writeFileSync(path.join(out,name+'-'+id+'.json'),JSON.stringify(v,null,2));
(async()=>{
 const browser=await launchBrowser({channel:'chrome',args:['--enable-gpu','--use-angle=d3d11','--disable-background-timer-throttling','--disable-renderer-backgrounding']});
 const p=await browser.newPage({viewport:{width:907,height:510}}),errors=[];
 p.on('pageerror',e=>errors.push(String(e)));p.on('console',m=>{if(m.type()==='error'||/Invalid PixelHunt checkpoint|Exception:/.test(m.text()))errors.push(m.text())});
 try{
 await p.addInitScript(({key,cards,old})=>{
   const level=old?3:5;
   localStorage.setItem(key,JSON.stringify({version:old?1:2,level,unlocked:level,collection:(1<<level)-1,preferred:-1,turn:0,fast:true,tutorialDone:true,nextLaunch:0,delivered:[],cards,trips:[]}));
   const put=Storage.prototype.setItem;
   window.logTrips={times:{},cap:{},samples:0};
   Storage.prototype.setItem=function(k,v){
     put.call(this,k,v);if(k!==key)return;
     const s=JSON.parse(v),now=performance.now(),log=window.logTrips,live=s.trips.filter(t=>!t.queued);
     if(!log.start && s.cards.some(c=>c.seat>=0)){log.start=now;log.last=now}
     if(!log.start)return;
     log.cap[log.previous||0]=(log.cap[log.previous||0]||0)+now-log.last;
     log.previous=live.length;log.last=now;log.samples++;
     for(const t of live)if(!log.times[t.target])log.times[t.target]=[now-log.start,t.path.length];
     if(s.delivered.length===1584&&!log.finish)log.finish=now;
   };
 },{key,cards,old});
 await p.goto(url+'/?play=timing');await p.locator('#loader').waitFor({state:'hidden',timeout:90000});await p.waitForTimeout(500);
 await require('./enter-game.cjs')(p);
 const b=await p.locator('canvas').boundingBox(),scale=Math.min(b.width/358,b.height/692),col=Math.min(b.width/scale-8,692*.525),dx=(col-6)/5;
 const read=()=>p.evaluate(k=>JSON.parse(localStorage.getItem(k)),key);
 let next=0,progress=-1,last=Date.now(),capture=false,mid=false;
 const shot=id=>p.screenshot({path:path.join(out,name+'-'+id+'.png')});
 await shot('start');
 while(true){
  let s=await read();assert.equal(s.level,old?3:5);assert.ok(s.fast);
  const n=s.delivered.length;if(n!==progress){last=Date.now();progress=n;}
  if(Date.now()-last>60000)throw Error('Stalled '+JSON.stringify([next,n,s.cards]));
  if(!capture&&n>4&&s.trips.some(t=>t.carrying)&&s.trips.some(t=>!t.carrying)){capture=true;save('inflight',s);}
  if(n>790&&!mid){mid=true;await shot('half');}
  if(n===1584){assert.equal(new Set(s.delivered).size,n);assert.equal(s.cards.length+s.trips.length,0);assert.ok(s.collection&(1<<s.level));assert.equal(next,70);break;}
  const c=s.cards.find(c=>c.order===next);
  if(c&&c.seat>=0 || !c&&next<70){console.log(new Date().toISOString(),name,'accepted',next++,'delivered',n);continue;}
  if(c&&s.cards.filter(x=>x.seat>=0).length<5){
    const depth=s.cards.filter(x=>x.lane===c.lane&&x.seat<0).indexOf(c);assert.ok(depth>=0&&depth<4);
    // Avoid even tapping a closed card. All cavities opened by pickups connect to the border.
    const gone=new Set([...s.delivered,...s.trips.filter(t=>t.carrying).map(t=>t.target)]),busy=new Set(s.trips.map(t=>t.target));
    const open=[...cells].some((v,i)=>v===palette[c.pigment]&&!gone.has(i)&&!busy.has(i)&&(i<36||i>=1548||i%36===0||i%36===35||[i+1,i-1,i+36,i-36].some(j=>gone.has(j))));
    if(open)await p.mouse.click(b.x+b.width/2+(c.lane-2)*dx*scale,b.y+b.height-(58+(3.5-depth)*42)*scale);
  }
  await p.waitForTimeout(180);
 }
 await p.waitForTimeout(320);await shot('finish');save('complete',await read());
 const log=await p.evaluate(()=>window.logTrips);save('trips',log);
 assert.equal(Object.keys(log.times).length,1584);assert.deepEqual(errors,[]);
 const paths=Object.values(log.times).map(t=>t[1]-1),mean=paths.reduce((x,y)=>x+y,0)/paths.length;
 const stats={browser:browser.version(),speed:2,ms:log.finish-log.start,order:'0..69',deliveries:1584,meanSteps:mean,maxSteps:Math.max(...paths),occupancyMs:log.cap,errors};
 save('summary',stats);console.log(stats);
 }catch(e){await p.screenshot({path:path.join(out,name+'-failed.png')});console.error(errors);throw e}finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
