from pathlib import Path
import sys
from PIL import Image
import numpy as np
p=Path(sys.argv[1])
f=p/'20261219-000758'
def load(x):return np.asarray(Image.open(x).convert('RGB'),dtype=np.int16)
def compare(a,b):
 d=np.abs(load(a)-load(b)).max(axis=2)
 return f"{a.stem} / {b.stem}  px(|delta|>8)={np.sum(d>8)}   max={d.max()}"
for a,b in [('Lit','Frente'),('Frente','SemLinha'),('Lateral','Normal'),('Lateral','LateralOposta'),('Frente','Azul'),('Frente','SemRecorte'),('Escuro','SemReflexo'),('Escuro','SemEstrelas'),('Repouso','Pico')]:
 print(compare(f/(a+'.png'),f/(b+'.png')))
for n in [1,5]:
 for m in ['Lit','SemLinha','SemFace','SemRecorte','SemReflexo','SemEstrelas','Pico']:
  print(compare(p/'Player'/f'{n}_Anime.png',p/'Player'/f'{n}_{m}.png'))
for folder in [f,p/'Player',p/'Movimento']:
 count=0
 for path in folder.glob("*.png"):
  a=load(path)
  if np.ptp(a)<10:print("blank",path.name)
  if np.sum((a[:,:,0]>245)&(a[:,:,2]>245)&(a[:,:,1]<10))>10:print("magenta",path.name)
  count+=1
 print(folder.name,count)
for seq in ('Giro','Luz'):
 images=sorted(f.glob(seq+'*.png'))
 ds=[np.mean(np.abs(load(a)-load(b))) for a,b in zip(images,images[1:])]
 print(seq,len(images),'mean abs change mean / max',np.mean(ds),max(ds))
for s in ('FullHD','QHD'):
 print(s,Image.open(f/(s+'.png')).size)
for img in sorted((p.parents[2]/'Assets/Personagens/Ayame/Estudio06p/NPR/Mascaras').glob('*.png')):
 m=np.array(Image.open(img).convert('RGBA'))
 print(img.name, m.shape, 'channels min',m.min(axis=(0,1)),'max',m.max(axis=(0,1)))
 if img.stem=='Estrelas':print('star blue IDs',np.unique(m[:,:,2]))
 if img.stem=='Regioes':print('red IDs',np.unique(m[:,:,0]))

