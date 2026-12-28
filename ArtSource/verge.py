"""Offline geometry study. Run from project root with python ArtSource/verge.py <Unity Editor/Data>."""
from pathlib import Path
import os,sys,subprocess,math,collections,csv
data=Path(sys.argv[1])
out=Path('Library/Verge')
out.mkdir(exist_ok=True)
coast=Path('Assets/Scripts/Coast.cs').read_text(encoding='utf8')
grass=Path('Assets/Scripts/Silvergrass.cs').read_text(encoding='utf8')
src=coast[:coast.index('    Material Paint')]+'''
    static readonly Vector3 U=Vector3.up;
    static void Main(){var m=new Meadow();m.Pampas();m.Silvergrass();}
    void Save(string name,List<Vector3> pts,List<int> ids){
        using(var w=new System.IO.BinaryWriter(System.IO.File.Create(name+".bin"))){
            foreach(int i in ids){var p=pts[i];w.Write(p.x);w.Write(p.z);}
        }
    }
'''+coast[coast.index('    void Pampas'):coast.rindex('        var mesh=new Mesh')].replace('var mat=Paint(2,"Plumas");','')+'''
        Save("field",verts,ids);
    }
'''+grass[grass.index('    void Silvergrass'):grass.index('        var mesh=new Mesh')]+'''
        Save("stalks",pts,indices);
    }
'''+coast[coast.index('    internal static float lengthLane'):]
(out/'study.cs').write_text(src,encoding='utf8')
mono=data/'MonoBleedingEdge'
refs=mono/'lib/mono/4.8-api'
unity=data/'Managed/UnityEngine'
sdk=data/'DotNetSdk'
subprocess.run([sdk/'dotnet.exe',next(sdk.glob('sdk/*/Roslyn/bincore/csc.dll')),'/nologo','/nostdlib','/out:study.exe',*['/r:'+str(p) for p in [refs/'mscorlib.dll',refs/'System.dll',refs/'Facades/netstandard.dll',unity/'UnityEngine.CoreModule.dll']],'study.cs'],cwd=out,check=True)
subprocess.run([mono/'bin/mono.exe','study.exe'],env=dict(os.environ,MONO_PATH=str(unity)),cwd=out,check=True)
# Conservative top-down view. Ignore vertical culling, shadow passes and occlusion.
import struct
def profile(layer,writer):
 triangles=list(struct.iter_unpack('<6f',(out/(layer+'.bin')).read_bytes()))
 for size in [0,8,6,4,3]:
  bins={}
  for ax,az,bx,bz,cx,cz in triangles:
   key=(math.floor((ax+bx+cx)/(3*size)),math.floor((az+bz+cz)/(3*size))) if size else (0,0)
   b=bins.setdefault(key,[100,100,-100,-100,0])
   b[:]=[min(b[0],ax,bx,cx),min(b[1],az,bz,cz),max(b[2],ax,bx,cx),max(b[3],az,bz,cz),b[4]+1]
  for radius in (4,7,10):
   samples=[]
   for degrees in range(0,360,10):
    a=math.radians(degrees)
    c,s=math.cos(a),math.sin(a)
    visible=[]
    for x,z,X,Z,n in bins.values():
     # Expansion on both axes for motion in the wind.
     corners=[(radius-u*c-v*s,u*s-v*c-.84) for u in (x-1.5,X+1.5) for v in (z-1.5,Z+1.5)]
     if all(max(d*math.tan(math.radians(22))*1.6+sign*w for d,w in corners)>=0 for sign in (-1,1)):
      visible.append(n)
    writer.writerow([layer,size,radius,degrees,len(bins),len(visible),len(triangles),sum(visible)])
    samples.append((len(visible),sum(visible)))
   if radius==7:print(layer,len(triangles),size,round(sum(v for v,t in samples)/36,1),round(100*sum(t for v,t in samples)/(36*len(triangles)),1))
with (out/'coverage.csv').open('w',newline='') as f:
 w=csv.writer(f)
 w.writerow(['layer','grid_m','radius_m','degrees','tiles','visible_tiles','triangles','visible_triangles'])
 for layer in ('field','stalks'):profile(layer,w)

