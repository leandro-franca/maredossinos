using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
namespace MareDosSinos {
internal sealed partial class Meadow {
    readonly System.Random seeds=new System.Random(88347);
    float R()=> (float)seeds.NextDouble();
    Material Paint(int mode,string path){
        var mat=Flat(mode);
        mat.mainTexture=Resources.Load<Texture2D>(path);
        return mat;
    }
    static Texture2D Ridge(string path){
        var map=Resources.Load<Texture2D>(path);
        map.filterMode=FilterMode.Trilinear;
        map.mipMapBias=-.28f;
        return map;
    }
    public Material Sky {get;private set;}
    void DistantBank(Material paint){
        // Leave a clear corridor around the sun and the waterfall.
        var forest=new Lacquer(root,"Cedros da outra margem",paint);
        var rng=new System.Random(2361);
        float Rand()=>(float)rng.NextDouble();
        foreach(float bearing in new[]{-2.81f,-2.12f,-1.27f,1.18f,2.16f,2.73f}){
            for(int k=0;k<21;k++){
                float width=Rand()*2-1;
                float a=bearing-.567f+.24f*width;
                float distance=29+7*Rand();
                float h=(3.12f+Rand()*2.21f)*(1-.64f*width*width);
                forest.Cedar(P(Sin(a)*distance,-2.56f,Cos(a)*distance),h,7*Rand());
            }
        }
        forest.Bake().GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
    }
    void Coast(Renderer floor){
        floor.enabled=false;
        for(int i=0;i<16;i++)GameObject.Find("Marco_"+i)?.SetActive(false);
        var sky=Part(root,"Enseada do Poente",Vector3.zero,Vector3.one*510,"FFFFFF",PrimitiveType.Sphere).GetComponent<Renderer>();
        var scenery=Paint(1,"Enseada");scenery.SetTexture("_Back",Ridge("Serra"));
        scenery.SetTexture("_West",Ridge("Arcadas"));
        scenery.SetTexture("_East",Ridge("Lago"));
        Sky=scenery;sky.sharedMaterial=scenery;sky.shadowCastingMode=ShadowCastingMode.Off;
        var disc=Part(root,"Trilha",Vector3.down*.108f,new Vector3(31,.105f,31),"543629",PrimitiveType.Cylinder).GetComponent<Renderer>();
        disc.shadowCastingMode=ShadowCastingMode.Off;disc.sharedMaterial=Paint(0,"Trilha");
        Pampas();Silvergrass();
        var paint=new Material(Resources.Load<Shader>("Duelo"));paint.SetFloat("_Vista",1);paint.SetTexture("_Mineral",disc.sharedMaterial.mainTexture);
        var stones=new Lacquer(root,"Pedras e musgo",paint);
        for(int j=0;j<240;j++){
            float a=j*2.39996f;
            float radius=11.9f+R()*2.4f;
            float size=.16f+Pow(R(),3)*.71f;
            Vector3 pos=new Vector3(Sin(a)*radius,-size*.24f,Cos(a)*radius);
            if(Abs(a%(2*PI)-.18f)<.46f)size*=.44f;
            stones.Bead(j%3==0?"6D6056":"68585B",pos,size,size*.87f,size*.86f,9);
            stones.Bead("827238",pos+U*size*.59f,size*.76f,size*.16f,size*.55f,8);
        }
        stones.Bake();Vigil(paint);DistantBank(paint);
        for(int i=0;i<6;i++){
            float a=-1.34f+i*1.04f;
            if(i==1)continue;
            var site=new GameObject("Vigília").transform;
            site.SetParent(root);site.position=new Vector3(Sin(a),0,Cos(a))*13;
            site.LookAt(Vector3.zero);
            var bell=new Lacquer(site,"Bronze antigo",paint);
            for(int j=-1;j<=1;j+=2){
                Vector3 foot=Vector3.right*(j*1.41f);
                bell.Cord("492D2C",.155f,foot,foot+U*3.54f);
                bell.Cord("916445",.024f,foot+Vector3.forward*.154f,foot+Vector3.forward*.154f+U*3.5f);
                bell.Cord("665556",.245f,foot,foot+U*.79f);
                bell.Cord("AC4730",.161f,foot+U*1.98f,foot+U*2.16f);
                bell.Cord("4A3029",.071f,foot+U*2.56f,foot*.52f+U*3.43f);
            }
            bell.Cord("402527",.157f,U*3.49f+Vector3.left*1.91f,U*3.49f+Vector3.right*1.91f);
            bell.Cord("785439",.06f,U*3.63f+Vector3.left*1.99f,U*3.63f+Vector3.right*1.99f);
            bell.Cord("7C4A28",.047f,U*2.65f,U*3.49f);
            bell.Rings("886036",24,(1.65f,.61f,.61f,0),(1.77f,.5f,.5f,0),(2.54f,.36f,.36f,0),(2.72f,.27f,.27f,0),(2.8f,.02f,.02f,0));
            bell.Bead("40282B",U*1.64f,.58f,.033f,.58f);
            foreach(float h in new[]{1.66f,1.76f,1.81f,2.37f,2.54f}){
                float r=h<1.7f?.615f:.53f-(h-1.76f)*.185f;
                bell.Rings("D49A4B",24,(h,r,r,0),(h+.032f,r+.003f,r+.003f,0));
            }
            bell.Bead("58362C",U*1.53f,.12f,.17f,.12f);
            // Bronze reliefs and the suspension ring are baked into the same mesh.
            Vector3 Radial(float angle)=>new Vector3(Sin(angle),0,Cos(angle));
            for(int k=0;k<12;k++){
                float theta=PI*k/6;
                var arch=new Vector3[13];
                for(int n=0;n<=12;n++){
                    float u=n/12f;
                    float rise=.17f*Sin(u*PI);
                    arch[n]=U*(1.855f+rise)+Radial(theta+(u-.5f)*PI/6)*(.492f-rise*.185f);
                }
                bell.Cord("D99D4A",.014f,arch);
                bell.Bead("CB893C",U*1.932f+Radial(theta)*.477f,.028f,.035f,.028f,7);
                for(int j=0;j<3;j++){
                    float h=2.124f+j*.076f;
                    bell.Bead("AD7534",U*h+Radial(theta)*(.44f-j*.014f),.028f,.028f,.028f,7);
                }
                bell.Cord("69422E",.012f,U*2.064f+Radial(theta+.26f)*.45f,U*2.37f+Radial(theta+.26f)*.397f);
            }
            var ring=new Vector3[25];
            for(int k=0;k<=24;k++)ring[k]=U*(2.925f+.157f*Cos(k*PI/12))+Vector3.right*(.157f*Sin(k*PI/12));
            bell.Cord("B8803A",.04f,ring);
            for(int sign=-1;sign<=1;sign+=2){
                Vector3 cap=Vector3.right*(1.41f*sign);
                bell.Cord("4D302A",.132f,cap+U*3.6f,cap+U*3.83f);
                bell.Cord("95663F",.16f,cap+U*3.8f,cap+U*3.85f);
                for(int j=0;j<4;j++){
                    var pin=cap+U*(3.44f+.113f*(j%2))+Vector3.forward*.152f+Vector3.right*(j<2?-.055f:.055f);
                    bell.Bead("BB8449",pin,.036f,.036f,.029f,7);
                }
            }
            bell.Bake();
        }
    }
    void Pampas(){
        var verts=new List<Vector3>();var cols=new List<Color>();var uv=new List<Vector2>();var ids=new List<int>();
        var mat=Paint(2,"Plumas");
        for(int j=0;j<5100;j++){
            float a=R()*PI*2, radius=j<2350?9+R()*6.55f:Sqrt(R())*10.1f;
            var o=new Vector3(Sin(a)*radius,-.036f,Cos(a)*radius);
            float lane=lengthLane(o);
            float edge=SmoothStep(0,1,InverseLerp(1.65f,8,lane));
            if(edge<.13f)continue;
            float h=(.05f+R()*.09f)+edge*(.39f+R()*.73f);
            if(j<2350)h=Max(h,.51f+R()*.71f);
            var tint=Color.Lerp(new Color(.48f,.33f,.31f),new Color(1,.85f,.79f),R());
            if(h<.45f)tint*=.54f;
            tint.a=h;
            float start=R()*PI;
            for(int side=0;side<2;side++){
                float angle=start+side*PI*.5f;
                Vector3 span=new Vector3(Cos(angle),0,Sin(angle))*h*(.38f+R()*.22f);
                int k=verts.Count;
                float drift=.19f+.13f*Sin(j*.37f);
                for(int row=0;row<=4;row++){
                    float v=row*.25f;
                    var mid=o+U*h*v*.88f+new Vector3(drift,.07f*Sin(j*2.41f),.11f*Cos(j*.49f))*v*v*h;
                    verts.Add(mid-span);verts.Add(mid+span);
                    cols.Add(tint);cols.Add(tint);
                    uv.Add(new Vector2(0,v));uv.Add(new Vector2(1,v));
                    if(row<4){
                        ids.Add(k);ids.Add(k+2);ids.Add(k+1);ids.Add(k+2);ids.Add(k+3);ids.Add(k+1);k+=2;
                    }
                }
            }
        }
        var mesh=new Mesh{indexFormat=IndexFormat.UInt32};
        mesh.SetVertices(verts);mesh.SetColors(cols);mesh.SetUVs(0,uv);mesh.SetTriangles(ids,0);
        var obj=new GameObject("Plumas de outono");obj.transform.SetParent(root);
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        var render=obj.AddComponent<MeshRenderer>();render.sharedMaterial=mat;render.shadowCastingMode=ShadowCastingMode.TwoSided;
    }
    internal static float lengthLane(Vector3 v)=>Abs(v.x*.94f+v.z*.19f+Sin(v.z*.74f)*.65f)+Abs(v.z)*.37f;
}
}
