"""Build the local comparison page from actual WebGL screenshots and timing samples."""
from pathlib import Path
import json
from statistics import median

base = Path(__file__).resolve().parents[1] / 'Builds' / 'Visual'
def stats(tag, scene):
    runs = [json.loads((base / tag / f'{scene}-1x-bench-{i}.json').read_text()) for i in range(1, 4)]
    assert all(r['browser'] == runs[0]['browser'] and r['gpu'] == runs[0]['gpu'] for r in runs)
    if scene.startswith('berry'):
        assert all(min(r['workers']) >= 18 for r in runs)
    return [median(r[k] for r in runs) for k in ('load','fps','p95')]

rows = []
for scene, title in [('heart-390','Candy Heart · 390 × 740'), ('berry-390','Berry Swirl · 390 × 740'),
                     ('berry-907','Berry Swirl · 907 × 510')]:
    a,b = (stats(tag,scene) for tag in ('before','after'))
    print(scene,a,b)
    rows.append('<tr><th>'+title+'</th>'+''.join(f'<td>{x:.1f} → {y:.1f}</td>' for x,y in zip(a,b))+'</tr>')
sizes=[(base/'before/PixelHunt-Web.zip').stat().st_size,(base.parent/'Release-1.2.0/PixelHunt-Web.zip').stat().st_size]
print('ZIP bytes',sizes)
html="""<!doctype html><html lang="uz"><meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>PixelHunt · Grafik taqqoslash</title>
<style>
*{box-sizing:border-box}body{margin:0;background:#172e32;color:#fff5da;font:16px/1.5 system-ui}
main{max-width:1060px;margin:auto;padding:24px}h1{font-size:clamp(28px,5vw,46px);margin:0}
p{color:#d1e4db;max-width:82ch}a{color:#93eadc}nav{display:flex;flex-wrap:wrap;gap:7px;margin:14px 0}
button{font:inherit;font-weight:600;cursor:pointer;color:inherit;background:#29484c;border:1px solid #668280;border-radius:20px;padding:6px 14px}
button[aria-pressed=true]{background:#ffd578;color:#392636;border-color:#ffd578}
section{display:grid;grid-template-columns:1fr 1fr;gap:14px;text-align:center}
figure{margin:0;min-width:0}figcaption{font-weight:bold;margin:8px}
img,video{width:100%;max-width:390px;display:block;margin:auto;border-radius:12px}
[hidden]{display:none}
.wide{grid-template-columns:1fr}.wide img{max-width:907px}
table{border-collapse:collapse;width:100%;min-width:610px;text-align:left}
td,th{padding:10px;border-bottom:1px solid #466062}article{overflow:auto}
@media(max-width:560px){main{padding:12px}section{gap:6px}button{font-size:14px}figcaption{font-size:13px}}
</style><main><h1>PixelHunt</h1><p>1.1.1 va 1.2.0 · Unity WebGL’dan olingan o‘yin kadrlari</p>
<nav id="choices" aria-label="Kadr"></nav><nav id="speeds" aria-label="Tezlik"></nav>
<section><figure><figcaption></figcaption><img alt="Birinchi kadr"><video hidden controls muted playsinline></video></figure>
<figure><figcaption></figcaption><img alt="Ikkinchi kadr"><video hidden controls muted playsinline></video></figure></section>
<nav><button id="play" hidden>Ikkalasini birga ko‘rish</button></nav>
<p id="note"></p><h2>Bir kompyuterda o‘lchangan natijalar</h2>
<article><table><thead><tr><th>O‘yin oynasi</th><th>Yuklanish, ms</th><th>Kadr/s</th><th>P95, ms</th></tr></thead>
<tbody>ROWS</tbody></table></article>
<p>Har bir katakda eski va yangi natija berilgan. Uchta urinishning medianasi olindi.
P95 kadrlar orasidagi vaqtning 95 foizi shu qiymatdan oshmaganini bildiradi.
Telefon o‘lchami Chrome’da taqlid qilindi. Natijalar Android qurilmasining tezligini ko‘rsatmaydi.</p>
<p>WebGL ZIP hajmi SIZE. <a href="../PixelHunt-1.2.0-QA.md">Batafsil hisobot</a> ·
<a href="http://127.0.0.1:8526/?play=1.2.0">O‘yinni ochish</a></p></main>
<script>
const names={video:'Video',board:'Doska',press:'Karta tanlandi',walk:'Yurish',pickup:'Olish',lift:'Ko‘tarish',carry:'Tashish',delivery:'Topshirish',restore:'Tiklash',angle:'Kamera',hint:'Berry · Yordam',busy:'Berry · chumolilar',desktop:'Keng oyna',lens:'Belgilar'};
let state='carry',speed=1;
const nav=(id,items,active,change)=>{const root=document.getElementById(id);root.replaceChildren();
 for(const [key,title] of Object.entries(items)){const b=document.createElement('button');b.textContent=title;b.setAttribute('aria-pressed',key===String(active));b.onclick=()=>{change(key);show()};root.append(b)}};
function show(){
 const angle=state==='angle',wide=state==='desktop',lens=state==='lens',berry=wide||lens||['hint','busy'].includes(state);
 nav('choices',names,state,k=>state=k);nav('speeds',berry||angle?{}:{1:'1×',2:'2×'},speed,k=>speed=k);
 document.querySelector('section').classList.toggle('wide',wide);
 const name=angle?'heart-390-1x-board':berry?'berry-'+(wide?907:390)+'-1x-'+(wide?'hint':state):'heart-390-'+speed+'x-'+state;
 document.querySelectorAll('figure').forEach((f,i)=>{
 f.firstChild.textContent=lens?(i?'Bosib turganda':'Oddiy ko‘rinish'):angle?(i?'72° · qiya':'86° · tepadan'):(i?'1.2.0 · yangi':'1.1.1 · oldin');
 const img=f.querySelector('img'),video=f.querySelector('video');
 img.hidden=state==='video';video.hidden=!img.hidden;video.pause();
 if(img.hidden)video.src=(i?'after':'before')+'/heart-'+speed+'x.mp4';
 else img.src=lens?'after/berry-390-1x-'+(i?'lens':'released')+'.png':(i?'after':angle?'overhead':'before')+'/'+name+'.png'});
 const play=document.getElementById('play');play.hidden=state!=='video';
 play.onclick=()=>document.querySelectorAll('video').forEach(v=>{v.currentTime=0;v.play()});
 document.getElementById('note').textContent=angle?'Bir xil yangi material va oyna o‘lchami. Faqat kamera burchagi o‘zgaradi.':berry||state==='restore'?'Harakatdagi kadrlar orasida kichik vaqt farqi bo‘lishi mumkin.':'Kadrlar birinchi chumolining o‘yin hodisalari bo‘yicha tanlangan.'}
show();
</script></html>"""
(base/'compare.html').write_text(html.replace('ROWS',''.join(rows)).replace('SIZE',' → '.join(f'{s:,}'.replace(',',' ') for s in sizes)+' bayt'),encoding='utf-8')
