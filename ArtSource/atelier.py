"""Maré dos Sinos • meshes in millimetres with Y up, +Z facing the opponent.
Run in background from the project root. The .blend retains the subdivision cages."""
import bpy, math, struct
from math import sin,cos,pi,exp,sqrt
from mathutils import Vector as V
from pathlib import Path
root=Path(__file__).resolve().parents[1]
if "--export" not in __import__("sys").argv:bpy.ops.wm.read_factory_settings(use_empty=True)
tau=pi*2
objects=[]
def rgb(hex):
 return tuple((int(hex[i:i+2],16)/255)**2.2 for i in (0,2,4))
def put(label,col,vs,fs,level=1):
 me=bpy.data.meshes.new(label)
 me.from_pydata([(x*.001,-z*.001,y*.001) for x,y,z in vs],[],fs)
 me.update()
 obj=bpy.data.objects.new(label,me);collection.objects.link(obj)
 obj.location=(offset[0]*.001, -offset[2]*.001,offset[1]*.001)
 mat=bpy.data.materials.get(col) or bpy.data.materials.new(col)
 mat.diffuse_color=(*rgb(col),1)
 me.materials.append(mat)
 for poly in me.polygons:poly.use_smooth=True
 if level:
  sub=obj.modifiers.new('Acabamento','SUBSURF');sub.levels=level;sub.render_levels=level
 obj['part']=part;objects.append(obj)
 return obj
def tube(label,col,rows,level=1,loop=True):
 n=len(rows[0]);vs=sum(rows,[]);fs=[]
 for j in range(len(rows)-1):
  for i in range(n if loop else n-1):
   a=j*n+i;b=j*n+(i+1)%n
   fs.append((a,b,b+n,a+n))
 if loop and label not in ("Bainha da manga","Orla","Couro","Cordão","Linho cru","Gola"):fs.extend([tuple(reversed(range(n))),tuple(range(len(vs)-n,len(vs)))])
 return put(label,col,vs,fs,level)
def loft(label,col,profile,n=20,level=1,warp=None):
 rows=[]
 for y,w,d,z,*extra in profile:
  row=[]
  for i in range(n):
   a=tau*i/n;p=(sin(a)*w+(extra[0] if extra else 0),y,cos(a)*d+z)
   row.append(warp(*p,a) if warp else p)
  rows.append(row)
 return tube(label,col,rows,level)
def bead(col,p,scale,n=12):
 x,y,z=p;w,h,d=scale
 return loft('Detalhe',col,[(y+h*sin(a),w*cos(a),d*cos(a),z,x) for a in [-1.49,-1.08,-.55,0,.55,1.08,1.49]],n)
def curve(col,points,widths,axis=(0,1,0),flat=1,level=1,name='Fio'):
 rows=[];points=list(map(V,points));u=V(axis)
 for i,(p,w) in enumerate(zip(points,widths)):
  t=(points[min(i+1,len(points)-1)]-points[max(i-1,0)]).normalized()
  u=(u-t*t.dot(u)).normalized()
  v=u.cross(t).normalized()
  rows.append([p+w*(u*cos(a*pi/4)+v*flat*sin(a*pi/4)) for a in range(8)])
 return tube(name,col,rows,level)
def group(tag,x=0,y=0,z=0):
 global part,offset
 part=who+tag;offset=(origin+x,y,z)
