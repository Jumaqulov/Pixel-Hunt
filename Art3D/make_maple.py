from pathlib import Path
import numpy as np
from PIL import Image
root=Path(__file__).resolve().parents[1]
n=768
y,x=np.mgrid[:n,:n]/n
rng=np.random.default_rng(943)
# Continuous periodic grain with gentle lateral growth and narrow board joints.
wave=x+.002*np.sin(y*2*np.pi)+.0014*np.sin(2*np.pi*(2*y+3*x))+.0007*np.sin(2*np.pi*(4*y-5*x))
coarse=np.zeros_like(x); fine=coarse.copy()
for freq in range(2,43):
 coarse+=np.cos(2*np.pi*freq*wave+rng.uniform(0,6.28))/(freq**.62)
for freq in range(50,248,3):
 fine+=np.cos(2*np.pi*freq*wave+rng.uniform(0,6.28))/(freq**.5)
joint=np.minimum(x*5%1,1-x*5%1)
tone=coarse*2.6+fine*2.1-11*np.exp(-(joint/.005)**2)+4*np.exp(-((joint-.010)/.005)**2)+rng.normal(0,.65,x.shape)
c=np.stack([240+tone*.48,202+tone*.83,154+tone],axis=2)
p=root/'Unity3D/Assets/Burrow/Resources'
p.mkdir(exist_ok=True)
Image.fromarray(np.uint8(np.clip(c,0,255))).save(p/'Maple.jpg',quality=87)
