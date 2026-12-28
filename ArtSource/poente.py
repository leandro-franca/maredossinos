"""Run on Atelier.blend with --export and a stage number (11 through 16).
The original cages stay intact. See ArtSource/README.md.
"""
import bpy,sys
from pathlib import Path
from math import atan2
assert '--export' in sys.argv
stage=int(sys.argv[-1])
assert 11<=stage<=16
source=Path(__file__).with_name('atelier.py')
exec(compile(source.read_text(encoding='utf8').split('if "--export" in __import__')[0],str(source),'exec'))
objects=[o for o in bpy.context.scene.objects if o.type=='MESH' and 'part' in o]
assert not bpy.context.scene.get('poente')
bpy.context.scene['poente']=stage
def bell(x,c,w):return exp(-((x-c)/w)**2)
def select(tag):
 global part,collection,offset
 ref=next(o for o in objects if o['part']==tag)
 part=tag;collection=ref.users_collection[0]
 x,z,y=ref.location;offset=(1000*x,1000*y,-1000*z)
def sculpt(o):
 tag=o['part']; label=o.name.split('.')[0]
 for vert in o.data.vertices:
  x,z,y=vert.co*1000;z=-z;a=atan2(x,z)
  if tag=='ATorso':
   x*=1-.092*bell(y,42,112)-.054*bell(y,355,100)
   z*=1-.047*bell(y,44,109)
   if label=='Gola':
    y+=.049*x-12*cos(2*a+.7)
    x*=.97
   if label=='Colo':x*=.89
  elif tag=='ASleeve':
   x*=.95+.086*bell(y,-70,60)
   z*=.935+.12*bell(y,-89,65)
  elif tag=='ATrouser':
   x*=1+.059*bell(y,-58,120)-.1*bell(y,-230,43)
   z*=1+.092*bell(y,-78,98)
   if stage>=13:
    y+=bell(y,-125,100)*(15*sin(2*a+1.7)+8*cos(a*4+.27))
    pleat=1+bell(y,-90,135)*(.044*sin(a*5+.02*y)+.027*sin(10*a-.021*y))
    x*=pleat;z*=pleat
  elif stage>=12 and (tag=='AHead' or (tag=='BHead' and stage>=16)) and o.get('blush'):
   old=tag=='BHead'
   x*=1-(.036 if old else .059)*bell(y,-99,40)
   if z>80:
    z+=bell(x,0,13)*bell(y,-46,19)*(6 if old else 3)
    z-=bell(abs(x),57,34)*bell(y,1,13)*2
    z+=bell(abs(x),72,39)*bell(y,-46,23)*1.9
    y+=bell(y,-151,25)*(1 if old else 5)
  elif stage>=12 and tag=='ABack':
   f=bell(y,-150,96)
   x+=f*(-15+8*sin(a*6));y+=f*(9*sin(6*a+.25)-9)
   z+=7*f*cos(3*a)
  elif stage>=12 and tag=='AFringe':
   y+=bell(y,40,45)*(6*sin(.061*x)-7-.034*x)
  elif stage>=13 and tag=='AForearm':
   x*=.86;z*=.86
  elif stage>=15 and tag=='BTorso':
   x*=1-.071*bell(y,35,100)-.036*bell(y,391,79)
   if label=='Colo':x*=.9
  elif stage>=15 and tag=='BForearm':
   x*=1+.108*bell(y,-55,89);z*=1+.083*bell(y,-60,90)
   y-=20*bell(y,-94,30)*(.5+.5*cos(a+.32))
  vert.co=(x*.001,-z*.001,y*.001)
 o.data.update()
