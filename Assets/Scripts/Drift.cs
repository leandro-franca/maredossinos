using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
namespace MareDosSinos {
public sealed partial class Duel {
    // A single dynamic mesh keeps leaf bursts independent of the gameplay clock and RNG.
    sealed class Drift {
        struct Husk {
            public Vector3 source,velocity;
            public double born;
            public float size,duration,angle;
        }
        const int N=112;
        readonly Husk[] motes=new Husk[N];
        readonly Vector3[] vertices=new Vector3[N*6];
        readonly System.Random rng=new System.Random(172);
        readonly Mesh mesh;
        readonly Material mat;
        readonly Vector3[] feet=new Vector3[2];
        readonly float[] distances=new float[2];
        double previousImpact,previousWave;
        int cursor;
        float R()=> (float)rng.NextDouble();
        public Drift(Transform parent){
            var obj=new GameObject("Palha e pétalas");obj.transform.SetParent(parent,false);
            mesh=new Mesh{name="Folhas ao vento"};mesh.MarkDynamic();
            var cols=new Color[N*6];var tris=new int[N*12];
            string[] colors={"F6D79D","C08243","EDC884","8D773D","B19A56","F9DEC0"};
            for(int j=0;j<N;j++){
                Color tint=Meadow.Tint(colors[j%colors.Length]).linear;
                for(int k=0;k<6;k++)cols[6*j+k]=k==2||k==4?tint*.57f:tint;
                int[] indices={0,1,2,1,3,2,2,3,4,3,5,4};
                for(int k=0;k<12;k++)tris[12*j+k]=indices[k]+6*j;
            }
            mesh.vertices=vertices;mesh.triangles=tris;mesh.colors=cols;
            mesh.bounds=new Bounds(Vector3.zero,Vector3.one*42);
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            var draw=obj.AddComponent<MeshRenderer>();draw.shadowCastingMode=ShadowCastingMode.Off;
            mat=new Material(Resources.Load<Shader>("Duelo"));draw.sharedMaterial=mat;
        }
        public void Dispose(){Destroy(mesh);Destroy(mat);}
        public void Reset(Duel d){
            System.Array.Clear(motes,0,N);
            previousImpact=previousWave=-100;
            for(int j=0;j<2;j++){feet[j]=d.pair[j].T.position;distances[j]=0;}
            System.Array.Clear(vertices,0,vertices.Length);mesh.vertices=vertices;
        }
        void Cast(Vector3 source,double now,int count,float force,float spread){
            for(int j=0;j<count;j++){
                float angle=R()*PI*2;
                var outward=new Vector3(Cos(angle),0,Sin(angle));
                motes[cursor]=new Husk{born=now,source=source+outward*(R()*spread)+U*.048f,
                    duration=.58f+.56f*R(),angle=angle,size=.035f+.068f*R(),
                    velocity=outward*(.27f+R())*force+U*(.63f+.97f*R())*Sqrt(force)};
                cursor=(cursor+1)%N;
            }
        }
        public void Tick(Duel d){
            double t=d.now;
            if(d.waveTime>=0&&t>=d.waveTime&&d.waveTime!=previousWave){
                previousWave=d.waveTime;
                var o=d.wave.position;o.y=0;Cast(o,t,47,4.3f,1.6f);
            }
            if(d.burst>=0&&d.burst<=t&&d.burst!=previousImpact){
                previousImpact=d.burst;
                var o=d.origin;o.y=0;
                Cast(o,t,d.perfectFX?16:7,d.perfectFX?2.1f:1.19f,.66f);
            }
            for(int j=0;j<2;j++){
                var f=d.pair[j];var pt=f.T.position;
                float delta=(feet[j]-pt).magnitude;feet[j]=pt;
                if(delta>.8f||(j==0?d.JumpHeight(t):d.BossHeight(t))>.05f)continue;
                distances[j]+=delta;
                if(distances[j]>.68f){
                    distances[j]-=.68f;bool fast=f.speed>4.8f;
                    Cast(pt,t,fast?6:2,fast?1.54f:.77f,.25f);
                }
            }
            for(int i=0;i<N;i++){
                var h=motes[i];float age=(float)(t-h.born);
                if(age<0||age>=h.duration){
                    if(h.size>0){System.Array.Clear(vertices,6*i,6);motes[i].size=0;}
                    continue;
                }
                float u=age/h.duration,phase=h.angle+age*9;
                float r=h.size*(1-u*u);
                var c=h.source+h.velocity*(age*(1-.43f*u))+new Vector3(-.51f,.04f*Sin(phase),-.21f)*age;
                c.y=Max(.012f,c.y-3.5f*age*age);
                var length=new Vector3(Cos(phase),Sin(phase*2)*.46f,Sin(phase))*r;
                var side=new Vector3(-Sin(phase),.77f*Sin(phase*1.6f),Cos(phase))*r*.33f;
                int k=i*6;
                vertices[k]=c-length;vertices[k+1]=c-side-length*.3f;vertices[k+2]=c+side-length*.21f;
                vertices[k+3]=c-side*.74f+length*.33f;vertices[k+4]=c+side*.71f+length*.44f;vertices[k+5]=c+length+U*r*.28f;
            }
            mesh.SetVertices(vertices,0,vertices.Length,MeshUpdateFlags.DontRecalculateBounds);
            mesh.RecalculateNormals();
        }
    }
    Drift drift;
}
}
