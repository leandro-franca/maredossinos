using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
namespace MareDosSinos {
public sealed partial class Duel {
    static readonly bool showAssists=false;
    int cameraSlot=3;
    void SelectView(Keyboard k){
        int slot=k.digit1Key.wasPressedThisFrame?1:k.digit2Key.wasPressedThisFrame?2:
            k.digit3Key.wasPressedThisFrame?3:k.digit4Key.wasPressedThisFrame?4:
            k.digit5Key.wasPressedThisFrame?5:k.digit6Key.wasPressedThisFrame?6:k.digit7Key.wasPressedThisFrame?7:0;
        if(slot!=0)ApplyView(slot);
    }
    void ApplyView(int slot){
        cameraSlot=slot;originalView=false;
        if(!portraitLens)lensBlend=0;
        if(!locked){locked=true;yaw=Bearing;}
        Message(portraitLens?"POENTE   /   "+slot:slot==6?"6   SOBRE O OMBRO":slot==7?"7   DUELO AMPLO":"CÂMERA   "+slot+" / 5",1);
    }
    bool opening,title,help,quiet;
    Texture2D shadeRamp;
    void DrawShade(float left,float width,float h){
        if(!shadeRamp){
            shadeRamp=new Texture2D(256,1,TextureFormat.RGBA32,false);
            shadeRamp.wrapMode=TextureWrapMode.Clamp;
            for(int j=0;j<256;j++)shadeRamp.SetPixel(j,0,new Color(.046f,.019f,.054f,.9f*(1-EaseScene((j-61)/194f))));
            shadeRamp.Apply(false,true);
        }
        GUI.DrawTexture(new Rect(left,0,width*.73f,h),shadeRamp);
    }
    double opened;
    int parries,longest,landed;
    static float EaseScene(float v)=>SmoothStep(0,1,Clamp01(v));
    void Home(){
        training=false;practice=0;ResetFight();
        title=Edition.Level>=100;opening=!title;
        opened=now;Animate();
        if(opening)foley.PlayOneShot(cues[0],.46f);
    }
    void ClearScene(){
        title=opening=help=false;
        parries=longest=landed=0;
        ResetValley();
        Shader.SetGlobalVector("_SteelLight",Vector4.zero);
    }
    void Skip(){
        opening=title=false;
        guardHeld=Mouse.current?.rightButton.isPressed??false;
        events.Clear();ClearGuard();next=now+1;Animate();
    }
    bool Director(Keyboard k,Mouse m){
        if(Edition.Level<19)return false;
        if(!ritual&&k.vKey.wasPressedThisFrame&&!paused&&!training&&!Done){
            SwitchDuel();
            sprintLeft=flightTime=restLeft=0;
            if(!title&&!opening)Message(savio?"MODO SÁVIO":"MODO ORIGINAL",1.1);
        }
        if(k.mKey.wasPressedThisFrame){
            quiet=!quiet;audioOut.mute=foley.mute=field.mute=quiet;
        }
        if(Edition.Level>=100){
            if(k.f1Key.wasPressedThisFrame){
                if(!paused)Pause(true);
                help=!help;return true;
            }
            if(paused&&k.qKey.wasPressedThisFrame){Pause(false);Home();return true;}
            #if !UNITY_WEBGL || UNITY_EDITOR
            if(title&&!paused&&k.escapeKey.wasPressedThisFrame){Application.Quit();return true;}
#endif
        }
        if(paused)return false;
        if(ritual)return false;
        if(Done&&now-finish>.57&&k.enterKey.wasPressedThisFrame){ResetFight();return true;}
        if(Edition.Level>=100&&Done&&k.escapeKey.wasPressedThisFrame){Home();return true;}
        if(!title&&!opening)return false;
        events.Clear();
        if(k.f5Key.wasPressedThisFrame){ResetFight();return true;}
        if(k.tKey.wasPressedThisFrame){training=true;practice=0;ResetFight();return true;}
        if(k.enterKey.wasPressedThisFrame||m.leftButton.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame||
           opening&&(now-opened>=5.4||k.escapeKey.wasPressedThisFrame)){
            if(title){
                title=false;opening=true;opened=now;foley.PlayOneShot(cues[0],.46f);
            }else{Skip();return true;}
        }
        Animate();return true;
    }
    void Cinema(){
        if(Edition.Level<19)return;
        float t=(float)(now-opened);
        var tr=cam.transform;
        void Shot(Vector3 eye,Vector3 at,float lens){
            tr.position=eye;tr.LookAt(at);cam.fieldOfView=lens;
        }
        if(title){
            float drift=Sin(t*.29f);
            Shot(new Vector3(2.34f+.21f*drift,1.89f,-8.31f),new Vector3(-3.16f,1.48f,.75f),51);
        }else if(opening){
            if(t<2.2f){
                Shot(new Vector3(-6.29f-t*.29f,1.91f+t*.15f,-2.8f-t*.66f),
                     new Vector3(-12.35f,1.99f,-.67f+t*.54f),47);
            }else{
                var target=b.T.position+U*1.43f;
                float u=EaseScene((t-2.2f)/3.2f);
                var eye=target+b.T.forward*(2.35f+.34f*u)-b.T.right*(1.34f-u*.85f)+U*.14f;
                float back=EaseScene((t-4.12f)/1.28f);
                var q=Quaternion.LookRotation(target-b.T.right*.43f-eye);
                tr.SetPositionAndRotation(Vector3.Lerp(eye,tr.position,back),Quaternion.Slerp(q,tr.rotation,back));
                cam.fieldOfView=Lerp(38,cam.fieldOfView,back);
            }
        }else if(Done){
            float u=EaseScene((float)(now-finish)/1.67f);
            var line=(b.T.position-p.T.position).normalized;
            var center=Vector3.Lerp(p.T.position,b.T.position,.5f)+U*.94f;
            var eye=center+(Vector3.Cross(U,line)*3.77f-line*1.28f)+U*(.62f-u*.48f);
            if(eye.sqrMagnitude>135)eye=center-Vector3.Cross(U,line)*3.6f+U*.71f;
            tr.SetPositionAndRotation(Vector3.Lerp(tr.position,eye,u),
                Quaternion.Slerp(tr.rotation,Quaternion.LookRotation(center-eye),u));
            cam.fieldOfView=Lerp(cam.fieldOfView,43,u);
        }
    }
    bool Cards(float h,float scale){
        if(Edition.Level<19)return false;
        float left=800-Screen.width/scale*.5f,width=Screen.width/scale;
        void Line(float x,float y,float len){
            Box(x,y,len,1,edgeGold);
            Box(x+len*.25f,y+3,len*.5f,1,bronze);
            Facet(x+len*.5f,y,6);
            Facet(x+len*.5f-17,y,4);Facet(x+len*.5f+17,y,4);
        }
        void Bars(float t){
            float size=h*.083f*t;
            Box(left,0,width,size,inset);Box(left,h-size,width,size,inset);
        }
        if(paused&&Edition.Level>=100){
            Box(left,0,width,h,new Color(.045f,.022f,.047f,.78f));
            float y=h*.5f-222;
            Heading(help?"Controles":"Pausa",442,y,54);
            Line(442,y+84,705);
            string[] rows=help?new[]{"WASD     Mover                         Shift     Esquivar ou correr","Mouse esq.     Atacar              Mouse dir.     Aparar ou segurar a guarda","Espaço     Saltar                      R     Curar em movimento","Roda     Distância                    Clique na roda     Fixar alvo","F3     Precisão e FPS                F5     Reiniciar        V     Original / Sávio","F4   Eclipse      F6 / F7 / F8   Saque, rasteira ou impacto","1 a 5    Ângulo lateral       6    Ombro       7    Duelo amplo","C    Poente      F9    Câmera      F10    Foto      F11    Técnicas opcionais"}:
                new[]{"F1     Controles","M     Som     "+(quiet?"desligado":"ligado"),"Q     Voltar ao início","T     Alternar treino durante o duelo","F2     Modelos originais      F3     Precisão do parry"};
            for(int i=0;i<rows.Length;i++)Text(rows[i],445,y+111+i*38,884,20,TextAnchor.MiddleLeft,ivory);
            Text("Esc     Continuar",445,y+411,700,21,TextAnchor.MiddleLeft,gold);
            return true;
        }
        if(paused)return false;
        if(title){
            DrawShade(left,width,h);
            float y=h*.33f;
            if(!relics)relics=Resources.Load<Texture2D>("Reliquias");
            Relic(113,y-125,63,false);
            float glow=.5f+.5f*Sin(Time.unscaledTime*1.76f);
            Box(113,y+159,3,25,new Color(1,.804f,.47f,.55f+.4f*glow));
            Text("V I G Í L I A   D A   T R A V E S S I A",115,y-35,620,16,TextAnchor.MiddleLeft,gold);
            Heading("Maré dos Sinos",107,y,79);
            Line(115,y+115,504);
            Text("Enter     Iniciar duelo",128,y+154,585,25,TextAnchor.MiddleLeft,ivory);
            Text("T     Treino",115,y+208,530,21,TextAnchor.MiddleLeft,ivory);
            Text("F1     Controles",115,y+251,530,21,TextAnchor.MiddleLeft,ivory);
            Text("V     Modo     "+(savio?"Sávio":"Original"),115,y+294,530,21,TextAnchor.MiddleLeft,gold);
            Text(Application.platform==RuntimePlatform.WebGLPlayer?"F4     Treino do eclipse":"F4     Treino do eclipse       Esc     Sair",115,y+337,530,21,TextAnchor.MiddleLeft,ivory);
            Text("DEMONSTRAÇÃO     /     "+Edition.Number,114,h-72,530,15,TextAnchor.MiddleLeft,gold);
            return true;
        }
        if(ritual){
            Bars(.94f);
            float fade=Max(1-EaseScene(Abs(SceneTime-1.67f)/1.64f),1-EaseScene(Abs(SceneTime-26.91f)/.97f));
            fade=Max(fade,1-EaseScene(Abs(SceneTime-13.84f)/.59f));
            Box(left,0,width,h,new Color(.008f,.01f,.02f,fade));
            Text("Espaço     Pular",1260,h-62,262,16,TextAnchor.MiddleRight,ivory);
            return true;
        }
        if(opening){
            float t=(float)(now-opened);Bars(1-EaseScene((t-4.12f)/1.28f));
            if(t<4.22f){
                Heading(t<2.2f?"Vigília da Travessia":"Mestra do Poente",105,h*.71f,46);
                Line(108,h*.71f+74,414);
                Text("Espaço     Pular",1260,h-62,262,16,TextAnchor.MiddleRight,ivory);
            }
            return true;
        }
        if(!Done)return false;
        float age=(float)(now-finish);
        Bars(EaseScene(age/.65f));
        if(age<.57f)return true;
        bool lost=p.hp==0;
        Box(left,h*.65f,width,.27f*h,new Color(.055f,.029f,.056f,.73f));
        Line(119,h*.68f-7,472);
        Heading(lost?"O último eco":finisher?"Último corte":"Duelo vencido",116,h*.68f,48);
        Text(lost?"Retornando ao campo…":"Enter     Revanche       ·       F5     Reiniciar        V     Original / Sávio",119,h*.68f+79,730,20,TextAnchor.MiddleLeft,gold);
        if(Edition.Level>=100){
            Text("Tempo   "+(finish-duelStart).ToString("0.0")+" s      ·      Golpes certos   "+landed,850,h*.69f,625,21,TextAnchor.MiddleRight,ivory);
            Text("Parries   "+parries+"      ·      Melhor sequência   "+longest,850,h*.69f+48,625,21,TextAnchor.MiddleRight,gold);
            Text("Esc     Início",850,h*.69f+96,625,17,TextAnchor.MiddleRight,ivory);
        }
        return true;
    }
}
}
