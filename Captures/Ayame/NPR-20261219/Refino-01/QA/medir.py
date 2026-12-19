import numpy as np
from pathlib import Path
from PIL import Image
import sys
p=Path(sys.argv[1])
def read(f): return np.asarray(Image.open(p/(f+'.png')).convert('RGB'),dtype=np.int16)
for name in ['Rosto','Corpo','Jogo','Costas','TresQuartos']:
    off=read(name+'0')
    bg=np.all(off==off[0,0],axis=-1)
    print(name,'pixels de tinta distintos do controle, delta RGB máximo > 12 em 255')
    for i in (1,2):
        d=np.abs(read(name+str(i))-off).max(-1)>12
        print(('inicial','refinado')[i-1],d.sum(),'exterior',(d&bg).sum(),'interior',(d&~bg).sum())
for a,b in [('Distancia','Jogo2'),('DistanciaPico','Jogo2'),('Frente','Corpo2'),('Verso','Costas2')]:
    if not (p/(a+'.png')).exists(): continue
    d=(read(a)-read(b)).max(-1)
    print(a,'pixels de brilho > 12, > 40, > 80',*((d>val).sum() for val in [12,40,80]), 'max',d.max())
for rev in (0,1):
    off=read('SemBrilhoCostas' if rev else 'SemBrilho')[305:868,470:1450]
    t=range(150,239,3) if rev else range(0,93,3)
    files=[p/('Brilho%03d.png'%i) for i in t]
    if not all(f.exists() for f in files):continue
    stack=np.stack([(read(f.stem)[305:868,470:1450]-off).max(-1) for f in files])
    active=(stack.max(0)>50)
    print('costas' if rev else 'frente','pixels com pico > 50',active.sum(),'voltam a delta <=2',(active & (stack.min(0)<=2)).sum())
    print('amostras de brilho > 40',list(zip(t,[int(v) for v in (stack>40).sum(axis=(1,2))])))

