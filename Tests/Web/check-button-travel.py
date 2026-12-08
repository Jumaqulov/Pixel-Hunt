"""Measure the moving Play inscription in actual idle/held WebGL captures."""
from pathlib import Path
import sys
from PIL import Image

folder = Path(sys.argv[1]) if len(sys.argv)>1 else Path('Builds/Buttons')
for width,height in [(320,568),(390,740),(907,510)]:
    wide=width>height
    w,h,x,y=(780,460,579,273) if wide else (360,620,180,458)
    scale=min(width/w,height/h)
    def point(a,b):
        return round(width/2+(a-w/2)*scale),round(height/2+(b-h/2)*scale)
    def label(name):
        im=Image.open(folder/f'{width}-{name}.png').convert('RGB')
        assert im.size==(width,height)
        area=im.crop((*point(x-85,y-21),*point(x+85,y+23)))
        rows=[j for j in range(area.height) for i in range(area.width)
              if max(area.getpixel((i,j)))<115]
        assert len(rows)>250, (width,name,'missing inscription')
        return sum(rows)/len(rows)
    rest=label('home')
    for action in (['held','keyboard-held'] if wide else ['held']):
        shift=label(action)-rest
        assert 5*scale < shift < 13*scale,(width,action,shift)
        print(width,action,round(shift,2),'CSS px down')
