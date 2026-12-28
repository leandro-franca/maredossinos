#if UNITY_EDITOR
using System.IO;
using System.Collections;
using UnityEditor;
using UnityEditor.Media;
using UnityEngine;
namespace MareDosSinos {
public sealed partial class Duel {
    bool recording;
    [MenuItem("Maré dos Sinos/Gravar prévia em Play Mode",true)]
    static bool CanRecord()=>Application.isPlaying&&FindAnyObjectByType<Duel>()!=null;
    [MenuItem("Maré dos Sinos/Gravar prévia em Play Mode")]
    static void Reel(){
        var duel=FindAnyObjectByType<Duel>();
        if(!duel||duel.b==null||duel.recording)return;
        duel.StartCoroutine(duel.Film());
    }
    IEnumerator Film(){
        recording=true;
        int rate=Time.captureFramerate;
        Time.captureFramerate=30;
        training=variations=originalView=false;practice=0;range=4.75f;
        if(classic)ToggleLook();
        ResetFight();engaged=true;
        var copy=Instantiate(cam);copy.enabled=false;
        if(copy.TryGetComponent<AudioListener>(out var listener))listener.enabled=false;
        var rt=new RenderTexture(1280,720,24);copy.targetTexture=rt;
        var tex=new Texture2D(1280,720,TextureFormat.RGBA32,false);
        var old=RenderTexture.active;
        try{
            var video=new VideoTrackAttributes{frameRate=new MediaRational(30),width=1280,height=720,includeAlpha=false};
            Directory.CreateDirectory("Builds");
            string file="Builds/Duelo-"+System.DateTime.Now.ToString("yyyyMMdd-HHmmss")+".mp4";
            var track=new AudioTrackAttributes{channelCount=2,sampleRate=new MediaRational(44100),language="por"};
            float[] mix=new float[1470*492],mixR=new float[1470*492];
            void Place(AudioClip clip,int frame,float gain){
                int start=(frame+270)*1470;
                float[] data=new float[clip.samples*clip.channels];clip.GetData(data,0);
                for(int j=0;start+j<mix.Length;j++){
                    int k=(int)((long)j*clip.frequency/44100);if(k>=clip.samples)break;
                    mix[start+j]+=data[k*clip.channels]*gain;
                    mixR[start+j]+=data[(k+1)*clip.channels-1]*gain;
                }
            }
            if(foley){
                Place(cues[0],-270,.44f);
                for(int f=-270;f<222;f+=81)Place(cues[1],f,.128f);
                for(int f=14;f<48;f+=14)Place(cues[f%4==0?4:5],f,.21f);
            }
            double last=-100,lastWave=-100,lastSwing=-100;
            var stereo=new float[2940];
            using(var enc=new MediaEncoder(Path.GetFullPath(file),video,track)){
                double epoch=now;
                p.T.forward=F;b.T.forward=-F;yaw=0;
                b.T.position=p.T.position+F*3.7f;
                for(int i=-270;i<222;i++){
                    now=epoch+i/30d;
                    if(i>=13&&i<=47)b.T.position=p.T.position+F*(3.7f-(i-13)*.051f);
                    if(i==48)b.Strike(now,0,.6,.47);
                    if(i==82)b.Strike(now,1,.5,.47);
                    if(i==63||i==94)GuardEvent(now,true);
                    if(i==68||i==99)GuardEvent(now,false);
                    if(i==118)StartGround(Quake);
                    if(i==137)air=now;
                    if(i==146)p.Strike(now,Descending,.174,.269);
                    if(i==173)b.Strike(now,2,.81,.47);
                    if(i==195)GuardEvent(now,true);
                    if(i==201)GuardEvent(now,false);
                    if(b.pending&&b.style==Quake)MoveGround(now);
                    if(b.pending&&now>=b.hit)Resolve(b,p);
                    if(p.pending&&now>=p.hit)Resolve(p,b);
                    Animate();LateUpdate();
                    copy.transform.SetPositionAndRotation(cam.transform.position,cam.transform.rotation);
                    copy.fieldOfView=cam.fieldOfView;
                    if(i< -108){
                        opening=true;opened=epoch-9;Cinema();opening=false;
                        copy.transform.SetPositionAndRotation(cam.transform.position,cam.transform.rotation);
                        copy.fieldOfView=cam.fieldOfView;
                    }else if(i<0){
                        var actor=i< -54?p:b;
                        float u=(i+108)%54/54f;
                        var center=actor.T.position+U*(actor==p?1.28f:1.5f);
                        copy.transform.position=center+actor.T.forward*(2.12f-.32f*u)+actor.T.right*((actor==p?1:-1)*(.68f+u*.66f))+U*.175f;
                        copy.transform.LookAt(center);copy.fieldOfView=39;
                    }
                    copy.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,1280,720),0,0);tex.Apply();
                    RenderTexture.active=old;
                    if(!enc.AddFrame(tex))throw new System.Exception("Frame "+i);
                    if(burst>last && burst<=now){last=burst;Place(sounds[hitKind],i,.64f);if(foley&&hitKind==1){Place(cues[6],i,.29f);Place(tail[(contactIndex+2)%3],i,.41f);}}
                    if(waveTime>lastWave&&waveTime>0){lastWave=waveTime;Place(thud,i,.55f);}
                    foreach(var actor in pair)if(actor.soundAt>lastSwing&&actor.soundAt>0&&actor.soundAt-now<.13&&actor.soundAt>=now){
                        Place(foley?BladeAir(actor):whoosh,i,.64f);lastSwing=actor.soundAt;
                    }
                    for(int j=0;j<1470;j++){
                        float sample=mix[(i+270)*1470+j]*Mathf.Clamp01((221-i)/9f);
                        stereo[2*j]=Mathf.Clamp(sample,-.95f,.95f);
                        stereo[2*j+1]=Mathf.Clamp(mixR[(i+270)*1470+j]*Mathf.Clamp01((221-i)/9f),-.95f,.95f);
                    }
                    enc.AddSamples(new System.ReadOnlySpan<float>(stereo));
                    if(i%60==0)Debug.Log("Duelo frame "+i);
                    yield return null;
                }
            }
            Debug.Log("Duelo captured");
        }finally{
            Time.captureFramerate=rate;RenderTexture.active=old;copy.targetTexture=null;rt.Release();
            Destroy(copy.gameObject);Destroy(rt);Destroy(tex);
            recording=false;EditorApplication.isPlaying=false;
        }
    }
}
}
#endif

