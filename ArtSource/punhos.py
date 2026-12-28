"""Blender -b ArtSource/Poente.blend --python-exit-code 1 --python ArtSource/punhos.py -- --export"""
from pathlib import Path
import sys
assert '--export' in sys.argv
src=Path(__file__).with_name("atelier.py")
exec(compile(src.read_text(encoding="utf8").split('if "--export" in __import__')[0],str(src),'exec'))
assert bpy.context.scene.get('poente')==16
objects=[o for o in bpy.context.scene.objects if o.type=='MESH' and 'part' in o]
def sweep(label,c,sp,axis=(0,1,0),n=10):
 P=[V(r[:3]) for r in sp];u=V(axis);rows=[]
 for j,r in enumerate(sp):
  t=(P[min(len(P)-1,j+1)]-P[max(0,j-1)]).normalized()
  u=(u-t*u.dot(t)).normalized();assert u.length>.9
  v=t.cross(u)
  rows.append([P[j]+u*(r[3]*cos(tau*k/n))+v*(r[-1]*sin(tau*k/n)) for k in range(n)])
 return tube(label,c,rows,1)
def sculpt(opened):
 sweep('Palma',skin,[(s*21,-6,-59,22,26),(s*24,-5,-46,24,31),(s*32,-3,-35,21,44),(s*39,0,-19,15,49),(s*41,2,1,16,49),(s*39,3,19,13,47),(s*34,5,31,10,40),(s*32,5,34,4,30)],(1,0,0),16)
 for i,(name,y,w) in enumerate(zip(['Indicador','Médio','Anelar','Mínimo'],[36,12,-11,-32],[12.7,13,12,10.9])):
  a=[1,1.5,0,-2][i];end=[-1,-6,-3,5][i]
  row=[(42,y,-10,w,14),(43,y,10,w*1.11,14),(38,y,26,w*1.04,13),(26,y,36+a,w,12),(10,y,40+a,w*.94,11.7),(-7,y+.8,39+a,w*.97,11.4),(-20,y+2,34,w*.91,10.4),(-32,y+3,23,w*.88,10.3),(-36,y+4,11,w*.83,9.6),(-36,y+4,end,w*.77,8.8),(-34,y+4,end-4,4,5),(-33,y+4,end-5,1,1)]
  nailrow=[(-44,y+4,14,2,1),(-45,y+4,12,6,1.3),(-45,y+4,end+4,6,1.3),(-44,y+4,end+1,3,1)]
  crease=[(23,y-6,48+a,.15),(20,y-2,49.6+a,.82),(20,y+3,49.5+a,.65),(22,y+6,48+a,.1)]
  if opened:
   length=[.94,1,.92,.76][i];spread=[6,2,-2,-8][i]
   xz=[(42,-10),(43,10),(40,26),(37,38),(33,50),(29,61),(24,71),(18,80),(12,86),(6,91),(3,93),(1,94)]
   def point(j):
    x,z=xz[j]
    return x+(i-1)*min(1,j/9)*1.4,y+spread*j/11,26+(z-26)*length if j>2 else z
   row=[(*point(j),*r[3:]) for j,r in enumerate(row)]
   nailrow=[(x+7,yy,z+6,w0,h0) for j,(_,_,_,w0,h0) in enumerate(nailrow,7) for x,yy,z in [point(j)]]
   crease=[(47,y-5,40,.15),(47,y-1,42,.82),(47,y+4,43,.65),(47,y+7,41,.1)]
  if not opened:
   # Wrap the middle phalanges in contact with the oval binding.
   row=[(x*.908,y,z*.902,w,h) for x,y,z,w,h in row]
   nailrow=[(x*.94,y,z*.902,w,h) for x,y,z,w,h in nailrow]
   crease=[(x*.908,y,z*.902,w) for x,y,z,w in crease]
  sweep(name,skin,[(s*x,*r) for x,*r in row])
  sweep('Unha',nail,[(s*x,*r) for x,*r in nailrow],n=8)
  sweep('Dobra',line,[(s*x,*r) for x,*r in crease],(0,0,1) if opened else (1,0,0),6)
 sweep('Polegar',skin,[(s*29,5,-34,18),(s*26,28,-38,21),(s*15,45,-38,18),(s*-7,47,-36,15),(s*-26,45,-31,15),(s*-43,36,-18,13),(s*-54,24,0,12),(s*-56,23,12,10),(s*-55,21,16,6),(s*-54,21,17,2)],n=12)
 sweep('Unha do polegar',nail,[(-62*s,30,-3,3,1),(-65*s,28,0,7,1.6),(-67*s,24,9,7,1.6),(-65*s,22,13,4,1)])
for old in (False,True):
 skin,nail,line=('E3AB84','F1BE9F','AB6751') if old else ('F5BF93','FFCFAB','BB7053')
 for s in [1,-1]:
  part=('B' if old else 'A')+('Right' if s==1 else 'Left')
  prev=[o for o in objects if o['part']==part]
  collection=prev[0].users_collection[0]
  x,z,y=prev[0].location;offset=(1000*x,1000*y,-1000*z)
  for o in prev:objects.remove(o);bpy.data.objects.remove(o,do_unlink=True)
  pos=len(objects);sculpt(False)
  for o in objects[pos:]:
   for v in o.data.vertices:
    radius=math.hypot(v.co.x,v.co.y)
    if radius<.0269:
     v.co.x*=.0269/radius;v.co.y*=.0269/radius
   o.data.update()
  if s<0:
   part=part[0]+'Open';offset=(offset[0],offset[1]-255,0);sculpt(True)
# Roll the forearm into the crook of the elbow, taper at the wrist.
part='AForearm'
arm=next(o for o in objects if o['part']==part and o.name.startswith('Pulso'))
collection=arm.users_collection[0]
x,z,y=arm.location;offset=(1000*x,1000*y,-1000*z)
objects.remove(arm);bpy.data.objects.remove(arm,do_unlink=True)
loft('Antebraço','F5BF93',[(-175,18,21,0),(-162,33,34,0),(-144,39,41,0),
 (-123,42,43,0),(-95,43,44,0),(-45,47,49,0),(13,55,57,0),
 (58,63,61,0),(95,64,61,0),(127,59,57,0),(146,56,54,0),
 (162,52,49,0),(175,43,41,0),(186,29,28,0),(192,12,12,0),(193,3,3,0)],32)
loft('Fio de cobre','BD7746',[(-127,47,49,0),(-126,48,50,0),(-124,48,50,0),(-123,47,49,0)],28)
bpy.context.preferences.filepaths.save_version=0
save_parts()
bpy.ops.wm.save_as_mainfile(filepath=str(root/'ArtSource/Travessia.blend'))

