// Share only the executable. Each case still creates and closes its own context.
const {withChrome}=require('./test-browser.cjs');
const suites=['menus','buttons','languages','rules','postcard-sheen'];
withChrome(async browser=>{
 for(const name of suites){
  console.log('Running',name);
  await require('./check-'+name+'.cjs')(browser);
  if(browser.contexts().length)throw Error(name+' left a browser context open');
 }
}).catch(e=>{console.error(e);process.exitCode=1});
