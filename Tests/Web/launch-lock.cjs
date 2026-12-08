'use strict';
const fs=require('node:fs/promises');
const path=require('node:path');
const {setTimeout:delay}=require('node:timers/promises');
const {counts,requireQuiet}=require('./windows-logon-events.cjs');

// One file per Windows account, shared across checkouts and Node processes.
// Exclusive creation is atomic. Never steal an old lock on a timeout: a slow
// launch or a crashed parent may have left a browser starting in the background.
function accountLock(){
 const root=process.env.LOCALAPPDATA;
 if(!root || !path.isAbsolute(root))throw Error('Cannot locate per-account launch lock');
 return path.join(root,'PixelHunt-Playwright-start.lock');
}
async function acquire(file){
 const deadline=Date.now()+90000;
 for(;;){
  try{return await fs.open(file,'wx')}
  catch(e){
   if(e.code!=='EEXIST')throw e;
   if(Date.now()>=deadline)throw Error('Browser launch still locked: '+file);
   await delay(100);
  }
 }
}

// The callback finishes after process verification, before the test creates
// any pages. A waiting process must read the log again after acquiring the lock.
async function guardedStart(start,{file=accountLock(),read=counts,settle=5000}={}){
 const handle=await acquire(file);
 try{
  await handle.writeFile(String(process.pid));
  requireQuiet(read());
  try{return await start()}
  finally{
   // Even a rejected Playwright launch may have already spawned a process.
   await delay(settle);
   requireQuiet(read());
  }
 }finally{
  await handle.close();
  await fs.unlink(file);
 }
}
module.exports={guardedStart};
