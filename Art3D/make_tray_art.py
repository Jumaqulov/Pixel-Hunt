"""Bake original game-control textures for a small varnished toy puzzle."""
from pathlib import Path
import re
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
root=Path(__file__).resolve().parents[1]
dest=root/'Unity3D/Assets/Burrow/Resources/TrayArt'
dest.mkdir(exist_ok=True)
palette=re.findall(r'"(#[0-9A-F]{6})"',(root/'Unity3D/Assets/Burrow/BerryPicture.cs').read_text())
def rgb(s):return tuple(bytes.fromhex(s[1:]))
def mix(a,b,t):return tuple(round(x*(1-t)+y*t) for x,y in zip(a,b))
def render_chip(s):
    base=rgb(s); white=(255,250,244); dark=(50,27,51)
    w,h=180,114
    im=Image.new('RGBA',(w,h)); d=ImageDraw.Draw(im)
    def rr(b,r,c):d.rounded_rectangle(b,r,fill=c)
    rr((2,6,177,112),18,(115,75,53,115))
    rr((2,1,177,108),17,mix(base,dark,.57))
    rr((5,3,174,104),15,mix(base,white,.65))
    rr((5,11,174,106),15,mix(base,dark,.24))
    # A curved gradient face with a bright upper bevel and a deeper rim.
    mask=Image.new('L',(w,h));ImageDraw.Draw(mask).rounded_rectangle((9,8,170,97),12,fill=255)
    yy,xx=np.mgrid[:h,:w];shine=(.13+.20*np.exp(-((yy-11)/13)**2)+.09*np.exp(-((xx-24)/60)**2))*np.maximum(0,1-yy/145)
    arr=np.uint8(np.clip(np.array(base)+(np.array(white)-base)*shine[...,None],0,255))
    im.paste(Image.fromarray(arr),(0,0),mask)
    rr((61,3,121,12),4,mix(base,dark,.48))
    d.line((63,12,118,12),fill=mix(base,white,.55),width=2)
    d.arc((10,10,31,29),175,274,fill=mix(base,white,.81),width=3)
    d.line((24,101,153,101),fill=mix(base,white,.23),width=2)
    # Small embossed pixel flower, away from the quantity.
    for x,y in ((23,51),(30,45),(36,51),(30,58)):
        rr((x,y,x+5,y+5),1,mix(base,dark,.15))
    return im
for i,s in enumerate(palette):render_chip(s).save(dest/f'box{i:02}.png')
def icon(name,motif):
    im=Image.new('RGBA',(128,136));d=ImageDraw.Draw(im)
    d.ellipse((6,10,122,132),fill=(84,52,62,150))
    d.ellipse((5,2,122,124),fill='#955825',outline='#FFF0B8',width=4)
    d.ellipse((10,6,117,116),fill='#F49B24',outline='#FFC658',width=3)
    d.ellipse((15,10,112,105),fill='#FFAF38')
    d.arc((16,11,112,109),193,283,fill='#FFE093',width=4)
    def arrow(points):
        d.polygon([(x,y+4) for x,y in points],fill='#A2641F');d.polygon(points,fill='#FFF8DC')
    if motif=='speed':
        for x in [29,56]:arrow([(x,34),(x+35,60),(x,86)])
    elif motif=='hint':
        d.ellipse((42,27,87,73),fill='#835328');d.ellipse((41,23,86,69),fill='#FFF6D9')
        d.rounded_rectangle((50,61,76,82),5,fill='#FFF6D9');d.rounded_rectangle((52,85,74,90),3,fill='#82562F')
        for x1,y1,x2,y2 in [(29,38,24,34),(63,16,63,12),(99,36,104,32)]:d.line((x1,y1,x2,y2),fill='#FFF7D7',width=4)
    else:
        d.arc((33,32,93,90),-150,169,fill='#875A2C',width=10);d.arc((33,28,93,86),-150,169,fill='#FFF8DC',width=10)
        arrow([(23,34),(52,27),(45,51)])
    im.save(dest/(name+'.png'))
for name in ['speed','hint','restart']:icon(name,name)
from PIL import ImageFont
font=ImageFont.truetype(str(dest.parent/'LilitaOne-Regular.ttf'),49)
sheet=Image.new('RGBA',(960,256));d=ImageDraw.Draw(sheet)
for n in range(40):
    x=(n%10)*96+48;y=(n//10)*64+30
    d.text((x,y+2),str(n),font=font,anchor='mm',fill='#582E41',stroke_width=3,stroke_fill='#582E41')
    d.text((x,y),str(n),font=font,anchor='mm',fill='#FFFDF7',stroke_width=2,stroke_fill='#482D3F')
sheet.save(dest/'numbers.png')
pad=Image.new('RGBA',(40,48));d=ImageDraw.Draw(pad)
d.arc((10,2,31,30),177,365,fill='#FBEAD2',width=5)
d.rounded_rectangle((6,19,35,43),6,fill='#604A4C',outline='#E3D1BB',width=3)
d.ellipse((18,26,23,31),fill='#F5E5CA');d.line((20,29,20,34), fill='#F5E5CA',width=2)
pad.save(dest/'lock.png')
