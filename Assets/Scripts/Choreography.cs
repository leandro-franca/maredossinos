using UnityEngine;
using static UnityEngine.Mathf;

namespace MareDosSinos {
internal sealed partial class Duelist {
    static readonly int HeadShade=Shader.PropertyToID("_HeadShade"),WristShade=Shader.PropertyToID("_WristShade");
    const int C=46,R=26;
    // Only the wind and body response vary per frame. Sample the cut once, per column.
    readonly struct CapeColumn {
        public readonly float x,torn,slit,notch,split,hang,corner;
        public CapeColumn(int i){
            x=2f*i/C-1;
            torn=.24f*Sin(i*1.16f)+.16f*Sin(i*4.27f)-.28f*Cos(i*.61f);
            slit=i==6||i==7||i==20||i==35||i==43?.117f:0;
            notch=.088f*(Max(0,1-Abs(x+.39f)*14)+.74f*Max(0,1-Abs(x-.27f)*23))+.023f*Sin(i*1.713f);
            split=.117f*Max(0,1-Abs(x+.64f)*10);
            hang=.063f*(.6f+.4f*Cos(4*x));
            corner=Ease((x+.21f)/1.12f);
        }
    }
    static CapeColumn[] PrepareCapeColumns(){
        var result=new CapeColumn[C+1];
        for(int i=0;i<=C;i++)result[i]=new CapeColumn(i);
        return result;
    }
    static readonly CapeColumn[] columns=PrepareCapeColumns();
    Vector3 previous,move;
    float weightShift,braking,phase,drive,guardBlend,drag,sway;
    float pivotLag,pivotSpeed,priorYaw,rushBlend;
    float airTuck,landingTilt,settledYaw,restBreath;
    Vector3 lastBlade,lastGrip;
    bool recovering;
    readonly float[] heelRoll=new float[2];
    bool placed;
    readonly bool[] planted=new bool[2];
    readonly Vector3[] contact=new Vector3[2];
    float landing,lastHeight;
    float clothLift,hemVelocity,twist,twistVelocity,pendant,pendantVelocity;
    // Hold the supporting foot in world space, with limited reach during fast turns.
    Vector3 Support(int i,Vector3 ankle,float support){
        if(support<.01f){planted[i]=false;return ankle;}
        if(!planted[i]){
            planted[i]=true;contact[i]=rig.TransformPoint(ankle);
        }
        Vector3 delta=rig.InverseTransformPoint(contact[i])-ankle;
        delta.y=0;
        return ankle+Vector3.ClampMagnitude(delta,.135f)*support;
    }
    void Cloak(){
        var fabric=New(body,"Capa e selo solar").node;
        cloak=new Mesh{name="Capa vermelha"};cloak.MarkDynamic();
        cloth=new Vector3[(C+1)*(R+1)];
        var uv=new Vector2[cloth.Length];var colors=new Color[cloth.Length];var indices=new int[R*C*6];
        for(int j=0;j<=R;j++)for(int i=0;i<=C;i++){
            int k=i+j*(C+1);
            uv[k]=new Vector2((float)i/C,(float)j/R);
            float along=(float)j/R,across=(float)i/C;
            float hem=InverseLerp(.68f,1,along);
            float fold=Sin(11*across+along*2);
            colors[k]=Color.Lerp(Meadow.Tint("C04730").linear,Meadow.Tint("75221D").linear,
                .54f*along+.36f*hem+.14f*fold);
            if(j==R||i==C)continue;
            int a=6*(j*C+i);
            indices[a]=k;indices[a+1]=k+1;indices[a+2]=k+C+1;
            indices[a+3]=k+1;indices[a+4]=k+C+2;indices[a+5]=k+C+1;
        }
        cloak.vertices=cloth;cloak.colors=colors;cloak.uv=uv;cloak.triangles=indices;
        cloak.bounds=new Bounds(V(-.28f,.13f,-.45f),V(3.6f,2.7f,2.6f));
        fabric.gameObject.AddComponent<MeshFilter>().sharedMesh=cloak;
        var material=new Material(silk);material.SetFloat("_Cape",1);
        fabric.gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;
    }
    // Four damped sections transmit turning and landing impulses towards the hem.
    readonly Vector3[] response=new Vector3[5],velocity=new Vector3[5];
    // A damped wave travels down the braid. Bound the accumulated angles
    // so a sudden lock-on reversal cannot whip the tip through the face.
    readonly Vector2[] plait=new Vector2[10],plaitRate=new Vector2[10];
    float previousHeadYaw,headTurnSpeed;
    bool headTracked;
    void SwayBraid(float h){
        Vector2 driveAtRoot=new Vector2(Clamp(response[0].x,-1,1),Clamp(response[0].y,-1,1));
        for(int j=0;j<plait.Length;j++){
            float rate=44-j*1.55f;
            plaitRate[j]+=h*((driveAtRoot-plait[j])*(rate*rate)-1.62f*rate*plaitRate[j]);
            plait[j]+=h*plaitRate[j];
            driveAtRoot=Vector2.ClampMagnitude(plait[j],1);
        }
    }
    void Fabric(float t,float turn,float force,float dt,float snap,float landingPulse){
        response[0]=V(Clamp(twistVelocity*.00185f,-1,1)+weightShift*.39f,
            Clamp(1.32f*landingPulse+snap*.87f+braking*.36f,-1,1),drive+force*.33f);
        if(master){
            Vector3 facing=head.forward;
            float yaw=Atan2(facing.x,facing.z)*Rad2Deg;
            float delta=DeltaAngle(previousHeadYaw,yaw);
            float speed=headTracked&&dt>.0001f&&Abs(delta)<55?Clamp(delta/dt,-410,410):0;
            headTurnSpeed=Lerp(headTurnSpeed,speed,1-Exp(-19*dt));
            previousHeadYaw=yaw;headTracked=true;
            response[0].x=Clamp(response[0].x-headTurnSpeed*.0017f,-1,1);
        }
        int steps=Max(1,CeilToInt(dt*120));
        float h=dt/steps;
        for(int j=0;j<steps;j++){
            if(master)SwayBraid(h);
            for(int k=1;k<5;k++){
                float omega=35-3*k;
                velocity[k]+=h*((response[k-1]-response[k])*(omega*omega)-velocity[k]*(1.39f*omega));
                response[k]+=h*velocity[k];
            }
        }
        if(master){
            for(int k=0;k<2;k++){
                float wave=Sin(t*5.3f-k*.83f)+.32f*Sin(t*8.2f+k);
                tie[k].localRotation=Quaternion.Euler(13*wave+14*response[4].y+Clamp(plaitRate[9].y*1.7f,-12,12),19*plait[9].x+11*(plait[9].x-plait[6].x)+Clamp(plaitRate[9].x,-10,10),10*wave+9*drive+11*plait[9].y);
            }
            for(int j=0;j<braid.Length;j++){
                float wave=Sin(t*3-j*.45f)+.33f*Sin(t*4.8f-.7f*j);
                float lag=Clamp(twistVelocity*.002f,-.94f,.94f)+.57f*response[1+j/3].x;
                Vector2 waveBend=plait[j]-plait[0];
                var motion=response[1+j/3];
                float distal=j/9f;
                motion.x+=waveBend.x*(.42f+.74f*distal);
                motion.y+=distal*(.31f*plait[j].y-.27f*drive);
                motion.y+=waveBend.y*.81f;
                braid[j].localRotation=Quaternion.Euler(j==0?17+drive*9+force*7:wave*1.96f+hemVelocity*.082f+motion.y*1.44f,motion.x*2.4f,j==0?-85+turn*.129f+sway*25+wave*3:1.18f+3.52f*distal*distal+wave*1.95f+lag+motion.x*.78f);
            }
            return;
        }
        for(int j=0;j<=R;j++){
            float u=(float)j/R;
            int band=Min(3,(int)(u*4));
            var ripple=Vector3.Lerp(response[band],response[band+1],u*4-band)*u*u;
            float edge=u*u,arc=Sin(PI*u),spread=.283f+.151f*u+.041f*arc;
            float tail=Max(0,u-.79f),slit=Ease((u-.83f)/.17f);
            float notch=Ease((u-.72f)/.28f),split=Ease((u-.68f)/.32f);
            float foldPhase=u*2+.44f*Sin(t*3.2f-u*4),curlPhase=t*6.2f-8*u+.83f*Sin(t*2.1f);
            for(int i=0;i<=C;i++){
                ref readonly var col=ref columns[i];
                float x=col.x,flutter=Sin(5*t-6*u+x*3);
                float torn=tail*col.torn+slit*col.slit;
                float cut=notch*col.notch+split*col.split;
                float hang=col.hang*edge*(1-drive)*1.47f,corner=col.corner*edge;
                float fold=Sin(11*x+foldPhase)*arc;
                // Long folds trail the shoulders, the worn outside corners react last.
                float curl=Sin(curlPhase+3*x)*edge*Abs(x);
                float pullBack=.019f*fold*(1-drive*.4f)+.026f*curl;
                float billow=Sin(3.2f*t-5.1f*u+.75f*x)+.42f*Sin(4.1f*t-7*u+4*x);
                cloth[i+j*(C+1)]=V(x*spread+edge*(-.43f+sway+.052f*flutter+.0024f*turn)+.017f*curl-.076f*u+ripple.x*.126f+.054f*cut,
                    .468f+cut-hang+.062f*corner+.036f*curl-u*(.629f-.166f*drive-.066f*force)+edge*(.006f*hemVelocity+.092f*x*x+.043f*billow+.017f*flutter+torn*.52f)+arc*(.041f-.066f*x)+ripple.y*.119f+ripple.x*x*.084f,
                    -.161f-pullBack-.317f*u+.37f*cut-.097f*u*drive-.069f*ripple.z+(.18f-.075f*u)*x*x+(.012f+.021f*u)*Sin(x*9+u*3+billow*.57f)+.012f*u*Sin(19*x-6*u+flutter)+edge*(.037f*flutter-.041f*billow)-force*u*.147f);
            }
        }
        cloak.SetVertices(cloth,0,cloth.Length,UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
        cloak.RecalculateNormals();
    }
    static Vector3 Hinge(Vector3 a,Vector3 b,Vector3 bend,float length){
        Vector3 v=b-a;
        return (a+b)*.5f+Vector3.ProjectOnPlane(bend,v).normalized*Sqrt(Max(.001f,length*length-.25f*v.sqrMagnitude));
    }
    static float Ease(float t)=>SmoothStep(0,1,Clamp01(t));
    public void Reset(){
        System.Array.Clear(plait,0,plait.Length);System.Array.Clear(plaitRate,0,plaitRate.Length);
        System.Array.Clear(response,0,5);System.Array.Clear(velocity,0,5);
        headTracked=false;impactFocus=previousHeadYaw=headTurnSpeed=tuftAngle=tuftSpeed=0;hasGrip[0]=hasGrip[1]=false;recovering=false;settledYaw=restBreath=airTuck=landingTilt=heelRoll[0]=heelRoll[1]=pivotLag=pivotSpeed=rushBlend=focusBlend=flinch=glance=0;clothLift=hemVelocity=twist=twistVelocity=pendant=pendantVelocity=0;placed=false;planted[0]=planted[1]=false;tension=cuffWind=formerJump=hemRate=hemLag=landing=lastHeight=0;trailing=drag=sway=0;guardBlend=weightShift=braking=drive=phase=0;move=Vector3.zero;}
    public void Pose(float jump,float duck,float fall,int type,float time,float elapsed,float until,float recovery,
        bool attack,bool guarding,float parryAge,float bounceAge,float bruiseAge,bool broken,float sip){
        float dt=Min(.05f,Time.unscaledDeltaTime)*MotionSpeed;
        float yawNow=root.eulerAngles.y;
        float yawStep=placed?DeltaAngle(priorYaw,yawNow):0;priorYaw=yawNow;
        pivotLag=SmoothDamp(pivotLag,Clamp(yawStep/Max(.001f,dt)*.036f,-13,13),ref pivotSpeed,.083f,310,dt);
        Vector3 v=placed?root.position-previous:Vector3.zero;
        previous=root.position;placed=true;
        float speed=v.magnitude/Max(.001f,dt);
        if(speed>58)v=Vector3.zero;
        float burstPose=master&&!attack&&speed>13&&speed<=58?1:0;
        rushBlend=MoveTowards(rushBlend,burstPose,dt*(burstPose>0?20:8));
        v=Vector3.ClampMagnitude(v,dt*9.2f);
        var oldSpeed=move.z;
        move=Vector3.Lerp(move,root.InverseTransformDirection(v)/Max(dt,.001f),1-Exp(-18*dt));
        drive=Lerp(drive,Clamp01(move.magnitude/3.4f),1-Exp(-17*dt));
        drag=Lerp(drag,Clamp(-move.x*.053f,-.32f,.32f),1-Exp(-6*dt));
        sway=Lerp(sway,drag,1-Exp(-5*dt));
        float run=Ease((move.magnitude-4.35f)/2.42f);
        braking=Lerp(braking,Clamp((oldSpeed-move.z)/Max(dt,.001f)*.019f,-1,1),1-Exp(-10*dt));
        weightShift=Lerp(weightShift,Clamp(move.x*.25f,-1,1),1-Exp(-7*dt));
        phase=Repeat(phase+v.magnitude*Lerp(3.64f,2.35f,run),2*PI);
        float side=type==1?-1:1;
        float prep=attack?Ease(elapsed/Max(.01f,elapsed+until-.146f)):0;
        float release=attack?Ease((.146f-until)/.146f):0;
        float follow=attack?Ease(-until/.113f):0;
        float recover=attack?Ease((recovery+until)/Max(.046f,recovery-.077f)):0;
        bool bell=type==3&&attack;
        if(bell)recover=Ease((recovery+until)/.63f);
        bool draw=master&&type==4&&attack;
        float tuck=draw?Ease(elapsed/.23f)*(1-Ease((.16f-until)/.16f)):0;
        if(draw){
            prep=Ease(elapsed/.23f);release=Ease((.16f-until)/.16f);
            recover=Ease((recovery+until)/.44f);
        }
        bool sweep=master&&type==5&&attack;
        bool quake=master&&type==6&&attack;
        if(sweep||quake){
            prep=Ease(elapsed/(sweep?.33f:.24f));
            release=Ease(1-until/(sweep?.21f:.235f));
            recover=Ease((recovery+until)/(sweep?.38f:.48f));
        }
        float weight=prep*recover;
        bool refined=Edition.Level>=16;
        // Preserve exact endpoints at impact. The hips lead while the wrists lag.
        float gather=refined?Sin(PI*prep)*recover:0;
        float driveCut=refined?Sin(PI*release)*recover:0;
        float settleCut=refined?Sin(PI*follow)*recover:0;
        float returnArc=refined?Sin(PI*recover)*follow:0;
        float kneel=bell?weight*follow:0;
        float parry=parryAge<0?0:1-Ease(parryAge/.208f);
        float bounce=bounceAge<0?0:Ease(bounceAge/.046f)*(1-Ease(bounceAge/.26f));
        float pain=broken?1:bruiseAge<0?0:Ease(bruiseAge/.04f)*(1-Ease(bruiseAge/.225f));
        float snap=parryAge>=0?Sin(PI*Clamp01(parryAge/.201f)):0;
        float defend=guarding?1:0;
        guardBlend=MoveTowards(guardBlend,defend,dt*(guarding?28:9));
        float block=attack?0:Max(guardBlend,parry);
        float breath=.79f*Sin(time*(master?2.19f:2.66f)+(master?1:0))+.21f*Sin(time*4.1f+.87f);
        float stride=Sin(phase);
        // The pelvis moves onto the planted leg before the shoulders follow.
        float floatStep=Sin(phase-.38f)*drive*(1-duck)*(1-weight)*(1-block);
        float guardShock=parryAge>=0?Sin(PI*Clamp01(parryAge/.162f))*Exp(-5*parryAge):0;
        float soften=Max(0,1-pain-bounce-sip);
        float push=weight*(release*.24f-.067f-.071f*follow)*(1-bounce);
        float turn=side*weight*(38-61*release-24*follow)*(1-bounce)+side*bounce*24;
        if(draw)turn=weight*(-36+release*64+follow*18);
        if(sweep)turn=weight*(81-91*release-65*follow);
        if(quake)turn=weight*(18-33*release);
        if(!sweep&&!draw&&!quake){
            turn+=side*(6*gather-9*driveCut-5*settleCut+4*returnArc)*(1-bounce);
        }
        float crouch=sweep?.28f*weight:quake?.20f*weight*Max(release,1-Clamp01(jump*3)):0;
        float height=(master?.94f:.861f)-crouch-.14f*tuck-.16f*kneel+jump+.012f*breath-.039f*drive*Abs(stride)-.259f*duck-.123f*pain-.061f*weight;
        if(lastHeight>.001f&&jump<=.001f)landing=1;
        lastHeight=jump;
        landing=Max(0,landing-dt*4.9f);
        float settle=Sin(PI*landing)*landing;
        height-=.076f*settle;
        float airborne=Clamp01(jump*1.12f);
        airTuck=Lerp(airTuck,airborne,1-Exp(-22*dt));
        landingTilt=Lerp(landingTilt,settle,1-Exp(-19*dt));
        float compression=Max(0,Sin(phase*2-.5f))*drive;
        height-=compression*.019f*(1-airborne);
        // Load the rear foot before the cut, settle into the lead leg on contact.
        float grounded=(1-airborne)*(1-duck)*(1-Ease(fall));
        float transfer=grounded*weight*(1-bounce);
        float load=transfer*(1-release);
        float commit=transfer*release;
        height-=grounded*(.032f*gather+.021f*driveCut+.024f*settleCut);
        height-=.026f*load+.018f*commit+.016f*snap;
        float gait=grounded*(1-weight)*(1-pain)*(1-block)*(1-sip);
        float supportSide=-Cos(phase)*drive*gait;
        height-=gait*.038f*Abs(braking);
        // Pelvis initiates the stride. The shoulder girdle settles a little later.
        restBreath=Lerp(restBreath,breath,1-Exp(-6.4f*dt));
        settledYaw=Lerp(settledYaw,turn,1-Exp(-17*dt));
        float followThrough=Clamp(settledYaw-turn,-23,23)*grounded;
        var hip=V(.037f*supportSide+.031f*stride*drive-.056f*snap+.033f*(commit-load),
            height,push+.031f*braking*gait-.064f*block-.076f*bounce-.031f*load+.037f*commit);
        float settleTurn=Clamp(pivotLag*.077f,-1,1);
        hip+=gait*V(-.029f*settleTurn+.012f*breath,-.113f*rushBlend-.013f*Abs(settleTurn),.072f*rushBlend);
        float sink=Ease(fall);
        rig.localRotation=Quaternion.identity;
        hip.y-=sink*.46f;
        hip+=gait*V(.012f*restBreath-.016f*weightShift,-.008f*Abs(supportSide),.015f*stride*drive);
        hip+=V(-.029f*side*settleCut,-.011f*settleCut,.013f*driveCut)*grounded;
        var evadeAxis=Vector3.ClampMagnitude(V(move.x,0,move.z)/6,1)*duck;
        hip+=grounded*soften*V((master?.014f:.024f)*floatStep,
            .011f*Cos(phase*2-.68f)*drive-.024f*guardShock,.014f*braking-.032f*guardShock);
        hip+=V(evadeAxis.x*.11f,0,evadeAxis.z*.116f);
        
        float lean=(master?12:19)+breath*1.1f+16*kneel+run*12+drive*8+30*duck+weight*(release*22-7)-16*bounce-(broken?-28:14)*pain+snap*9;
        lean+=sink*49+settle*7+2.7f*load+3.1f*commit-2.5f*bounce;
        if(sweep)lean=5+weight*29;
        if(quake)lean=5+weight*(-13+54*release);
        lean+=grounded*(-3.5f*gather+4*driveCut+5*settleCut-2*returnArc);
        float readyPose=grounded*(1-block)*(1-weight)*(1-pain)*(1-bounce)*(1-sip)*(1-sink);
        hip.y-=(master?.009f:.029f)*readyPose*(1-drive);
        lean+=gait*(braking*5+run*2.1f*Sin(phase*2-.55f));
        lean+=landingTilt*5.5f+airTuck*(master?-3:4.7f);
        lean+=gait*(17*rushBlend+2.7f*drive*Cos(phase*2)) + readyPose*(master?5:7);
        float shoulderLead=(master?0:-11*airTuck)-evadeAxis.x*21+side*(4.8f*gather-4.3f*returnArc)-pivotLag*.54f*(1-weight);
        shoulderLead+=.24f*followThrough+.98f*restBreath*readyPose;
        shoulderLead+=grounded*((master?-3.6f:-5.1f)*floatStep+6.3f*guardShock);
        lean+=grounded*(master?.82f:1.54f)*breath*readyPose;
        // The long descending cut loads the back leg. Sweep turns through the hips.
        if(bell)lean+=-7*gather+8*settleCut;
        if(sweep)shoulderLead+=-7*driveCut+9*settleCut;
        if(draw)lean+=4.6f*gather-3.8f*returnArc;
        if(quake)lean+=7*settle-4*driveCut;
        var bend=Quaternion.Euler(lean,turn+shoulderLead+(master?-16:-11)+readyPose*(master?-40:1)+stride*drive*9,side*(weight*7+gather*2.7f-settleCut*3.2f)-pain*11+sway*19-evadeAxis.x*17-gait*weightShift*6-2.5f*supportSide+2.4f*stride*drive*grounded);
        // Independent response times keep the tips moving through a change of direction.
        float liftGoal=weight+.68f*rushBlend+.24f*Abs(settleTurn)+duck*.45f+.43f*airborne+.64f*settle+.26f*snap;
        if(nightPose)liftGoal+=.32f*nightDrive+.24f*nightTwist+.18f*nightLand;
        clothLift=SmoothDamp(clothLift,liftGoal,ref hemVelocity,.135f,20,dt);
        twist=SmoothDamp(twist,turn-.83f*pivotLag,ref twistVelocity,.156f,900,dt);
        pendant=SmoothDamp(pendant,turn*.32f-1.2f*pivotLag-12*stride*drive-10*snap,ref pendantVelocity,.104f,400,dt);
        var gaze=Quaternion.Euler(-lean*.69f+gather*3.1f+settleCut*2.4f-returnArc*1.8f+readyPose*(master?7:1)+4*settle+3*snap+pain*6,-turn*.68f+(master?31:14)+2*breath+3*settleTurn,-side*weight*4);
        if(nightPose)NightBody(ref hip,ref bend,ref gaze);
        coat.localPosition=hip;
        Torso(hip,bend,gaze);
        if(flask){
            flask.localPosition=hip+V(.018f,.043f,-.003f);
            flask.localRotation=Quaternion.Euler(-6-Abs(stride)*drive*15-airborne*14-8*settle,
                -12+pendant+4*breath,5*stride*drive-.35f*pendant+4*breath+sway*31);
        }
        if(master)Unwrap();
        HairMotion(time,Lerp(turn,twist,.56f),airborne,pain,weight,snap);
        coat.localRotation=Quaternion.Euler(0,twist*.16f+breath*1.6f,0);
        shadow.localPosition=Y*.011f;
        Fabric(time,twist,clothLift,dt,snap,settle);
        var rest=master?V(-.84f,-.647f+.022f*breath,.116f):V(.356f,.52f+.024f*breath,1);
        Vector3 handPos=hip+V(master?.025f:.169f,.134f+.014f*breath,master?.452f:.376f);
        handPos+=readyPose*(master?V(-.346f,-.116f,-.175f):V(.16f,-.167f,.102f));
        handPos+=gait*drive*V(-.026f*Cos(phase),.016f*Sin(2*phase-.46f),-.025f*Sin(phase));
        handPos+=readyPose*V(.009f*breath,-.018f*Abs(settleTurn),.013f*breath);
        if(master){
            handPos+=gait*rushBlend*V(-.13f,-.102f,-.156f);
            rest=Vector3.Slerp(rest,V(-.5f,-.34f,-.8f),gait*rushBlend);
        }
        if(!master){
            // Keep the rear hand above the leading knee, even in the low part of a sidestep.
            float across=Abs(evadeAxis.x);
            handPos+=V(.046f*evadeAxis.x+.092f*duck,.174f*duck+.036f*across+.29f*duck*(1-duck),.212f*duck+.024f*across+.086f*duck*(1-duck));

            rest=Vector3.Slerp(rest,V(-.49f*evadeAxis.x+.14f,.59f,1),duck);
        }
        Vector3 guardHand=handPos;
        Vector3 start=type==2?V(.025f,1,-.6f):V(side*.86f,.66f,-.27f);
        Vector3 end=type==2?V(.07f,-.74f,.74f):V(-side,-.34f,.38f);
        if(bell){start=V(-.38f,.91f,-.37f);end=V(-.21f,-.92f,.55f);}
        Vector3 path=Vector3.Slerp(start,V(0,.049f,1),release);
        path=Vector3.Slerp(path,end,follow);
        var wrist=Vector3.Lerp(type==2?V(.056f,.69f,.203f):V(.37f*side,.45f,.121f),V(0,.294f,.538f),release);
        wrist=Vector3.Lerp(wrist,V(type==2?0:-side*.36f,.138f,.319f),follow);
        if(bell){
            wrist=Vector3.Lerp(V(.19f,.8f,.14f),V(.02f,.32f,.55f),release);
            wrist=Vector3.Lerp(wrist,V(-.13f,.09f,.48f),follow);
        }
        if(refined){
            float heavy=bell||type==2?1:0;
            wrist+=V(side*(.069f*driveCut-.044f*settleCut),.063f*driveCut-.066f*returnArc,.056f*settleCut-.031f*gather);
            path=Quaternion.AngleAxis(side*driveCut*(9-7*heavy),Y)*path;
            path=Quaternion.AngleAxis(heavy*(-12*driveCut+8*settleCut),X)*path;
        }
        handPos=Vector3.Lerp(handPos,hip+wrist,weight);
        Vector3 dir=Vector3.Slerp(rest,path,weight);
        dir=Vector3.Slerp(dir,V(-.88f+snap*.43f,.59f,.19f+snap*.49f),block);
        handPos=Vector3.Lerp(handPos,hip+V(.269f-snap*.254f,.247f+snap*.161f,.5f+snap*.07f),block);
        dir=Vector3.Slerp(dir,V(.74f,-.61f,.4f),sip);
        handPos=Vector3.Lerp(handPos,hip+V(.33f,.14f,.25f),sip);
        float recoil=Max(bounce,pain);
        dir=Vector3.Slerp(dir,V(side,.64f,.13f),recoil*.91f).normalized;
        handPos=Vector3.Lerp(handPos,hip+V(.395f*side,.346f,.215f),recoil);
        if(master){
            var mouth=hip+V(-.254f,.061f,.205f);
            var axis=V(-.14f,-.24f,-1).normalized;
            scabbard.localPosition=mouth;
            scabbard.localRotation=Quaternion.FromToRotation(Y,axis);
            float hidden=draw?Ease((elapsed-.12f)/.11f)*(1-Ease((.16f-until)/.105f)):0;
            edge.localScale=V(1,Max(.001f,1-hidden),1);
            if(draw){
                var drawHand=Vector3.Lerp(mouth-axis*.125f,V(.08f,.26f,.58f)+hip,release);
                drawHand=Vector3.Lerp(drawHand,hip+V(.51f,.31f,.29f),follow);
                var outDir=Vector3.Slerp(axis,V(-1,.08f,0),Clamp01(release*2));
                outDir=Vector3.Slerp(outDir,Z,Clamp01(release*2-1));
                outDir=Vector3.Slerp(outDir,V(1,.24f,.13f),follow);
                handPos=Vector3.Lerp(guardHand,drawHand,weight);
                dir=Vector3.Slerp(Vector3.Slerp(rest,-X,Clamp01(weight*2)),outDir,Clamp01(weight*2-1)).normalized;
            }
        }
        if(sweep||quake){
            Vector3 strike,grasp;
            if(sweep){
                float angle=(107-107*release-103*follow)*Deg2Rad;
                strike=V(Sin(angle),-.073f,Cos(angle)).normalized;
                grasp=V(.51f*Sin(angle),-.19f,.29f+.27f*Cos(angle));
            }else{
                strike=Vector3.Slerp(V(.18f,1,-.55f),Z,Clamp01(release*1.8f));
                strike=Vector3.Slerp(strike,V(.36f,-.52f,.77f),Clamp01((release-.55f)/.45f));
                grasp=Vector3.Lerp(V(.03f,.77f,.14f),V(.13f,-.04f,.32f),release);
            }
            dir=Vector3.Slerp(rest,strike,weight).normalized;
            handPos=Vector3.Lerp(guardHand,hip+grasp,weight);
        }
        if(!master&&attack&&(type==7||type==8)){
            float cut=Ease((.14f-until)/.24f);
            Vector3 high=type==7?V(-.2f,1,-.34f):V(.94f,.22f,-.35f);
            Vector3 low=type==7?V(.12f,-.8f,.68f):V(-.85f,-.46f,.38f);
            Vector3 via=Vector3.Slerp(high,Z,Clamp01(2*cut));
            via=Vector3.Slerp(via,low,Clamp01(2*cut-1));
            dir=Vector3.Slerp(rest,via,weight).normalized;
            var grip=Vector3.Lerp(type==7?V(0,.76f,.23f):V(.44f,.49f,.15f),V(-.19f,.06f,.49f),cut);
            handPos=Vector3.Lerp(handPos,hip+grip,weight);
        }
        if(refined){
            // Accents use zero-ended envelopes so the pose reaches the same hit frame.
            Vector3 flourish;
            if(bell)flourish=V(.052f*gather,.088f*driveCut-.045f*settleCut,-.062f*gather);
            else if(sweep)flourish=V(.039f*driveCut,-.05f*settleCut,.043f*driveCut);
            else if(quake)flourish=V(-.051f*gather,.073f*gather-.021f*settleCut,.069f*driveCut);
            else if(draw)flourish=V(.074f*driveCut,.033f*driveCut,-.062f*returnArc);
            else if(!master&&(type==7||type==8))flourish=V(side*.054f*gather,.047f*driveCut,-.032f*returnArc);
            else flourish=V(side*.055f*gather,-.036f*returnArc,.042f*driveCut);
            if(attack)handPos+=flourish*soften;
            float ring=parryAge<0?0:Sin(51*parryAge)*Exp(-13*parryAge);
            handPos+=V(-.044f*ring,.022f*ring,-.063f*snap);
            float shiver=parryAge<0?0:Sin(108*parryAge)*Exp(-19*parryAge);
            handPos+=V(.023f*guardShock,.009f*shiver,-.032f*guardShock);
            dir=Quaternion.AngleAxis(9*ring+3.7f*shiver,Z)*dir;
            if(draw)handPos+=V(-.031f*driveCut,.034f*driveCut,0);
            if(sweep)handPos+=V(0,.019f*driveCut,.071f*driveCut);
            if(quake)handPos+=V(.053f*gather,.062f*driveCut,.046f*driveCut);
        }
        // Keep a short visual follow-through on interrupted swings. A live guard or strike always wins.
        if(recovering&&!attack&&!guarding&&parry<=0&&bounce<=0&&sip<=0&&!broken&&pain<.02f){
            float u=1-Exp(-39*dt);
            handPos=Vector3.Lerp(lastGrip,handPos,u);
            dir=Vector3.Slerp(lastBlade,dir,u);
            recovering=(handPos-lastGrip).sqrMagnitude>.000004f||Vector3.Dot(lastBlade.normalized,dir.normalized)<.9998f;
        }else recovering=attack||bounce>.04f||pain>.02f;
        lastGrip=handPos;lastBlade=dir;
        sword.localPosition=handPos;
        sword.localRotation=Quaternion.FromToRotation(Y,dir)*Quaternion.AngleAxis(side*27,Y);
        // The loose cuff unwinds after the wrist. The sword axis stays authoritative.
        float windup=draw?weight*(1-release):0;
        float fan=draw?weight*Sin(PI*release):0;
        float clothTarget=windup-1.35f*fan-.52f*weight*follow+.38f*guardShock;
        cuffWind=Lerp(cuffWind,clothTarget,1-Exp(-dt*(draw?23:12)));
        for(int i=0;i<2;i++){
            int sign=i*2-1;
            var shoulder=rig.InverseTransformPoint(body.TransformPoint(V(sign*(master?.181f:.178f),.352f,0)));
            Vector3 fist=handPos-dir*(i==0?.144f:0);
            float free=i==0?sip:0;
            if(i==0)fist=Vector3.Lerp(fist,hip+V(-.064f,.54f,.211f),sip);
            if(master&&i==0&&VeilProgress>0&&VeilProgress<1){
                float pull=Pull;
                var grasp=rig.InverseTransformPoint(head.TransformPoint(V(-.116f-.247f*pull,-.012f-.24f*pull*pull,.211f+.143f*Sin(PI*pull))));
                free=Ease(VeilProgress/.29f)*(1-Ease((VeilProgress-.71f)/.29f));
                fist=Vector3.Lerp(fist,grasp,free);
            }
            if(draw&&i==0)fist=Vector3.Lerp(fist,scabbard.localPosition,weight);
            float brace=Clamp01(block+weight+snap);
            shoulder+=Y*(.008f*restBreath*readyPose+.014f*gather-.012f*settleCut)
                +Z*(.011f*drive*stride*sign+.026f*sign*side*driveCut);
            if(nightPose){
                NightHand(i,hip,ref fist);
                shoulder+=V(.021f*sign*nightCoil,.046f*nightLoad,.054f*nightDrive);
                shoulder+=Vector3.ClampMagnitude(fist-shoulder,.075f)*Ease(((fist-shoulder).magnitude-.58f)/.15f);
            }
            var reach=fist-shoulder;
            float extend=Ease((reach.magnitude-.39f)/.265f);
            shoulder+=reach.normalized*(.041f*extend+.009f*brace)+Y*(.013f*brace+.023f*Clamp01(reach.y*2))-.009f*X*sign*extend;
            var elbow=Hinge(shoulder,fist,V(sign*(.76f+.3f*brace+.19f*returnArc),-1+.29f*gather,-.24f-.17f*load-.21f*settleCut),.327f);
            if(master){
                if(nightPose)elbow+=V(sign*.052f*nightCoil,.061f*nightLoad,-.048f*nightRecoil);
                elbow+=V(.073f*sign,-.048f,-.036f)*readyPose;
                if(draw){
                    elbow+=(i==1?V(.071f,.049f,-.029f):V(-.051f,-.018f,-.044f))*windup;
                    elbow+=V(sign*.038f,.055f,.023f*sign)*fan;
                }
            }
            else if(i==1)elbow+=V(-.044f,.088f,-.058f)*readyPose+V(.087f,.073f,.018f)*duck;
            elbow+=V(sign*.048f,-.031f,-.042f)*guardShock;
            elbow+=V(sign*.011f,-.019f,.018f)*block*(1-snap);
            var axis=sword.localRotation;
            if(i==0&&draw)axis=Quaternion.Slerp(axis,scabbard.localRotation,weight);
            if(nightPose){
                float switchGrip=Ease((nightTime-15.98f-i*.42f)/1.62f);
                axis=Quaternion.Slerp(axis,twins[i].localRotation,switchGrip);
                brace=Clamp01(.18f+.54f*nightLoad+.42f*nightReach+.27f*nightRecoil);
            }
            Grip(i,shoulder,elbow,fist,axis,free,brace);
            var socket=hip+X*(.118f*sign);
            float lift=Max(0,sign*Cos(phase))*drive;
            lift=lift*lift*(3-2*lift);
            var ankle=V(sign*((master?.159f:.216f)+.11f*duck),.081f+lift*(.157f+run*.105f)+jump*(1+.14f*sign),sign*((master?.145f:.315f)+.095f*weight));
            if(quake)ankle=V(sign*.17f,.081f+jump*(1+sign*.09f),sign*.24f);
            else {
                var travel=move.normalized*(stride*sign*drive*(.31f+run*.164f));
                // Keep the left leg on its own side even when circling the target.
                travel.x=sign*Max(-.106f,travel.x*sign);
                ankle+=travel;
                ankle.z-=sign*drive*(master?.062f:.172f)*(1-weight);
            }
            if(!master){
                ankle+=V(sign*.078f,0,sign*.085f)*(1-drive)*readyPose;
                float leading=Clamp01(.5f+sign*(evadeAxis.x+evadeAxis.z)*.5f);
                ankle+=evadeAxis*(.264f*leading-.116f)+Y*(.082f*leading*duck);
            }
            ankle.z-=sink*(sign>0?.13f:.44f);
            if(sign>0)ankle.z+=push*.82f;
            if(!master)ankle.z+=jump*sign*.163f;
            float support=Ease(-sign*Cos(phase)*3.4f)*drive*(1-weight)*(1-duck)*(1-sink);
            if(nightPose)NightFoot(sign,jump,ref ankle,ref support);
            ankle=Support(i,ankle,jump>.001f?0:support);
            if(refined){
                float stepArc=grounded*(1-sink)*(1-drive);
                if(sign>0)ankle+=V(.021f*side*load,.045f*driveCut,.092f*commit)*stepArc;
                else ankle.z-=.055f*load*stepArc;
            }
            ankle.x=sign*Max(.107f,ankle.x*sign);
            float targetRoll=Clamp01(-Cos(phase)*sign*2)*drive*gait;
            heelRoll[i]=Lerp(heelRoll[i],targetRoll,1-Exp(-23*dt));
            if(!master){
                ankle.z+=sign*airTuck*.078f;
                ankle.y+=airborne*(sign<0?.164f:.062f);
            }
            float toe=(sign<0?12:2)*airTuck+heelRoll[i]*Clamp(-sign*stride*move.z*1.73f,-9,11)+lift*(15+run*11-22*sign*stride)+airborne*(24-sign*12);
            float footYaw=sign*13+(sign<0?-12:4)*readyPose+3.4f*stride*drive*gait-pivotLag*(1-support)*.69f+sign*7*load+turn*.065f+weightShift*12*gait;
            float rollOff=Max(0,sign*Cos(phase))*drive*grounded*(1-weight);
            toe+=rollOff*((master?6:9)*Sin(phase)*sign-2);
            footYaw+=sign*3.8f*rollOff;
            float rad=toe*Deg2Rad;
            float clearance=.078f*Cos(rad)+Max(.21f*Sin(rad),-.092f*Sin(rad));
            ankle.y=Max(ankle.y,clearance+.003f);
            var knee=Hinge(socket,ankle,Z+X*(sign*(master?.27f:.432f)+weightShift*.17f*gait),master?.441f:.477f);
            Limb(legs[i],thigh[i],calf[i],socket,knee,ankle,.462f,.47f,Quaternion.Euler(toe,footYaw,0));
            if(!master){
                // Compression on the supporting leg, then the fabric trails the free knee.
                float swing=drive*gait*Sin(phase-.35f)*sign;
                var cloth=thigh[i];
                cloth.localScale=Vector3.Scale(cloth.localScale,V(1+.045f*support,1,1+.036f*Abs(swing)));
                cloth.localRotation=Quaternion.AngleAxis(6*swing+sign*3*support,Y);
            }
        }
        Drape(time,dt,weight,jump,turn);
        if(nightPose)FlowHair(time);
        silk.SetVector(HeadShade,head.position);
        silk.SetVector(WristShade,(hand[0].position+hand[1].position)*.5f);
    }
}
}


