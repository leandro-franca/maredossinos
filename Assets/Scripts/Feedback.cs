using UnityEngine;
using static UnityEngine.Mathf;

namespace MareDosSinos {
public sealed partial class Duel {
    AudioSource audioOut;
    readonly AudioClip[] sounds=new AudioClip[4];
    readonly Transform[] sparks=new Transform[28];
    readonly Vector3[] rays=new Vector3[28];
    Vector3 origin;
    double burst=-100;
    GUIStyle label;
    bool perfectFX,blood;
    double waveTime=-100;
    Transform wave;
    AudioClip thud;
    void PrepareWave(){
        wave=new GameObject("Abalo do Vale").transform;
        wave.SetParent(transform,false);
        for(int i=0;i<64;i++){
            float a=i*2*PI/64;
            var arc=meadow.Part(wave,"Onda",new Vector3(Sin(a),0,Cos(a)),new Vector3(.097f,.034f,.025f),i%3==0?"FFB04F":"FFE5AD");
            arc.localRotation=Quaternion.Euler(0,a*Rad2Deg,0);
        }
        wave.gameObject.SetActive(false);
        var rng=new System.Random(351);
        var samples=new float[19845];
        float rumble=0;
        for(int i=0;i<samples.Length;i++){
            float t=i/44100f;
            rumble=.91f*rumble+.09f*((float)rng.NextDouble()*2-1);
            samples[i]=.54f*Sin(2*PI*(107*t-74*t*t))*Exp(-12*t)+rumble*Exp(-7*t);
        }
        thud=AudioClip.Create("Impacto no chão",samples.Length,1,44100,false);
        thud.SetData(samples,0);
    }
    void ReleaseWave(){if(thud)Destroy(thud);}
    void EmitWave(Vector3 center,double t){
        waveTime=t;wave.position=center+U*.115f;
        audioOut.PlayOneShot(thud,.92f);
    }
    void UpdateWave(){
        float age=(float)(now-waveTime);
        bool visible=waveTime>=0&&age>=0&&age<.4f;
        if(wave.gameObject.activeSelf!=visible)wave.gameObject.SetActive(visible);
        if(!visible)return;
        float radius=Lerp(.25f,QuakeRadius,1-Pow(1-Clamp01(age/.31f),3));
        wave.localScale=new Vector3(radius,3*(1-age/.4f),radius);
        wave.position=new Vector3(wave.position.x,.115f-.18f*Pow(age/.4f,4),wave.position.z);
    }
    void PrepareFX(){
        audioOut=gameObject.AddComponent<AudioSource>();
        PrepareSteel();
        for(int k=0;k<sounds.Length;k++)sounds[k]=Sound(k);
        for(int i=0;i<sparks.Length;i++){
            sparks[i]=meadow.Part(transform,"Faísca",Vector3.zero,Vector3.one,"FFF1BA");
            sparks[i].GetComponent<Renderer>().material.EnableKeyword("_EMISSION");
            sparks[i].gameObject.SetActive(false);
        }
    }
    void ReleaseFX(){foreach(var s in sounds)if(s)Destroy(s);if(whoosh)Destroy(whoosh);if(flare)Destroy(flare);if(glow)Destroy(glow);}
    void Impact(bool perfect,bool cut,bool clash=false){
        int kind=clash?3:cut?2:perfect?1:0;Spray(kind);
        if(foley&&perfect){
            foley.PlayOneShot(cues[6],.275f);
            foley.PlayOneShot(tail[contactIndex],.51f);
            contactIndex=(contactIndex+1)%3;
        }
        audioOut.PlayOneShot(sounds[kind],perfect?.813f:.72f);
        perfectFX=perfect;blood=cut;burst=now;
        origin=(p.T.position+b.T.position)*.5f+U*1.35f;
        for(int i=0;i<sparks.Length;i++){
            var r=sparks[i];
            if(!cut){r.gameObject.SetActive(false);continue;}
            rays[i]=Random.onUnitSphere*(perfect?6:3)+U;
            r.rotation=Quaternion.LookRotation(rays[i]);
            var mat=r.GetComponent<Renderer>().material;
            mat.color=cut?Meadow.Tint("920D18"):Color.white;
            mat.SetColor("_EmissionColor",cut?Color.black:new Color(3,perfect?1.65f:.53f,.11f));
            r.gameObject.SetActive(i<(perfect?18:10));
        }
    }
    void LateUpdate(){
        if(paused)return;
        Flashes();
        float t=(float)(now-burst);
        if(t<0)return;
        for(int i=0;i<sparks.Length;i++){
            var r=sparks[i];
            if(!r.gameObject.activeSelf)continue;
            if(t>.215f){r.gameObject.SetActive(false);continue;}
            r.position=origin+rays[i]*t-U*t*t*8;
            r.localScale=new Vector3(.019f,.019f,blood?.075f:perfectFX?.37f:.19f)*(1-t/.22f);
        }
        if(t>.46f)burst=double.PositiveInfinity;
    }
    static void Box(float x,float y,float w,float h,Color color){
        GUI.color=color;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
    }
    static readonly Color dark=new Color(.075f,.04f,.08f,.86f),ivory=Meadow.Tint("FFF2D4"),gold=Meadow.Tint("FFD07B");
    void Text(string txt,float x,float y,float w,int size,TextAnchor align,Color color){
        label.fontSize=size;label.alignment=align;
        var r=new Rect(x,y,w,size+10);
        label.normal.textColor=new Color(0,0,0,.9f);GUI.Label(r,txt,label);
        r.y-=1.6f;r.x-=1;label.normal.textColor=color;GUI.Label(r,txt,label);
    }
    void Center(string str,float y,int size,Color c)=>Text(str,0,y,1600,size,TextAnchor.MiddleCenter,c);
    void OnGUI(){
        if(p==null||Event.current.type!=EventType.Repaint)return;
        if(label==null)label=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold};
        float scale=Min(Screen.width/1600f,Screen.height/810f),H=Screen.height/scale;
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1600*scale)*.5f,0,0),Quaternion.identity,new Vector3(scale,scale,1));
        const TextAnchor L=TextAnchor.MiddleLeft;
        if(Cards(H,scale)){GUI.matrix=Matrix4x4.identity;return;}
        Instruments(H);NightPanel(H);
        if(training||debug||classic){
            Text(practice==Sweep?"TREINO    /    RASTEIRO":practice==Quake?"TREINO    /    IMPACTO":drawPractice?"TREINO    /    SAQUE":training?"TREINO    /    SEM DANO":"MARÉ DOS SINOS",1120,27,432,16,TextAnchor.MiddleRight,gold);
            Text($"PARRY AO APERTAR    {GuardTiming.BaseWindow*1000:0} ms",1120,55,432,15,TextAnchor.MiddleRight,ivory);
        }
        if(locked&&!Done){
            var s=cam.WorldToScreenPoint(b.T.position+U*1.38f);
            if(s.z>0){Box((s.x-Screen.width*.5f)/scale+800-4,H-s.y/scale-4,8,8,dark);Box((s.x-Screen.width*.5f)/scale+800-2.5f,H-s.y/scale-2.5f,5,5,ivory);}
        }
        if(showAssists&&!paused&&!Done&&b.pending&&Danger(b.style)){
            var v=cam.WorldToScreenPoint(b.T.position+U*(2.52f+BossHeight(now)*b.T.localScale.y));
            float x=Clamp((v.x-Screen.width*.5f)/scale+800,52,1548);
            float y=Clamp(H-v.y/scale,65,H-115);
            if(v.z<=0){x=800;y=100;}
            float pulse=1+Clamp01(1-(float)(b.hit-now)/.22f)*.23f;
            var saved=GUI.matrix;
            GUIUtility.ScaleAroundPivot(new Vector2(pulse,pulse),new Vector2(x,y));
            GUIUtility.RotateAroundPivot(45,new Vector2(x,y));
            Box(x-29,y-29,58,58,dark);
            Box(x-26,y-26,52,52,Meadow.Tint("FF2528"));
            Box(x-21,y-21,42,42,Meadow.Tint("9B0712"));
            GUIUtility.RotateAroundPivot(-45,new Vector2(x,y));
            Box(x-4,y-20,8,25,ivory);Box(x-4,y+10,8,8,ivory);
            GUI.matrix=saved;
        }
        if(!engaged&&!paused){
            Center("Aproxime-se para iniciar o duelo",H-158,22,ivory);
            Center("WASD   mover      •      Shift   esquivar / correr      •      Espaço   saltar      •      Clique na roda   fixar alvo",H-114,18,ivory);
            Center("Botão esquerdo   atacar      •      Botão direito   aparar / segurar para bloquear",H-83,18,ivory);
        }
        if(!engaged&&!paused)Center("T  treino     F2  visual     F3  precisão     F5  reiniciar     F6  saque     F7  rasteiro     F8  impacto     F9  câmera     F11  técnicas     Esc  pausa",H-40,15,ivory);
        if(variations&&!Done&&!paused){
            Text("F11   ·   TÉCNICAS",1120,87,432,15,TextAnchor.MiddleRight,gold);
            if(CanFinish)Center("CLIQUE ESQUERDO   ·   EXECUTAR",H*.68f,19,ivory);
        }
        if(now<feedback&&!Done&&!paused)Center(notice,H*.735f,22,gold);
        if(debug){
            Box(40,137,374,174,dark);
            if(engaged)Text("Duelo   "+((Done?finish:now)-duelStart).ToString("0.0")+" s    •    Mestra   "+b.hp+"/"+b.maxHp,55,270,345,16,L,ivory);
            Text("JANELA    "+(guard.Window*1000).ToString("0.0")+" ms",55,147,335,17,L,gold);
            Text(training?"Treino":TacticLabel,55,241,345,16,L,gold);
            Text(detail,55,179,335,17,L,ivory);
            Text(Distance.ToString("0.0")+" m    •    "+(locked?"Alvo fixado":"Câmera livre")+"    •    "+RoundToInt(1/Max(.001f,Time.smoothDeltaTime))+" FPS",55,211,345,16,L,ivory);
        }
        if(paused||(Done&&now-finish>.57)){
            Box(800-Screen.width/scale*.5f,0,Screen.width/scale,H,new Color(.04f,.016f,.05f,.52f));
            Center(paused?"Pausa":p.hp<=0?"O último eco se desfez":finisher?"Último corte":"Duelo vencido",H*.4f,51,ivory);
            Center(paused?"Esc   continuar":p.hp<=0?"Retornando ao campo…":"F5   lutar novamente",H*.4f+85,21,gold);
            if(paused)Center("R  cura    •    T  treino    •    F2  visual    •    F3  precisão    •    F5  reiniciar    •    F6 a F8  golpes",H*.4f+142,17,ivory);
            if(Done)Center((finish-duelStart).ToString("0.0")+" s",H*.4f+126,20,ivory);
        }
        GUI.matrix=Matrix4x4.identity;
    }
}
}

