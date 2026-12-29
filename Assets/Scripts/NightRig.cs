
using UnityEngine;
using static UnityEngine.Mathf;
namespace MareDosSinos {
internal sealed partial class Duelist {
    readonly Transform[] twins=new Transform[2];
    readonly Transform[] crimsonEdge=new Transform[2];
    readonly float[] bladeLength=new float[2];
    readonly MaterialPropertyBlock[] fingerPose={new MaterialPropertyBlock(),new MaterialPropertyBlock()};
    readonly Renderer[] palms=new Renderer[2];
    MeshFilter rightPalm;
    Mesh originalRight;
    bool nightPose;
    public Vector3 SourcePoint=>sword.TransformPoint(Y*.11f);
    public Vector3 GripPoint(int i)=>twins[i].position;
    public float Formation(int i)=>bladeLength[i];
    float LetGo(int i)=>Ease((nightTime-15.34f-i*.42f)/.94f);
    float OpenPalm(int i){
        float t=nightTime;
        float loose=i==0?.69f*(1-Ease((t-8.4f)/1.15f)):0;
        return loose+.85f*LetGo(i)*(1-Ease((t-18.6f-i*.33f)/.82f));
    }
    float nightStep,nightLoad,nightReach,nightLand,nightTwist,nightRecoil,nightScale=1,nightSag;
    int nightCombo=-1,nightIndex;
    float settleTime,nightCoil,nightBreath,nightDrive,nightParried;
    public void Repel(){nightParried=1;}
    internal Color NightTone=>robeTone;
    float previousRobe=-1;
    static readonly Color initialRobe=Meadow.Tint(Duel.InitialRobe).linear,duskRobe=Meadow.Tint("660611").linear;
    readonly Vector2[] hairLag=new Vector2[HairRows],hairSpeed=new Vector2[HairRows];
    
    
    float nightTime,kneeling,windUp,slash,releaseNight,spinNight;
    readonly Vector3[] previousWrist=new Vector3[2],previousAxis=new Vector3[2];
    float poseBlend;
    Quaternion previousBend,previousGaze,renderBend,renderGaze;
    Vector3 previousHip,renderHip;
    bool hasPose;
    
