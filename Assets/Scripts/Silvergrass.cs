using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
namespace MareDosSinos {
internal sealed partial class Meadow {
    void Silvergrass(){
        var pts=new List<Vector3>();var tex=new List<Vector2>();var indices=new List<int>();var pigment=new List<Color>();
        var wind=new Vector3(.92f,0,.4f);
        for(int j=0;j<3700;j++){
            float angle=R()*2*PI;
            float distance=Sqrt(R())*14;
            var origin=new Vector3(Cos(angle)*distance,-.018f,Sin(angle)*distance);
            float lane=lengthLane(origin);
            float t=SmoothStep(0,1,InverseLerp(2.4f,7,lane));
            if(t<.081f||distance>12.4f)continue;
            float h=(.35f+.92f*t)*(.61f+.62f*R())*(.9f+.13f*Sin(origin.z*2+origin.x));
            float softness=R(),reach=.19f+.33f*R();
            float band=.5f+.5f*Sin(2.48f*origin.x+1.97f*origin.z+Sin(origin.z*4));
            h*=.91f+.18f*band;
            reach+=.096f*band;
            var bend=wind+new Vector3(R()-.5f,0,R()-.5f)*.82f;
            var tint=Color.Lerp(new Color(.48f,.225f,.115f),new Color(1,.759f,.53f),softness);
            tint.a=h;
            int first=pts.Count;
            // Keep the six samples of the seed head. Simplify the buried stem
            // outside the clearing, without changing wind UVs or random draws.
            int row=0;
            for(int k=0;k<10;k++){
                if(distance>7.8f && (k==1||k==3))continue;
                float u=k<4?k*.217f:.661f+(k-4)*.0678f;
                float q=Max(0,(u-.65f)/.35f);
                var mid=origin+h*(U*(u-.108f*q*q)+bend*(u*u*reach+.162f*q*q));
                float width=k<4?.005f:Max(.001f,Sin(PI*q)*.024f+.005f*(1-q));
                Vector3 across=Vector3.Lerp(new Vector3(.72f,0,.69f),new Vector3(.18f,-.93f,.12f),q)*width*h;
                pts.Add(mid-across);pts.Add(mid+across);
                tex.Add(new Vector2(-1,u));tex.Add(new Vector2(1,u));
                pigment.Add(tint);pigment.Add(tint);
                if(k==0)continue;
                int m=first+2*(++row);
                indices.Add(m-2);indices.Add(m-1);indices.Add(m);
                indices.Add(m);indices.Add(m-1);indices.Add(m+1);
            }
        }
        // Tapered blades and fine hairs follow the same gust field as the plumes.
        for(int j=0;j<8600;j++){
            float a=j*2.39996f,d=Sqrt(R())*12.7f;
            var o=new Vector3(Sin(a)*d,-.012f,Cos(a)*d);
            float lane=lengthLane(o);
            if(lane<1.43f)continue;
            float edge=SmoothStep(0,1,InverseLerp(1.42f,6.1f,lane));
            float h=(.08f+.82f*edge)*(.41f+.73f*R());
            var lean=new Vector3(.33f+.55f*Sin(j*5.17f),0,.41f*Cos(a));
            var cross=new Vector3(Cos(a),0,-Sin(a))*(.011f+.009f*edge);
            var ink=Color.Lerp(new Color(.088f,.081f,.018f),new Color(.38f,.326f,.087f),R());
            int start=pts.Count;
            int row=0;
            for(int k=0;k<4;k++){
                if(d>7.8f && k==1)continue;
                float t=k/3f;
                var mid=o+h*(U*(t-.165f*t*t)+lean*(t*t));
                var w=cross*(1-t*.987f);
                pts.Add(mid-w);pts.Add(mid+w);
                var color=ink*(.51f+t*.69f);color.a=h;
                pigment.Add(color);pigment.Add(color);
                tex.Add(new Vector2(-.56f,.61f*t));tex.Add(new Vector2(.56f,.61f*t));
                if(k==0)continue;
                int m=start+2*(++row);
                indices.Add(m-2);indices.Add(m-1);indices.Add(m);
                indices.Add(m);indices.Add(m-1);indices.Add(m+1);
            }
        }
        // Fan-shaped groups along the margins. Keep their random stream separate from the arena.
        var rng=new System.Random(715);
        float Noise()=>(float)rng.NextDouble();
        void Ribbon(Vector3 at,Vector3 across,float level,Color color,int step){
            int k=pts.Count;
            pts.Add(at-across);pts.Add(at+across);
            tex.Add(new Vector2(-1,level));tex.Add(new Vector2(1,level));
            pigment.Add(color);pigment.Add(color);
            if(step==0)return;
            indices.Add(k-2);indices.Add(k-1);indices.Add(k);
            indices.Add(k);indices.Add(k-1);indices.Add(k+1);
        }
        for(int clump=0;clump<169;clump++){
            float z=-8.5f+Noise()*16;
            float bank=clump%2==0?1:-1;
            float x=bank*(1.53f+Noise()*1.59f+.24f*Sin(z*2))-.31f*Sin(.8f*z);
            if(clump<19){x=1.43f+Noise()*1.17f;z=-3.57f+Noise()*1.44f;}
            var o=new Vector3(x,-.021f,z);
            float h=(.33f+.45f*Noise())*(1+.13f*Sin(z*3+x));
            for(int j=0;j<12;j++){
                float a=j*2.4f+Noise();
                var radial=new Vector3(Cos(a),0,Sin(a));
                var side=new Vector3(-Sin(a),0,Cos(a));
                float length=h*(.4f+Noise()*.71f);
                float width=.013f+Noise()*.017f;
                var basePoint=o+radial*(Noise()*.16f);
                var leaf=Color.Lerp(new Color(.081f,.084f,.019f),new Color(.42f,.274f,.071f),Noise());
                for(int k=0;k<=5;k++){
                    float t=k/5f;
                    var c=leaf*(.39f+.78f*t);c.a=length;
                    var m=basePoint+length*(U*(t-.46f*t*t*t)+(.54f*radial+.33f*wind)*t*t);
                    Ribbon(m,side*width*(.69f+.29f*Sin(PI*t)-.68f*t*t),.61f*t,c,k);
                }
            }
            for(int j=0;j<6;j++){
                var point=o+new Vector3(Noise()-.5f,0,Noise()-.5f)*.34f;
                var bow=wind*(.33f+.48f*Noise())+new Vector3(.26f*Noise(),0,.45f*Sin(j*4));
                float length=h*(.89f+Noise()*.51f);
                var plume=Color.Lerp(new Color(.54f,.294f,.14f),new Color(1,.732f,.51f),Noise());
                plume.a=length;
                for(int k=0;k<13;k++){
                    float t=k<4?k*.211f:.655f+(k-4)*.043125f;
                    float q=Clamp01((t-.655f)/.345f);
                    var m=point+length*(U*(t-.139f*q*q)+bow*(.62f*t*t+.183f*q));
                    var across=Vector3.Lerp(new Vector3(.71f,0,.57f),new Vector3(.07f,-1,.12f),q);
                    Ribbon(m,across*(.004f+.036f*Sin(PI*q))*length,t,plume,k);
                }
            }
        }
        // Split plumes on the verge. The shaft and secondary sprays share one ribbon mesh.
        for(int group=0;group<87;group++){
            float z=-7.4f+Noise()*14.8f;
            float x=(group%2==0?1:-1)*(1.64f+Noise()*1.32f)-.39f*Sin(.82f*z);
            Vector3 home=new Vector3(x,-.009f,z);
            if(lengthLane(home)<1.65f)continue;
            float stature=.35f+Noise()*.49f;
            for(int j=0;j<5;j++){
                var start=home+new Vector3(Noise()-.5f,0,Noise()-.5f)*.43f;
                float h=stature*(.84f+.42f*Noise());
                Vector3 bow=wind*(.49f+Noise()*.38f)+new Vector3(0,0,.34f*Sin(j*2.4f));
                var ivory=Color.Lerp(new Color(.64f,.355f,.21f),new Color(1,.812f,.62f),Noise());
                ivory.a=h;
                Vector3 Arc(float t)=>start+h*(U*(t-.17f*t*t*t)+bow*t*t);
                for(int k=0;k<=8;k++){
                    float t=k/8f;
                    Ribbon(Arc(t),new Vector3(.68f,-t,.39f)*(.004f+.021f*Max(0,Sin((t-.61f)*8.05f)))*h,t,ivory,k);
                }
                for(int k=0;k<7;k++){
                    float t=.626f+k*.044f;
                    float s=(k%2==0?1:-1);
                    var across=new Vector3(.005f,.008f,.006f)*h;
                    Ribbon(Arc(t),across*.28f,t,ivory,0);
                    Ribbon(Arc(t+.047f)+U*(s*.024f*h),across,t+.047f,ivory,1);
                    Ribbon(Arc(t+.104f)+new Vector3(.016f,s*.056f,.02f)*h,across*.04f,t+.104f,ivory,2);
                }
            }
        }
        var mesh=new Mesh{name="Espigas ao vento",indexFormat=IndexFormat.UInt32};
        mesh.SetVertices(pts);mesh.SetUVs(0,tex);mesh.SetColors(pigment);mesh.SetTriangles(indices,0);mesh.UploadMeshData(true);
        var stalks=new GameObject(mesh.name);stalks.transform.SetParent(root,false);
        stalks.AddComponent<MeshFilter>().sharedMesh=mesh;
        var r=stalks.AddComponent<MeshRenderer>();r.sharedMaterial=Flat(3);r.shadowCastingMode=ShadowCastingMode.TwoSided;
    }
}
}
