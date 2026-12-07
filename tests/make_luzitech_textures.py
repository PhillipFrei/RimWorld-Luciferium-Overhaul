"""Rasterize the agreed geometric capsule design; standard-library only."""
from pathlib import Path
import math, struct, zlib
root=Path(__file__).resolve().parents[1]/'Textures/Things/Item/Drug'
root.mkdir(parents=True,exist_ok=True)
def chunk(kind,data):return struct.pack('>I',len(data))+kind+data+struct.pack('>I',zlib.crc32(kind+data)&0xffffffff)
for name,color in [('Psycast',(137,84,186)),('Defense',(52,123,200)),('Work',(220,173,57))]:
 rows=[]
 for y in range(128):
  row=bytearray()
  for x in range(128):
   samples=[]
   for dy in [.125,.375,.625,.875]:
    for dx in [.125,.375,.625,.875]:
     u=((x+dx-64)+(y+dy-64))/math.sqrt(2)
     v=((y+dy-64)-(x+dx-64))/math.sqrt(2)
     d=math.hypot(u,max(0,abs(v)-29))
     if d>22:samples.append((0,0,0,0));continue
     c=color if v<0 else (212,220,230)
     if d>19:c=tuple(int(a*.58) for a in c)
     elif -13<u<-8 and -36<v<-7:c=tuple(int(a*.45+255*.55) for a in c)
     samples.append((*c,255))
   a=sum(p[3] for p in samples)/16
   row.extend([round(sum(p[i]*p[3] for p in samples)/max(1,sum(p[3] for p in samples))) for i in range(3)]+[round(a)])
  rows.append(b'\0'+row)
 data=b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',128,128,8,6,0,0,0))+chunk(b'IDAT',zlib.compress(b''.join(rows)))+chunk(b'IEND',b'')
 (root/('Luzitech'+name+'.png')).write_bytes(data)
print('Generated three transparent capsule textures')
