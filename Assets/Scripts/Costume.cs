using UnityEngine;
using static UnityEngine.Mathf;
namespace MareDosSinos {
internal sealed partial class Duelist {
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
    static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
    readonly bool master;
    readonly Transform root,rig,body,head,sword,coat,shadow;
    readonly Transform[] old,thigh=new Transform[2],calf=new Transform[2],foot=new Transform[2],upper=new Transform[2],lower=new Transform[2],hand=new Transform[2],braid=new Transform[10];
    Transform scabbard,edge,flask;
    readonly Material silk;
    Mesh cloak;
    Vector3[] cloth;
    readonly string blue,red,hair,skin;
    const string ink="231C29",leather="4C2823",brass="E7A848",cream="FFE8B1";
    Lacquer New(Transform parent,string name)=>new Lacquer(parent,name,silk);
    public void Dye(string hex){
        robeTone=Meadow.Tint(hex).linear;
        silk.SetVector("_Robe",robeTone);
    }
    public Duelist(Transform parent,bool enemy){
        master=enemy;root=parent;
        old=new Transform[root.childCount];
        for(int i=0;i<old.Length;i++)old[i]=root.GetChild(i);
        rig=new GameObject("Traje • Poente").transform;rig.SetParent(root,false);
        silk=new Material(Resources.Load<Shader>("Duelo"));
        blue=master?"252032":"30314B";red=master?"6A3840":"AA392A";
        hair=master?"E9D8C5":"211B24";skin=master?"E1A57A":"F1B389";
        body=Joint(rig,"Traje");
        if(!master){
            var charm=New(rig,"Cantil de bronze");
            charm.Cord(leather,.018f,V(-.12f,.018f,-.088f),V(-.108f,.023f,-.221f),V(-.064f,-.018f,-.354f),V(-.037f,.05f,-.198f),V(.022f,.012f,-.113f));
            var bottle=V(-.064f,-.152f,-.354f);
            // A turned bronze vessel with continuous curves instead of stacked faceted discs.
            charm.Vessel(bottle);
            // Narrow hammered band around the flask. Keep it in the existing mesh.
            var joinery=new Vector3[33];
            for(int j=0;j<=32;j++){
                float angle=j*PI/16;
                var facet=V(.111f*Sin(angle),0,.083f*Cos(angle));
                joinery[j]=bottle+facet*1.01f+Y*(.004f*Cos(8*angle));
                if(j%4==2)charm.Bead("F3C178",bottle+facet*1.031f,.008f,.008f,.008f,7);
            }
            charm.Cord("764527",.005f,joinery);
            charm.Cord("BD823B",.003f,bottle+V(-.04f,.096f,-.033f),bottle+V(-.08f,.066f,-.026f),bottle+V(-.103f,.046f,0));
            // Double leather sling and brass ferrule follow the hanging flask.
            for(int side=-1;side<=1;side+=2){
                var top=V(-.073f+side*.04f,.049f,-.161f);
                var join=bottle+V(.032f*side,.093f,0);
                charm.Cord("452329",.011f,top,Vector3.Lerp(top,join,.46f)+Y*.023f,join);
                charm.Bead("C98739",join,.016f,.015f,.016f);
            }
            charm.Bead("5A3022",bottle+Y*.153f,.032f,.026f,.031f);
            charm.Bead("EAC27A",bottle+V(-.038f,.05f,-.070f),.013f,.008f,.006f);
            for(int band=0;band<2;band++){
                var rim=new Vector3[41];
                for(int k=0;k<=40;k++){
                    float a=k*PI/20,r=.055f+band*.031f;
                    rim[k]=bottle+V(r*Sin(a),r*Cos(a),band==0?-.075f:-.057f);
                }
                charm.Cord(band==0?"925021":"EEAF50",.0034f,rim);
            }
            
            
            
            for(int petal=0;petal<6;petal++){
                float a=PI*petal/3;
                var c=bottle-Z*.084f;
                charm.Cord("8D522B",.004f,c,c+V(.038f*Sin(a),.038f*Cos(a),0),c+V(.026f*Sin(a+.6f),.026f*Cos(a+.6f),0),c);
            }
            charm.Cord(brass,.035f,bottle+Y*.089f,bottle+Y*.148f);
            for(int band=0;band<3;band++)
                charm.Cord(band==1?"69361F":"EFC47B",.043f,bottle+Y*(.103f+band*.016f),bottle+Y*(.114f+band*.016f));
            flask=charm.Bake();
        }
        coat=Robe();
        head=Face();
        if(master)Braid();else Cloak();
        for(int i=0;i<2;i++)Limbs(i);
        sword=Steel();
        if(master){
            var sheath=New(rig,"Bainha de laca");
            sheath.Rings("451C27",14,(0,.056f,.045f,0),(.86f,.049f,.04f,0),(1.22f,.039f,.032f,.012f));
            foreach(float band in new[]{0f,.10f,1.17f})
                sheath.Rings(brass,14,(band,.058f,.047f,0),(band+.036f,.058f,.047f,0));
            scabbard=sheath.Bake();
        }
        var shade=New(rig,"Sombra");shade.Bead("69412E",Vector3.zero,.417f,.004f,.305f,24);shadow=shade.Bake();shadow.gameObject.SetActive(false);
        Skeleton();Tailor();Present(true);
    }
    public void Present(bool use){
        foreach(var t in old)t.gameObject.SetActive(!use);
        rig.gameObject.SetActive(use);
    }
    readonly Transform[] tie=new Transform[2];
    Transform Ribbon(Transform anchor,int sign){
        var r=New(anchor,"Fita");
        r.Tress(sign>0?"942F2A":"763033",Vector3.zero,V(.113f*sign,-.075f,.033f),
            V(.053f*sign,-.189f,-.047f),V(.165f*sign,-.273f,-.019f),Z,.032f);
        var tr=r.Bake();tr.localPosition=-Y*.084f;return tr;
    }
    void Braid(){
        for(int i=0;i<braid.Length;i++){
            var b=New(i==0?head:braid[i-1],"Trança");
            float r=.061f-i*.00316f;
            // Three interlaced strands, continuous phase at each articulated joint.
            for(int k=0;k<3;k++){
                var strand=new Vector3[15];
                var silkLine=new Vector3[15];
                for(int j=0;j<strand.Length;j++){
                    float u=j/14f;
                    float t=(i+u)*PI+k*(2*PI/3);
                    float radius=r-.0025f*u;
                    strand[j]=V(radius*.476f*Sin(t),-.105f*u,radius*.36f*Sin(2*t));
                    silkLine[j]=strand[j]+Z*r*.565f;
                }
                b.Cord(k==0?"AF907D":k==1?"FFF0D5":"E4C7AA",r*.569f,strand);
                b.Cord("977160",r*.043f,System.Array.ConvertAll(strand,p=>p+Z*r*.542f+X*.010f));
                b.Cord("FFF0D4",r*.038f,silkLine);
                // Fine back seam on the side facing the field.
                var seam=new Vector3[strand.Length];
                for(int j=0;j<seam.Length;j++){
                    float phase=(i+j/14f)*PI+k*(2*PI/3);
                    seam[j]=strand[j]-Z*(.55f*r)+X*(.14f*r*Cos(phase));
                }
                b.Cord(k==1?"D0AC87":"997562",r*.044f,seam);
            }
            if(i%2==0){
                float sign=i%4==0?1:-1;
                b.Tress("F5D9B4",V(0,0,-.52f*r),V(sign*r*1.46f,-.021f,-r*.7f),
                    V(sign*r*1.17f,-.085f,-.58f*r),V(0,-.111f,-.45f*r),X,.0021f);
            }
            b.Bead("996F5F",V(0,-.052f,0),r*.53f,.067f,r*.51f,14);
            if(i==9){
                for(int sign=-1;sign<=1;sign+=2){
                    tie[sign<0?0:1]=Ribbon(b.node,sign);
                    b.Tress("6F2425",-Y*.082f,V(.12f*sign,-.122f,0),V(.052f*sign,-.218f,-.09f),V(.089f*sign,-.159f,-.034f),X,.018f);
                }
                b.Bead("9A3327",-Y*.086f,.035f,.027f,.034f);
                b.Cord(red,.029f,-Y*.07f,-Y*.102f);
                b.Cord("C1864F",.0305f,-Y*.078f,-Y*.082f);
                b.Cord("E1AD6D",.0305f,-Y*.093f,-Y*.097f);
                b.Lock(hair,-Y*.1f,-Y*.16f,V(.035f,-.236f,-.023f),.036f);
            }
            braid[i]=b.Bake();
            var mesh=braid[i].GetComponent<MeshFilter>().sharedMesh;
            var tags=new Vector2[mesh.vertexCount];
            for(int j=0;j<tags.Length;j++)tags[j]=new Vector2(0,-1.43f);
            mesh.uv=tags;
            Painted(braid[i].GetComponent<MeshRenderer>());
            braid[i].localPosition=i==0?V(0,.145f,-.249f):-Y*.105f;
        }
    }
    void Limbs(int i){
        upper[i]=Surface(rig,"Sleeve");
        lower[i]=Surface(rig,"Forearm");
        hand[i]=Surface(rig,i==0?"Left":"Right");
        if(!master){
            // Bound leather over the forearm seam, anchored to the sleeve rather than the sword.
            var wrap=New(lower[i],"Tiras de couro");
            wrap.Rings("522C26",20,(-.158f,.034f,.034f,0),(-.149f,.044f,.044f,0),(-.105f,.051f,.051f,0),(-.097f,.046f,.046f,0));
            for(int band=0;band<3;band++){
                float y=-.149f+.016f*band,r=.046f+.0025f*band;
                wrap.Rings(band==1?"814530":"673126",20,(y,r,r,0),(y+.011f,r+.0018f,r+.0018f,0));
            }
            var edge=new Vector3[33];
            for(int k=0;k<33;k++){
                float a=k*PI/16;
                float y=-.126f+.018f*Sin(a);
                float r=.051f+.003f*Sin(a);
                edge[k]=V(r*Sin(a),y,r*Cos(a));
            }
            wrap.Cord("C28B52",.002f,edge);
            wrap.Bead("DEA662",V(.053f,-.108f,0),.004f,.006f,.006f,8);
            wrap.Bake();
        }
        thigh[i]=Surface(rig,"Trouser");
        var boot=New(rig,"Perneira");
        boot.Rings(leather,14,(-.25f,.061f,.07f,0),(-.14f,.058f,.061f,0),(.111f,.086f,.087f,0),(.16f,.092f,.09f,0));
        boot.Rings(master?blue:"B28B67",16,(.09f,.078f,.082f,0),(.143f,.106f,.116f,0),(.243f,.099f,.101f,0));
        if(!master){
                boot.Rings("B78B61",28,(.014f,.077f,.086f,0),(.026f,.09f,.094f,0),
                    (.033f,.102f,.103f,.003f),(.048f,.09f,.091f,0),
                    (.062f,.124f,.126f,.01f),(.112f,.135f,.136f,.011f),
                    (.178f,.136f,.138f,.008f),(.242f,.107f,.117f,0));
                boot.Rings("734731",24,(.023f,.094f,.1f,0),(.03f,.1f,.102f,0));
                for(int j=0;j<7;j++){
                    float a=2*PI*j/7;
                    var radial=V(Sin(a),0,Cos(a));
                    var across=V(Cos(a),0,-Sin(a));
                    boot.Tress("936547",Y*.049f+radial*.093f,Y*.067f+radial*.145f+across*.01f,
                        Y*.12f+radial*.137f+across*.021f,Y*(.136f+.043f*Sin(j))+radial*.128f+across*.04f,across,.004f);
                }
            }
            for(int j=0;j<3;j++){
            float y=-.195f+.122f*j,r=.071f+j*.011f;
            boot.Rings("71402D",22,(y,r,r,0),(y+.027f,r,r,0));
                boot.Rings("A16A45",22,(y+.002f,r+.001f,r+.001f,0),(y+.006f,r+.001f,r+.001f,0));
        }
        if(!master)for(int stripe=0;stripe<2;stripe++){
            Vector3[] lace=new Vector3[26];
            for(int k=0;k<26;k++){
                float u=k/25f,a=u*PI*3.75f*(stripe==0?1:-1),r=.066f+.019f*u;
                lace[k]=V(Sin(a)*r,u*.192f-.195f,Cos(a)*(r+.006f));
            }
            boot.Cord(stripe==0?"593128":"744131",.0073f,lace);
        }
        calf[i]=boot.Bake();
        var shoe=New(rig,"Botas");
        shoe.Rings(leather,16,(-.067f,.081f,.148f,.057f),(-.022f,.084f,.153f,.059f),(.019f,.071f,.132f,.041f),(.07f,.059f,.066f,0));
        shoe.Rings("734437",22,(-.057f,.083f,.151f,.058f),(-.05f,.085f,.155f,.059f));
          for(int s=-1;s<=1;s+=2){
              shoe.Cord("372122",.004f,V(.067f*s,-.033f,.15f),V(.051f*s,.012f,.114f),V(.039f*s,.044f,.079f),V(.042f*s,.064f,.023f));
              shoe.Cord("875638",.007f,V(.058f*s,.013f,.074f),V(.019f*s,.042f,.084f),V(-.051f*s,.039f,.048f));
          }
          shoe.Rings(ink,16,(-.078f,.085f,.155f,.061f),(-.054f,.084f,.155f,.061f));foot[i]=shoe.Bake();
    }
    Transform Steel(){
        var steel=New(rig,"Espada");
        steel.Rings(ink,12,(-.269f,.023f,.021f,0),(.098f,.023f,.021f,0));
        for(int i=0;i<10;i++){
            float h=-.25f+.032f*i;
            steel.Rings(i==0?brass:"714230",16,(h,.025f,.023f,0),(h+.012f,.025f,.023f,0));
            for(int s=-1;s<=1;s+=2){
                steel.Cord("B77E45",.0026f,V(-.02f,h,.011f*s),V(0,h+.015f,.024f*s),V(.02f,h+.03f,.011f*s));
                steel.Cord("865231",.003f,V(.02f,h,.011f*s),V(0,h+.015f,.024f*s),V(-.02f,h+.03f,.011f*s));
            }
        }
        steel.Rings(brass,22,(.068f,.02f,.02f,0),(.079f,.089f,.077f,0),(.098f,.085f,.077f,0),(.113f,.034f,.027f,0),(.154f,.032f,.023f,0));
        steel.Rings("925823",32,(.085f,.09f,.08f,0),(.094f,.09f,.08f,0));
        for(int i=0;i<8;i++){
            float a=i*PI*.25f;
            Vector3 petal=V(.063f*Sin(a),.106f,.054f*Cos(a));
            steel.Bead("573321",petal,.009f,.004f,.008f);
              steel.Bead("F0C478",petal+Y*.0036f,.0048f,.0021f,.0048f,8);
              var tangent=V(Cos(a),0,-Sin(a));
              var ray=V(Sin(a),0,Cos(a));
              for(int petalSide=-1;petalSide<=1;petalSide+=2){
                  var start=Y*.111f+ray*.029f;
                  steel.Tress("70411D",start,start+ray*.022f+tangent*(.001f*petalSide),
                      petal-ray*.009f+tangent*(.018f*petalSide),petal,.001f*Y+X,.00165f);
              }
        }
        steel.Rings("F2C571",40,(.091f,.091f,.081f,0),(.096f,.091f,.081f,0),(.099f,.087f,.077f,0));
        for(int side=-1;side<=1;side+=2){
            var line=new Vector3[33];
            for(int j=0;j<=32;j++){
                float a=j*PI/16;
                line[j]=V(.044f*Sin(a),side>0?.109f:.076f,.039f*Cos(a));
            }
            steel.Cord("A05627",.0028f,line);
        }
        var grip=steel.Bake();
        steel=New(grip,"Fio");
        edge=steel.Forge();
        return grip;
    }
}
internal sealed partial class Lacquer {
    // A ridge, a flat and a bevel on each side. Duplicate edges preserve crisp facet normals.
    public void Vessel(Vector3 center){
        int start=vertices.Count;
        for(int i=0;i<=16;i++){
            float a=i*PI/16-PI*.5f;
            float r=Max(.001f,Cos(a));
            var shade=Color.Lerp(Meadow.Tint("835024").linear,Meadow.Tint("D69D43").linear,.5f+.5f*Sin(a));
            for(int j=0;j<32;j++){
                float b=j*PI/16;
                vertices.Add(center+new Vector3(.111f*r*Sin(b),.113f*Sin(a),.083f*r*Cos(b)));
                colors.Add(shade);
                if(i>0)Quad(start+(i-1)*32+j,start+(i-1)*32+(j+1)%32,32);
            }
        }
    }
    public Transform Forge(){
        const int slices=48;
        float[] across={-1,-.62f,.49f,1,.49f,-.62f,-1};
        float[] depth={0,1,.69f,0,-.69f,-1,0};
        string[] tones={"6F6480","C2BDD0","FFF6DE","FFF6DE","C2BDD0","6F6480"};
        var uv=new System.Collections.Generic.List<Vector2>();
        for(int panel=0;panel<6;panel++){
            var color=Meadow.Tint(tones[panel]).linear;
            for(int j=0;j<=slices;j++){
                float u=j/(float)slices;
                float point=Clamp01((u-.9167f)*12);
                float w=(.0208f-.0045f*u)*(1-.997f*point*point);
                for(int k=panel;k<=panel+1;k++){
                    vertices.Add(new Vector3(across[k]*w-.0185f*point*point,.149f+1.187f*u,
                        depth[k]*.007f*(1-.993f*point)+.023f*u*u));
                    uv.Add(new Vector2(across[k],4+u));colors.Add(color);
                }
                if(j!=0)Quad(vertices.Count-4,vertices.Count-3,2);
            }
        }
        var blade=Bake();
        var metal=blade.GetComponent<MeshFilter>().sharedMesh;
        metal.SetUVs(0,uv);
        // Tilt the polished flats very slightly towards the cutting edge.
        // Paired rows share the bend so a reflection travels continuously along the steel.
        var normals=metal.normals;
        for(int k=0;k<normals.Length;k++){
            int panel=k/(2*(slices+1));
            float t=uv[k].y-4;
            float ridge=panel==1||panel==4?1:.29f;
            float roll=(panel<3?1:-1)*ridge*(3.6f*Sin(PI*t)+6.3f*SmoothStep(0,1,InverseLerp(.81f,1,t)));
            normals[k]=Quaternion.AngleAxis(roll,Vector3.up)*normals[k];
        }
        metal.normals=normals;
        return blade;
    }
}
}
