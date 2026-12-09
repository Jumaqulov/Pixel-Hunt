'use strict';
const {entry,play,K,assert}=require('./player.cjs');
entry(module,async(browser,width)=>{
 for(const [w,locale,next] of [[320,'uz-UZ','ru'],[390,'ru-RU','en'],[907,'en-US','uz']]){
  if(width&&+width!==w)continue;
  await play(browser,'languages',w,{locale},async t=>{
   const {p,tap,g,read,raw,shot,reload,key}=t;
   const check=async lang=>{
    assert.equal(await p.locator('html').getAttribute('lang'),lang);
    assert.match(await p.locator('canvas').getAttribute('aria-label'),{en:/arrow keys/,ru:/стрелки/,uz:/strelkalar/}[lang]);
    assert.match(await p.locator('#loader span').textContent(),{en:/Loading/,ru:/Загрузка/,uz:/yuklanmoqda/}[lang]);
   };
   await check(locale.slice(0,2));await tap(g.gear);
   for(const lang of ['uz','en','ru',next]){
    await tap(g.panel({uz:80,en:180,ru:280}[lang],95));await check(lang);
    if(lang!==next)await shot(lang);
   }
   assert.equal(await raw(K.lang),next);await reload();await check(next);
   await tap(g.play);await tap(g.card(0,0));await key('p');const s=await read();
   await tap(g.panel(180,235));await tap(g.panel(next==='en'?80:180,95));
   await tap(g.panel(180,430));await shot('switched');assert.deepEqual(await read(),s);
   await check(next==='en'?'uz':'en');
  });
 }
 if(!width)await play(browser,'fallback',320,{locale:'fr-FR',seed:{[K.lang]:'??'}},async({p})=>{
  assert.equal(await p.locator('html').getAttribute('lang'),'en');
 });
});
