using UnityEngine;
using static UnityEngine.Mathf;
namespace MareDosSinos {
public sealed partial class Duel {
    Texture2D relics;
    GUIStyle book;
    static readonly Color edgeGold=Meadow.Tint("CCA264"),glint=Meadow.Tint("FFE3A1"),bronze=Meadow.Tint("6A452B"),inset=Meadow.Tint("241E20");
    void Capsule(float x,float y,float w,float h,float r,Color color){
        GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,r);
    }
    void Facet(float x,float y,float r){
        var m=GUI.matrix;
        GUIUtility.RotateAroundPivot(45,new Vector2(x,y));
        Capsule(x-r,y-r,r*2,r*2,2,inset);
        Capsule(x-r+1,y-r+1,r*2-2,r*2-2,2,edgeGold);
        Capsule(x-r+3,y-r+3,r*2-6,r*2-6,1,bronze);
        Box(x-1.5f,y-1.5f,3,3,glint);
        GUI.matrix=m;
    }
    void Scabbard(float x,float y,float w,float h,float fraction,Color color){
        Capsule(x-4,y-4,w+8,h+8,h*.5f+4,inset);
        Capsule(x-3,y-3,w+6,h+6,h*.5f+3,edgeGold);
        Capsule(x-2,y-2,w+4,h+4,h*.5f+2,bronze);
        Capsule(x-1,y-1,w+2,h+2,h*.5f+1,inset);
        Capsule(x+3,y+1,w-6,h*.38f,h*.19f,new Color(.32f,.212f,.167f,.28f));
        if(fraction<=0)return;
        float width=Max(1,w*Clamp01(fraction));
        Capsule(x,y,width,h,h*.48f,color);
        if(width>12){
            Capsule(x+2,y+h*.62f,width-4,h*.33f,h*.155f,new Color(.114f,.045f,.053f,.22f));
            if(fraction<.994f)Capsule(x+width-3,y+1,2,h-2,1,new Color(1,.82f,.52f,.52f));
            Capsule(x+2,y+1,width-4,h*.42f,h*.21f,new Color(1,.93f,.68f,.13f));
            Capsule(x+4,y+1,width-8,1,0,new Color(1,.88f,.62f,.41f));
        }
    }
    void Relic(float x,float y,float size,bool flask){
        float round=flask?15:size/2;
        Capsule(x-3,y-3,size+6,size+6,round+3,inset);
        Capsule(x-2,y-2,size+4,size+4,round+2,edgeGold);
        Capsule(x,y,size,size,round,inset);
        Capsule(x+3,y+3,size-6,size-6,round-3,Meadow.Tint("382C27"));
        Capsule(x+4,y+4,size-8,size-8,round-4,Meadow.Tint("241E1C"));
        if(!flask){
            for(int i=0;i<12;i++){
                float a=i*PI/6,r=size*.454f;
                Capsule(x+size*.5f+Cos(a)*r-1,y+size*.5f+Sin(a)*r-1,2,2,1,edgeGold);
            }
        }else{
            for(int i=0;i<4;i++)Facet(x+(i%2==0?6:size-6),y+(i<2?6:size-6),4);
        }
        float margin=flask?9:6;
        GUI.DrawTextureWithTexCoords(new Rect(x+margin-(flask?4:0),y+margin,size-margin*2,size-margin*2),relics,new Rect(flask?.5f:0,0,.5f,1));
    }
    void Heading(string title,float x,float y,int size){
        if(book==null){
            book=new GUIStyle(GUI.skin.label){font=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Times New Roman","Arial"},32),alignment=TextAnchor.MiddleLeft};
        }
        book.fontSize=size;
        var rect=new Rect(x,y,790,size+11);
        book.normal.textColor=inset;
        for(int i=0;i<8;i++){
            var r=rect;r.x+=Cos(i*.7854f)*1.8f;r.y+=Sin(i*.7854f)*1.8f+1;GUI.Label(r,title,book);
        }
        book.normal.textColor=ivory;GUI.Label(rect,title,book);
    }
    void Dial(){
        float x=800,y=38;
        Box(x-210,y,420,2,new Color(.12f,.08f,.08f,.7f));Box(x-207,y,414,1,edgeGold);
        for(int i=0;i<24;i++){
            float dx=DeltaAngle(cam.transform.eulerAngles.y,i*15)*4.2f;
            if(Abs(dx)>198)continue;
            bool major=i%6==0;
            Box(x+dx,y-(major?6:3),1.6f,major?13:7,glint);
            if(major)Text(i==0?"N":i==6?"L":i==12?"S":"O",x+dx-19,y-33,38,16,TextAnchor.MiddleCenter,ivory);
        }
        Facet(x,y,6);
    }
    void Finial(float x,float y,int side){
        Facet(x,y,11);
        Facet(x+side*21,y,5);
        var m=GUI.matrix;
        for(int s=-1;s<=1;s+=2){
            GUIUtility.RotateAroundPivot(s*side*18,new Vector2(x,y));
            Capsule(x+(side<0?-33:10),y-1,23,2,1,edgeGold);
            GUI.matrix=m;
        }
    }
    void Instruments(float H){
        if(!relics)relics=Resources.Load<Texture2D>("Reliquias");
        Scabbard(94,36,362,10,(float)p.hp/p.maxHp,Meadow.Tint("AD372F"));
        Scabbard(94,60,259,8,1-p.posture/100,Meadow.Tint("448A75"));
        float remaining=StaminaAt(paused?pauseBegin:now);
        Color energy=now<shortageUntil?Meadow.Tint("E87852"):now<perfectUntil?glint:Meadow.Tint("B3C963");
        Scabbard(94,81,259,7,remaining/MaxStamina,energy);
        if(now<shortageUntil)Capsule(94,81,259,7,3,new Color(1,.25f,.08f,.23f));
        if(now<perfectUntil)Capsule(94,81,259,7,3,new Color(1,.81f,.37f,.25f));
        for(int j=1;j<5;j++)Box(94+259*j/5f,81,1,7,new Color(.11f,.09f,.04f,.45f));
        if(debug||training)Text("STAMINA  "+FloorToInt(remaining)+" / 100",365,76,208,16,TextAnchor.MiddleLeft,ivory);
        Relic(33,20,69,false);Relic(34,H-114,74,true);
        Text(potions.ToString(),77,H-76,32,24,TextAnchor.MiddleCenter,ivory);
        Dial();
        if(engaged&&!paused){
            Heading(final?(Savio?"Mestra do Poente  /  Eclipse Carmesim  •  Sávio":"Mestra do Poente  /  Eclipse Carmesim"):Savio?"Mestra do Poente   ·   Sávio":"Mestra do Poente",298,H-119,29);
            Scabbard(286,H-71,1028,13,(float)b.hp/b.maxHp*(final?EaseScene((float)(now-nightStart)*1.2f):1),Meadow.Tint("9E2726"));
            Finial(281,H-65,-1);Finial(1319,H-65,1);
            Scabbard(588,H-45,424,5,b.posture/MasterGuard,Meadow.Tint("E2A342"));
            if(!training&&!final){
                for(int i=0;i<(Savio?1:2);i++){
                    float marker=286+1028*(Savio?.5f:i==0?.7f:.4f);
                    Box(marker,H-71,1.5f,13,edgeGold);
                    Facet(marker,H-75,4);
                }
                if(showAssists&&!Done&&now<restUntil-HealTime && p.hp<p.maxHp && potions>0 && !Healing && now>=p.stun && now>=p.end && !Evading(now))
                    Center("R   •   CURA SEGURA",H-161,18,gold);
            }
        }
    }
}
}
