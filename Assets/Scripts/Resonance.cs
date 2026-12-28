using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
namespace MareDosSinos {
internal sealed partial class Duelist {
    public Vector4 Sole(int i)=>Sole(i,out _);
    public Vector4 Sole(int i,out Vector2 lift){
        var f=foot[i];
        var heel=f.TransformPoint(V(0,-.078f,-.066f));
        var toe=f.TransformPoint(V(0,-.078f,.182f));
        lift=new Vector2(heel.y,toe.y);
        return new Vector4(heel.x,heel.z,toe.x,toe.z);
    }
    public float Elevation(int i){
        var f=foot[i];
        return Max(0,Min(f.TransformPoint(V(0,-.078f,-.066f)).y,f.TransformPoint(V(0,-.078f,.182f)).y));
    }
    public Vector4 Soles {
        get {
            var l=foot[0].position;var r=foot[1].position;
            return new Vector4(l.x,l.z,r.x,r.z);
        }
    }
    public void Meet(Vector3 target){
        Vector3 dir=target-sword.position;
        if(dir.sqrMagnitude<.016f)return;
        // Align the curved blade with the visual contact point. Match Forge's
        // 48 cross sections, including the lateral displacement at the tip.
        float reach=edge.InverseTransformVector(dir).magnitude;
        float u=Clamp01((reach-.149f)/1.187f);
        float tip=Clamp01((u-.9167f)*12);
        var curve=edge.TransformVector(V(-.0185f*tip*tip,reach,.023f*u*u));
        sword.rotation=Quaternion.FromToRotation(curve,dir)*sword.rotation;
        AdjustHands();
    }
    public Vector3 Heel=>sword.TransformPoint(Y*.166f);
    public Vector3 Tip=>sword.TransformPoint(Y*1.33f);
}
public sealed partial class Duel {
    readonly List<Vector3> flarePos=new List<Vector3>(1800);
    readonly List<Color> flareColor=new List<Color>(1800);
    readonly List<Vector2> flareUV=new List<Vector2>(1800);
    readonly List<int> flareIds=new List<int>(2700);
    Mesh flare;
    Material glow;
    double stillUntil=-1;
    bool snapContact;
    int hitKind;
    readonly Vector3[] stars=new Vector3[78];
    readonly float[] lifetimes=new float[78];
    readonly System.Random glitter=new System.Random(106);
    float Rand()=>(float)glitter.NextDouble();
    AudioClip whoosh;
    static AudioClip Sound(int kind){
        const int rate=44100;
        int n=(int)(rate*(kind==1?1.12f:kind==4?.31f:.68f));
        var sample=new float[n];
        var rng=new System.Random(kind+374);
        float low=0,slow=0;
        float[] modes={707,1192,1743,2471,3568,4827,6810,7554};
        for(int i=0;i<n;i++){
            float t=i/(float)rate;
            float noise=(float)(rng.NextDouble()*2-1);
            low+=.32f*(noise-low);slow+=.082f*(noise-slow);
            float ring=0;
            if(kind==4)sample[i]=slow*Pow(Sin(PI*i/n),3)*.85f;
            else if(kind==2)sample[i]=.5f*Exp(-18*t)*Sin(2*PI*81*t)+.45f*low*Exp(-10*t)+.27f*noise*Exp(-50*t);
            else{
                for(int j=0;j<modes.Length;j++){
                    float freq=modes[j]*(kind==1?1:kind==3?.82f:.53f);
                    float decay=(kind==1?5.2f:kind==3?10:19)+j*1.3f;
                    ring+=Sin(2*PI*freq*t+.041f*Sin(57*t))*Exp(-t*decay)*(.13f-j*.011f);
                }
                float thump=Sin(2*PI*(153-240*t)*t)*Exp(-32*t);
                float transient=(noise*.55f+low*.78f)*Exp(-84*t);
                sample[i]=Clamp(ring+transient+.41f*thump,-.98f,.98f);
            }
            sample[i]*=Min(1,(n-i)/1400f);
        }
        AudioClip clip=AudioClip.Create("Aço "+kind,n,1,rate,false);
        clip.SetData(sample,0);return clip;
    }
    void PrepareSteel(){
        flare=new Mesh{name="Luz de contato"};flare.MarkDynamic();
        var go=new GameObject("Centelhas");go.transform.SetParent(transform,false);
        go.AddComponent<MeshFilter>().sharedMesh=flare;
        glow=new Material(Resources.Load<Shader>("Centelha"));
        var mr=go.AddComponent<MeshRenderer>();mr.sharedMaterial=glow;mr.shadowCastingMode=ShadowCastingMode.Off;
        whoosh=Sound(4);
    }
    static Vector3 OnSteel(Vector3 a,Vector3 end,Vector3 pt){
        var v=end-a;
        return a+v*Clamp01(Vector3.Dot(pt-a,v)/Max(.00001f,v.sqrMagnitude));
    }
    Vector3 CrossPoint(){
        if(classic)return (p.T.position+b.T.position)*.5f+U*1.31f;
        Vector3 pa=p.art.Heel,pt=p.art.Tip,ba=b.art.Heel,bt=b.art.Tip;
        if(final){
            if(beat.ray)return pa+(pt-pa)*.54f;
            int hand=beat.side<0?0:1;
            ba=b.art.Edge(hand,.11f);bt=b.art.Edge(hand,1.69f);
            if(beat.side==0){
                var left=b.art.Edge(0,.11f);var end=b.art.Edge(0,1.69f);
                if((OnSteel(left,end,pt)-pt).sqrMagnitude<(OnSteel(ba,bt,pt)-pt).sqrMagnitude){ba=left;bt=end;}
            }
        }
        Vector3 x=pa,y=ba;
        for(int i=0;i<5;i++){x=OnSteel(pa,pt,y);y=OnSteel(ba,bt,x);}
        return (x+y)*.5f;
    }
    void Stroke(Vector3 a,Vector3 end,float width,Color c){
        var n=Vector3.Cross(end-a,cam.transform.position-a).normalized*width;
        int k=flarePos.Count;
        flarePos.Add(a-n);flarePos.Add(a+n);flarePos.Add(end-n);flarePos.Add(end+n);
        flareUV.Add(new Vector2(-1,-1));flareUV.Add(new Vector2(-1,1));flareUV.Add(new Vector2(1,-1));flareUV.Add(new Vector2(1,1));
        for(int j=0;j<4;j++)flareColor.Add(c);
        flareIds.Add(k);flareIds.Add(k+1);flareIds.Add(k+2);flareIds.Add(k+2);flareIds.Add(k+1);flareIds.Add(k+3);
    }
    void Spray(int kind){
        hitKind=kind;snapContact=true;
        stillUntil=now+(kind==1?.036:kind==3?.027:kind==2?.022:.012);
        Vector3 direction=cam.transform.right*(b.style==1?-1:1);
        for(int i=0;i<stars.Length;i++){
            float a=Rand()*PI*2;
            if(kind==1&&i%3!=0)a=(i%2==0?0:PI)+.41f+(Rand()-.5f)*.79f;
            stars[i]=(direction*Cos(a)+U*Sin(a)+cam.transform.forward*(Rand()-.5f))*(1.7f+Rand()*9)+U*1.22f+direction*1.37f;
            lifetimes[i]=.123f+.29f*Rand();
        }
    }
    void Flashes(){
        if(!flare)return;
        flare.Clear();flarePos.Clear();flareColor.Clear();flareIds.Clear();flareUV.Clear();
        float age=(float)(now-burst);
        bool full=hitKind==1;
        float intensity=!blood&&age>=0&&age<.15f?Pow(1-age/.15f,2)*(full?1:.28f):0;
        Shader.SetGlobalVector("_SteelLight",new Vector4(origin.x,origin.y,origin.z,intensity));
        Vector3 right=cam.transform.right,up=cam.transform.up;
        if(!blood&&age>=0&&age<.43f){
            float k=full?1:hitKind==3?.71f:.41f;
            float flash=Pow(Clamp01(1-age/.154f),2);
            Color fire=new Color(1,.28f,.023f,flash*2.7f);
            var core=new Color(1,.89f,.53f,flash*4);
            void Beam(Vector3 dir,float len,float size,Color color){
                Stroke(origin-dir*(len*k),origin+dir*(len*k),size*k,color);
            }
            if(flash>.001f){
                Beam(right,.59f,full?.248f:.355f,fire);
                var slash=right+up*(b.style==1?-.34f:.34f);
                Beam(slash,1.24f,.043f,core);
                Beam(slash,.54f,.134f,new Color(1,.48f,.075f,flash*2.5f));
                Beam(up-right*.21f,.8f,.039f,core);
                Beam(right,.24f,full?.165f:.25f,core);
                if(full&&!classic){
                    // Warm light travels along the actual cutting edges from the point of contact.
                    float t=age/.154f;
                    foreach(var fighter in pair){
                        var h=fighter.art.Heel;
                          if(final&&fighter==b)h=b.art.Edge(beat.side<0?0:1,.1f);
                        var axis=(final&&fighter==b?b.art.Edge(beat.side<0?0:1,1.68f):fighter.art.Tip)-h;
                        float u=Clamp01(Vector3.Dot(origin-h,axis)/Max(.0001f,axis.sqrMagnitude));
                        for(int side=-1;side<=1;side+=2){
                            float tail=Clamp01(u+side*t*.7f);
                            float lead=Clamp01(u+side*(.12f+t*1.65f));
                            if(Abs(lead-tail)<.004f)continue;
                            Stroke(h+axis*tail,h+axis*lead,.033f,new Color(1,.41f,.08f,flash*2.8f));
                            Stroke(h+axis*tail,h+axis*lead,.009f,new Color(1,.92f,.71f,flash*3));
                        }
                    }
                }
            }
            if(full&&age<.2f){
                float t=age/.2f,r=.12f+.61f*(1-Pow(1-t,3));
                var halo=new Color(1,.39f,.035f,(1-t)*1.7f);
                Vector3 at(float a)=>origin+(right*Cos(a)+up*Sin(a))*r;
                for(int i=0;i<50;i++){
                    float a=.125664f*i;
                    float pressure=.52f+.48f*Cos(3*a+4*t);
                    // Two fine broken arcs move beyond the contact flash.
                    if(i%25<7 && t>.09f){
                        float offset=a+.64f*t;
                        Vector3 trail=at(offset)-origin;
                        Stroke(origin+trail*1.12f,origin+(at(offset+.148f)-origin)*1.126f,
                            .009f*(1-t),new Color(1,.64f,.29f,(1-t)*1.26f));
                    }
                    if(pressure>.08f)Stroke(at(a-.07f),at(a+.15f),(.027f*(1-t)+.003f)*pressure,halo);
                }
            }
            for(int i=0;i<(full?78:hitKind==3?44:17);i++){
                float life=age/lifetimes[i];
                if(life>=1)continue;
                Vector3 v=stars[i]*k;
                Vector3 tip=origin+v*(age*(1-life*.32f))-U*(age*age*7);
                Vector3 last=tip-(v-U*(age*14))*Min(.05f,age+.004f)*(1-life*.7f);
                float fade=(1-life)*(1-.33f*life);
                if(tip.y<.015f)continue;
                float ember=.56f+.44f*Sin(41*age+i*2.76f);
                Stroke(last,tip,(.022f+.022f*ember)*fade,new Color(1,.136f,.009f,fade*2));
                Stroke(last,tip,.009f*fade+.003f,new Color(1,.58f,.132f,fade*(2.1f+ember)));
                if(i%3==0&&life>.19f)Stroke(tip-right*.029f,tip+right*.029f,.009f,new Color(1,.852f,.421f,3*fade*ember));
            }
        }
        foreach(var f in pair){
            if(classic||f.hit<0)continue;
            float t=(float)(now-f.hit);
            if(t>=-.14f&&t<.09f){
                float w=1-Abs(t)/.15f;
                Stroke(f.art.Heel,f.art.Tip,.033f,new Color(1,.68f,.34f,w*1.6f));
            }
        }
        if(Edition.Level>=17)Afterglow(age,right,up);
        WindAndSteel();NightFX();
        if(flarePos.Count==0)return;
        flare.SetVertices(flarePos);flare.SetColors(flareColor);flare.SetUVs(0,flareUV);flare.SetTriangles(flareIds,0);
    }
    Fighter[] pair;
    static readonly int WindA=Shader.PropertyToID("_WindA"),WindB=Shader.PropertyToID("_WindB"),ShockFront=Shader.PropertyToID("_ShockFront");
    readonly Vector3[] grassOrigin=new Vector3[2],wakeVelocity=new Vector3[2];
    readonly Vector3[] lastSteel=new Vector3[2];
    readonly Vector2[] bladeWind=new Vector2[2];
    static readonly int CutA=Shader.PropertyToID("_CutA"),CutB=Shader.PropertyToID("_CutB");
    void PartGrass(){
        float dt=Clamp(Time.unscaledDeltaTime,.001f,.05f);
        for(int j=0;j<2;j++){
            var pos=pair[j].T.position;
            Vector3 tip=classic?pos:pair[j].art.Tip;
            if(final&&pair[j]==b)tip=b.art.Edge(beat.side<0?0:1,1.64f);
            var travel=tip-lastSteel[j];lastSteel[j]=tip;
            float velocity=travel.magnitude/dt;
            float low=1-SmoothStep(0,1,InverseLerp(.37f,1.24f,tip.y));
            var gust=!classic&&travel.sqrMagnitude<1.8f&&velocity>3
                ?Vector2.ClampMagnitude(new Vector2(travel.x,travel.z)/(dt*11),1)*low:Vector2.zero;
            bladeWind[j]=Vector2.Lerp(bladeWind[j],gust,1-Exp(-dt*(gust.sqrMagnitude>.01f?36:9)));
            Shader.SetGlobalVector(j==0?CutA:CutB,new Vector4(tip.x,tip.z,bladeWind[j].x,bladeWind[j].y));
            var delta=pos-grassOrigin[j];
            if(delta.sqrMagnitude>4)wakeVelocity[j]=Vector3.zero;
            else wakeVelocity[j]=Vector3.Lerp(wakeVelocity[j],Vector3.ClampMagnitude(delta/(dt*6),1),1-Exp(-8*dt));
            var v=wakeVelocity[j];grassOrigin[j]=pos;
            Shader.SetGlobalVector(j==0?WindA:WindB,new Vector4(pos.x-v.x*.79f,pos.z-v.z*.79f,v.x,v.z));
        }
        float t=(float)(now-waveTime);
        if(t>=0&&t<.51f){
            var at=wave.position;
            Shader.SetGlobalVector(ShockFront,new Vector4(at.x,at.z,QuakeRadius*(1-Pow(Clamp01(1-t/.32f),3)),1-SmoothStep(0,1,Clamp01((t-.23f)/.28f))));
        }else Shader.SetGlobalVector(ShockFront,Vector4.zero);
    }
    void PresentFight(){
        PartGrass();
        if(snapContact||now>=stillUntil){
            Pose(p);Pose(b);
            if(snapContact&&!blood){
                if(!classic){
                    Vector3 center=(p.T.position+b.T.position)*.5f+U*1.43f;
                    center+=p.T.right*(b.style==1?-.08f:.08f);
                    // Meet on the two finite blades, closer to the actual line of the swing.
                    var contact=CrossPoint();
                    if(final&&beat.ray)center=contact;
                    if((contact-center).sqrMagnitude<.37f)
                        center=Vector3.Lerp(center,contact,hitKind==1?.42f:.24f);
                    p.art.Meet(center);if(!final)b.art.Meet(center);origin=center;
                }else origin=CrossPoint();
            }
            snapContact=false;
        }
        foreach(var f in pair){
            if(f.pending&&now>=f.hit-.126&&f.soundAt!=f.hit){
                f.soundAt=f.hit;
                audioOut.PlayOneShot(foley?BladeAir(f):whoosh,f.style>=2?.81f:.61f);
            }
        }
        if(Edition.Level>=18)Soundscape();
        Shader.SetGlobalVector("_SoleAL",p.art.Sole(0,out var al));
        Shader.SetGlobalVector("_SoleAR",p.art.Sole(1,out var ar));
        Shader.SetGlobalVector("_SoleBL",b.art.Sole(0,out var bl));
        Shader.SetGlobalVector("_SoleBR",b.art.Sole(1,out var br));
        Shader.SetGlobalVector("_LiftA",new Vector4(al.x,al.y,ar.x,ar.y));
        Shader.SetGlobalVector("_LiftB",new Vector4(bl.x,bl.y,br.x,br.y));
        Shader.SetGlobalVector("_StepsA",p.art.Soles);
        Shader.SetGlobalVector("_StepsB",b.art.Soles);
        Shader.SetGlobalVector("_HeroFeet",new Vector4(p.T.position.x,0,p.T.position.z,1-JumpHeight(now)*.59f));
        Shader.SetGlobalVector("_MasterFeet",new Vector4(b.T.position.x,0,b.T.position.z,1-BossHeight(now)*.41f));
    }
}
}