    Duel.Beat cutNight;
    public Vector3 Edge(int i,float distance){
        float h=Max(0,distance-.1f);
        return twins[i].TransformPoint(Y*(Min(distance,.1f)+h*bladeLength[i])+Z*(.105f*bladeLength[i]*Pow(h/1.6f,2)));
    }
    public void SetNight(float t,Duel.Beat cut,float u,float toImpact,bool live,int move,int index,float speed,float recovery){
        bool change=nightPose&&(move!=nightCombo||index!=nightIndex);
        float dt=Min(.05f,Time.unscaledDeltaTime)*speed;
        if(change){
            settleTime=0;
            previousHip=renderHip;previousBend=renderBend;previousGaze=renderGaze;
            for(int j=0;j<2;j++){
                previousWrist[j]=twins[j].localPosition;
                previousAxis[j]=twins[j].localRotation*Y;
            }
        }
        settleTime+=dt;
        nightBreath+=dt*2.25f;
        nightParried=MoveTowards(nightParried,0,dt*5.8f);
        nightCombo=move;nightIndex=index;nightScale=speed;
        float tint=Ease((t-13.42f)/6.54f);
        if(previousRobe!=tint){
            previousRobe=tint;robeTone=Color.Lerp(initialRobe,duskRobe,tint);silk.SetVector("_Robe",robeTone);
        }
        float elapsed=Max(0,-toImpact);
        nightSag=live?Ease(elapsed/.082f)*(1-Ease((elapsed-.09f)/Max(.2f,recovery*.8f))):0;
        nightLoad=live?Ease(u/.32f)*(1-Ease((u-.45f)/.38f)):0;
        nightReach=live?Ease((.22f-toImpact)/.22f)*(1-Ease((elapsed-.048f)/.27f)):0;
        nightLand=live?Clamp01(cut.lift)*Ease((.07f-toImpact)/.125f)*(1-Ease((elapsed-.055f)/.29f)):0;
        nightRecoil=live?Ease(elapsed/.083f)*(1-Ease((elapsed-.12f)/.23f)):0;
        nightStep=cut.side!=0?cut.side:(index%2==0?1:-1);
        nightTwist=live?Sin(PI*Ease((u-.14f)/.86f)):0;
        if(!twins[0])ForgePair();
        // Both palms need the authored finger extension. Mirror the left mesh only for this stance.
        if(!nightPose)rightPalm.sharedMesh=hand[0].GetComponent<MeshFilter>().sharedMesh;
        nightPose=true;nightTime=t;cutNight=cut;
        poseBlend=t<28||!hasPose?1:live?Ease(u/(move==2?.41f:.33f)):Ease(settleTime/.21f);
        nightCoil=live?Sin(PI*Ease(u/.69f)):0;
        nightDrive=live?Ease((u-.25f)/.62f)*(1-Ease(elapsed/.18f)):0;
        kneeling=Ease(t/1.7f)*(1-Ease((t-17.4f)/4.3f));
        windUp=live?Ease(u/(move==4?.46f:.54f)):0;
        slash=Ease(1-toImpact/.16f)*.5f+Ease(-toImpact/.09f)*.5f;
        releaseNight=live?1-Ease((-toImpact-.055f)/.29f):0;
        float pivot=Ease((u-.04f)/.78f);
        if(move==1)pivot=Ease((u-.015f)/.795f);
        spinNight=cut.spin*pivot;
        for(int i=0;i<2;i++){
            float localTime=t-i*.33f;
            float handle=Ease((localTime-18.42f)/.83f);
            float grow=bladeLength[i]=Ease((localTime-19.21f)/3.08f);
            twins[i].gameObject.SetActive(handle>0);
            twins[i].localScale=Vector3.one;
            hilts[i].localScale=V(Min(1,handle*1.8f),handle,Min(1,handle*1.8f));
            crimsonEdge[i].gameObject.SetActive(grow>.001f);
            crimsonEdge[i].localScale=V(Min(1,grow*4),Max(.001f,grow),Max(.001f,grow));
            crimsonEdge[i].localPosition=Y*(.1f*(1-grow));
        }
    }
    readonly Transform[] hilts=new Transform[2];
    void ForgePair(){
        rightPalm=hand[1].GetComponent<MeshFilter>();
        originalRight=rightPalm.sharedMesh;
        for(int i=0;i<2;i++){
            palms[i]=hand[i].GetComponent<Renderer>();
            twins[i]=Joint(rig,"Carmesim "+i);
            var forge=New(twins[i],"Punho");
            forge.Rings("350D21",10,(-.22f,.019f,.019f,0),(.11f,.026f,.024f,0));
            forge.Rings("7E0612",10,(.06f,.041f,.042f,0),(.087f,.095f,.058f,0),(.111f,.033f,.025f,0));
            for(int j=0;j<6;j++){
                float h=-.19f+j*.04f;
                forge.Rings("A12530",8,(h,.023f,.022f,0),(h+.009f,.023f,.022f,0));
            }
            hilts[i]=forge.Bake();
            forge=New(twins[i],"Fio do eclipse");
            forge.Rings("AC0014",6,(.1f,.035f,.022f,0),(.32f,.055f,.018f,0),(.91f,.041f,.013f,.016f),(1.57f,.032f,.01f,.064f),(1.7f,.001f,.001f,.105f));
            forge.Cord("FF3940",.008f,V(.034f,.11f,0),V(.05f,.32f,0),V(.038f,.91f,.016f),V(.031f,1.57f,.064f),V(0,1.7f,.105f));
            crimsonEdge[i]=forge.Bake();
        }
        PrepareHair();
    }
    public void EndNight(){
        if(!nightPose)return;
        turning=false;turnMemory=turnRate=0;previousRobe=-1;hasPose=false;nightCombo=-1;nightParried=nightBreath=0;
        rightPalm.sharedMesh=originalRight;
        hand[1].localScale=Vector3.one;
        foreach(var palm in palms)palm.SetPropertyBlock(null);
        edge.localScale=Vector3.one;edge.localPosition=Vector3.zero;
        Dye(Duel.InitialRobe);
        System.Array.Clear(hairLag,0,HairRows);System.Array.Clear(hairSpeed,0,HairRows);
        streamer.gameObject.SetActive(false);nightPose=false;rig.localRotation=Quaternion.identity;
        foreach(var tr in twins)tr.gameObject.SetActive(false);
        hairRoot.gameObject.SetActive(false);braid[0].gameObject.SetActive(true);
        DyeHair(0);
    }
    void NightBody(ref Vector3 hip,ref Quaternion bend,ref Quaternion gaze){
        float breathIn=Ease((nightTime-10.9f)/1.97f)*(1-Ease((nightTime-13.12f)/.31f));
        float jolt=Ease((nightTime-13.18f)/.19f)*(1-Ease((nightTime-13.4f)/.56f));
        float collapse=Ease((nightTime-13.39f)/.82f)*(1-Ease((nightTime-15.84f)/2.55f));
        hip+=V(.018f,.028f,-.044f)*breathIn+V(0,-.036f,-.043f)*jolt;
        hip+=V(-.046f,-.06f,.072f)*collapse;
        float bow=kneeling*(1-.76f*Ease((nightTime-4)/3)+.65f*Ease((nightTime-13)/.44f));
        float load=windUp*releaseNight;
        float bowRise=Ease((nightTime-17.2f)/2.25f)*(1-Ease((nightTime-19.48f)/2.42f));
        float stagger=Clamp01(flinch);
        float breath=Sin(nightBreath)*(1-load);
        hip+=V(-nightStep*.047f*nightCoil,.012f*breath-.046f*nightCoil,-.061f*nightCoil);
        float swing=nightStep*(nightReach-nightLoad*.86f);
        hip+=V(.063f*swing+.037f*bowRise,-.39f*kneeling-(cutNight.low?.23f:.064f)*load
            -.086f*nightLoad-.112f*nightLand-.06f*nightSag,.11f*nightReach-.085f*nightLoad-.05f*nightRecoil);
        bow+=.21f*bowRise+.23f*collapse-.14f*breathIn+.25f*jolt-.14f*Ease((nightTime-5)/2)*(1-Ease((nightTime-10)/3));
        float turn=cutNight.side*load*(44-83*slash);
        turn+=14*Ease((nightTime-6.3f)/2.1f)*(1-Ease((nightTime-10.3f)/3.2f))-9*collapse;
        float spread=Ease((nightTime-19)/4)*(1-Ease((nightTime-24)/3));
        float dashLean=nightCombo==4?nightTwist*14:0;
        float waist=nightCombo==2?nightStep*nightTwist*15:0;
        float arc=cutNight.pitch<0?17*nightLoad-13*nightReach:14*nightReach;
        float swaySide=nightStep*(nightLoad*5-nightReach*8)+nightRecoil*4;
        float pose=5+breath*1.23f+nightCoil*5+bow*43+load*(7+8*slash)-14*spread+arc+dashLean+nightLand*12+nightSag*7;
        if(cutNight.fall)pose-=21*nightLoad;
        // Keep the impact planes intact. Anticipation and follow-through are pose offsets.
        switch(nightCombo){
            case 0:
                pose+=13*nightCoil-11*nightTwist+10*nightLand;
                hip.y-=.078f*nightLand;
                break;
            case 1:
                waist+=nightStep*(28*nightTwist-22*nightRecoil);
                swaySide+=nightStep*12*nightCoil;
                break;
            case 2:
                waist+=nightStep*(nightIndex==5?25:13)*nightCoil;
                hip.x+=.048f*nightStep*nightDrive;
                break;
            case 3:
                pose+=cutNight.ray?15*nightRecoil-8*nightLoad:cutNight.fall?22*nightSag:0;
                break;
            case 4:
                swaySide+=cutNight.flank*6*nightTwist;
                pose+=nightIndex==9?17*nightLand:10*nightDrive-12*nightRecoil;
                break;
        }
        var special=Quaternion.Euler(pose,turn-9+waist+nightRecoil*nightStep*12,swaySide);
        bend=nightTime>=28?Quaternion.Slerp(special,bend,Max(stagger,nightCombo<0?.45f:0)):special;
        gaze=Quaternion.Euler(bow*6-7*spread+13*collapse-9*jolt+8*breathIn-.61f*arc-.42f*dashLean+nightLand*5,-turn*.71f+6-waist*.6f,-swaySide*.46f);
        if(hasPose&&poseBlend<1){
            hip=Vector3.Lerp(previousHip,hip,poseBlend);
            bend=Quaternion.Slerp(previousBend,bend,poseBlend);
            gaze=Quaternion.Slerp(previousGaze,gaze,poseBlend);
        }
        renderHip=hip;renderBend=bend;renderGaze=gaze;hasPose=true;
        rig.localRotation=Quaternion.AngleAxis(spinNight,Y);
    }
    public float MotionSpeed=>nightPose?nightScale:1;
    void NightFoot(int sign,float jump,ref Vector3 ankle,ref float support){
        if(nightTime<28){
            ankle.z+=sign*.25f*kneeling;
            support=0;return;
        }
        if(nightCombo<0)return;
        float lead=sign==nightStep?1:0;
        float lift=jump>.01f?Clamp01(jump/.64f):0;
        ankle.z+=lead*(.17f*nightReach+.14f*nightSag-.126f*nightLoad)
            -(1-lead)*(.18f*nightLoad+.16f*nightReach)+lift*(lead*.21f-.17f);
        ankle.y+=lift*(.19f+.12f*lead)+.055f*nightTwist*lead;
        ankle.x+=sign*((cutNight.low?.16f:.063f)*nightLoad+.063f*nightLand);
        float plant=lead*nightDrive+(1-lead)*nightCoil;
        support=Max(support,.86f*plant)*(1-lift);
        ankle.y+=.038f*(1-lead)*nightDrive*(1-lift);
        ankle.z+=.058f*lead*nightDrive;
        if(cutNight.spin!=0)support=0;
    }
    // Sample the same wrist and blade path for the rig and the swept hit test.
    static void CutAxis(Duel.Beat cut,int sign,float phase,out Vector3 grip,out Vector3 dir){
        float angle=(.5f-phase)*(cut.low?3.04f:cut.pitch>60?2.49f:2.76f);
        float side=Sin(angle);
        var plane=V(sign*Cos(cut.pitch*Deg2Rad),Sin(cut.pitch*Deg2Rad),0);
        dir=(Z*Cos(angle)+side*plane+Y*(cut.low?-.065f:-.025f)).normalized;
        grip=V(sign*(cut.side==0?.19f:.13f),cut.low?-.26f:.246f,.145f)+dir*.427f;
        // Raise the backswing and keep the point clear of the ground on recovery.
        if(!cut.low){
            grip.y+=.102f*Abs(side);
            dir.y=Max(dir.y,-.37f);
            dir.Normalize();
        }
    }
    public void MarkPath(Duel.Beat cut,System.Action<Vector3,Vector3,float,Color> line){
        for(int s=-1;s<=1;s+=2){
            if(cut.side!=0&&s!=cut.side)continue;
            for(int j=-4;j<=4;j++){
                CutAxis(cut,s,.5f+j*(cut.ray?.008f:.066f),out var g,out var axis);
                g.y+=.85f;
                line(root.TransformPoint(g),root.TransformPoint(g+axis*(cut.ray?9:1.7f)),.016f,new Color(.1f,.8f,1,.68f));
            }
        }
    }
    public bool Touches(Vector3 point,Duel.Beat cut){
        Vector3 local=root.InverseTransformPoint(point);
        for(int s=-1;s<=1;s+=2){
            if(cut.side!=0&&s!=cut.side)continue;
            for(int j=-4;j<=4;j++){
                CutAxis(cut,s,.5f+j*(cut.ray?.008f:.066f),out var g,out var dir);
                g.y+=.85f;
                var tip=g+dir*(cut.ray?9:1.7f);
                Vector3 test=local;
                Vector3 a=g; a.y=0;var v=tip-g;v.y=0;
                var q=Vector3.Lerp(g,tip,Clamp01(Vector3.Dot(local-a,v)/Max(.00001f,v.sqrMagnitude)));
                test.y=Clamp(q.y,.22f,1.73f);
                if((q-test).sqrMagnitude<.34f*.34f)return true;
            }
        }
        return false;
    }
    void NightHand(int i,Vector3 hip,ref Vector3 fist){
        int s=i*2-1;
        float t=nightTime;
        float lift=Ease((t-17.68f-i*.29f)/2.04f);
        float flourish=lift*(1-Ease((t-22.35f-i*.25f)/3.04f));
        float sweep=Ease((t-19.34f-i*.33f)/2.55f)*(1-Ease((t-23.7f)/2.4f));
        float high=i==1?1:0;
        var rest=V(s*(.334f+.083f*flourish+.063f*sweep),-.027f+.072f*high+.153f*flourish+.087f*sweep,.245f+.103f*high+.083f*flourish);
        rest+=V(.012f*s*Cos(nightBreath),.014f*Sin(nightBreath),.012f*Cos(nightBreath));
        Vector3 blade=V(s*(.67f-.23f*high),-.32f+.20f*high,.67f+.22f*high).normalized;
        blade=Vector3.Slerp(blade,V(s*.84f,.37f+.21f*high,.42f).normalized,flourish);
        blade=Vector3.Slerp(blade,V(s*.75f,.64f,.16f).normalized,.51f*sweep);
        bool active=cutNight.side==s||cutNight.side==0;
        if(!active){
            rest+=V(s*.092f,.104f,-.214f)*nightReach+V(-.093f*s,.177f,.106f)*nightLoad;
            rest+=V(s*.047f,-.025f,-.082f)*nightCoil;
            blade=Vector3.Slerp(blade,V(s*.52f,.73f,.44f).normalized,.68f*nightCoil);
            blade=Vector3.Slerp(blade,V(.46f*s,.18f,-.86f).normalized,nightReach*.84f);
        }
        if(active&&releaseNight>0){
            CutAxis(cutNight,s,slash,out var g,out var axis);
            if(cutNight.low)g.y+=.088f;
            if(cutNight.fall){
                g=Vector3.Lerp(g,V(.16f*s,.76f,.24f),nightLoad);
                axis=Vector3.Slerp(axis,V(.21f*s,.92f,.31f).normalized,nightLoad);
            }
            float prepare=nightCoil*(1-nightReach);
            // Wrist leads on the lift and trails the blade after contact.
            float follow=nightRecoil*(1-nightLoad);
            g+=V(s*.041f,-.055f,-.062f)*follow;
            axis=Vector3.Slerp(axis,V(-s*.71f,cutNight.low?.035f:-.21f,.63f).normalized,.31f*follow);
            if(nightCombo==0){
                g+=V(.065f*s,.19f,-.07f)*prepare;
                axis=Vector3.Slerp(axis,V(.26f*s,.9f,-.34f).normalized,prepare*.76f);
            }
            if(nightCombo==1){
                g+=V(.12f*s,cutNight.low?-.05f:.072f,-.13f)*prepare;
                axis=Vector3.Slerp(axis,V(s*.85f,.19f,-.52f).normalized,.66f*prepare);
            }
            if(nightCombo==3&&cutNight.ray){
                g+=V(.09f*s,.115f,-.166f)*prepare+V(.05f*s,.064f,-.133f)*nightRecoil;
            }
            if(nightCombo==4){
                g+=V(-.155f*s,nightIndex==9?.19f:-.103f,-.126f)*prepare;
                axis=Vector3.Slerp(axis,V(s*.52f,.33f,-.79f).normalized,prepare*.7f);
            }
            if(nightCombo==2){
                g+=V(.054f*s,.063f,-.079f)*nightTwist;
                axis=Vector3.Slerp(axis,V(.69f*s,nightIndex%2==0?.32f:.67f,-.45f).normalized,.63f*prepare);
            }
            if(nightCombo==0&&nightIndex==2)g.x+=.118f*s*nightLoad;
            if(nightCombo==4&&nightIndex==7)g.z-=.16f*nightLoad;
            rest=Vector3.Lerp(rest,g,windUp*releaseNight);
            blade=Vector3.Slerp(blade,axis,windUp*releaseNight);
            if(cutNight.side==0&&cutNight.pitch>60){
                blade=(blade+X*(s*(.36f*nightLoad-.145f*nightReach))).normalized;
            }
        }
        if(nightTime>28&&active){
            float repel=Sin(PI*nightParried);
            rest+=V(.071f*s,.081f,-.106f)*repel;
            blade=Vector3.Slerp(blade,V(.72f*s,.64f,.27f).normalized,.46f*repel);
        }
        // Bring both hands to the same hilt, pause, then carry the steel with the torso.
        float gather=Ease((t-6.38f)/2.48f),turnIn=Ease((t-8.62f)/2.54f);
        float inhale=Ease((t-11.2f)/1.63f)*(1-Ease((t-13.14f)/.29f));
        float strike=Ease((t-13.12f)/.34f);
        if(i==0){
            var hilt=Vector3.Lerp(V(.276f,.255f,.422f),V(.055f,.325f,.435f),gather);
            hilt=Vector3.Lerp(hilt,V(.086f,.178f+.034f*inhale,.545f+.045f*inhale),turnIn);
            var point=Vector3.Slerp(V(.17f,-.91f,.38f).normalized,V(.93f,.36f,.14f).normalized,gather);
            point=Vector3.Slerp(point,V(.235f,-.113f,-.966f).normalized,turnIn);
            var fixedGrip=rig.InverseTransformPoint(body.TransformPoint(V(.012f,.128f,.307f)));
            var fixedAxis=rig.InverseTransformDirection(body.TransformDirection(V(.235f,-.113f,-.966f))).normalized;
            sword.localPosition=Vector3.Lerp(hip+hilt,fixedGrip,strike);
            sword.localRotation=Quaternion.FromToRotation(Y,Vector3.Slerp(point,fixedAxis,strike));
            float length=1-.775f*Ease((t-7.48f)/2.45f);
            edge.localScale=V(1,length,1);edge.localPosition=Y*(.145f*(1-length));
        }
        var onGrip=sword.localPosition-sword.localRotation*Y*(i==0?.142f:0);
        float reach=Ease((t-6.96f)/2.61f);
        if(i==0)onGrip=Vector3.Lerp(hip+V(-.251f,-.014f,.295f),onGrip,reach);
        float release=Ease((t-15.66f-i*.42f)/1.94f);
        fist=Vector3.Lerp(onGrip,hip+rest,release);
        fist+=V(s*.066f,.055f,.059f)*Sin(PI*release);
        if(t>28&&poseBlend<1&&previousWrist[i].sqrMagnitude>.01f){
            fist=Vector3.Lerp(previousWrist[i],fist,poseBlend);
            blade=Vector3.Slerp(previousAxis[i],blade,poseBlend);
        }
        twins[i].localPosition=fist;
        twins[i].localRotation=Quaternion.FromToRotation(Y,blade);
        fingerPose[i].SetFloat(ReleaseHand,OpenPalm(i));
        palms[i].SetPropertyBlock(fingerPose[i]);
    }