def visage(old):
 group('Head',0,1530)
 skin='E3AB84' if old else 'F5BF93'
 def features(x,y,z,a):
  if cos(a)<0:return x,y,z
  k=abs(x)
  def g(cx,cy,w,h):return exp(-((k-cx)/w)**2-((y-cy)/h)**2)
  z+=cos(a)*(6*g(78,-42,39,23)-5*g(56,0,42,16)+7*g(47,33,49,19)+11*g(0,-25,12,39)+10*g(0,-48,15,14)+5*g(10,-83,30,12)+4*g(0,-127,24,17))
  return x,y,z
 face=loft('Maçãs, nariz e queixo',skin,[(-156,8,12,106),(-151,28,28,91),(-141,48,46,77),(-126,79,71,61),(-103,103,98,45),(-85,114,116,35),(-69,123,124,29),(-55,130,131,25),(-47,134,133,24),(-39,136,134,24),(-23,139,137,22),(-8,141,139,20),(8,142,139,20),(31,147,138,18),(56,149,142,12),(100,143,138,3),(145,122,117,-2),(182,80,83,-8),(202,17,18,-12)],64,2,features)
 face['blush']=True
 for s in [-1,1]:
  bead(skin,(140*s,-23,5),(23,44,23));bead('B6735C',(149*s,-22,20),(10,26,9))
  curve('A26452',[(s*4,-60,168),(s*10,-59,166),(s*17,-60,162)],[.5,2,.2])
  if old:
   bead('BC8042',(s*147,-66,19),(8,13,9))
   curve('A05F48',[(s*32,-64,155),(s*49,-76,151),(s*55,-91,139),(s*57,-102,131)],[.1,1.5,1,.1])
   for k in range(2):curve('B47B62',[(s*58,-42-k*5,149),(s*76,-40-k*6,143),(s*105,-31-k*7,116)],[.2,1.3,.2])
  else:
   group('Brows',0,1530)
   curve('422834',[(s*19,25,166),(s*38,31,164),(s*72,43,151),(s*94,46,133),(s*111,38,113)],[1,5.8,5,3,.2],flat=.55)
   curve('A3614D',[(s*25,11,165),(s*56,31,161),(s*81,27,152),(s*99,16,138)],[.1,1.6,1,.2])
   group('Head',0,1530)
 curve('8C4038',[(-34,-93,149),(-19,-88,156),(0,-89,158),(19,-88,156),(34,-93,149)],[.35,2.4,1.9,2.4,.35],flat=.66)
 curve('C47560',[(-18,-97,151),(0,-99,154),(18,-97,151)],[.1,3,.1])
 if old:
  loft('Forro da venda','BDA58D',[(-44,155,168,0),(-25,165,176,0),(32,164,175,0),(49,157,168,0)],36)
  for j in range(4):
   def wrap(x,y,z,a):return x,y+sin(a)*(-6 if j==1 else 7)+4*cos(2*a+j),z+1.6*sin(a*3+y*.17)
   h=j*19-27;r=163+j*2
   loft('Linho cru',['C9AB91','EAD3B6','DCC3A8','EED8BF'][j],[(h+dy,r+dr,r+14+dr,0) for dy,dr in [(-17,-3),(-14,1),(-11,2),(-8,0),(1,2),(8,1),(12,3),(13,-3)]],36,1,wrap)
 else:
  group('Eyes',0,1530)
  for s in [-1,1]:
   # Almond surfaces, set against the cheek curve
   def pt(x,y,d=0):return (s*x,y,163-.00176*x*x+d)
   rows=[]
   for i in range(11):
    f=i/10;x=21+79*f;m=sin(f*pi)**.8
    rows.append([pt(x,(-5+f*9)+m*h,5*m) for h in (-16,-8,4,18)])
   tube('Esclerótica','FFF2DF',rows,1,False)
   bead('331C25',pt(56,0,6),(18,18,5))
   bead('99502C',pt(56,-4,10),(15,13,3))
   bead('311D22',pt(56,2,12),(9,13,3))
   bead('F4AB4C',pt(59,-10,13),(6,3,1.5))
   bead('FFF6DA',pt(50,8,16),(5,4.6,1.8))
   bead('FFF6DA',pt(64,-7,15),(2,2,1))
   curve('412735',[pt(87,15,9),pt(98,16,9),pt(104,22,8)],[2,2.6,.1])
   curve('291B27',[pt(20,-3,4),pt(33,11,6),pt(53,20,10),pt(77,20,11),pt(95,10,8),pt(106,16,9)],[.4,3.8,4.5,4,4.5,.1])
   curve('733D36',[pt(32,-13,4),pt(61,-19,7),pt(88,-8,7),pt(98,4,7)],[.1,1.6,1.5,.3])
