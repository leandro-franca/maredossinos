
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Networking;
using System.IO;
using static UnityEngine.Mathf;
namespace MareDosSinos {
public sealed partial class Duel {
    Vector3 cameraIn;
    Quaternion rotationIn;
    float fovIn,blueHour,nightFraming;
    Volume nocturne;
    Transform moon;
    Color amber,ambient;
    AudioSource track;
    readonly AudioClip[] library=new AudioClip[5];
    AudioClip pulse;
    int cueIndex,playing=-1;
    static readonly float[] accents={4,9,13.5f,16,17.3f,18.5f,21,24,26};
    static readonly string[] files={"Phase1","Phase2","Phase3","Eclipse","FinalPhase"};
    // Prepare a moonlit version of the four existing panoramas once. Never
    // mutate the source textures or sample GPU data during an attack.
    readonly string[] horizon={"_MainTex","_East","_West","_Back"};
    readonly Texture[] warm=new Texture[4];
    readonly Texture2D[] cool=new Texture2D[4];
    bool cold;
    void SkyPalette(){
        var saved=RenderTexture.active;
        for(int k=0;k<4;k++){
            Texture src=warm[k]=meadow.Sky.GetTexture(horizon[k]);
            int w=src.width,h=src.height;
            var temp=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
            Graphics.Blit(src,temp);RenderTexture.active=temp;
            var dst=cool[k]=new Texture2D(w,h,TextureFormat.RGBA32,true,false);
            dst.ReadPixels(new Rect(0,0,w,h),0,0,false);
            RenderTexture.active=saved;RenderTexture.ReleaseTemporary(temp);
            var colors=dst.GetPixels32(0);
            for(int i=0;i<colors.Length;i++){
                var c=colors[i];int y=(c.r*4+c.g*3+c.b)>>3;
                colors[i]=new Color32((byte)(y*55/100),(byte)(y*72/100),(byte)(y*88/100+12),255);
            }
            dst.SetPixels32(colors);dst.Apply(true,true);
            dst.wrapMode=src.wrapMode;dst.filterMode=FilterMode.Trilinear;
        }
    }
    void InitNight(){
        SkyPalette();
        amber=RenderSettings.sun.color;ambient=RenderSettings.ambientLight;
        nocturne=gameObject.AddComponent<Volume>();nocturne.isGlobal=true;nocturne.priority=250;
        var mixer=nocturne.profile.Add<ChannelMixer>();
        mixer.redOutRedIn.Override(69);mixer.redOutGreenIn.Override(-30);
        mixer.greenOutRedIn.Override(3);mixer.greenOutGreenIn.Override(61);
        mixer.blueOutRedIn.Override(12);mixer.blueOutGreenIn.Override(42);mixer.blueOutBlueIn.Override(77);
        var grade=nocturne.profile.Add<ColorAdjustments>();
        grade.contrast.Override(12);grade.postExposure.Override(-.17f);
        var shade=nocturne.profile.Add<Vignette>();
        shade.intensity.Override(.29f);shade.smoothness.Override(.57f);
        moon=meadow.Part(transform,"Lua nova",Vector3.zero,Vector3.one,"050716",PrimitiveType.Sphere);
        moon.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        moon.gameObject.SetActive(false);
        track=gameObject.AddComponent<AudioSource>();track.loop=true;track.volume=0;
        pulse=AudioClip.Create("Pulso",24000,1,48000,false);
        float[] samples=new float[24000];
        for(int i=0;i<samples.Length;i++){
            float t=i/48000f;
            float BeatAt(float x)=>x<0?0:Sin(2*PI*(84-67*x)*x)*Exp(-15*x)*Min(1,x*250);
            samples[i]=BeatAt(t)+.61f*BeatAt(t-.19f);
        }
        pulse.SetData(samples,0);
#if !UNITY_WEBGL || UNITY_EDITOR
        StartCoroutine(LoadLocalMusic());
#endif
    }
#if !UNITY_WEBGL || UNITY_EDITOR
    System.Collections.IEnumerator LoadLocalMusic(){
        string folder=Path.Combine(Path.GetDirectoryName(Application.dataPath),"CustomMusic");
        for(int i=0;i<files.Length;i++)foreach(var ext in new[]{"ogg","wav","mp3"}){
            string path=Path.Combine(folder,files[i]+"."+ext);
            if(!File.Exists(path))continue;
            var type=ext=="wav"?AudioType.WAV:ext=="ogg"?AudioType.OGGVORBIS:AudioType.MPEG;
            using(var request=UnityWebRequestMultimedia.GetAudioClip(new System.Uri(path).AbsoluteUri,type)){
                yield return request.SendWebRequest();
                if(request.result!=UnityWebRequest.Result.Success){Debug.LogWarning(request.error);continue;}
                library[i]=DownloadHandlerAudioClip.GetContent(request);
                if(library[i]){Debug.Log("Local track ready "+files[i]);break;}
            }
        }
    }
#endif
    void ResetTracks(){if(track){track.Stop();playing=-1;track.volume=0;}}
    void CloseNight(){
        foreach(var map in cool)if(map)Destroy(map);
        ResetTracks();foreach(var clip in library)if(clip)Destroy(clip);
        if(pulse)Destroy(pulse);
        if(nocturne)Destroy(nocturne.profile);
    }
    void Music(){
        int want=title||opening||Done&&!ritual||!engaged?-1:ritual?3:final?4:Stage;
        track.mute=quiet;
        if(playing!=want){
            track.volume=MoveTowards(track.volume,0,Time.unscaledDeltaTime*.83f);
            if(track.volume>0)return;
            track.Stop();playing=want;track.clip=null;
        }
        if(want<0||!library[want])return;
        if(!track.clip){track.clip=library[want];track.Play();}
        track.volume=MoveTowards(track.volume,.44f,Time.unscaledDeltaTime*.42f);
    }
    void RitualAudio(){
        field.volume=.08f*(1-EaseScene(SceneTime/6))+.08f*EaseScene((SceneTime-18)/9);
        while(cueIndex<accents.Length&&SceneTime>=accents[cueIndex]){
            int n=cueIndex++;
            foley.PlayOneShot(n==2?sounds[2]:n>=3&&n<=5?pulse:n==6?cues[3]:cues[0],n==1?.23f:.66f);
        }
    }
    void Lighting(float level){
        if(cold!=(level>.86f)){
            cold=level>.86f;
            for(int i=0;i<4;i++)meadow.Sky.SetTexture(horizon[i],cold?cool[i]:warm[i]);
        }
        blueHour=level;nocturne.weight=level;
        RenderSettings.sun.color=Color.Lerp(amber,new Color(.66f,.81f,1),level);
        RenderSettings.ambientLight=Color.Lerp(ambient,new Color(.43f,.55f,.78f),level);
        moon.gameObject.SetActive(level>0);
    }
    void NightFrame(){
        Music();
        if(!ritual&&!final)return;
        float t=SceneTime;
        Lighting(EaseScene((t-7)/8.9f));
        b.art.SetNight(t,beat,family>=0?BeatProgress(now):0,(float)(b.hit-now),family>=0,family,step,rate,(float)(b.end-b.hit));
    }
    Vector3 sunPoint;
    void NightCamera(){
        if(!ritual&&!final)return;
        var tr=cam.transform;
        if(ritual){
            float t=SceneTime;
            var center=b.T.position;
            p.T.gameObject.SetActive(t<.65f||t>27.55f);
            float start=EaseScene(t/3.6f),rise=EaseScene((t-16)/6);
            float close=EaseScene((t-3.5f)/3.5f),pull=EaseScene((t-7)/5),reveal=EaseScene((t-19)/6);
            Vector3 target=center+U*(1.1f+.16f*close-.29f*pull+.24f*rise);
            Vector3 eye=center-towardSun*(3.35f-1.87f*close+2.26f*pull+1.75f*reveal)
                +Vector3.Cross(U,towardSun)*(1.34f-.66f*close-1.62f*pull-.26f*reveal)
                +U*(1.52f-.38f*close-.28f*pull+.44f*reveal);
            float look=EaseScene((t-21.4f)/2.9f)*(1-EaseScene((t-24.5f)/1.6f));
            float profile=EaseScene((t-7)/4)*(1-EaseScene((t-14)/4));
            eye+=(towardSun*.89f-Vector3.Cross(U,towardSun)*1.62f+U*.34f)*profile;
            eye+=towardSun*(look*.76f)+U*(look*.135f);
            target+=U*(look*.21f);
            var back=EaseScene((t-26)/1.62f);
            tr.SetPositionAndRotation(Vector3.Lerp(Vector3.Lerp(cameraIn,eye,start),tr.position,back),
                Quaternion.Slerp(Quaternion.Slerp(rotationIn,Quaternion.LookRotation(target-eye),start),tr.rotation,back));
            cam.fieldOfView=Lerp(Lerp(fovIn,39-4*close+12*pull,start),cam.fieldOfView,back);
        }else if(locked&&!Done){
            float rise=NightHeight(now);
            float lead=family<0?0:beat.lift*EaseScene(BeatProgress(now)*3)*Clamp01((float)(b.hit-now)*4);
            float frameTarget=Max(Max(rise,lead*.67f),family==4?1.1f:family==3?.62f:0);
            nightFraming=Lerp(nightFraming,frameTarget,1-Exp(-Min(.05f,Time.unscaledDeltaTime)*rate*(frameTarget>nightFraming?9:4)));
            cam.fieldOfView+=nightFraming*3;
            tr.position-=tr.forward*(nightFraming*.51f);
            // Keep raised swords inside the frame without moving the lock point or changing aim.
            float overhead=EaseScene((rise-.32f)/1.8f);
            float follow=family==4?1:EaseScene(rise/.78f);
            var aim=Vector3.Lerp(p.T.position,b.T.position,.56f)+U*(1.24f+rise*.49f);
            tr.rotation=Quaternion.Slerp(tr.rotation,Quaternion.LookRotation(aim-tr.position),.28f*Clamp01(nightFraming)*follow);
            tr.position-=tr.forward*(.54f*overhead);
            tr.rotation*=Quaternion.Euler(-5.8f*overhead,0,0);
            cam.fieldOfView+=overhead*2;
        }
        sunPoint=tr.position+(towardSun+U*.145f)*157;
        float size=EaseScene((SceneTime-7.1f)/8.45f);
        moon.position=sunPoint+Vector3.Cross(U,towardSun)*(-6*size*(1-size));
        moon.localScale=Vector3.one*(30.1f*size);
    }
    readonly Arc[] crimsonTrails={new Arc(),new Arc()};
    // The two edges share samples between frames. UV.x stays at the centre
    // of Centelha so the ribbon does not acquire gaps at the frame boundaries.
    void CrimsonBand(Vector3 a,Vector3 z,Vector3 c,Vector3 d,float va,float vz,Color tint,float front,float back){
        int k=flarePos.Count;
        flarePos.Add(a);flarePos.Add(z);flarePos.Add(c);flarePos.Add(d);
        flareUV.Add(new Vector2(0,va));flareUV.Add(new Vector2(0,vz));
        flareUV.Add(new Vector2(0,va));flareUV.Add(new Vector2(0,vz));
        float opacity=tint.a;
        tint.a=opacity*front;flareColor.Add(tint);flareColor.Add(tint);
        tint.a=opacity*back;flareColor.Add(tint);flareColor.Add(tint);
        flareIds.Add(k);flareIds.Add(k+1);flareIds.Add(k+2);flareIds.Add(k+2);flareIds.Add(k+1);flareIds.Add(k+3);
    }
    void TraceCrimson(int i,Vector3 grip,Vector3 tip){
        var trail=crimsonTrails[i];
        int count=trail.when.Length;
        int at=trail.index;
        // Sample by duel time in slow motion and reject stale positions on restarts.
        double gap=now-trail.when[at];
        if(gap<0||gap>.105||(trail.blade[at]-tip).sqrMagnitude>4)trail.count=0;
        if(trail.count==0||gap>=.005){
            at=trail.index=(at+1)%count;
            trail.when[at]=now;trail.blade[at]=tip;trail.guard[at]=grip;
            trail.count=Min(count,trail.count+1);
        }
        float span=family==4?.095f:.128f;
        float alpha=1;
        for(int j=1;j<trail.count;j++){
            int before=(at+count-1)%count;
            float fade=1-(float)(now-trail.when[before])/span;
            if(fade<=0)break;
            var a=trail.blade[at];var z=trail.blade[before];
            var v=a-trail.guard[at];var w=z-trail.guard[before];
            float speed=Clamp01((a-z).magnitude/Max(.001f,(float)(trail.when[at]-trail.when[before]))*.083f);
            float energy=speed*speed;
            float back=fade*fade;
            CrimsonBand(a-v*.72f,a-v*.035f,z-w*.72f,z-w*.035f,1,0,new Color(1,.013f,.035f,.54f*energy),alpha,back);
            CrimsonBand(a-v*.035f,a+v*.012f,z-w*.035f,z+w*.012f,0,1,new Color(1,.19f,.13f,1.28f*energy),alpha,back);
            alpha=back;at=before;
        }
    }
    // Reuse the batched stroke mesh. All displacements use the duel clock, including slow practice.
    void MoonDust(){
        float t=ritual?SceneTime:(float)(now-nightStart)+28;
        Vector3 center=b.T.position;
        for(int i=0;i<46;i++){
            float u=Repeat(i*.618f+t*(.071f+.003f*(i%9)),1);
            float angle=i*2.4f+.44f*u;
            var leaf=center+new Vector3(Cos(angle)*(2+i%6)-u*1.4f,.13f+u*2.7f,Sin(angle)*(2+i%6));
            Stroke(leaf,leaf+new Vector3(-.067f,.022f*Sin(i+t*6),.024f),.012f,new Color(.61f,.8f,1,blueHour*.71f*Sin(PI*u)));
        }
        float age=(float)(now-burst);
        if(final&&hitKind==1&&!blood&&age>=0&&age<.21f){
            float q=age/.21f;
            for(int i=0;i<17;i++){
                var dir=cam.transform.right*Cos(i*2.4f)+U*Sin(i*2.4f)+cam.transform.forward*.32f;
                var shard=origin+dir*((.41f+.16f*(i%4))*q)-U*(.22f*q*q);
                Stroke(shard,shard+dir*(.107f*(1-q)),.024f,new Color(1,.038f,.021f,1.58f*(1-q)));
            }
        }
        if(!final||family<0)return;
        float progress=BeatProgress(now);
        if(family==4&&beat.flank!=0&&progress>.37f&&progress<1){
            float weight=Sin(PI*(progress-.37f)/.63f);
            for(int i=1;i<=3;i++){
                Vector3 shade=Vector3.Lerp(center,departure,i*.086f)+U*.9f;
                var c=new Color(.89f,.012f,.047f,.31f*weight/i);
                Stroke(shade-U*.59f,shade+U*.5f+b.T.forward*.19f,.21f,c);
                Stroke(shade+b.T.right*.23f,shade-b.T.right*.69f+U*.47f,.055f,c);
            }
        }
        float land=(float)(now-b.hit);
        if(land<0||land>.35f||beat.lift<.4f&&!beat.fall)return;
        float part=land/.35f;
        for(int k=0;k<23;k++){
            float a=k*2.4f;
            var v=new Vector3(Sin(a),0,Cos(a));
            var mote=center+v*(.28f+part*(.84f+.17f*(k%6)))+U*(.05f+.24f*Sin(part*PI));
            Stroke(mote,mote+.19f*v,.058f,new Color(.75f,.66f,.57f,.58f*(1-part)));
        }
    }
    // Draw the liquid in world space between animated sockets, even in slow motion.
    void BloodForge(int i){
        float t=SceneTime-i*.33f,hand=i*2-1;
        var origin=b.art.SourcePoint;
        var palm=b.art.GripPoint(i);
        var view=cam.transform.forward;
        float head=EaseScene((t-16.42f)/2),tail=EaseScene((t-19.1f)/1.58f);
        if(head>tail){
            for(int strand=0;strand<2;strand++){
                Vector3 prev=origin,offset=Vector3.zero;
                for(int k=0;k<=32;k++){
                    float u=Lerp(tail,head,k/32f),arch=Sin(PI*u),phase=10*u-5*t+strand*PI;
                    var point=Vector3.Lerp(origin,palm,u)+arch*(U*(.13f+.064f*Sin(phase)-.28f*u)
                        +b.T.forward*(.19f+.074f*Cos(phase))+b.T.right*(hand*.045f*Sin(phase)));
                    float width=(strand==0?.029f:.012f)*(.8f+.25f*Cos(phase*2))*(head-tail);
                    var across=Vector3.Cross(view,point-prev).normalized*width;
                    if(k>0){
                        if(k==1)offset=across;
                        var color=new Color(1,.005f,.026f,.84f);
                        CrimsonBand(prev,prev+offset,point,point+across,0,1,color,1,1);
                        CrimsonBand(prev,prev-offset,point,point-across,0,1,color,1,1);
                        if(Cos(phase*2)>.6f)Stroke(prev,point,width*.42f,new Color(1,.105f,.054f,1));
                    }
                    prev=point;offset=across;
                }
            }
        }
        float length=b.art.Formation(i);
        if(length<=.001f)return;
        var tip=b.art.Edge(i,1.7f);
        var axis=(tip-b.art.Edge(i,.1f)).normalized;
        var side=Vector3.Cross(axis,view).normalized;
        var normal=Vector3.Cross(side,axis);
        float pulse=1-EaseScene((t-22.29f)/.48f);
        for(int j=0;j<2;j++){
            var prev=b.art.Edge(i,.1f);
            for(int k=1;k<=30;k++){
                float u=k/30f,theta=hand*(u*14-t*6)+j*PI;
                var point=b.art.Edge(i,.1f+1.6f*u)+(side*Cos(theta)+normal*Sin(theta))
                    *(.082f*Sin(PI*u)*pulse*Min(1,length*4));
                Stroke(prev,point,.016f,new Color(1,.015f,.052f,pulse));
                prev=point;
            }
        }
        float glint=pulse*(.034f+.094f*EaseScene((t-22.04f)/.25f));
        Stroke(tip-side*glint,tip+side*glint,.024f,new Color(1,.26f,.13f,pulse*2));
        Stroke(tip-axis*glint,tip+axis*glint,.057f,new Color(1,.015f,.04f,pulse));
    }
    void NightFX(){
        if(!ritual&&!final)return;
        MoonDust();
        Vector3 right=Vector3.Cross(U,towardSun),up=(U-.145f*towardSun).normalized;
        if(blueHour>.5f){
            float intensity=EaseScene((blueHour-.5f)*2);
            Vector3 Ring(float theta)=>sunPoint+(right*Cos(theta)+up*Sin(theta))*15.23f;
            for(int i=0;i<140;i++){
                float a=i*PI/70;
                var v=Ring(a);
                Stroke(v,Ring(a+.047f),.46f,new Color(1.6f,1.43f,1,5.2f*intensity));
                Stroke(v,Ring(a+.047f),1.92f,new Color(.29f,.54f,.94f,.46f*intensity));
                Stroke(v,v+(v-sunPoint)*(.13f+.11f*Sin(i*7+Time.time)),.4f,new Color(.42f,.61f,1,.23f*intensity));
            }
        }
        if(ritual&&SceneTime>16&&SceneTime<23.5f)
            for(int i=0;i<2;i++)BloodForge(i);
        if(SceneTime>19.21f){
            for(int i=0;i<2;i++){
                if(b.art.Formation(i)<.001f)continue;
                var a=b.art.Edge(i,.12f);var tip=b.art.Edge(i,1.69f);
                var red=new Color(1,.001f,.005f,1.46f);
                Stroke(a,tip,.035f,red);
                float glow=.5f+.5f*Sin((float)now*6+i*PI);
                Stroke(a,tip,.058f,new Color(.89f,.008f,.015f,.27f+.29f*glow));
                float gleam=Repeat((float)now*1.17f+i*.51f,1);
                Stroke(Vector3.Lerp(a,tip,gleam),Vector3.Lerp(a,tip,Min(1,gleam+.14f)),.016f,new Color(1,.28f,.17f,1.5f));
                Stroke(a,tip,.085f,new Color(.95f,.002f,.007f,.25f));
                if(final&&family>=0&&Abs((float)(b.hit-now))<.18f&&(beat.side==0||beat.side==i*2-1)){
                    TraceCrimson(i,a,tip);
                    
                }
                else crimsonTrails[i].count=0;
                for(int j=0;j<12;j++){
                    float f=Repeat(j*.179f+(float)now*.9f,1);
                    var point=Vector3.Lerp(a,tip,f)+Vapor(j,f)*.11f;
                    Stroke(point,point+U*.045f,.012f,new Color(1,.018f,.04f,1-f));
                }
            }
        }
        if(!final||family<0)return;
        float rel=(float)(b.hit-now);
        if(beat.ray&&rel>-.23f&&rel<.28f){
            float density=EaseScene((.28f-rel)/.24f)*(1-EaseScene(-rel/.23f));
            var from=b.T.position+U*1.19f;
            float length=9.81f*EaseScene((.17f-rel)/.17f);
            var end=from+b.T.forward*Max(.1f,length);
            Stroke(from,end,.119f,new Color(1,.006f,.01f,density));
            Stroke(from,end,.028f,new Color(1,.32f,.16f,1.9f*density));
            for(int j=-1;j<=1;j+=2)
                Stroke(from+b.T.right*(j*.12f),end+b.T.right*(j*.36f),.021f,new Color(1,.02f,.018f,.72f*density));
        }
        if(beat.fall&&rel>-.23f){
            var point=focusPoint+U*.087f;
            for(int i=0;i<6;i++){
                float phase=2*PI*i/6+rel*2;
                var tangent=new Vector3(Cos(phase),0,Sin(phase));
                Stroke(point+tangent*1.35f,point+tangent*(.18f+Clamp01(rel/.8f)),.036f,new Color(1,.08f,.036f,.92f));
            }
            float h=Clamp01(rel/.19f)*7;
            Stroke(focusPoint+U*h,focusPoint+U*(h+6),.18f,new Color(1,.09f,.16f,1.7f));
        }
        if(geometry&&rel>-.14f&&!beat.low&&!beat.fall){
            b.art.MarkPath(beat,Stroke);
        }
        if(beat.lift>.6f&&rel<0&&rel>-.35f){
            float elapsed=-rel/.35f;
            for(int k=0;k<36;k++){
                float theta=k*PI/18;
                var v=new Vector3(Sin(theta),0,Cos(theta));
                var point=b.T.position+v*(elapsed*(1.43f+.66f*beat.lift))+.12f*U;
                Stroke(point,point+v*.24f+U*(.33f*Sin(PI*elapsed)*Abs(Sin(87*k))),.028f,new Color(1,.08f,.03f,1-elapsed));
            }
        }
        if((geometry&&beat.low||beat.fall)&&rel>-.14f){
            var c=(beat.fall?focusPoint:b.T.position)+U*.044f;
            float radius=beat.fall?1.45f:beat.low?NightReach:2.84f;
            float span=beat.low||beat.fall?PI:beat.ray?.21f:1.32f;
            Vector3 Point(float a)=>c+(b.T.forward*Cos(a)+b.T.right*Sin(a))*radius;
            for(int j=0;j<56;j++){
                float a=span*(j/28f-1);
                Stroke(Point(a),Point(a+span/28),.028f,new Color(1,.22f,.15f,1));
            }
        }
    }
    static Vector3 Vapor(int n,float t)=>new Vector3(Sin(n+t*6),t,Cos(n*5+t));
}
}