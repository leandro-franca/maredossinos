using UnityEngine;
using static UnityEngine.Mathf;
namespace MareDosSinos {
public sealed partial class Duel {
    float Bearing=>Atan2(Delta.x,Delta.z)*Rad2Deg;
    // Each step stores a cut direction and its wind-up in milliseconds.
    sealed class Form {
        public string title;
        public (int cut,int ms)[] steps;
        public Form(string name,params (int,int)[] steps){title=name;this.steps=steps;}
    }
    static readonly Form[] forms={
        new Form("Corte simples",(0,660)),
        new Form("Corte duplo",(1,600),(0,305)),
        new Form("Três folhas",(0,560),(1,340),(0,270)),
        new Form("Lua descendente",(2,810)),
        new Form("Maré tardia",(0,530),(1,285),(2,725)),
        new Form("Passo do poente",(1,610),(0,375)),
        new Form("Avanço",(0,455)),
        new Form("Retorno",(1,395)),
        new Form("Silêncio",(2,975),(0,325)),
        new Form("Perseguição",(1,485),(0,290),(2,490)),
        new Form("Sentença",(2,405)),
        new Form("Última pétala",(1,555),(0,335),(1,275),(2,615),(0,320)),
        new Form("Queda do Sino",(Bell,1120)),
        new Form("Saque do Poente"),new Form("Lua Minguante"),new Form("Abalo do Vale"),
        new Form("Corte de avanço",(0,330)),new Form("Corte de retorno",(1,370))
    };
    const int Sweep=5,Quake=6;
    const float QuakeRadius=4.8f;
    int groundWait,nextGround;
    Vector3 leapOrigin,groundAim;
    static bool GroundAttack(int style)=>style==Sweep||style==Quake;
    static bool Danger(int style)=>style==DrawCut||GroundAttack(style);
    float JumpHeight(double t)=>t<air||t>=air+.65?0:.93f*Sin((float)(t-air)*PI/.65f);
    float Flight(double t)=>Clamp01((float)((t-b.start-.19)/.69));
    float BossHeight(double t){
        if(final)return NightHeight(t);
        if(b.style!=Quake||!b.pending)return 0;
        float u=Flight(t);return 4*1.52f*u*(1-u);
    }
    void StartGround(int style){
        bool low=style==Sweep;
        TrackSpecial(style);form=low?14:15;combo=0;counterUntil=-1;retreat=sprintLeft=flightTime=0;
        leapOrigin=b.T.position;groundAim=p.T.position;
        b.Strike(now,style,low?.71:.88,low?.54:.79);
        next=b.end+(training?1.05:AfterSpecial(.38));
        nextGround=low?Quake:Sweep;groundWait=2;
        untilDraw=Max(1,untilDraw);
    }
    void MoveGround(double t){
        bool low=b.style==Sweep;
        float u=low?SmoothStep(0,1,(float)((t-b.start-.41)/.30)):Flight(t);
        // Freeze the destination before contact. Running clear remains possible.
        if(t<b.hit-(low?.26:.54))groundAim=p.T.position;
        Vector3 aim=groundAim-leapOrigin;
        Vector3 facing=aim.sqrMagnitude>.0001f?aim.normalized:b.T.forward;
        b.T.forward=facing;
        if(low){
            b.T.position=leapOrigin+facing*Max(0,aim.magnitude-1.48f)*u;
        }else{
            // Crouch and push off before the arc, land short of the target.
            var takeoff=Vector3.ClampMagnitude(leapOrigin-facing*.84f,11.3f);
            var wind=Vector3.Lerp(leapOrigin,takeoff,SmoothStep(0,1,(float)((t-b.start)/.19)));
            var landing=takeoff+facing*Clamp(Vector3.Dot(groundAim-takeoff,facing)-1.55f,0,5.4f);
            b.T.position=Vector3.Lerp(wind,landing,u);
        }
    }
    const int DrawCut=4, DrawForm=13;
    const double DrawCharge=.48, DrawRush=.16;
    int untilDraw;
    Vector3 drawOrigin,drawBack;
    void StartDraw(){
        TrackSpecial(DrawCut);form=DrawForm;combo=0;counterUntil=-1;retreat=0;
        sprintLeft=flightTime=0;
        drawOrigin=b.T.position;
        drawBack=Vector3.ClampMagnitude(drawOrigin+Delta.normalized*1.15f,11.3f);
        b.Strike(now,DrawCut,DrawCharge+DrawRush,.64);
        next=b.end+(training?1.12:AfterSpecial(.45));
        untilDraw=Stage==2?3:4;
    }
    // Sample the same dash trajectory on a normal frame and at the exact contact timestamp.
    void MoveDraw(double t){
        float wind=SmoothStep(0,1,(float)((t-b.start)/.25));
        float rush=SmoothStep(0,1,(float)((t-(b.hit-DrawRush))/DrawRush));
        var from=Vector3.Lerp(drawOrigin,drawBack,wind);
        var aim=p.T.position-from;
        var facing=aim.sqrMagnitude>.0001f?aim.normalized:b.T.forward;
        b.T.forward=facing;
        b.T.position=Vector3.Lerp(from,p.T.position-facing*1.18f,rush);
    }
    const int Bell=3, BellForm=12;
    double BellRecovery=>Stage==0?1.7:Stage==1?1.4:HealTime;
    double restUntil,duelStart;
    int exchanges,form,blocks,untilBell;
    float aggression,passive,retreat;
    double observedHeal,counterUntil;
    int Stage;
    float sprintLeft,restLeft,flightTime;
    internal const string InitialRobe="252032";
    void SetStage(int value){
        Stage=value;ResetPursuit();sprintLeft=restLeft=flightTime=0;
        b.art.Dye(InitialRobe);
        b.model.Dye(InitialRobe);
    }
    void Progress(){
        int phase=StageFor(b.hp);
        if(phase>Stage){
            SetStage(phase);
            if(phase==2 && !Done)revealQueued=true;
        }
    }
    float Approach(float dt,float away,bool sees,bool punish){
        float walk=!FastApproach?1.65f:Distance>4?3.8f:2.61f;
        if(training||!FastApproach||punish||Healing||!sees||PosturePercent>80||Distance<2.6f){
            sprintLeft=flightTime=0;
            return punish&&FastApproach?6:walk;
        }
        flightTime=away>3?flightTime+dt:Max(0,flightTime-2*dt);
        if(restLeft<=0 && sprintLeft<=0 && Distance>4.2f && (flightTime>.2f||Distance>6)){
            sprintLeft=1.45f;
            restLeft=sprintLeft+2.35f;
        }
        if(sprintLeft<=0)return walk;
        float speed=8.9f;
        return Lerp(walk,speed,Min(Clamp01((Distance-2.6f)/1.05f),Clamp01(sprintLeft/.18f)));
    }
    string TacticLabel=>final?AttackName:(Stage==0?"Estudo":Stage==1?"Disputa":"Pressão")+"   /   "+(b.pending?forms[form].title:sprintLeft>0?"Corrida":"Em guarda");
    void ResetTactics(){
        groundWait=2;nextGround=Sweep;waveTime=-100;
        untilDraw=1;untilBell=2;restUntil=-50;duelStart=now;exchanges=form=blocks=0;aggression=passive=retreat=0;observedHeal=counterUntil=-1;SetStage(FirstStage);
    }
    bool TryCounter(double t){
        if(revealing||Stage==0||aggression<1.8f||PosturePercent>74||++blocks%2!=0||
           Vector3.Dot(b.T.forward,-Delta.normalized)<.55f)return false;
        b.parried=p.deflected=t;b.block=t+.16;counterUntil=t+.62;next=t+.19;combo=0;
        Impact(true,false);Message("A MESTRA APAROU",.42);Pressure(p,16);return true;
    }
    static readonly int[] savioOpening={2,0,4,1,6,3,8,5};
    static readonly int[] savioPressure={11,4,1,9,8,0,2,5,3,6};
    int ChooseForm(){
        if(untilBell<=0)return BellForm;
        if(now<counterUntil)return 7;
        if(Stage==0)return new[]{0,1,3,5}[exchanges%4];
        if(Stage==2&&retreat>.42f)return 9;
        if(chain>=3&&form!=4&&form!=8)return exchanges%2==0?4:8;
        if(aggression>2.25f&&form!=5)return 5;
        if(passive>1.6f&&form!=2)return Stage==2?11:2;
        if(Savio){
            var pool=FinalRush?savioPressure:savioOpening;
            return pool[exchanges%pool.Length];
        }
        return Stage==1?new[]{2,4,6,8,5}[exchanges%5]:new[]{11,4,9,8,2,5,6}[exchanges%7];
    }
    float LungeSpeed=>!FastApproach?1.65f:b.style==Bell?3.5f:b.style==2?4.1f:!training&&(form==6||form==9)?4.65f:2.3f;
    void Think(float dt,float away=0){
        if(Savio){
            closeWait=Max(0,closeWait-dt);burstWait=Max(0,burstWait-dt);
        }
        if(UpdateReveal())return;
        if(now<restUntil){observedHeal=-1;return;}
        sprintLeft=Max(0,sprintLeft-dt);restLeft=Max(0,restLeft-dt);
        aggression=Max(0,aggression-dt*.64f);
        passive=aggression<.55f?passive+dt:0;
        bool sees=Vector3.Dot(b.T.forward,-Delta.normalized)>.5f;
        if(!Healing||!sees||training)observedHeal=-1;
        else if(observedHeal<0)observedHeal=now;
        if(now<b.stun||now<b.end&&!b.pending){sprintLeft=flightTime=0;return;}
        if(b.pending){
            if(RushCut){MoveRush(now);return;}
            if(GroundAttack(b.style)){MoveGround(now);return;}
            if(b.style==DrawCut){MoveDraw(now);return;}
            if(b.hit-now>(b.style==Bell?.36:.19))Face(b,-Delta,dt);
            if(!training&&form==5&&combo==1&&b.hit-now>.28)
                b.T.position+=b.T.right*dt*(!FastApproach?1.65f:2.25f);
            if(b.hit-now<.22){
                b.T.position+=b.T.forward*dt*LungeSpeed;
            }
            return;
        }
        Face(b,-Delta,dt);
        if(Pursue(dt,sees))return;
        bool punish=!training&&observedHeal>=0&&now-observedHeal>=.22&&now<heal+.69;
        if(now>=next && sees && !punish && Distance<=3.85f &&
           (training?drawPractice:combo==0&&untilDraw<=0&&untilBell>0&&now>=counterUntil)){
            StartDraw();return;
        }
        int chosen=training?practice:nextGround;
        if(GroundAttack(chosen)&&sees&&!punish&&now>=next&&Distance<=(chosen==Sweep?2.25f:5.5f)
           &&(training||combo==0&&groundWait<=0&&now>=counterUntil&&form!=DrawForm)){
            StartGround(chosen);return;
        }
        if(Distance>3){combo=0;retreat+=dt;}
        if(!training&&!punish&&combo==0&&now<next&&PosturePercent>74&&Distance<2.6f){
            b.T.position+=Delta.normalized*dt*1.55f;return;
        }
        float approach=Approach(dt,away,sees,punish);
        if(Distance>1.94f)
            b.T.position-=Delta.normalized*dt*approach;
        if(now<next&&!punish){
            if(Distance<1.95f)b.T.position+=b.T.right*dt*.55f;
            return;
        }
        if(training){
            if(practice!=0)return;
            if(Distance<=2.16f){b.Strike(now,0,.69,.47);next=b.end+1.05;}
            return;
        }
        if(Distance>(punish?2.58f:2.16f)||!sees)return;
        if(punish){combo=0;form=10;}
        else if(combo==0)form=ChooseForm();
        counterUntil=-1;retreat=0;
        var steps=forms[form].steps;
        var step=steps[combo++];
        bool last=combo==steps.Length;
        double recovery=form==BellForm?BellRecovery:last?(FinalRush?.39:.47):.14;
        b.Strike(now,step.cut,step.ms*.001,recovery);
        next=b.end+(last&&form!=BellForm?SequenceGap:0);
        if(last)untilBell=form==BellForm?(FinalRush?5:3):untilBell-1;
        if(last){combo=0;exchanges++;untilDraw--;groundWait--;}
    }
}
}