def hair(old):
 group('Back',0,1530)
 base='DBCCBA' if old else '221C27'
 loft('Volume',base,[(-133,94,70,-106),(-95,136,99,-90),(-28,168,133,-72),(44,178,159,-37),(81,175,179,-19),(143,151,168,-15),(197,108,120,-18),(223,38,50,-18),(226,2,3,-16)],32)
 if old:
  bead('E3D5C0',(0,122,-168),(102,107,106),24)
  bead('8A2930',(0,121,-256),(66,61,38))
 for j in range(26):
  a=1.02+j*(tau-2.04)/25
  r=V((sin(a),0,cos(a)));side=V((cos(a),0,-sin(a)))
  if old:
   points=[(38,214,-14),r*122+V((25,208,-9)),r*203+V((0,119,-13)),r*163+V((0,61,-96)),(0,122,-240)]
   widths=[7,39,43,32,.8];col=['F5E4C9','D9CAB8','EADBC6'][j%3]
  else:
   drift=-64+49*sin(j*29)
   points=[(27,219,-18),r*122+V((9,222,-19)),r*211+V((-5,95,-14)),r*218+V((-15,-12,-12)),r*199+V((drift,-130+19*sin(j*8),-26)),r*151+V((drift-43,-156+44*cos(j*5.2),-61))]
   widths=[6,42,46,39,19,.3];col=['271F2C','2D2330','211C27','28202C'][j%4]
  curve(col,points,widths,side,.48,1,'Mecha')
  if not old and j%3!=1:
   tips=[V(p)+r*(w*.4+12)+side*16 for p,w in zip(points,widths)]
   tips[-2]+=V((-41,12,0));tips[-1]+=V((-65,28+21*sin(j),-12))
   curve('312633' if j%2 else '211B25',tips,[1,9,14,12,8,.2],side,.53,2)
  if j%2==0:
   curve('B9A48D' if old else '171521',[V(p)+r*w*.49 for p,w in zip(points,widths)],[w*.029 for w in widths],side,.9,1)
 if not old:
  for j in range(8):
   curve('28202D',[(61,207,-33),(-74,267,-60),(-179,166-j*12,-93),(-183-j*9,71-j*26,-124),(-231-j*8,64-j*32,-89-j*9),(-243-j*9,95-j*34,-74-j*9)],[2,4,7,5,4,.1],(0,0,1),.77,2)
 group('Fringe',0,1530)
 for s in (-1,1):
  for j in range(8):
   u=(j/7)**1.16
   if old:
    pts=[(35,141,134),(30+s*25,155,151),(22+s*141*u,167-68*u,158-29*u),(s*(126+49*u),130-103*u,102-84*u),(s*169,74-38*u,-41),(s*86,123,-189)]
    widths=[3,22,37,38,33,.5]
   else:
    pts=[(27,216,-14),(19+s*66*u,221,115-u*75),(s*(133*u)+17,145,205-u*u*56),(s*(163*u)+10,75-u*61,183-u*u*94),(s*(180*u)-36+10*cos(j*3),46-204*u**5+29*sin(11*u+s)+12*s,170-u*u*104)]
    widths=[3,32,31,16,.1]
   curve((['EADBC4','F5E5D1','D9C7B7'] if old else ['231C28','302534','28212E'])[j%3],pts,widths,(1,0,0),.52,2)
  if old:
   for j in range(2):
    curve('E6D6BC',[(s*139,93,77),(s*173,52,70),(s*172,-20,66),(s*163,-67,88),(s*163,-151+j*36,59)],[5,16,14,9,.1],(0,0,1),.53,2)
  else:
   curve('261C28',[(s*87,166,132),(s*130,105,122),(s*156,49,83),(s*146,-34,103),(s*127,-89,117),(s*142,-134,90)],[3,14,13,11,5,.2],(1,0,0),.52,2)
   curve('332636',[(s*63,203,81),(s*146,155,92),(s*186,79,58),(s*184,-4,97),(s*163,-73,113)],[1,5,6,4,.2],(1,0,0),.6,2)
 if not old:
  for j in range(3):
   curve('251D2B',[(36,214,-29),(-25,241+j*6,-14),(-116,259+j*8,-21),(-173,217+j*8,-32),(-228,217+j*6,-64)],[1,5,5,3,.1],(0,1,0),.64,2)
 else:
  for s in (-1,1):
   curve('F5E4CA',[(s*123,142,48),(s*200,113,83),(s*194,21,91),(s*179,-14,81),(s*175,-91,108)],[2,5,4,2,.2],(1,0,0),.6,2)
