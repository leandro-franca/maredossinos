"""Blender -b ArtSource/Travessia.blend --python-exit-code 1 --python ArtSource/aurora.py -- --export"""
import bpy,sys
from math import atan2
from pathlib import Path
assert '--export' in sys.argv
src=Path(__file__).with_name('atelier.py')
exec(compile(src.read_text(encoding='utf8').split('if "--export" in __import__')[0],str(src),'exec'))
assert bpy.context.scene.get('poente')==16 and not bpy.context.scene.get('aurora')
objects=[o for o in bpy.context.scene.objects if o.type=='MESH' and 'part' in o]
def select(tag):
 global part,collection,offset
 ref=next(o for o in objects if o['part']==tag)
 part=tag;collection=ref.users_collection[0]
 x,z,y=ref.location;offset=(1000*x,1000*y,-1000*z)
def g(x,c,w):return exp(-((x-c)/w)**2)
for o in objects:
 tag=o['part'];old=tag[0]=='B';kind=tag[1:];label=o.name.split('.')[0]
 if kind in ('Left','Right','Open'):continue
 for v in o.data.vertices:
  x,z,y=v.co*1000;z=-z;a=atan2(x,z);u=abs(x)
  if kind=='Head' and o.get('blush'):
   # Soften the jaw and move the cheek planes without disturbing eye sockets.
   x*=1+(.027 if old else .064)*g(y,-104,42)-.016*g(y,19,39)
   if z>65:
    z+=g(u,77,32)*g(y,-35,23)*2.4+g(u,0,17)*g(y,-38,31)*2.1
    z-=g(u,51,42)*g(y,4,13)*1.4+g(u,9,16)*g(y,-70,9)*1.7
    y+=g(y,-150,24)*(2 if old else 6)
  elif kind=='Head' and label.startswith('Linho'):
   y+=1.85*sin(a*3+.06*y);z+=.83*cos(a*4)
  elif kind=='Brows':
   y+=2.7-2.8*g(u,93,19)
  elif kind=='Torso':
   if label=='Colo':x*=1.04;z*=1.04
   elif y>100:
    x*=1-.047*g(y,316,103)+.042*g(y,160,65)
    y-=g(u,193,40)*g(y,403,57)*13
    if label=='Casaco':z*=1+.038*g(y,186,104)*sin(5*a+.012*y)
  elif kind=='Sleeve':
   puff=1-.092*g(y,58,82)+.056*g(y,-93,36)
   x*=puff;z*=puff
   y+=g(y,-105,63)*(8*cos(a*3)+5*sin(5*a))
  elif kind=='Forearm':
   if old and math.hypot(x,z)>82:
    # The underside of the cuff falls in a bell shape, including the existing trim.
    y-=g(y,-72,85)*(9+12*cos(a-.68))
    z*=1+.066*g(y,-49,102)
   elif not old:
    x*=1-.051*g(y,-44,55)+.026*g(y,67,45)
    z*=1+.045*g(y,83,56)
  elif kind=='Trouser':
   if not old:
    fold=1-.072*g(y,-211,48)+.046*g(y,-138,48)+.038*sin(3*a+.017*y)*g(y,-115,75)
    x*=fold;z*=fold
    y+=g(y,-134,64)*11*sin(a*2+.025*y)
  elif tag=='ABack':
   low=g(y,-129,82)
   x+=low*(-19+10*sin(a*7));y+=low*(16*cos(5*a+.76)+9)
   z+=low*(-12+9*sin(a*4))
  elif tag=='AFringe':
   y+=g(y,34,56)*(5+4*cos(x*.057))
  elif tag=='BBack' and y>50:
   y+=6*g(y,165,66)*cos(4*a)
  v.co=x*.001,-z*.001,y*.001
 o.data.update()
for s in (-1,1):
 select('AEyes')
 def eye(x,y,d):return (x*s,y,163-.00176*x*x+d)
 for j in range(3):
  x=83+j*6
  curve('36212A',[eye(x,15-j*2,10),eye(x+5,16-j*2,10),eye(x+11,19-j*2,9),eye(x+15,23-j*2,8)],[1.7,2,1,.1],(0,1,0),.54,1,'Cílio externo')
 for actor in 'AB':
  select(actor+'Head')
  curve('ECB38A' if actor=='A' else 'D89E7D',[(s*141,-48,23),(s*158,-27,24),(s*161,7,18),(s*143,17,14)],[1,4,3,.1],(0,0,1),.59,1,'Contorno da orelha')
  curve('A35045',[(0,-90,158),(s*13,-89,158),(s*25,-91,155),(s*34,-94,150)],[.44,1.1,.74,.1],(0,1,0),.55,1,'Arco do lábio')
 select('BFringe')
 for j in range(3):
  curve(['E9D3BB','C8AC9A','FFF0D7'][j],[(s*64,186,102),(s*(151+j*4),130,110),(s*(182+j*6),49,84),(s*(171+j*8),-29,98),(s*(128+j*18),-81-j*11,111)],[.3,4.4-j,3,1.7,.1],(1,0,0),.43,1,'Fio de luar')
select('ABack')
for j in range(12):
 a=1.49+j*.301;r=V((sin(a),0,cos(a)));t=V((cos(a),0,-sin(a)))
 end=r*(212+10*sin(j*4))+V((-108+18*cos(2*j),-107+25*sin(j*3.7),-47))
 pts=[(-12,212,-64),r*182+V((0,160,-23)),r*245+V((-18,49,-32)),end,end+V((-47,-14+27*cos(j),-9))]
 curve(['261C26','211A24','30222D'][j%3],pts,[1,17,24,11,.1],t,.44,1,'Camada ao vento')
 if j%2==0:
  curve('57323A',[V(p)+r*q for p,q in zip(pts,[0,9,12,6,0])],[.1,1.4,1.7,1,.1],t,.5,1,'Borda de luz')
select('AFringe')
for j in range(3):
 curve('251B24',[(39,202,-51),(-11,239,-60),(-97,274-j*7,-43),(-199,277-j*9,-60),(-237,227+j*5,-87)],[1,3+j,4,1.9,.1],(0,1,0),.61,2,'Redemoinho')
for actor in 'AB':
 select(actor+'Torso')
 for s in (-1,1):
  curve('766044' if actor=='B' else '524762',[(s*92,441,67),(s*111,407,116),(s*57,323,168),(s*4,234,179),(-s*58,165,150)],[.1,2.6,2.5,1.8,.1],(1,0,0),.5,1,'Debrum')
 select(actor+'Sleeve')
 for j in range(9):
  a=tau*j/9;r=V((sin(a),0,cos(a)));t=V((cos(a),0,-sin(a)))
  curve('3E3037' if actor=='B' else '292339',[r*112+V((0,-46,0)),r*129+V((0,-84,0)),r*149+t*10+V((0,-96,0)),r*129+t*22+V((0,-118,0))],[.1,4,5,.1],t,.32,1,'Manga dobrada')
bpy.context.scene['aurora']=153
bpy.context.preferences.filepaths.save_version=0
save_parts()
bpy.ops.wm.save_as_mainfile(filepath=str(root/'ArtSource/Aurora.blend'))