for o in objects:sculpt(o)
if stage>=12:
 select('ABack')
 for j in range(14):
  a=1.4+j*.26;r=V((sin(a),0,cos(a)));t=V((cos(a),0,-sin(a)))
  end=r*(193+14*sin(j*2.1))+V((-89-18*sin(j),-145+26*sin(j*5),-53))
  pts=[(12,209,-54),r*180+V((0,162,-27)),r*220+V((-20,11,-37)),end,end+V((-34,-13+29*cos(j),-7))]
  curve(['271F29','211B25','2C222B'][j%3],pts,[1,21,21,13,.1],t,.46,1,'Nuca')
  if j%2:curve('463039',[V(p)+r*w for p,w in zip(pts,[0,14,10,6,0])],[.2,1.9,1,.6,.1],t,.4,1,'Fio de luz')
 select('AFringe')
 for s in [-1,1]:
  curve('261C25',[(s*81,161,137),(s*112,118,156),(s*152,47,127),(s*132,-51,117),(s*156,-97,94)],[1,10,8,4,.1],(1,0,0),.55,2,'Têmpora')
  curve('36222A',[(33,203,92),(s*54,142,198),(s*68,73,188),(s*42,28+12*s,171)],[1,11,6,.2],(1,0,0),.48,2,'Franja')
 select('AEyes')
 for s in [-1,1]:
  curve('79463A',[(s*28,14,166),(s*51,26,161),(s*82,22,155),(s*101,16,149)],[.2,1.35,1.1,.1],(0,1,0),.6,1,'Pálpebra')
  curve('392232',[(s*94,10,154),(s*101,9,152),(s*108,14,147)],[1.5,1.4,.1],(0,1,0),.6,1,'Cílio')
if stage>=13:
 # The reference leaves both arms bare between the rolled sleeve and the grip.
 for o in list(objects):
  if o['part']!='AForearm':continue
  if o.name.startswith('Couro'):
   objects.remove(o);bpy.data.objects.remove(o,do_unlink=True)
  else:o.data.materials[0]=bpy.data.materials['F5BF93']
 select('AForearm')
 loft('Cordão de pulso','6C3428',[(-129,43,45,0),(-127,47,49,0),(-120,47,49,0),(-118,43,45,0)],24)
 select('ATorso')
 for j in range(2):
  loft('Cinto','46262A' if j==0 else '86452B',[(h,174+e,148+e,0) for h,e in [(0,-5),(3,2),(15,3),(17,-5)]],48,1,lambda x,y,z,a:(x,y+11+j*37+(13-j*21)*sin(a+.5),z))
 curve('613125',[(-57,64,-146),(-88,72,-152),(-129,39,-149),(-108,1,-170),(-58,8,-170),(-68,46,-152)],[6,11,12,11,8,3],(0,1,0),.62,2,'Nó')
 for s in [-1,1]:
  curve('774329',[(-78,54,-144),(-76+s*32,32,-157),(-90+s*29,-31,-191),(-99+s*49,-78+s*23,-212)],[7,11,10,6],(1,0,0),.53,1,'Tira')
 select('ASleeve')
 for k in range(7):
  a=tau*k/7;r=V((sin(a),0,cos(a)));t=V((cos(a),0,-sin(a)))
  curve('25223D',[r*92+V((0,103,0)),r*126+V((0,41,0)),r*124+t*16+V((0,-52,0)),r*147+V((0,-98,0))],[.3,5,10,.2],t,.32,1,'Prega')
if stage>=15:
 select('BTorso')
 for s in [-1,1]:
  pts=[(s*73,457,45),(s*95,427,119),(s*66,376,154),(s*6,301,186),(-s*71,189,150),(-s*116,97,117)]
  curve('443443',pts,[9,12,13,14,11,3],(1,.43*s,0),.48,2,'Lapela')
  curve('B48551',[V(p)+V((s*9,0,4)) for p in pts],[.2,2,1.8,1.8,1,.15],(1,0,0),.64,1,'Viés')
 loft('Faixa de vinho','71232B',[(h,176+d,148+d,0) for h,d in [(-7,-6),(3,2),(20,5),(65,4),(73,0),(78,-9)]],44,1,lambda x,y,z,a:(x,y+12*sin(a-.62),z))
if stage>=16:
 select('BFringe')
 for s in [-1,1]:
  for k in range(4):
   curve(['DAC2AC','FFF0D7','BA9986','EFDBC1'][k],[(s*62,170,119),(s*(142+3*k),126,107),(s*(185+5*k),47,91),(s*(163+7*k),-40,104),(s*(176+8*k),-106+k*21,111)],[.15,3.4,3,1.8,.1],(1,0,0),.53,2,'Prata')
 select('BHead')
 for s in [-1,1]:
  curve('AC6A55',[(s*99,-1,143),(s*109,2,135),(s*119,8,122)],[.2,1.2,.1],(0,1,0),.5,2,'Olhar')
save_parts()
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(root/'ArtSource/Poente.blend'))