def garments(old):
 skin='E3AB84' if old else 'F5BF93'
 robe='252032' if old else '30314B'
 group('Torso',0,918)
 def folds(x,y,z,a):
  t=1+.036*sin(7*a+y*.009)+.034*cos(11*a-y*.012)+.013*sin(17*a+.019*y)
  return (x*t,y+min(1,abs(y-442)/64)*6*sin(a*3-y*.018),z*t)
 loft('Casaco',robe,[(-90,164,128,0),(5,169,126,0),(74,159,133,0),(90,177,142,0),(101,185,152,0),(111,163,134,0),(137,188,143,3),(183,192,140,8),(265,213,157,13),(327,225,141,4),(395,216,122,0),(417,178,104,0),(457,107,85,0),(460,84,75,0)],32,1,folds)
 loft('Colo',skin,[(387,79,82,0),(422,74,78,0),(439,70,74,0),(495,61,58,0),(533,71,68,0),(572,88,76,0)])
 for s in [-1,1]:
  for k,c in [(0,'E2C59F'),(1,robe)]:
   pts=[(s*68,466,-51),(s*(80+k*24),448,65),(s*(76+k*28),399,117),(s*(9+k*29),295,178),(-s*(65-k*26),184,154),(-s*(121-k*28),61,101)]
   curve(c,pts,[19,23,22,19,18,11] if k==0 else [32,31,34,34,32,32],(1,.24*s,0),.44,2)
 loft('Obi','4D2527' if old else '56322D',[(-14,185,145,0),(-2,190,149,0),(20,183,145,0),(68,180,143,0),(81,183,145,0),(86,173,134,0)],32)
 for j in range(3):
  loft('Cordão','982D26' if old else 'A7693D',[(24+j*8+i,190+d,150+d,0) for i,d in [(-4,-2),(0,3),(4,1)]],48,1,lambda x,y,z,a:(x,y+11*sin(a+.3),z))
 if not old:
  for k in range(3):
   def drape(x,y,z,a):return x*(1+.021*cos(6*a)),y+14*sin(a*2+k)+6*sin(a*4),z+5*sin(a*6)
   loft('Gola',['9F3227','B53B2D','B8422E'][k],[[(310,310,187,0),(319,334,194,0),(359,325,189,0),(406,303,168,0),(453,196,126,0)],[(364,287,177,0),(381,323,188,0),(399,300,188,0),(443,215,167,0),(478,152,137,0)],[(427,190,155,0),(448,225,174,0),(466,207,169,0),(503,135,129,0),(516,110,103,0),(493,83,70,0)]][k],40,1,drape)
  for col,z,r in [('734230',168,41),('DF9E44',176,35),('9C532D',188,27),('F3C76A',192,17)]:bead(col,(-124,384,z),(r,r,12))
 else:
  for s in [-1,1]:
   curve('A63727',[(0,38,168),(103*s,99,174),(105*s,6,186),(0,27,173),(49*s,-21,211),(43*s,-173,248),(62*s,-269,296)],[10,11,10,8,8,7,6],(1,0,0),.62,2)
  bead('BC8948',(0,35,173),(17,15,10))
 group('Sleeve',334,1100)
 loft('Manga',robe,[(-156,67,68,0),(-143,108,103,0),(-124,117,114,0),(-116,129,126,0),(-98,136,134,0),(-78,111,109,0),(-53,123,121,0),(18,112,116,0),(91,113,110,0),(151,97,89,0),(186,54,45,0),(193,10,10,0)],44,1,folds)
 loft('Bainha da manga','AD8247' if old else '53607F',[(-136,115,113,0),(-132,120,118,0),(-123,128,127,0),(-120,127,125,0)],28,1,folds)
 group('Forearm',334,792)
 loft('Pulso',skin if old else '60382E',[(-173,33,36,0),(-144,48,48,0),(-99,52,55,0),(20,68,68,0),(111,75,71,0),(146,74,69,0),(174,34,34,0)],22)
 if old:
  loft('Punho',robe,[(-72,53,52,0),(-81,104,111,0),(-99,135,140,0),(-94,145,148,0),(-58,155,150,0),(28,143,138,0),(94,114,115,0),(152,91,95,0),(170,63,68,0)],36,1,folds)
  loft('Orla','AA7841',[(-100,135,140,0),(-99,145,150,0),(-94,148,153,0),(-88,148,153,0),(-87,143,148,0)],36,1,folds)
  loft('Forro de seda','201D2C',[(-87,49,47,0),(-89,99,108,0),(-96,130,138,0)],32,1,folds)
  for j in range(6):
   a=j*tau/6;r=V((sin(a),0,cos(a)));side=V((cos(a),0,-sin(a)))
   for k in range(-3,4):
    start=r*151+V((0,-76,0))
    end=r*151+side*(k*14)+V((0,8-k*k*3,0))
    curve('C09653' if k%2 else 'A97741',[start,start+side*k*6+V((0,30,0))+r*7,end-r*2,end],[1,4,10,3],side,.37,1)
 else:
  for j in range(6):
   y=-129+j*46;r=53+5*j
   loft('Couro','92603F' if j else 'C28946',[(y,r,r+2,0),(y+3,r+4,r+5,0),(y+15,r+4,r+6,0),(y+20,r,r+2,0)],24,1,lambda x,y,z,a:(x,y+sin(a)*11,z))
 for s in (-1,1):
  group('Left' if s<0 else 'Right',s*505,947)
  bead(skin,(s*25,0,-9),(31,57,39))
  for i in range(4):
   y=37-i*24
   d=[0,2,1,-4][i]
   w=[13.6,14,13,11.6][i]
   bead(skin,(s*36,y,14),(17,w+1,19))
   curve(skin,[(s*23,y,-26),(s*40,y,-5),(s*40,y,22),(s*19,y,37+d),(-s*8,y,35+d),(-s*28,y+1,21),(-s*30,y+3,6),(-s*28,y+4,-3)],[w+2,w+2,w+1,w,w,w-1,w-2,5],(0,1,0),1.18,2,'Dedos')
   curve('BD8064' if old else 'D79372',[(s*18,y-6,49+d),(s*15,y,51+d),(s*17,y+6,49+d)],[.2,.88,.1],(1,0,0),.6)
   bead('EBB492' if old else 'FAD0AD',(-s*40,y+2,9),(2.5,7,8))
  curve(skin,[(s*30,0,-21),(s*30,38,-28),(s*11,59,-28),(-s*19,58,-21),(-s*41,33,-2),(-s*36,16,22)],[20,24,19,18,16,11],(0,1,0),1,2,'Polegar')
  bead('F1B999' if old else 'FFD0AE',(-s*46,23,16),(5,9,9))
 group('Trouser',132,693)
 loft('Calças',robe if old else 'C7A178',[(-250,77,82,0),(-205,114,115,0),(-181,137,137,0),(-162,146,141,0),(-142,123,119,0),(-126,151,154,0),(-103,156,154,0),(-64,144,145,0),(24,144,141,0),(93,145,148,0),(175,128,133,0),(236,82,86,0)],44,1,folds)
