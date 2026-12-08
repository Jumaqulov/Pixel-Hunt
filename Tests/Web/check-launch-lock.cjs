'use strict';
// Two actual Node processes, a synthetic event counter and no browser imports.
const assert=require('node:assert/strict');
const fs=require('node:fs'),path=require('node:path'),os=require('node:os');
const {execFile}=require('node:child_process');
const {promisify}=require('node:util');
const {setTimeout:delay}=require('node:timers/promises');
const {guardedStart}=require('./launch-lock.cjs');

async function until(test){
 const deadline=Date.now()+15000;
 while(!test()){
  if(Date.now()>deadline)throw Error('Timed out waiting for peer');
  await delay(25);
 }
}
async function worker(dir,id,scenario){
 const file=path.join(dir,'start.lock'),events=path.join(dir,'events');
 const record=action=>fs.appendFileSync(path.join(dir,'trace'),id+' '+action+'\n');
 let reads=0,started=false;
 function read(){
  record('read');
  // Inject the event during the first post-check, as late as possible.
  if(++reads===2&&id==='A'&&scenario==='event')fs.writeFileSync(events,'1');
  return {failed:fs.existsSync(events)?1:0,locked:0};
 }
 record('waiting');
 try{
  await guardedStart(async()=>{
   record('start');started=true;
   if(id==='A')await until(()=>fs.existsSync(path.join(dir,'release')));
   if(id==='A'&&scenario==='throw')throw Error('synthetic launch failure');
  },{file,read,settle:30});
  assert.notEqual(scenario,'event');
  record('playing');
  if(id==='A')await until(()=>fs.existsSync(path.join(dir,'second-done')));
 }catch(e){
  if(scenario==='event'){
   assert.match(e.message,/Stop browser tests/);
   assert.equal(started,id==='A');
  }else if(id==='A'&&scenario==='throw')assert.equal(e.message,'synthetic launch failure');
  else throw e;
  record('blocked');
 }
 if(id==='B')fs.writeFileSync(path.join(dir,'second-done'),'');
 record('done');
}
async function race(scenario){
 const dir=fs.mkdtempSync(path.join(os.tmpdir(),'pixelhunt-lock-'));
 const trace=path.join(dir,'trace');
 const lines=()=>fs.existsSync(trace)?fs.readFileSync(trace,'utf8').trim().split('\n'):[];
 const child=id=>promisify(execFile)(process.execPath,[__filename,dir,id,scenario],{windowsHide:true,timeout:22000});
 const a=child('A');
 await until(()=>lines().includes('A start'));
 const b=child('B');
 await until(()=>lines().includes('B waiting'));
 await delay(300);
 assert.ok(!lines().includes('B read'),'second pre-check ran outside the lock');
 fs.writeFileSync(path.join(dir,'release'),'');
 await Promise.all([a,b]);
 const log=lines();
 assert.equal(log.filter(s=>s==='A read').length,2);
 assert.ok(log.indexOf('B read')>log.lastIndexOf('A read'));
 assert.equal(log.includes('B start'),scenario!=='event');
 if(scenario==='clear')assert.ok(log.indexOf('B start')<log.indexOf('A done'));
 assert.ok(!fs.existsSync(path.join(dir,'start.lock')));
 console.log(scenario,'PASS',log.join(' / '));
 for(const name of ['trace','release','second-done','events']){
  const f=path.join(dir,name);
  if(fs.existsSync(f))fs.unlinkSync(f);
 }
 fs.rmdirSync(dir);
}
async function main(){
 if(process.argv[2])return worker(...process.argv.slice(2));
 for(const scenario of ['event','clear','throw'])await race(scenario);
}
main().catch(e=>{console.error(e);process.exitCode=1});
