using UnityEngine;
using static UnityEngine.Mathf;

namespace MareDosSinos {
internal sealed partial class Duelist {
    // The upper wrap follows the pleats at its waist. Only the free side catches wind.
    const int Across=24;
    Mesh wrap;
    Vector3[] lap;
    Transform knot;
    void MakeWrap(Transform anchor){
        wrap=new Mesh{name="Sobreposição de seda"};
        wrap.MarkDynamic();
        lap=new Vector3[(Rows+1)*(Across+1)];
        var pigment=new Color[lap.Length];
        var uv=new Vector2[lap.Length];
        var tri=new int[6*Rows*Across];
        var dye=Meadow.Tint(blue).linear;
        dye.a=0;
        for(int j=0;j<=Rows;j++)for(int i=0;i<=Across;i++){
            int k=j*(Across+1)+i;
            pigment[k]=dye;
            uv[k]=new Vector2(i/(float)Across,6+j/(float)Rows);
            if(i==Across||j==Rows)continue;
            int a=6*(j*Across+i);
            tri[a]=k;tri[a+1]=k+Across+1;tri[a+2]=k+1;
            tri[a+3]=k+1;tri[a+4]=k+Across+1;tri[a+5]=k+Across+2;
        }
        wrap.vertices=lap;wrap.colors=pigment;wrap.uv=uv;wrap.triangles=tri;
        var outer=Joint(anchor,"Pano de ginkgo");
        outer.gameObject.AddComponent<MeshFilter>().sharedMesh=wrap;
        Painted(outer.gameObject.AddComponent<MeshRenderer>());
        var obi=New(anchor,"Laço de cinábrio");
        for(int side=-1;side<=1;side+=2){
            var p=V(.124f*side,.051f,.037f);
            obi.Tress("8C281D",Vector3.zero,p+Y*.038f,p-X*.021f*side,p-Y*.025f,Y,.017f);
            obi.Tress("AF3924",p-Y*.025f,p-Y*.074f,V(.024f*side,-.018f,.048f),Vector3.zero,Y,.012f);
            obi.Tress("92251E",Vector3.zero,V(.021f*side,-.089f,.072f),V(.068f*side,-.209f,.13f),
                      V(.045f*side,-.354f-.058f*side,.163f),X,.013f);
        }
        obi.Bead("CB8945",Vector3.zero,.031f,.023f,.025f);
        knot=obi.Bake();
        knot.localPosition=V(-.066f,.014f,.202f);
    }
    void FlutterWrap(float t,float force){
        float breeze=.34f*response[4].x+Sin(2.7f*t)+.34f*Sin(4.9f*t);
        knot.localRotation=Quaternion.Euler(-3-6*force,6*breeze,7*breeze+trailing*17);
        for(int j=0;j<=Rows;j++){
            float u=j/(float)Rows;
            for(int i=0;i<=Across;i++){
                float w=i/(float)Across;
                float free=u*u*w*w;
                float wave=Sin(3.7f*t-4*u+2*w)+.35f*Sin(6*t+3*w);
                float sample=Strips*(.016f+.294f*w+.047f*u);
                int a=(int)sample;
                int k=j*(Strips+1)+a;
                float angle=sample*2*PI/Strips-.29f;
                var radial=V(Sin(angle),0,Cos(angle));
                var point=Vector3.Lerp(pleats[k],pleats[k+1],sample-a);
                point+=radial*(.016f+u*.017f+free*(.083f+.049f*wave+.084f*force));
                point.y+=u*(.031f+.072f*w)+free*(.071f+.049f*wave+.084f*force);
                float dragFold=Sin(PI*w)*u*u*Sin(2.3f*t-3.4f*u+1.8f*w);
                point+=radial*.023f*dragFold;
                point.y+=free*(.087f*response[4].y+.038f*landingTilt-.013f*hemRate)+.017f*dragFold;
                point.y=Max(point.y,.018f-coat.localPosition.y);
                point.z+=free*(.074f*wave-.06f*drive+.103f*response[4].x);
                lap[j*(Across+1)+i]=point;
            }
        }
        wrap.SetVertices(lap,0,lap.Length,UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
        wrap.RecalculateNormals();wrap.bounds=hem.bounds;
    }
}
}