def save_parts():
 bpy.context.view_layer.update()
 graph=bpy.context.evaluated_depsgraph_get()
 parts={}
 for obj in objects:
  ob=obj.evaluated_get(graph);me=ob.data;me.calc_loop_triangles()
  name=obj['part'];vs,idx=parts.setdefault(name,([],[]))
  base=len(vs);mat=obj.data.materials[0];col=mat.diffuse_color[:3]
  for v in me.vertices:
   x,z,y=v.co;nx,nz,ny=v.normal
   clr=col
   if obj.get('blush'):
    b=exp(-((abs(x)-.082)/.033)**2-((y+.041)/.023)**2)*min(1,max(0,-z*10))
    clr=(col[0],col[1]*(1-.24*b),col[2]*(1-.22*b))
   vs.append(struct.pack('<6f4B',x,y,-z,nx,ny,-nz,*[round(f*255) for f in clr],0 if mat.name=='252032' else 255))
  for t in me.loop_triangles:
   idx.extend(base+i for i in t.vertices)
 # Validate the paired morph targets before touching the playable archive.
 for who in ('A','B'):
  if who+'Open' not in parts:
   if any(k.endswith('Open') for k in parts):raise ValueError('Pose ausente '+who+'Open')
   continue
  closed,tri=parts[who+'Left'];opened,other=parts[who+'Open']
  if len(closed)!=len(opened) or tri!=other:
   raise ValueError('Topologia diferente entre as mãos de '+who)
  for i,(u,v) in enumerate(zip(closed,opened)):
   x,y,z,nx,ny,nz=struct.unpack_from('<6f',u)
   X,Y,Z,NX,NY,NZ=struct.unpack_from('<6f',v)
   if not all(map(math.isfinite,(x,y,z,X,Y,Z,nx,ny,nz,NX,NY,NZ))):
    raise ValueError('Coordenada inválida no vértice %d de %s'%(i,who))
   if u[24:]!=v[24:] or abs(y-Y)>.017 or math.dist((x,y,z),(X,Y,Z))>.145:
    raise ValueError('Correspondência de dedos inválida no vértice %d de %s'%(i,who))
 import io
 dest=root/'Assets/Resources/Atelier.bytes'
 with io.BytesIO() as out:
  out.write(struct.pack('<I',len(parts)))
  for name in sorted(parts):
   vs,tri=parts[name]
   tag=name.encode('ascii')
   out.write(bytes([len(tag)])+tag+struct.pack('<II',len(vs),len(tri)))
   out.write(b''.join(vs));out.write(struct.pack('<%dI'%len(tri),*tri))
   print(name,len(vs),len(tri)//3)
  if '--verify' in __import__('sys').argv:
   with dest.open('rb') as prior:
    count=struct.unpack('<I',prior.read(4))[0]
    if count!=len(parts):raise ValueError('Contagem de partes diferente')
    seen=set()
    for j in range(count):
     tag=prior.read(prior.read(1)[0]).decode('ascii')
     n,m=struct.unpack('<II',prior.read(8))
     vs,tri=parts[tag]
     if tag in seen or n!=len(vs) or m!=len(tri) or prior.read(28*n)!=b''.join(vs) or prior.read(4*m)!=struct.pack('<%dI'%m,*tri):
      raise ValueError('Diferença na parte '+tag)
     seen.add(tag)
    if prior.read():raise ValueError('Dados extras no arquivo')
   print('Verified all',count,'mesh parts')
  else:
   temp=dest.with_suffix('.bytes.tmp')
   temp.write_bytes(out.getbuffer())
   temp.replace(dest)
if "--export" in __import__("sys").argv:
 objects=list(o for o in bpy.context.scene.objects if o.type=='MESH' and 'part' in o)
 save_parts()
else:
 for old in [False,True]:
  origin=910 if old else -910
  who='B' if old else 'A'
  collection=bpy.data.collections.new('Mestra' if old else 'Viajante')
  bpy.context.scene.collection.children.link(collection)
  visage(old);hair(old);garments(old)
 save_parts()
 for area in bpy.context.screen.areas:
  if area.type=='VIEW_3D':
   area.spaces.active.shading.color_type='MATERIAL'
   area.spaces.active.region_3d.view_distance=3.8
   area.spaces.active.region_3d.view_location=(0,0,1)
 bpy.context.preferences.filepaths.save_version=1
 bpy.ops.wm.save_as_mainfile(filepath=str(root/'ArtSource/Atelier.blend'))
 
