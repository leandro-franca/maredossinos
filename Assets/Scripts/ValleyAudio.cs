using UnityEngine;
using static UnityEngine.Mathf;
namespace MareDosSinos {
public sealed partial class Duel {
    // Non-musical contact effects. Build samples once, never during a deflection.
    readonly AudioClip[] cues=new AudioClip[7];
    readonly Vector3[] strideOrigin=new Vector3[2];
    readonly float[] travel=new float[2];
    readonly bool[] offGround=new bool[2];
    AudioSource field,foley;
    double lastThreat=-1;
    int soundedPhase,stepIndex;
    bool soundedEnd;
    static AudioClip TextureSound(int id){
        const int hz=24000;
        float duration=id==0?4.3f:id==1?2.7f:id==2?.57f:id==3?.46f:id==6?.83f:.19f;
        var samples=new float[(int)(duration*hz)];
        var noise=new System.Random(311+id);
        float low=0,med=0;
        for(int i=0;i<samples.Length;i++){
            float t=i/(float)hz,x=(float)noise.NextDouble()*2-1;
            low+=.044f*(x-low);med+=.35f*(x-med);
            float envelope=Min(1,t*450)*Min(1,(duration-t)*12);
            float value;
            if(id==0){
                float bronze=.34f*Sin(PI*2*184*t)*Exp(-.96f*t)+.21f*Sin(PI*2*186.2f*t)*Exp(-1.13f*t)
                    +.18f*Sin(PI*2*479*t)*Exp(-1.74f*t)+.095f*Sin(PI*2*1021*t)*Exp(-2.6f*t);
                value=bronze+.39f*med*Exp(-47*t);
            }else if(id==1){
                float swish=Pow(.5f+.5f*Sin(t*2*PI/duration),2);
                value=(low*.85f+med*.12f)*(.37f+.54f*swish);
                if(i<2400)envelope*=i/2400f;
                if(samples.Length-i<2400)envelope*=(samples.Length-i)/2400f;
            }else if(id==2){
                value=(.49f*(x-med)+.32f*med)*Exp(-7*t)+.16f*Sin(2*PI*(1840-410*t)*t)*Exp(-8*t);
            }else if(id==3){
                value=(.82f*low+.13f*med)*Sin(PI*t/duration);
            }else if(id==6){
                value=med*.25f*Exp(-4*t)+.17f*Sin(2*PI*2937*t)*Exp(-7*t)+.115f*Sin(2*PI*4142*t)*Exp(-9*t);
            }else{
                float knee=id==4?113:92;
                value=(.4f*Sin(2*PI*(knee-145*t)*t)+.81f*low)*Exp(-24*t)+.36f*med*Exp(-14*t);
            }
            samples[i]=Clamp(value*envelope,-.92f,.92f);
        }
        var clip=AudioClip.Create(new[]{"Sino do vale","Capim","Bainha","Tecido","Terra","Passo","Aço frio"}[id],samples.Length,1,hz,false);
        clip.SetData(samples,0);return clip;
    }
    void SetupValley(){
        if(Edition.Level<18)return;
        PrepareFoley();for(int i=0;i<cues.Length;i++)cues[i]=TextureSound(i);
        field=gameObject.AddComponent<AudioSource>();foley=gameObject.AddComponent<AudioSource>();
        field.loop=true;field.clip=cues[1];field.volume=.16f;field.Play();
        audioOut.volume=.79f;
        Debug.Log("Valley audio ready: "+cues.Length);
    }
    void CloseValley(){
        ReleaseFoley();foreach(var cue in cues)if(cue)Destroy(cue);
    }
    void ResetValley(){
        if(!foley)return;
        veilHeard=false;contactIndex=0;
        System.Array.Clear(stepUp,0,4);previousFootfall[0]=previousFootfall[1]=-5;
        soundedPhase=FirstStage;soundedEnd=false;lastThreat=-1;
        foley.Stop();
        for(int j=0;j<2;j++){
            travel[j]=0;offGround[j]=false;strideOrigin[j]=pair[j].T.position;
        }
    }
    void Soundscape(){
        if(!foley||paused||ritual)return;
        field.volume=MoveTowards(field.volume,(engaged&&!Done?.073f:.16f)+.034f*Sin(Time.time*1.13f),Time.unscaledDeltaTime*.2f);
        if(Done){
            if(!soundedEnd){foley.PlayOneShot(cues[0],.47f);soundedEnd=true;}
            return;
        }
        if(!veilHeard&&Unveil>.26f){
            veilHeard=true;foley.PlayOneShot(cues[3],.62f);foley.PlayOneShot(veilRustle,.18f);
        }
        if(Stage!=soundedPhase){soundedPhase=Stage;foley.PlayOneShot(cues[0],.29f);}
        if(b.pending&&Danger(b.style)&&lastThreat!=b.start){
            lastThreat=b.start;foley.PlayOneShot(cues[b.style==DrawCut?2:3],.52f);
        }
        for(int j=0;j<2;j++){
            var f=pair[j];
            float moved=Vector3.Distance(f.T.position,strideOrigin[j]);strideOrigin[j]=f.T.position;
            bool loft=(j==0?JumpHeight(now):BossHeight(now))>.054f;
            bool landed=!loft&&offGround[j];
            if(landed){
                GroundContact(j,GrassAt(f),.42f,true);
                previousFootfall[j]=now;
            }
            offGround[j]=loft;
            Footfalls(j,f,moved,loft||landed);
        }
    }
}
}
