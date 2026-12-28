using UnityEngine;
using static UnityEngine.Mathf;

namespace MareDosSinos {
internal sealed class Swordswoman {
    public readonly Transform root;
    readonly Transform torso,blade,guard,grip,tip,skirt,shadow;
    readonly Transform[] arm=new Transform[4],leg=new Transform[4],boots=new Transform[2],hands=new Transform[2],cloth=new Transform[3];
    readonly bool boss;
    Transform blind;
    public void ShowEyes(bool show){if(blind)blind.gameObject.SetActive(!show);}
    float cycle,step;
    static readonly Vector3 U=Vector3.up,F=Vector3.forward,X=Vector3.right;
    public Vector3 Point=>tip.position;
    public void Dye(string hex){
        skirt.GetComponent<Renderer>().sharedMaterial.color=Meadow.Tint(hex);
    }
    public Swordswoman(Meadow m,bool enemy) {
        boss=enemy;
        var obj=GameObject.Find(enemy?"Mestra":"Protagonista");
        obj.GetComponent<Renderer>().enabled=false;obj.GetComponent<Collider>().enabled=false;
        root=obj.transform;root.localScale=Vector3.one*(enemy?1.09f:1);
        string tunic=boss?"282036":"243352",hair=boss?"F7E9CF":"231C2C",robe=boss?"433346":"C52F23",skin="F2AE79",gold="F2AB49";
        Transform P(Transform t,string n,Vector3 p,float x,float y,float z,string c,bool ball=false)
            =>m.Part(t,n,p,new Vector3(x,y,z),c,ball?PrimitiveType.Sphere:PrimitiveType.Cube);
        shadow=P(root,"Sombra",U*.01f,.81f,.016f,.57f,"513334",true);
        torso=P(root,"Tronco",U,1,1,1,tunic);
        torso.GetComponent<Renderer>().enabled=false;
        P(torso,"Casaco",U*.23f,.51f,.65f,.33f,tunic,true);
        P(torso,"Gola",U*.44f,.42f,.13f,.36f,robe,true);
        P(torso,"Faixa",U*.03f,.48f,.14f,.35f,"602B25",true);
        P(torso,"Fivela",new Vector3(-.15f,.02f,-.165f),.11f,.12f,.055f,gold,true);
        P(torso,"Rosto",U*.675f+F*.036f,.335f,.40f,.335f,skin,true);
        P(torso,"Cabelo",U*.735f-F*.045f,.42f,.416f,.414f,hair,true);
        P(torso,"Franja",U*.828f+F*.065f,.382f,.17f,.301f,hair,true);
        if(boss){
            for(int i=-1;i<=1;i+=2)P(torso,"Olho",U*.697f+F*.19f+X*.065f*i,.04f,.018f,.018f,"281D23",true);
            blind=P(torso,"Venda",U*.697f+F*.079f,.37f,.079f,.28f,"472033",true);
            P(torso,"Coque",U*.915f-F*.126f,.25f,.244f,.26f,hair,true);
        } else {
            P(torso,"Nuca",U*.61f-F*.104f,.407f,.305f,.29f,hair,true);
            for(int i=-1;i<=1;i+=2)P(torso,"Olho",U*.687f+F*.189f+X*.065f*i,.027f,.04f,.018f,hair,true);
        }
        for(int i=0;i<3;i++){
            cloth[i]=P(torso,boss?"Trança":"Capa",Vector3.zero,boss?.129f:.54f-i*.055f,.29f,boss?.129f:.072f,boss?hair:robe,boss);
        }
        if(!boss)P(torso,"Emblema",U*.303f-F*.261f,.15f,.15f,.035f,"FFE3AA",true);
        skirt=P(root,"Túnica",U*.824f,.56f,boss?.84f:.42f,.46f,tunic,true);
        for(int i=0;i<4;i++){
            arm[i]=P(root,"Braço",Vector3.zero,.158f,.31f,.16f,i%2==0?tunic:"50302B",true);
            leg[i]=P(root,"Perna",Vector3.zero,i%2==0?.235f:.153f,.42f,i%2==0?.24f:.16f,i%2==0?(boss?tunic:"CDA574"):"412831",true);
        }
        for(int i=0;i<2;i++){
            boots[i]=P(root,"Bota",Vector3.zero,.173f,.14f,.32f,"38232A",true);
            hands[i]=P(root,"Mão",Vector3.zero,.115f,.13f,.123f,skin,true);
        }
        blade=P(root,"Lâmina",Vector3.zero,.058f,1,.032f,"E6F5FF");
        tip=P(root,"Ponta",Vector3.zero,.046f,.135f,.027f,"F7FFFF",true);
        guard=P(root,"Guarda",Vector3.zero,.232f,.042f,.141f,gold,true);
        grip=P(root,"Punho",Vector3.zero,.049f,.364f,.052f,"541F28");
    }
    static void Bone(Transform t,Vector3 a,Vector3 b) {
        t.localPosition=(a+b)*.5f;
        t.localRotation=Quaternion.FromToRotation(U,b-a);
        var s=t.localScale;s.y=(a-b).magnitude+.025f;t.localScale=s;
    }
    public void Draw(float speed,float height,float wind,float swing,int style,float block,float recoil,float dodge,float fall) {
        float time=Time.time;
        step=MoveTowards(step,Clamp01(speed*.45f),Time.deltaTime*10);
        cycle+=Time.deltaTime*speed*2.8f;
        float bob=.021f*Sin(time*3)+step*.035f*Abs(Sin(cycle))-.21f*dodge-.115f*recoil+height;
        var hip=U*(.99f+bob);
        root.localRotation=Quaternion.Euler(0,root.eulerAngles.y,fall*86);
        torso.localPosition=hip;
        torso.localRotation=Quaternion.Euler(7+24*dodge-18*recoil+12*swing,(style==1?-1:1)*(28*wind-56*swing)-14,0);
        shadow.gameObject.SetActive(fall<.1f);
        skirt.localPosition=hip-U*(boss?.285f:.18f);
        for(int i=0;i<3;i++){
            float wave=Sin(time*4-i*.85f);
            cloth[i].localPosition=new Vector3(.022f*i*wave,(boss?.58f:.32f)-i*.207f,-.213f-i*(.056f+.082f*step+.021f*wave));
            cloth[i].localRotation=Quaternion.Euler(14+step*20+wave*5,0,wave*5);
        }
        Vector3 start=style==1?new Vector3(-1,.54f,.16f):style==2?new Vector3(.04f,1,-.5f):new Vector3(1,.55f,.14f);
        Vector3 end=style==1?new Vector3(1,-.32f,.36f):style==2?new Vector3(.02f,-.76f,.77f):new Vector3(-1,-.36f,.36f);
        var rest=new Vector3(.21f,.48f,1);
        var dir=Vector3.Slerp(rest,start,wind);
        if(swing>0)dir=swing<=.5f?Vector3.Slerp(start,F,swing*2):Vector3.Slerp(F,end,swing*2-1);
        dir=Vector3.Slerp(dir,new Vector3(-1,.59f,.26f),block);
        dir=Vector3.Slerp(dir,new Vector3(1,.75f,-.12f),recoil).normalized;
        var h=hip+new Vector3(.102f,.205f,.446f);
        h+=wind*new Vector3(style==1?-.44f:.24f,style==2?.61f:.26f,-.2f);
        if(swing>0) h=hip+new Vector3((style==2?0:style==1?-1:1)*(.35f-.7f*swing),.48f-.36f*swing,.32f+.36f*Sin(PI*swing));
        h=Vector3.Lerp(h,hip+new Vector3(.24f,.36f,.47f),block);
        if(style==4&&boss){
            float tucked=swing>0?Clamp01(1-2*swing):Clamp01(wind*2);
            h=Vector3.Lerp(h,hip+new Vector3(-.26f,.08f,.32f),tucked);
            dir=Vector3.Slerp(dir,new Vector3(-.18f,-.21f,-1),tucked).normalized;
        }
        if(boss&&(style==5||style==6)){
            float amount=swing>0?1:wind;
            if(style==5){
                float arc=(1-2*swing)*1.79f;
                dir=Vector3.Slerp(dir,new Vector3(Sin(arc),-.09f,Cos(arc)),amount);
                h=Vector3.Lerp(h,hip+new Vector3(.4f*Sin(arc),-.49f,.32f),amount);
            }else{
                float drop=Clamp01(2*swing);
                dir=Vector3.Slerp(dir,Vector3.Slerp(U,new Vector3(0,-.65f,.75f),drop),amount);
                h=Vector3.Lerp(h,hip+new Vector3(0,.72f-.9f*drop,.44f),amount);
            }
        }
        Bone(grip,h-dir*.26f,h+dir*.06f); Bone(blade,h+dir*.08f,h+dir*1.28f);
        guard.localPosition=h+dir*.064f;guard.localRotation=blade.localRotation;
        tip.localPosition=h+dir*1.31f;tip.localRotation=blade.localRotation;
        for(int i=0;i<2;i++){
            int j=2*i;float sign=i*2-1;
            var shoulder=hip+torso.localRotation*new Vector3(sign*.21f,.37f,0);
            var hand=h-dir*(i==0?.174f:0);
            var elbow=(shoulder+hand)*.5f+new Vector3(sign*.14f,-.15f,-.08f);
            Bone(arm[j],shoulder,elbow);Bone(arm[j+1],elbow,hand);hands[i].localPosition=hand;
            var ankle=new Vector3(sign*(.19f+.14f*dodge),.082f+Max(0,sign*Sin(cycle))*step*.22f+height*(1+.12f*sign),sign*(.16f+step*.31f*Cos(cycle)));
            var thigh=hip+X*sign*.134f;
            var knee=(thigh+ankle)*.5f+F*(.14f+dodge*.2f+step*.08f);
            Bone(leg[j],thigh,knee);Bone(leg[j+1],knee,ankle);boots[i].localPosition=ankle+F*.049f;
        }
    }
}
}
