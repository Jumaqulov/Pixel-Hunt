"""Generate original title lettering and a small menu icon atlas. Requires Pillow."""
from math import cos,sin,pi
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
out=Path(__file__).resolve().parents[1]/'Unity3D/Assets/Burrow/Resources'
ink='#48263C'
cream='#FFF4D6'
font=ImageFont.truetype(str(out/'LilitaOne-Regular.ttf'),320)
logo=Image.new('RGBA',(1800,500))
draw=ImageDraw.Draw(logo)
words=[(65,'Pixel','#05BFC7','#A9FFFF','#08728B'),(65+font.getlength('Pixel')+14,'Hunt','#FFB220','#FFF495','#D26317')]
for offset,w,col in [(18,27,cream),(0,27,cream),(18,19,ink),(0,19,ink)]:
    for x,word,*_ in words:
        draw.text((x,offset+25),word,fill=col,font=font,stroke_width=w,stroke_fill=col)
for x,word,face,light,dark in words:
    for offset,w,col in [(9,2,dark),(0,1,light),(5,0,face)]:
        draw.text((x,offset+25),word,fill=col,font=font,stroke_width=w,stroke_fill=col)
    # Each letter catches the same softbox along the top.
    mask=Image.new('L',logo.size)
    ImageDraw.Draw(mask).text((x,30),word,font=font,fill=255,stroke_width=0,stroke_fill=255)
    for y in range(60,222):
        t=.48*max(0,(222-y)/162)
        draw.bitmap((0,y),mask.crop((0,y,logo.width,y+1)),fill=tuple(round(int(face[k:k+2],16)*(1-t)+int(light[k:k+2],16)*t) for k in (1,3,5)))
logo=logo.crop(logo.getbbox())
logo.resize((900,round(900*logo.height/logo.width)),Image.Resampling.LANCZOS).save(out/'MenuTitle.png',optimize=True)

icons=Image.new('RGBA',(700,100))
for n in range(7):
    tile=Image.new('RGBA',(400,400))
    d=ImageDraw.Draw(tile)
    def poly(points,col=ink):d.polygon([(4*x,4*y) for x,y in points],fill=col)
    def oval(x,y,r,col):d.ellipse(((x-r)*4,(y-r)*4,(x+r)*4,(y+r)*4),fill=col)
    def rect(x,y,w,h,r,col):d.rounded_rectangle((4*x,4*y,4*(x+w),4*(y+h)),radius=4*r,fill=col)
    if n==0:
        poly([(19,4),(93,50),(19,96)])
        poly([(29,22),(75,50),(29,78)],cream)
    if n==1:
        rect(9,9,82,82,12,ink);rect(16,16,68,68,7,cream);rect(22,22,56,46,4,'#57C5D4')
        oval(62,35,8,'#FFD953')
        poly([(22,68),(22,56),(39,38),(56,57),(65,49),(78,60),(78,68)],'#387C55')
    if n==2:
        for i in range(8):
            a=i*pi/4
            poly([(50+x*cos(a)-y*sin(a),50+x*sin(a)+y*cos(a)) for x,y in [(26,-12),(46,-9),(46,9),(26,12)]])
        oval(50,50,36,ink);oval(50,50,19,cream);oval(50,50,12,ink)
    if n==3:
        d.arc((44,44,356,356),-112,167,fill=ink,width=55)
        poly([(13,6),(56,43),(9,54)])
    if n==4:
        poly([(2,46),(50,5),(98,46),(84,46),(84,89),(57,89),(57,59),(43,59),(43,89),(16,89),(16,46)])
    if n==5:poly([(5,50),(46,9),(56,20),(34,42),(91,42),(91,58),(34,58),(56,80),(46,91)])
    if n==6:poly([(3,52),(15,40),(39,65),(83,15),(97,28),(40,88)])
    icons.paste(tile.resize((100,100),Image.Resampling.LANCZOS),(100*n,0))
icons.save(out/'MenuIcons.png',optimize=True)