    const int Locks=25,HairRows=16;
    Mesh mane;
    Transform hairRoot,streamer;
    readonly Vector3[] points=new Vector3[Locks*HairRows*3];
    readonly Color[] pigment=new Color[Locks*HairRows*3];
    readonly Mesh[] crownMesh=new Mesh[5];
    readonly Color[][] original=new Color[5][],dyed=new Color[5][];
    float lastDye=-1;
    readonly Vector3[] braidLocal=new Vector3[10];
    float turnMemory,turnRate,oldSpin;
    bool turning;
    void PrepareHair(){
        streamer=Joint(rig,"Fita ao vento");
        Ribbon(streamer,-1);Ribbon(streamer,1);
        hairRoot=Joint(head,"Cascata");
        mane=new Mesh{name="Mechas soltas"};mane.MarkDynamic();
        var faces=new int[Locks*(HairRows-1)*12];int n=0;
        for(int i=0;i<Locks;i++)for(int j=0;j<HairRows-1;j++)for(int k=0;k<2;k++){
            int v=(i*HairRows+j)*3+k;
            faces[n++]=v;faces[n++]=v+1;faces[n++]=v+3;
            faces[n++]=v+3;faces[n++]=v+1;faces[n++]=v+4;
        }
        mane.vertices=points;mane.triangles=faces;
        hairRoot.gameObject.AddComponent<MeshFilter>().sharedMesh=mane;
        hairRoot.gameObject.AddComponent<MeshRenderer>().sharedMaterial=silk;
        var layers=new[]{backHair,fringe,looseLocks,templeLocks,flyaways};
        for(int i=0;i<layers.Length;i++){
            crownMesh[i]=layers[i].GetComponent<MeshFilter>().mesh;
            original[i]=crownMesh[i].colors;dyed[i]=new Color[original[i].Length];
        }
    }
    void DyeHair(float f){
        if(lastDye==f)return;lastDye=f;
        for(int i=0;i<crownMesh.Length;i++){
            for(int j=0;j<original[i].Length;j++){
                Color c=original[i][j];
                dyed[i][j]=Color.Lerp(c,new Color(.055f+.38f*c.r,.001f+.003f*c.g,.004f+.006f*c.b,c.a),f);
            }
            crownMesh[i].colors=dyed[i];
        }
    }
    void FlowHair(float t){
        float flown=Clamp01((nightTime-15.94f)/3.25f);
        streamer.gameObject.SetActive(flown>0&&flown<1);
        if(flown>0&&flown<1){
            streamer.position=braid[9].position+rig.right*(flown*3.3f)+Y*(Sin(PI*flown)*.48f-flown*.76f);
            streamer.localRotation=Quaternion.Euler(23,flown*490,64+flown*359);
        }
        float open=Ease((nightTime-16)/2.35f);
        // The root responds first. More distant sections retain angular momentum through a turn.
        float h=Min(.04f,Time.unscaledDeltaTime)*nightScale*.5f;
        float yaw=rig.eulerAngles.y;
        float angular=turning&&h>.0001f?Clamp(DeltaAngle(oldSpin,yaw)/(.002f+2*h),-950,950):0;
        oldSpin=yaw;turning=true;
        turnMemory=SmoothDamp(turnMemory,-angular*.00046f,ref turnRate,.096f,8,h*2);
        hairLag[0]=new Vector2(Clamp(turnMemory-headTurnSpeed*.0012f+.22f*nightStep*nightTwist+.13f*nightStep*nightDrive,-.53f,.53f),
            .26f*drive+.31f*nightReach-.12f*nightLand+.2f*Clamp01(lastHeight));
        for(int n=0;n<2;n++)for(int j=1;j<HairRows;j++){
            float freq=47-j*.93f;
            hairSpeed[j]+=h*((hairLag[j-1]-hairLag[j])*(freq*freq)-hairSpeed[j]*(freq*1.37f));
            hairLag[j]=Vector2.ClampMagnitude(hairLag[j]+hairSpeed[j]*h,.73f);
        }
        bool loose=open>.001f;
        braid[0].gameObject.SetActive(!loose);hairRoot.gameObject.SetActive(loose);
        if(!loose)return;
        DyeHair(Ease((nightTime-18.5f)/1.54f));
        float floatUp=Ease((nightTime-17)/4)*(1-Ease((nightTime-23)/4));
        float gust=Clamp(drive*.33f+Abs(headTurnSpeed)*.00052f+.4f*floatUp+lastHeight*.14f,0,.79f);
        if(open<1)for(int j=0;j<10;j++)braidLocal[j]=head.InverseTransformPoint(braid[j].position);
        for(int i=0;i<Locks;i++){
            float x=(i%13-6)/6f,depth=i/13f;
            float len=1.16f-.21f*x*x+.119f*Sin(i*45)+.065f*depth;
            for(int j=0;j<HairRows;j++){
                float u=j/(HairRows-1f);
                float curl=Sin(3.3f*t-4*u+i*.87f);
                float drift=Clamp(hairLag[j].x+Sin(t*2-3*u)*.12f+.055f*curl,-.49f,.49f);
                Vector3 basePoint=V(x*(.179f+.32f*u)+u*u*(drift-.18f*gust-.24f+.12f*nightStep*nightCoil),.17f-u*len*(1-.56f*gust)+.08f*curl*u*u,-.198f+.087f*x*x-.076f*depth-.156f*Sin(PI*u*.78f)-u*(gust+.069f*curl));
                basePoint+=V(0,.36f,-.43f)*(u*u*hairLag[j].y);
                float spread=Ease((open-.26f*u)/.74f);
                int knot=Min(8,FloorToInt(u*9));
                float wave=Sin(4.3f*t-5*u+.52f*i+.83f*depth);
                basePoint+=V(.089f*wave-.24f*nightLand*x,.081f*wave+.09f*Abs(turnMemory),-.042f*wave)*(u*u);
                // Give the lower layer more weight than the fine strands at the crown.
                basePoint.y-=depth*u*(.062f+.14f*gust);
                basePoint.z+=.092f*depth*u*gust;
                var center=spread>=1?basePoint:Vector3.Lerp(Vector3.Lerp(braidLocal[knot],braidLocal[knot+1],u*9-knot),basePoint,spread);
                float width=Lerp(.018f,.045f+.012f*depth,spread)*(1-Pow(u,3)*.98f);
                float dye=Ease((nightTime-18.6f-u*3.7f)/1.42f);
                float ridge=Max(0,1-Abs(u-.29f-.077f*x-.038f*wave)*12);
                float roll=.46f*x+u*(.3f*wave+turnMemory);
                var across=V(Cos(roll),.08f*wave,Sin(roll));
                float red=.24f+.068f*Sin(7*i)+.093f*ridge+.045f*Abs(x);
                for(int k=0;k<3;k++){
                    int v=(i*HairRows+j)*3+k;
                    points[v]=center+across*((k-1)*width)-Z*(k==1?.017f:0);
                    pigment[v]=Color.Lerp(new Color(.86f,.72f,.62f),new Color(red,.002f+.008f*ridge,.006f+.016f*ridge),dye)*(k==1?1.16f:.59f);
                    pigment[v].a=1;
                }
            }
        }
        mane.vertices=points;mane.colors=pigment;mane.RecalculateNormals();mane.RecalculateBounds();
    }
}
}