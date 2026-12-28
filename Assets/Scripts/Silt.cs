using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace MareDosSinos {
public sealed partial class Duel {
    // One transparent batch. Only a lifted foot can leave a new print on landing.
    sealed class Silt {
        struct Puff {
            public Vector3 at,velocity;
            public double born;
            public float life,radius,opacity;
        }
        const int N=80;
        readonly Puff[] puffs=new Puff[N];
        readonly Vector3[] corners=new Vector3[N*4];
        readonly Color[] pigments=new Color[N*4];
        readonly bool[] lifted=new bool[4];
        readonly Mesh mesh;
        readonly Material mat;
        readonly System.Random random=new System.Random(53428);
        int cursor;
        double lastQuake;
        float Rand()=>(float)random.NextDouble();
        public Silt(Transform parent){
            var node=new GameObject("Poeira da trilha");
            node.transform.SetParent(parent,false);
            mesh=new Mesh{name="Poeira em contraluz"};mesh.MarkDynamic();
            var uv=new Vector2[4*N];var index=new int[6*N];
            for(int j=0;j<N;j++){
                int i=j*4,k=6*j;
                uv[i]=new Vector2(-1,-1);uv[i+1]=new Vector2(1,-1);
                uv[i+2]=new Vector2(-1,1);uv[i+3]=Vector2.one;
                index[k]=i;index[k+1]=i+1;index[k+2]=i+2;
                index[k+3]=i+1;index[k+4]=i+2;index[k+5]=i+3;
            }
            mesh.vertices=corners;mesh.uv=uv;mesh.triangles=index;mesh.colors=pigments;
            mesh.bounds=new Bounds(Vector3.zero,Vector3.one*48);
            node.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=node.AddComponent<MeshRenderer>();
            mat=new Material(Resources.Load<Shader>("Silt"));renderer.sharedMaterial=mat;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
        }
        public void Reset(){
            System.Array.Clear(puffs,0,N);System.Array.Clear(lifted,0,4);
            System.Array.Clear(corners,0,corners.Length);mesh.vertices=corners;
            lastQuake=-100;
        }
        public void Dispose(){Destroy(mesh);Destroy(mat);}
        void Scatter(Vector3 at,double now,int count,float power){
            for(int j=0;j<count;j++){
                float a=j*2.39996f+Rand()*.75f;
                var dir=new Vector3(Cos(a),0,Sin(a));
                puffs[cursor]=new Puff{
                    born=now,life=.31f+Rand()*.21f,at=at+dir*Rand()*.08f,
                    radius=(.089f+Rand()*.078f)*Min(2.15f,power),
                    opacity=.14f+Rand()*.13f,
                    velocity=dir*((.52f+Rand())*power)+U*(.26f+Rand()*.44f)
                };
                cursor=(cursor+1)%N;
            }
        }
        float rushSpacing;
        Vector3 rushOrigin;
        public void Tick(Duel d){
            double t=d.now;
            var pos=d.b.T.position;
            float stride=Vector3.Distance(rushOrigin,pos);
            if(!d.Done&&stride<2.05f&&d.b.speed>12&&d.BossHeight(t)<.06f){
                rushSpacing+=stride;
                if(rushSpacing>=.5f){
                    Scatter(Vector3.Lerp(rushOrigin,pos,.48f)+U*.043f,t,3,1.91f);
                    rushSpacing%=.5f;
                }
            }else rushSpacing=0;
            rushOrigin=pos;
            if(!d.classic&&!d.Done){
                for(int j=0;j<4;j++){
                    var f=d.pair[j/2];int side=j%2;
                    float h=f.art.Elevation(side);
                    if(h>.066f)lifted[j]=true;
                    if(!lifted[j]||h>.018f)continue;
                    lifted[j]=false;
                    var foot=f.art.Sole(side);
                    float force=Clamp(f.speed*.208f,.74f,1.68f);
                    Scatter(new Vector3(foot.x,.036f,foot.y),t,force>1?5:3,force);
                }
            }
            if(d.waveTime>=0&&d.waveTime<=t&&d.waveTime!=lastQuake){
                lastQuake=d.waveTime;
                var at=d.wave.position;at.y=.047f;
                Scatter(at,t,44,5.6f);
            }
            var right=d.cam.transform.right;
            for(int j=0;j<N;j++){
                var h=puffs[j];int i=4*j;
                if(h.life<=0)continue;
                float age=(float)(t-h.born),u=age/h.life;
                if(u>=1||u<0){puffs[j].life=0;System.Array.Clear(corners,i,4);continue;}
                var c=h.at+h.velocity*(age*(1-.49f*u))+new Vector3(-.16f,.02f,.04f)*(u*u);
                float r=h.radius*(.29f+u);
                var x=right*r*1.4f;var y=U*r*.79f;
                corners[i]=c-x-y;corners[i+1]=c+x-y;corners[i+2]=c-x+y;corners[i+3]=c+x+y;
                var tint=new Color(1,1,1,h.opacity*(1-u)*Clamp01(u*12));
                for(int k=0;k<4;k++)pigments[i+k]=tint;
            }
            mesh.SetVertices(corners,0,corners.Length,MeshUpdateFlags.DontRecalculateBounds);
            mesh.SetColors(pigments);
        }
    }
    Silt silt;
}
}
