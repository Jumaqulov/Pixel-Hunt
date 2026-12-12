"""Check actual 390px captures against projected top faces, not just game state."""
import json
import math
import re
from pathlib import Path
from PIL import Image

base=Path(__file__).resolve().parents[2]/'Builds'/'Visual'
rows=re.findall(r'"([A-Z]{36})"',(base.parents[1]/'Unity3D/Assets/Burrow/BerryPicture.cs').read_text())
if len(rows)!=44:
    raise SystemExit("Historical 1.2.0 capture check requires its original 36x44 BerryPicture.cs and Builds/Visual captures.")
for tag in ('before','after','overhead'):
    for speed in (1,2):
        stem=f'heart-390-{speed}x-'
        phases=json.loads((base/tag/(stem+'cycle.json')).read_text())
        assert len({v['target'] for v in phases.values()})==1
        assert phases['delivery']['delivered']==1 and not phases['walk']['carrying']
        assert all(phases[k]['carrying'] for k in ('pickup','lift','carry'))
        for k in phases:
            img=Image.open(base/tag/(stem+k+'.png')).convert('RGB')
            assert img.size==(390,740) and len(img.getcolors(1000000))>500
        print(tag,speed,'pickup / arrival ms',round(phases['pickup']['ms']),round(phases['delivery']['ms']))

for tag,pitch in [('after',72),('overhead',86)]:
    si,co=math.sin(math.radians(pitch)),math.cos(math.radians(pitch))
    for dense in (False,True):
        w,h,panel,name=(36,44,303,'berry-390-1x-hint') if dense else (7,7,200,'heart-390-1x-board')
        img=Image.open(base/tag/(name+'.png')).convert('RGB')
        scale=740/692
        cell=min(8.46/w,10.34/h)
        margin=max(.53,.88*cell)
        top,bottom=-h*cell/2-margin-.19,6.51
        px=min(min(390/scale-8,692*.525)*scale/(w*cell+2*margin+.38),
               (692-panel-33)*scale/((bottom-top)*si+.26*co))
        def center(r,c):
            return (195+(c-(w-1)/2)*cell*px,
                    (32+692-panel-1)*scale/2+(((r-(h-1)/2)*cell-(top+bottom)/2)*si-.075*co)*px)
        if dense:
            # Deduce open violet cells from the actual snapshot, excluding reservations.
            s=json.loads((base/tag/'berry-390-1x-state.json').read_text())['hint']
            empty=set(s['delivered'])|{t['target'] for t in s['trips'] if t['carrying']}
            busy={t['target'] for t in s['trips']}
            targets=[divmod(i,w) for i,symbol in enumerate(''.join(rows)) if symbol=='V' and i not in empty|busy
                     and any(j in empty for j in (i-w,i+w,i-1,i+1))]
        else:
            targets=[(r,c) for r in range(h) for c in range(w) if min(r,c,h-r-1,w-c-1)==0]
        assert targets
        def bright(x,y):
            r,g,b=img.getpixel((x,y))
            # The pulsing stroke has a full red channel throughout. The exposed
            # maple seams between unlit cells also have a warm hue, but peak lower.
            return r>=251 and g>=170
        def edge_score(row,col):
            x,y=center(row,col)
            dx,dy=cell*px/2,cell*px*si/2
            # Search within a pixel of the expected inner edge on each side.
            return sum(any(bright(round(x+sx*(dx-off)),round(y+sy*(dy-off))) for off in offsets)
                       for sx,sy in ((1,0),(-1,0),(0,1),(0,-1)))
        offsets=(.3,.9,1.5) if dense else (1,2,3)
        scores=[edge_score(r,c) for r,c in targets]
        print(tag,name,'aligned highlights',sum(v>=2 for v in scores),'/',len(scores),scores)
        assert all(v>=2 for v in scores)
        if not dense:
            assert all(edge_score(r,c)<2 for r in range(1,6) for c in range(1,6))
