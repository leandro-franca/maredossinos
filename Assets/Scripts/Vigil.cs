using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace MareDosSinos {
internal sealed partial class Lacquer {
    // The ankle-high grass is double-sided. Two bends suffice at game distance.
    public void Sprig(string pigment,Vector3 a,Vector3 b,Vector3 c,Vector3 tip,Vector3 side,float width){
        int start=vertices.Count;
        var top=Meadow.Tint(pigment).linear;
        for(int j=0;j<4;j++){
            float t=j/3f,u=1-t;
            var p=a*(u*u*u)+b*(3*u*u*t)+c*(3*u*t*t)+tip*(t*t*t);
            var span=side*(width*(1-t*t*.98f));
            vertices.Add(p-span);vertices.Add(p+span);
            var tone=Color.Lerp(top*.48f,top,t);
            colors.Add(tone);colors.Add(tone);
            if(j>0)Quad(start+2*j-2,start+2*j-1,2);
        }
    }
    // Short, broken strokes along a trunk. Local tangent keeps the profile
    // readable from the entire clearing without rotating it with the camera.
    public void Cedar(Vector3 root,float h,float seed){
        var side=Vector3.Cross(Vector3.up,root).normalized*h;
        var up=Vector3.up*h;
        var dark=Meadow.Tint("493254").linear;
        var light=Meadow.Tint("955673").linear;
        void Brush(Vector3 a,Vector3 b,Vector3 c,float warmth){
            int start=vertices.Count;
            vertices.Add(a);vertices.Add(b);vertices.Add(c);
            colors.Add(dark);colors.Add(Color.Lerp(dark,light,warmth));colors.Add(Color.Lerp(dark,light,warmth*.59f));
            faces.Add(start);faces.Add(start+1);faces.Add(start+2);
        }
        var axis=up+side*(.032f*Sin(seed));
        Brush(root-side*.025f,root+axis,root+side*.025f,.4f);
        for(int row=0;row<15;row++)for(int d=-1;d<=1;d+=2){
            float wave=seed+row*5.27f+d*2;
            float t=.14f+row*.055f+.019f*Sin(wave);
            float spread=(1-t)*(.19f+.061f*Cos(2*wave))+.012f;
            var p=root+axis*t;
            var tip=p+side*(d*spread)-up*(.029f+.028f*Sin(wave));
            float glow=.33f+.22f*Cos(wave);
            Brush(p-side*(d*.013f),p+up*Min(.12f,1-t),tip,glow);
            Brush(p+up*.052f,tip+up*(.022f*Cos(4*wave)),p-up*.031f,glow);
            Brush(p+side*(d*spread*.33f),tip+up*(.047f+.018f*Cos(wave)),tip-side*(d*spread*.27f),glow);
        }
    }
    // Uneven, bevelled courses with a broken cap of lichen on the upper faces.
    public void Boulder(Vector3 center,Vector3 size,int seed,bool block=false,bool moss=true){
        int n=block?16:11;
        int start=vertices.Count;
        float theta=seed*2.39996f;
        float[] heights={-1,-.8f,.37f,.78f,1};
        float[] width=block?new[]{.83f,1,.99f,.96f,.8f}:new[]{.58f,1,.93f,.69f,.29f};
        for(int row=0;row<5;row++){
            for(int j=0;j<n;j++){
                float a=j*2*PI/n+(block?PI/16:theta);
                float x=Sin(a),z=Cos(a);
                float radial=width[row]*(1+(block?.04f:.137f)*Sin(7*a+theta+row*.91f));
                if(block)radial/=Max(Abs(x),Abs(z));
                float y=heights[row]+(block?.038f:.103f)*Cos(3*a+theta+row);
                vertices.Add(center+Vector3.Scale(size,new Vector3(x*radial,y,z*radial)));
                float patina=Sin(a*3+theta)+Cos(7*a-theta);
                bool green=moss&&(row==4||row==3&&patina>-.4f||row==2&&patina>1.28f);
                var pigment=Meadow.Tint(green?(row==4?"787337":"53582B"):row==0?"393338":row==1?"574B4C":patina>0?"817266":"70656A").linear;
                colors.Add(pigment);
                if(row>0)Quad(start+(row-1)*n+j,start+(row-1)*n+(j+1)%n,n);
            }
        }
        for(int j=1;j<n-1;j++){
            faces.Add(start+4*n);faces.Add(start+4*n+j);faces.Add(start+4*n+j+1);
            faces.Add(start);faces.Add(start+j+1);faces.Add(start+j);
        }
    }
}
internal sealed partial class Meadow {
    static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);
    void Vigil(Material paint){
        var site=new GameObject("Vigília da travessia").transform;
        site.SetParent(root,false);site.position=P(-12.35f,0,-.67f);
        site.LookAt(P(0,0,-4));
        var arch=new Lacquer(site,"Portal de basalto",paint);
        for(int s=-1;s<=1;s+=2){
            arch.Boulder(P(s*1.05f,.37f,0),P(.46f,.52f,.47f),s+4,true);
            for(int k=0;k<4;k++)
                arch.Boulder(P(s*(1.05f-k*.018f),1.17f+.65f*k,0),P(.255f,.36f,.301f),k+7*s,true,k==3);
            arch.Boulder(P(s*.99f,3.36f,0),P(.35f,.19f,.38f),19*s,true);
        }
        arch.Boulder(P(0,3.72f,0),P(1.62f,.275f,.40f),25,true);
        arch.Boulder(P(0,3.99f,0),P(1.78f,.13f,.47f),32,true);
        var rope=new Vector3[27];
        for(int j=0;j<rope.Length;j++){
            float x=(j-13)/13f;rope[j]=P(x,3.27f-.31f*(1-x*x),.303f);
            if(j%4==1&&j>1&&j<25){
                var knot=rope[j];
                arch.Cord("D0A466",.021f,knot,knot-U*.15f);
                arch.Tress("F1D6A2",knot-U*.09f,knot+P(-.075f,-.22f,0),knot+P(.073f,-.29f,.04f),knot+P(.03f,-.45f,.02f),Vector3.right,.058f);
            }
        }
        arch.Cord("684532",.034f,rope);
        for(int strand=0;strand<3;strand++){
            var cord=new Vector3[185];
            for(int j=0;j<cord.Length;j++){
                float u=j/184f,x=2*u-1,a=2*PI*(strand/3f+u*14);
                cord[j]=P(x,3.27f-.31f*(1-x*x)+.023f*Cos(a),.303f+.023f*Sin(a));
            }
            arch.Cord(strand==0?"996334":strand==1?"B58A51":"D3AF6A",.022f,cord);
        }
        arch.Boulder(P(0,.51f,.47f),P(1.06f,.61f,.79f),41,true);
        arch.Boulder(P(0,1.14f,.5f),P(.83f,.134f,.72f),42,true,false);
        for(int j=0;j<44;j++){
            float x=1.68f*Sin(j*2.39996f);
            float f=.041f+.068f*(1+Cos(j*8.7f));
            arch.Bead(j%3==0?"757329":"525424",P(x,4.057f+.028f*Sin(j),.37f),f*1.36f,f*.64f,f,8);
            if(j%6!=0)continue;
            var last=P(x,4.09f,.449f);
            for(int k=0;k<4+j%5;k++){
                float side=k%2==0?1:-1;
                var next=last+P(.042f*Sin(j+1.7f*k),-.088f,.018f);
                arch.Cord("544823",.012f,last,next);
                arch.Tress(k%3==0?"A39146":"757537",last,next+P(.073f*side,.04f,0),next+P(.11f*side,-.015f,.06f),next+P(.105f*side,-.08f,.04f),Vector3.right,.051f);
                last=next;
            }
        }
        // Small offering tablets suspended under the lintel.
        for(int i=0;i<3;i++){
            float x=-.83f+.128f*i;
            var knot=P(x,3.27f-.31f*(1-x*x),.314f);
            var tablet=knot-U*(.34f+.085f*Sin(i*4));
            arch.Cord("9C422B",.007f,knot,tablet);
            arch.Boulder(tablet,P(.051f,.094f,.015f),i+193,true,false);
            arch.Cord("EBB760",.005f,tablet+P(-.023f,.032f,.02f),tablet+P(.023f,.032f,.02f));
            arch.Cord("D38040",.006f,tablet+P(0,.055f,.02f),tablet+P(0,-.05f,.02f));
        }
        // Small alpine flowers in the moss pockets. Leave the archway clear.
        for(int j=0;j<17;j++){
            float x=1.56f*Sin(j*2.4f);
            var blossom=P(x,4.066f+.066f*Sin(j*1.36f),.52f+.028f*Cos(j));
            for(int k=0;k<5;k++){
                float a=j+2*k*PI/5;
                arch.Bead(j%3==0?"C98894":"ECD2B8",blossom+P(.027f*Cos(a),.027f*Sin(a),0),.022f,.022f,.012f,6);
            }
            arch.Bead("CD8B39",blossom+P(0,0,.013f),.016f,.016f,.009f,6);
        }
        arch.Bake();
        var votive=new Material(paint);
        votive.SetVector("_Votive",new Vector4(0,1,0,0));
        var idol=new Lacquer(site,"Guardião das marés",votive);
        idol.node.localPosition=P(0,1.24f,.42f);
        idol.Rings("655C54",22,(0,.49f,.38f,0),(.14f,.53f,.42f,0),(.27f,.387f,.36f,0),(.64f,.33f,.29f,0),(.72f,.17f,.19f,0));
        idol.Rings("968676",32,(.672f,.108f,.131f,0),(.72f,.219f,.231f,0),(.79f,.276f,.263f,.011f),
            (.873f,.313f,.294f,.007f),(.972f,.328f,.306f,0),(1.05f,.321f,.304f,0),(1.18f,.262f,.252f,0),(1.28f,.091f,.082f,0));
        idol.Rings("7F2420",28,(.59f,.385f,.345f,0),(.614f,.382f,.345f,0));
        for(int j=0;j<17;j++){
            float a=(j-8)*.19f;
            var point=P(.348f*Sin(a),.637f-.146f*Cos(a),.386f*Cos(a));
            idol.Bead(j==8?"DB9F47":"603C31",point,.025f,.027f,.026f,9);
        }
        idol.Cord("615249",.008f,P(-.061f,.855f,.279f),P(0,.841f,.292f),P(.061f,.855f,.279f));
        idol.Bead("7C7064",P(0,.93f,.298f),.035f,.046f,.031f);
        idol.Rings("AC3627",24,(.566f,.37f,.329f,0),(.68f,.39f,.306f,0),(.742f,.308f,.267f,0));
        idol.Tress("C5442D",P(-.13f,.68f,.26f),P(.04f,.62f,.382f),P(.053f,.37f,.401f),P(.19f,.29f,.45f),Vector3.right,.16f);
        for(int s=-1;s<=1;s+=2){
            idol.Cord("463839",.014f,P(.059f*s,.995f,.303f),P(.12f*s,.969f,.293f),P(.188f*s,.993f,.249f));
            idol.Bead("73665A",P(.306f*s,.412f,.176f),.136f,.22f,.149f);
            idol.Bead("978577",P(.085f*s,.37f,.38f),.106f,.084f,.093f);
            idol.Bead("827361",P(.229f*s,.123f,.267f),.243f,.142f,.183f);
            var candle=P(s*.595f,.08f,.58f);
            idol.Bead("442E2B",candle-U*.076f,.114f,.036f,.114f,18);
            idol.Bead("D19948",candle-U*.062f,.093f,.023f,.093f,18);
            idol.Cord("A43227",.059f,candle-U*.07f,candle+U*.092f);
            idol.Bead("DA6643",candle+U*.091f,.059f,.013f,.059f,14);
            idol.Cord("392120",.006f,candle+U*.091f,candle+U*.13f);
            idol.Bead("FFB342",candle+U*.16f,.034f,.078f,.034f);
            idol.Bead("FFF5BC",candle+U*.15f+Vector3.forward*.025f,.021f,.039f,.021f);
        }
        idol.Rings("504039",32,(1.061f,.48f,.48f,0),(1.088f,.492f,.492f,0),(1.313f,.115f,.115f,0),(1.356f,.012f,.012f,0));
        idol.Rings("A28154",32,(1.079f,.495f,.495f,0),(1.108f,.465f,.465f,0));
        for(int j=0;j<6;j++){
            float h=1.12f+j*.034f,r=.452f-j*.057f;
            idol.Rings(j%2==0?"9D7646":"745133",36,(h,r,r,0),(h+.012f,r-.017f,r-.017f,0));
        }
        for(int k=0;k<18;k++){
            float a=2*PI*k/18;
            idol.Cord("8A6848",.012f,U*1.35f,P(.47f*Sin(a),1.099f,.47f*Cos(a)));
        }
        idol.Cord("E07C43",.009f,P(-.074f,.6f,.35f),P(-.043f,.48f,.406f),P(.017f,.356f,.436f));
        idol.Bead("C58E41",P(0,.033f,.675f),.194f,.061f,.125f);
        for(int j=0;j<8;j++){
            float a=j*2.4f;
            idol.Bead("EEAD46",P(.088f*Sin(a),.096f+.021f*(j%3),.68f+.054f*Cos(a)),.048f,.038f,.044f);
        }
        idol.Cord("513933",.009f,P(-.054f,.87f,.298f),P(0,.86f,.305f),P(.054f,.87f,.298f));
        idol.Bake();
        var verge=new Lacquer(root,"Margens de pedra",paint);
        for(int k=0;k<43;k++){
            float a=k*2.4f,r=12.67f+R()*.89f;
            float size=.39f+.67f*R();
            if(Cos(a)>.55f)size*=.59f;
            verge.Boulder(P(Sin(a)*r,.09f,Cos(a)*r),P(size,size*.93f,size*.86f),k);
        }
        for(int k=0;k<118;k++){
            float a=k*2.4f,r=1.6f+R()*8.4f;
            float size=.053f+.177f*Pow(R(),2);
            var o=P(Sin(a)*r,-.011f,Cos(a)*r);
            verge.Boulder(o,P(size,.014f+size*.105f,size*.64f),k,false,k%6==0);
        }
        // A broken footpath leads from the gate into the meadow.
        var cobbles=new System.Random(927);
        float Next()=>(float)cobbles.NextDouble();
        for(int j=0;j<45;j++){
            float z=-6.8f+j*.32f;
            float center=.37f*Sin(.85f*z)+.19f*Sin(z*2.3f);
            for(int k=0;k<4;k++){
                float x=center+(k-1.5f)*.51f+Next()*.31f;
                if(Next()<(Abs(x)<.37f?.69f:.39f))continue;
                float size=.113f+Next()*.162f;
                var at=P(x,-.027f,z+.238f*Next());
                verge.Boulder(at,P(size,.036f+Next()*.016f,size*.61f),j*4+k,false,k==0);
                for(int n=0;n<4;n++){
                    float w=.017f+Next()*.048f;
                    verge.Boulder(at+P(Next()*.54f-.27f,.021f,.113f+Next()*.067f),P(w,.014f,w*.68f),n*97+j,false,false);
                }
            }
        }
        for(int j=0;j<102;j++){
            float z=-7+j*.14f;
            float bank=(j%2==0?1:-1)*(.87f+.39f*Next())+.26f*Sin(z);
            if(Next()<.29f)continue;
            var baseStone=P(bank,-.024f,z);
            float r=.081f+.137f*Next();
            verge.Boulder(baseStone,P(r,.036f+.044f*Next(),r*.72f),j+425,false,j%3!=0);
            for(int n=0;n<4;n++){
                var sprout=baseStone+P(.86f*r,.025f,n*.032f);
                var end=sprout+P(.052f*Sin(n*2),.037f+.116f*Next(),.056f*Cos(n*2));
                verge.Tress(n==2?"BA9345":"797638",sprout,sprout+U*.055f,end+U*.031f,end,Vector3.right,.009f);
            }
        }
        verge.Bake();
        Wildflowers();
        // Low outcrops sink under a combatant, leaving the existing flat hit plane intact.
        var mineral=new Material(paint);mineral.SetFloat("_Vista",2);mineral.SetTexture("_Mineral",Resources.Load<Texture2D>("Trilha"));
        // Shared soft contact wash for the big rocks and their satellite chips.
        var wash=new Mesh{name="Terra úmida"};
        var points=new List<Vector3>();var stains=new List<Color>();
        var coords=new List<Vector2>();var triangles=new List<int>();
        void Shade(Vector3 at,float radius,float opacity){
            int start=points.Count;
            at+=P(.13f*radius,.034f,-.15f*radius);
            for(int i=0;i<4;i++){
                float x=(i&1)*2-1,z=(i>>1)*2-1;
                coords.Add(new Vector2(x,z));
                points.Add(at+P(x*1.43f,0,z*1.26f)*radius);
                stains.Add(new Color(.065f,.069f,.115f,opacity));
            }
            triangles.AddRange(new[]{start,start+1,start+2,start+1,start+3,start+2});
        }
        var rocks=new Lacquer(root,"Xisto da trilha",mineral);
        Vector3[] outcrops={P(1.97f,0,-2.27f),P(2.79f,0,-1.98f),P(-3.68f,0,-3.69f),
            P(-3.87f,0,2.8f),P(3.43f,0,1.12f),P(-3.17f,0,.25f),P(-1.89f,0,6.35f),
            P(4.89f,0,4.36f),P(-4.31f,0,-6.79f),P(3.46f,0,-6.33f),P(1.22f,0,-4.87f),P(1.68f,0,-4.71f),
            P(-3.16f,0,-1.77f),P(-2.97f,0,-2.02f),P(2.78f,0,3.39f)};
        // Low grass cannot hide the duel. Exclude it from the tall scenery
        // camera cutout, which would leave flat stubs above the soil.
        var grassPaint=new Material(paint);
        grassPaint.SetFloat("_Vista",.5f);
        var fringe=new Lacquer(root,"Capim da margem",grassPaint);
        var herb=new System.Random(632);
        float Seed()=>(float)herb.NextDouble();
        for(int j=0;j<outcrops.Length;j++){
            var at=outcrops[j];
            float r=j==0?.52f:j==10?.55f:j==11?.34f:.27f+R()*.36f;
            Shade(at,r,.66f);
            rocks.Boulder(at,P(r,.63f*r,.89f*r),j+7);
            for(int l=0;l<16;l++){
                float a=l*2.39996f;
                var rootPoint=at+P(Sin(a),0,Cos(a))*r*(.79f+.71f*Seed());
                float height=.076f+Seed()*.23f;
                for(int m=-1;m<2;m++){
                    var bend=P(.044f+m*.1f,height,.09f*Cos(a+2*m));
                    fringe.Sprig(m==0?"84833A":m==1?"B19946":"616333",rootPoint,rootPoint+U*(height*.72f)+bend*.21f,rootPoint+U*(height*.51f)+bend*.72f,rootPoint+bend,P(Cos(a),0,Sin(a)),.018f);
                }
            }
            for(int k=0;k<6;k++){
                float d=.081f+.19f*R();
                var offset=P(Sin(k*2.4f),0,Cos(k*2.4f))*r*(.7f+.53f*R());
                Shade(at+offset,d,.49f);
                rocks.Boulder(at+offset,P(d,.47f*d,.83f*d),k*7+j,false,k%3==0);
            }
        }
        wash.SetVertices(points);wash.SetUVs(0,coords);wash.SetColors(stains);wash.SetTriangles(triangles,0);
        var contact=new GameObject(wash.name);contact.transform.SetParent(root,false);
        contact.AddComponent<MeshFilter>().sharedMesh=wash;
        var shadeRenderer=contact.AddComponent<MeshRenderer>();
        shadeRenderer.sharedMaterial=new Material(Resources.Load<Shader>("Silt"));
        shadeRenderer.shadowCastingMode=ShadowCastingMode.Off;
        // Low, wind-combed tufts in the gaps between the rocks.
        foreach(var sitePoint in outcrops)for(int cluster=0;cluster<6;cluster++){
            float a=cluster*2.4f+Seed();
            var origin=sitePoint+P(Sin(a),0,Cos(a))*(.53f+.59f*Seed());
            for(int blade=0;blade<5;blade++){
                float turn=a+blade*1.63f;
                var v=P(Sin(turn),0,Cos(turn));
                var foot=origin+v*.043f;
                float height=.045f+.095f*Seed();
                var drift=(v*.74f+P(.45f,0,.14f))*height;
                fringe.Sprig(blade<2?"B39452":blade==2?"7A7939":"56512D",
                    foot,foot+U*height*.64f,foot+U*height+drift*.38f,foot+U*height*.68f+drift,
                    P(Cos(turn),0,-Sin(turn)),.012f);
            }
        }
        fringe.Bake().GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
        var shale=rocks.Bake().GetComponent<MeshRenderer>();
        shale.shadowCastingMode=ShadowCastingMode.Off;
    }

    void Wildflowers(){
        var v=new List<Vector3>();var uv=new List<Vector2>();var colors=new List<Color>();var ids=new List<int>();
        void Petal(Vector3 origin,Vector3 tip,Vector3 width,Color col){
            int i=v.Count;
            v.Add(origin);v.Add(Vector3.Lerp(origin,tip,.63f)+width);v.Add(Vector3.Lerp(origin,tip,.63f)-width);v.Add(tip);
            for(int j=0;j<4;j++){uv.Add(new Vector2(0,v[i+j].y));colors.Add(col);}
            ids.Add(i);ids.Add(i+1);ids.Add(i+2);ids.Add(i+1);ids.Add(i+3);ids.Add(i+2);
        }
        string[] hues={"E7AD89","F4D4BD","C089A5","F6C058","FFE7B4"};
        for(int j=0;j<146;j++){
            float a=j*2.4f,r=2.35f+R()*9.7f;
            var center=P(Sin(a)*r,0,Cos(a)*r);
            float lane=lengthLane(center);
            if(lane<1.55f||lane>6.8f)continue;
            var color=Tint(hues[j%5]).linear*.81f;color.a=1;
            float scale=Clamp01((lane-1.45f)*.37f);
            for(int k=0;k<11;k++){
                var o=center+P(R()-.5f,0,R()-.5f)*1.18f;
                float h=(.12f+scale*.64f)*(.53f+.61f*R());
                var tip=o+P(.38f*h,h,0);
                var leaf=Tint(k%2==0?"889044":"65662E").linear;
                Petal(o-U*.025f,tip+U*.015f,Vector3.right*.008f,leaf);
                for(int s=-1;s<=1;s+=2)Petal(o, o+P(s*.25f*h,h*.6f,.14f*s),P(.013f,.004f,.012f),leaf);
                float size=.022f+R()*.027f;
                for(int m=0;m<5;m++){
                    float t=m*2*PI/5+k;
                    Petal(tip,tip+size*P(Sin(t),.28f+.66f*Cos(t),Cos(t)),size*P(.46f*Cos(t),-.29f*Sin(t),-.45f*Sin(t)),color);
                }
                Petal(tip-U*.012f,tip+U*.031f,Vector3.right*.019f,Tint("EFA43F").linear);
            }
        }
        // Pale wild asters along the broken flagstones, below the silhouettes.
        for(int j=0;j<31;j++){
            float z=-6.8f+j*.449f;
            var cluster=P((j%2==0?1:-1)*(1.18f+.29f*Sin(j*7))+.19f*Sin(z*2),0,z);
            var petal=Tint(j%3==0?"EDAC9C":j%3==1?"F6DFC9":"BCA1C1").linear;
            for(int k=0;k<7;k++){
                float a=k*2.39996f;
                var stem=cluster+P(Cos(a),0,Sin(a))*(.034f*k);
                var tip=stem+P(.079f,.176f+.094f*Sin(k*5+j),.027f);
                Petal(stem,tip,Vector3.right*.006f,Tint("889043").linear);
                for(int f=0;f<7;f++){
                    float t=a+f*(2*PI/7);
                    Petal(tip,tip+P(Cos(t),.39f+.64f*Sin(t),Sin(t))*.035f,P(-Sin(t),.41f,Cos(t))*.012f,petal);
                }
                Petal(tip-U*.007f,tip+U*.019f,Vector3.right*.011f,Tint("F9B64C").linear);
            }
        }
        var mesh=new Mesh{name="Flores do vale",indexFormat=IndexFormat.UInt32};
        mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetColors(colors);mesh.SetTriangles(ids,0);mesh.UploadMeshData(true);
        var flowers=new GameObject(mesh.name);flowers.transform.SetParent(root,false);
        flowers.AddComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=flowers.AddComponent<MeshRenderer>();renderer.sharedMaterial=Flat(4);
        renderer.shadowCastingMode=ShadowCastingMode.TwoSided;
    }
}
}


