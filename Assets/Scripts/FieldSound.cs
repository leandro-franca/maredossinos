using UnityEngine;
using static UnityEngine.Mathf;

namespace MareDosSinos {
public sealed partial class Duel {
    // Short, non-musical transients. Only the reflected sound is stereo-delayed.
    readonly AudioClip[] turf=new AudioClip[6];
    readonly int[] turfIndex={0,3};
    AudioClip veilRustle;
    readonly AudioClip[] pass=new AudioClip[3],tail=new AudioClip[3];
    int contactIndex;
    bool veilHeard;
    readonly bool[] stepUp=new bool[4];
    readonly double[] previousFootfall=new double[2];
    static AudioClip Fleck(int category,int variant){
        const int hz=32000;
        bool leaves=category==0,air=category==1;
        int count=(int)(hz*(leaves?.31f:air?.294f:.68f));
        var data=new float[count*2];
        var rng=new System.Random(1513+category*31+variant);
        float bass=0,mid=0,grain=0,body=0;
        for(int i=0;i<count;i++){
            float t=i/(float)hz;
            float white=(float)rng.NextDouble()*2-1;
            bass+=.049f*(white-bass);
            mid+=.42f*(white-mid);
            float value;
            if(leaves){
                if(rng.NextDouble()<.0045)grain=.26f+.74f*(float)rng.NextDouble();
                grain*=.992f;
                float crush=Exp(-16*t)+.37f*Exp(-27*Abs(t-.105f-.01f*variant));
                value=(.82f*(mid-bass)*grain+.29f*(white-mid)*grain+.72f*bass)*crush;
            }else if(air){
                float u=(t-.117f)/(.046f+.007f*variant);
                body+=Lerp(.53f,.042f,SmoothStep(0,1,t*5))*(mid-body);
                value=(body*1.19f+.44f*bass+.119f*(mid-body))*Exp(-u*u*1.64f);
            }else{
                // The guard resonates first. The quieter response from the opposite cliff follows.
                float u=t-.021f;
                float f=349+variant*27;
                value=u<0?0:(.24f*Sin(2*PI*f*u)+.19f*Sin(2*PI*(f*2.87f)*u)+.16f*mid)*Exp(-u*16)
                    +.103f*Sin(2*PI*(2527-variant*104)*u)*Exp(-u*7);
            }
            value*=Min(1,t*450)*Min(1,(count-i)/720f);
            int k=i*2;
            data[k]=data[k+1]=Clamp(value,-.86f,.86f);
            if(!leaves&&!air){
                if(i>2293)data[k]+=.30f*data[k-4586];
                if(i>3233)data[k+1]+=.26f*data[k-6465];
            }
        }
        var clip=AudioClip.Create((leaves?"Espigas":air?"Fio":"Eco do aço")+variant,count,2,hz,false);
        clip.SetData(data,0);return clip;
    }
    // A soft sole pressing into turf, with a second, lighter brush as the blades bend.
    // Bake mono clips once. Playback never changes the pitch of the shared sword source.
    static AudioClip GrassContact(int variant){
        const int rate=32000;
        var rand=new System.Random(3719+variant*53);
        float Unit()=>(float)rand.NextDouble();
        float duration=.153f+.034f*Unit(),brush=.046f+.026f*Unit();
        float frequency=96+23*Unit(),filter=.19f+.085f*Unit();
        var samples=new float[(int)(duration*rate)];
        float body=0,low=0,silk=0,leaves=0,grain=.4f,target=.4f;
        for(int i=0;i<samples.Length;i++){
            float t=(float)i/rate;
            float x=2*Unit()-1;
            low+=.043f*(x-low);
            body+=.056f*(low-body);
            silk+=filter*(x-silk);
            leaves+=.29f*(silk-leaves);
            if(i%197==0)target=.32f+.68f*Unit();
            grain+=.012f*(target-grain);
            float touch=SmoothStep(0,1,t/.009f)*Exp(-30*t);
            float u=(t-brush)/.037f;
            float sweep=.53f*Exp(-u*u)+.29f*Exp(-19*t);
            float sole=.16f*Sin(2*PI*t*(frequency-125*t))+.87f*body;
            samples[i]=(touch*sole+.43f*(leaves-low)*sweep*grain)*
                SmoothStep(0,1,t/.005f)*SmoothStep(0,1,(duration-t)/.033f);
        }
        var clip=AudioClip.Create("Passo no capim "+variant,samples.Length,1,rate,false);
        clip.SetData(samples,0);return clip;
    }
    static float GrassAt(Fighter actor)=>SmoothStep(0,1,InverseLerp(2,4,Meadow.lengthLane(actor.T.position)));
    void GroundContact(int j,float grass,float volume,bool landing){
        float soil=volume*(1-grass);
        if(soil>.001f)foley.PlayOneShot(cues[landing?5:4+(stepIndex&1)],soil);
        if(grass>.001f){
            int index=turfIndex[j];
            foley.PlayOneShot(turf[index],volume*grass*(landing?1.08f:.84f));
            turfIndex[j]=(index+1)%turf.Length;
        }
    }
    void PrepareFoley(){
        veilRustle=Fleck(0,2);
        for(int i=0;i<turf.Length;i++)turf[i]=GrassContact(i);
        for(int j=0;j<3;j++){pass[j]=Fleck(1,j);tail[j]=Fleck(2,j);}
    }
    void ReleaseFoley(){
        Destroy(veilRustle);
        foreach(var clip in turf)if(clip)Destroy(clip);
        for(int j=0;j<3;j++){Destroy(pass[j]);Destroy(tail[j]);}
    }
    AudioClip BladeAir(Fighter fighter)=>pass[fighter.style>=2?2:fighter.style==1?1:0];
    void Footfalls(int j,Fighter actor,float moved,bool loft){
        if(loft||moved>.82f||actor.speed>14){
            travel[j]=0;stepUp[j*2]=stepUp[j*2+1]=false;return;
        }
        bool planted=false;
        if(!classic)for(int i=0;i<2;i++){
            float h=actor.art.Elevation(i);
            if(h>.055f)stepUp[j*2+i]=true;
            if(h<.021f&&stepUp[j*2+i]){
                stepUp[j*2+i]=false;planted=true;
            }
        }
        travel[j]+=moved;
        if((!planted||travel[j]<.24f)&&travel[j]<(classic?.87f:1.43f))return;
        if(now-previousFootfall[j]<.125)return;
        previousFootfall[j]=now;travel[j]=0;
        float amplitude=(j==0?.32f:.32f*Clamp01(1-Distance*.073f))*Lerp(.65f,1.19f,Clamp01(actor.speed/6));
        float grass=GrassAt(actor);
        GroundContact(j,grass,amplitude,false);
        if(actor.speed>4){
            float fabric=Lerp(.49f,.14f*InverseLerp(4.5f,6.7f,actor.speed),grass);
            if(fabric>.001f)foley.PlayOneShot(cues[3],amplitude*fabric);
        }
        stepIndex=(stepIndex+1)%6;
    }
}
}
