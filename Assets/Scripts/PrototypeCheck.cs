#if UNITY_EDITOR
using UnityEngine;
namespace MareDosSinos {
public sealed partial class Duel {
    public void VerifyPrototype(){bool oldMode=savio;savio=false;
        void Assert(bool pass,string what){if(!pass)throw new System.Exception("Mare test failed: "+what);}
        training=false;practice=0;ResetFight();
        Assert(b.hp==250&&p.hp==100,"health");
        exchanges=30;
        foreach(int hp in new[]{250,176,175,101,100,1}){
            b.hp=hp;Progress();Assert(Stage==(hp>175?0:hp>100?1:2),"hp threshold");
        }
        ResetFight();b.T.position=p.T.position+F*6;b.T.forward=-F;
        Assert(Approach(.5f,6.7f,true,false)==1.65f,"study walk");
        SetStage(1);Assert(Approach(.5f,6.7f,true,false)==1.65f&&Approach(.5f,6.7f,true,true)==1.65f,"middle walk");
        SetStage(2);
        for(int i=0;i<75;i++){now+=.01;p.T.position-=F*.067f;Think(.01f,6.7f);}
        Assert(Distance<5.5f && sprintLeft>0,"caught up");
        sprintLeft=0;Assert(Approach(.2f,6.7f,true,false)<6.7f,"sprint cooldown");
        Assert(Approach(.2f,6.7f,true,true)==6,"heal speed");
        b.T.position=p.T.position+F*1.7f;b.T.forward=-F;
        retreat=0;exchanges=9;chain=3;Assert(ChooseForm()==8,"adapt rhythm");
        retreat=1;Assert(ChooseForm()==9,"pursuit");
        aggression=3;blocks=1;Assert(TryCounter(now)&&ChooseForm()==7,"counter");
        ResetFight();b.T.position=p.T.position+F*1.7f;b.T.forward=-F;
        heal=now;Think(.01f);Assert(!b.pending,"heal delay");
        now+=.23;Think(.01f);Assert(b.pending&&form==10,"punishment");
        ResetFight();b.T.position=p.T.position+F*1.7f;b.T.forward=-F;
        for(int phase=0;phase<3;phase++)
        for(int mode=0;mode<5;mode++){
            ResetFight();b.T.position=p.T.position+F*1.7f;b.T.forward=-F;
            SetStage(phase);p.hp=50;untilBell=0;next=now;Think(.01f);
            Assert(b.pending&&b.style==Bell,"bell selected");
            now=b.hit;
            if(mode==0||mode==1){guard.Down(now-.07);if(mode==1)b.posture=90;}
            if(mode==2)dodge=now-.08;
            if(mode==3)b.T.position+=F*3;
            if(mode==4)guard.Down(now-.4);
            Resolve(b,p);
            Assert(p.hp==50&&System.Math.Abs(restUntil-now-new[]{1.7,1.4,1.1}[phase])<.00001,"recovery");
            heal=now;consumed=false;
            for(int i=0;i<109;i++){now+=.01;ApplyHeal(now);Think(.01f);Assert(!b.pending,"safe heal");}
            Assert(p.hp==50,"no partial heal");
            now=heal+HealTime;ApplyHeal(now);
            Assert(p.hp==95&&!Healing,"completed heal");
            now=restUntil+.35;b.T.position=p.T.position+F*1.7f;Think(.01f);Assert(b.pending,"attack resumes");
        }
        foreach(bool early in new[]{true,false}){
            ResetFight();b.T.position=p.T.position+F*1.7f;b.T.forward=-F;
            Assert(!guard.Held(now),"idle guard");p.hp=50;heal=now;consumed=false;
            b.Strike(now,0,early?1.099:1.1,.45);
            now+=1.12;Resolve(b,p);ApplyHeal(now);
            Assert(p.hp==(early?29:74),$"heal interruption early={early} hp={p.hp} time={heal}");
        }
        ResetFight();GuardEvent(now,true);GuardEvent(now+.02,false);
        Assert(!Blocking(now+.03)&&guard.Deflect(now+.150),"150 ms inclusive after tap");
        Assert(!guard.Deflect(now+.150),"single deflection");
        GuardEvent(now+1,true);
        Assert(!guard.Deflect(now+1.1501)&&Blocking(now+1.16),"block after expiry");
        GuardEvent(now+1.2,false);GuardEvent(now+1.25,true);
        Assert(guard.Window<.15&&guard.Deflect(now+1.35),"repeat penalty");
        GuardEvent(now+1.4,false);GuardEvent(now+1.45,true);
        Assert(guard.Window==.15&&guard.Deflect(now+1.45),"immediate and restored");
        dodge=now;
        Assert(!Immune(now-.001)&&Immune(now)&&Immune(now+1d/6)&&!Immune(now+.167),"dodge window");
        for(int mode=0;mode<9;mode++){
            ResetFight();b.T.position=p.T.position+F*2;b.T.forward=-F;
            untilDraw=0;next=now;Think(.01f);
            Assert(b.pending&&b.style==DrawCut,"scheduled draw");
            now=b.start+.28;Think(.01f);Animate();
            Assert(Distance>3,"draw retreat");
            now=b.hit-.08;Think(.01f);Animate();
            if(mode<3)GuardEvent(b.hit-(mode==0?.55:mode==1?.07:.15),true);
            if(mode==3)dodge=b.hit-.13;
            if(mode==4)dodge=b.hit-.3;
            if(mode==5)dodge=b.hit+.01;
            if(mode==6)air=b.hit-.22;
            if(mode==7)p.T.position-=F*3;
            if(mode==8){heal=b.hit-.32;consumed=false;}
            now=b.hit;Resolve(b,p);Animate();
            Assert(p.hp==(mode==3?100:55)&&chain==0&&p.posture<26,"draw damage "+mode);
            Assert(Mathf.Abs(Distance-1.18f)<.01f,"dash distance");
            if(mode==8)Assert(!Healing,"draw cancels heal");
        }
        ResetFight();training=true;practice=DrawCut;next=now;
        b.T.position=p.T.position+F*2;b.T.forward=-F;Think(.01f);
        Assert(b.pending&&b.style==DrawCut,"draw practice");
        now=b.hit;Resolve(b,p);Assert(p.hp==100,"practice safety");
        training=false;practice=0;
        foreach(int style in new[]{Sweep,Quake}){
            for(int defenseCase=0;defenseCase<6;defenseCase++){
                ResetFight();b.T.position=p.T.position+F*(style==Sweep?1.9f:4);b.T.forward=-F;
                next=now;groundWait=0;nextGround=style;Think(.01f);
                Assert(b.pending&&b.style==style,"ground selection");
                now=b.start+.5;Think(.01f);Animate();
                Assert(p.hp==100&&(style!=Quake||BossHeight(now)>1),"no aerial contact");
                double t=b.hit;
                if(defenseCase==0)GuardEvent(t-.05,true);
                if(defenseCase==1)GuardEvent(t-.6,true);
                if(defenseCase==2)dodge=t-.08;
                if(defenseCase==3)air=t-.28;
                if(defenseCase==4)air=t-.75;
                if(defenseCase==5)air=t-.01;
                now=t;Resolve(b,p);Animate();
                Assert(p.hp==(defenseCase==3?100:style==Sweep?72:62),"jump response "+style+" case "+defenseCase);
            }
            ResetFight();training=true;practice=style;b.T.position=p.T.position+F*2;b.T.forward=-F;
            next=now;Think(.01f);Assert(b.pending&&b.style==style,"practice selected");
            now=b.hit;Resolve(b,p);Assert(p.hp==100,"practice no damage");training=false;practice=0;
        }
        ResetFight();b.T.position=p.T.position+F*2;b.T.forward=-F;
        GuardEvent(now,true);Pressure(p,100);Assert(!Blocking(now),"stagger");
        now=p.stun+.01;Assert(Blocking(now)&&!guard.Deflect(now),"guard restored without parry");
        GuardEvent(now,false);Assert(!Blocking(now),"guard released");
        p.stun=now+.6;GuardEvent(now+.2,true);now+=.61;
        b.Strike(now-.5,0,.5,.47);Resolve(b,p);
        Assert(p.hp==100&&p.posture==26&&chain==0,"held during stun");
        GuardEvent(now,false);p.hp=45;BeginHeal();var startPos=p.T.position;
        WalkHealing(Vector3.right+F,.5f);
        Assert(Mathf.Abs(Vector3.Distance(startPos,p.T.position)-1.275f)<.001f,"healing speed");
        ApplyHeal(now+HealTime);Assert(p.hp==90&&potions==4,"moving heal completed");
        Debug.Log("Mare08 sweep, ground impact, held block and moving heal OK");
        Debug.Log("Stage gates, pursuit and tactics OK");
        ResetFight();
        b.T.position=p.T.position+F*1.7f;b.T.forward=-F;
        void Incoming(){
            b.Strike(now-.5,0,.5,.42);Resolve(b,p);
        }
        guard.Down(now-.14);Incoming();
        Assert(p.hp==100&&b.posture==21&&chain==1,"parry");
        guard.Up(now);now+=.35;guard.Down(now-.06);Incoming();
        Assert(p.hp==100&&b.posture==42&&chain==2,"consecutive parry");
        now+=.51;Incoming();Assert(p.hp==100&&p.posture==26,"block");
        guard.Up(now);now+=.45;Incoming();Assert(p.hp==79,"damage");
        now+=.6;dodge=now-.12;Incoming();Assert(p.hp==79,"dodge");
        now+=.6;Pressure(b,60);Assert(b.stun>now,"posture break");
        p.T.forward=F;p.Strike(now-.25,0,.25,.24);Resolve(p,b);
        Assert(b.hp==237,"counter");
        now+=.5;b.T.position+=F*4;Incoming();Assert(p.hp==79,"range");
        ResetFight();training=true;engaged=true;
        b.T.position=p.T.position+F*1.88f;b.T.forward=-F;Incoming();Assert(p.hp==100,"training");
        training=false;ResetFight();Animate();
        bool prior=variations;variations=true;
        ResetFight();b.T.position=p.T.position+F*1.8f;b.T.forward=-F;
        p.Strike(now-.245,0,.245,.23);b.Strike(now-.48,1,.5,.4);Resolve(p,b);
        Assert(!p.pending&&!b.pending&&b.posture==0&&p.hp==100,"clash");
        ResetFight();b.T.position=p.T.position+F*1.8f;b.T.forward=-F;
        StartGround(Sweep);now=b.hit;air=now-.25;Resolve(b,p);PlayerCut();
        Assert(p.style==Descending,"aerial");now=p.hit;Resolve(p,b);
        Assert(b.posture==0&&b.hp==237,"aerial posture");
        now+=1;b.hp=24;Pressure(b,100);PlayerCut();now=p.hit;Resolve(p,b);
        Assert(ritual&&b.hp==0,"finishing cut");
        ResetFight();SetStage(1);b.hp=100;Progress();Think(.01f);
        Assert(revealing&&Unveil==0,"reveal start");
        now+=.71;Think(.01f);b.hp=120;Progress();
        Assert(Stage==2&&Unveil==1,"permanent reveal");
        variations=prior;ResetFight();Animate();
        Assert(Unveil==0,"veil reset");
        foreach(bool mode in new[]{false,true}){
            savio=mode;ResetFight();b.hp=150;
            b.T.position=p.T.position+F*1.7f;b.T.forward=-F;
            StartDraw();now=b.hit;Resolve(b,p);
            Assert(!b.pending&&b.hp==150&&p.hp==55,"single draw, no siphon");
        }
        Debug.Log("Mare09 exchanges OK");
        foreach(bool mode in new[]{false,true}){
            savio=mode;ResetFight();
            portraitLens=true;
            float previous=0;
            for(int slot=1;slot<=5;slot++){
                ApplyView(slot);Animate();
                float side=Mathf.Abs(Mathf.DeltaAngle(yaw,cam.transform.eulerAngles.y));
                Assert(locked&&portraitLens&&cameraSlot==slot&&side>previous,"Poente perspective "+slot+" "+side);
                previous=side;
            }
            portraitLens=false;ApplyView(3);Animate();
        }
        savio=true;ResetFight();
        Assert(Stage==1&&SequenceGap==.33&&!FinalRush&&Unveil==0,"opening");
        Assert(Approach(.3f,6,true,false)>8,"opening speed");
        closeWait=1;next=now;Think(.01f);Assert(!RushCut,"no opening dash");
        ResetFight();b.hp=151;Progress();Assert(!revealQueued&&Unveil==0&&MasterGuard==150,"above half");
        b.hp=150;Progress();Assert(revealQueued&&MasterGuard==250,"at half");
        Think(.01f);Assert(revealing,"start reveal at half");
        now+=.72;Think(.01f);Progress();Assert(!revealing&&!revealQueued&&Unveil==1,"single reveal");
        for(int phase=1;phase<=2;phase++){
            ResetFight();SetStage(phase);
            untilBell=0;Assert(ChooseForm()==BellForm,"bell available");
            untilBell=2;
            foreach(int expected in new[]{0,1,2,3,4,5,6,8}){
                bool found=false;
                for(exchanges=0;exchanges<10;exchanges++)found|=ChooseForm()==expected;
                Assert(found,"moveset "+expected);
            }
            Assert(PickCloser(5,0,0)==Sweep&&PickCloser(5,0,.5f)==Quake&&PickCloser(5,0,.99f)==DrawCut,"all closers");
            Assert(PickCloser(3.2f,.5f,0)==-1&&PickCloser(6,.5f,0)==Sweep,"distance bias");
            b.T.position=p.T.position+F*1.7f;b.T.forward=-F;
            next=now;untilDraw=0;groundWait=0;nextGround=Quake;
            Think(.016f);Assert(b.pending&&b.style==DrawCut,"draw phase "+phase);
        }
        ResetFight();SetStage(2);heal=now;closeWait=1;next=now;
        for(int i=0;i<25;i++){now+=.01;Think(.01f);}
        Assert(Distance<2.2f&&p.hp==100,"rush while healing "+Distance+" "+form+" "+b.pending);
        Assert(SequenceGap>.1&&SequenceGap<.33,"moderate pressure");
        training=true;Assert(!Savio,"training untouched");training=false;
        foreach(bool mode in new[]{false,true}){
            savio=mode;ResetFight();
            int hpMax=mode?300:250;
            Assert(b.hp==hpMax&&b.maxHp==hpMax,"mode health");
            for(int hp=hpMax;hp>0;hp--){
                b.hp=hp;Progress();
                Assert(Stage==(mode?(hp>150?1:2):hp>175?0:hp>100?1:2),"phase change");
                Assert(MasterGuard==(!mode?100:Stage==1?150:250),"guard cap");
            }
            for(int phase=FirstStage;phase<3;phase++){
                ResetFight();SetStage(phase);
                Pressure(b,MasterGuard-1);Assert(b.stun<now,"early break");
                Pressure(b,1);Assert(b.stun>now&&b.posture==0,"exact break");
            }
            for(int scenario=0;scenario<5;scenario++){
                ResetFight();b.T.position=p.T.position+F*1.7f;b.T.forward=-F;
                b.posture=25;double regen=b.regen;
                if(scenario==1)b.stun=now+.9;
                if(scenario==2)b.Strike(now,1,.42,.3);
                if(scenario==3)StartGround(Sweep);
                if(scenario==4)StartDraw();
                p.Strike(now-.245,0,.245,.23);Resolve(p,b);
                if(scenario==0)Assert(b.hp==hpMax&&b.posture==37,"guard only");
                else Assert(b.hp==hpMax-13&&b.posture==25&&b.regen==regen,"clean hit "+scenario);
            }
        }
        savio=true;ResetFight();b.hp=120;SetStage(2);b.posture=175;
        SwitchDuel();Assert(b.hp==100&&b.posture==70&&MasterGuard==100,"original switch");
        SwitchDuel();Assert(b.hp==120&&b.posture==175&&MasterGuard==250,"Savio switch");
        int cases=0;
        foreach(int fps in new[]{30,60,165})
        foreach(float distance in new[]{3.5f,6f,10f})
        foreach(bool reverse in new[]{false,true})
        for(int defenseCase=0;defenseCase<5;defenseCase++){
            ResetFight();SetStage(2);b.hp=140;leftCut=reverse;
            p.T.position=-F*4;b.T.position=p.T.position+F*distance;b.T.forward=-F;
            next=now;closeWait=1;float step=1f/fps;
            Think(step);Assert(RushCut&&b.pending&&b.style==(reverse?0:1),"rush choice");
            Assert(b.hit-b.start>forms[form].steps[0].ms*.001,"slower rush");
            Vector3 originPoint=b.T.position;
            for(int frame=1;now<b.hit;frame++){
                double clock=System.Math.Min(b.hit,b.start+frame*step);
                float slice=(float)(clock-now);now=clock;
                p.T.position+=(defenseCase==1?Vector3.right:-F)*WalkSpeed*slice;
                if(now<b.hit)Think(slice);
            }
            Assert(Vector3.Distance(originPoint,b.T.position)>1,"advancing cut");
            if(defenseCase==2)guard.Down(now-.31);
            if(defenseCase==3)guard.Down(now-.09);
            if(defenseCase==4)dodge=now-.09;
            Resolve(b,p);
            if(defenseCase<=1)Assert(p.hp==79,"walk escape "+fps+" "+distance+" "+defenseCase);
            else if(defenseCase==2)Assert(p.hp==100&&p.posture==26,"rush block");
            else if(defenseCase==3)Assert(p.hp==100&&b.posture==21,"rush deflect");
            else Assert(p.hp==100&&p.posture==0&&b.posture==0,"rush dodge");
            cases++;
        }
        Debug.Log("Combat 1.81 OK: "+cases+" pursuit cases");
        int staminaCases=0;
        foreach(bool variant in new[]{false,true}){
            savio=variant;
            ResetFight();
            Assert(PlayerCut()&&StaminaAt(now)==86,"attack cost");
            Assert(StaminaAt(now+.55)==86&&Mathf.Abs(StaminaAt(now+.85)-95)<.001f&&StaminaAt(now+2)==100,"stamina recovery");
            ResetFight();
            Assert(TryJump()&&!TryJump()&&StaminaAt(now)==84,"jump once");
            ResetFight();
            for(int i=0;i<7;i++){Assert(PlayerCut(),"seven cuts");now+=.48;}
            Assert(!PlayerCut()&&StaminaAt(now)==2&&!TryJump(),"empty attacks");
            ResetFight();
            for(int i=0;i<5;i++){
                Assert(TryDodge(now,-F),"five dodges");
                SettleDodge();SettleDodge();now+=.51;
            }
            Assert(!TryDodge(now,-F)&&StaminaAt(now)==0,"no free dash");
            b.T.position=p.T.position+F*1.65f;b.T.forward=-F;
            guard.Down(now-.06);Incoming();
            Assert(b.posture==21&&p.hp==100&&StaminaAt(now)==0,"exhausted parry");
            now+=.6;Incoming();
            Assert(p.hp==100&&p.posture==26,"held guard");
            foreach(double age in new[]{0,.149999,.150,.150001,.151,.16,1d/6,.167})
            foreach(float start in new[]{0f,20f,100f}){
                ResetFight();guardHeld=false;balance=start;recoverAt=now+1;
                b.T.position=p.T.position+F*1.65f;b.T.forward=-F;
                b.Strike(now-.5,0,.5+age,.42);
                bool accepted=TryDodge(now,-F);
                bool precise=age<=.150, safe=precise||start>=20&&age<=1d/6;
                Assert(accepted==(start>=20||precise),"dodge affordability");
                now=b.hit+.024;Resolve(b,p);SettleDodge();
                Assert(p.hp==(safe?100:79),"dodge hp "+age+" "+start);
                Assert(StaminaAt(now)==(precise||!accepted?start:start-20),"dodge charge "+age+" "+start);
                Assert((now<perfectUntil)==precise,"feedback "+age);
                staminaCases++;
            }
            ResetFight();b.T.position=p.T.position+F*1.85f;b.T.forward=-F;
            b.Strike(now-.3,0,.44,.4);
            Assert(TryDodge(now,-F),"lateral escape");
            p.T.position-=F;now=b.hit;Resolve(b,p);SettleDodge();
            Assert(StaminaAt(now)==100&&now<perfectUntil,"blade cleared");
            ResetFight();balance=0;recoverAt=now+1;
            b.T.position=p.T.position+F*(2.17f*b.T.localScale.x+.1f);b.T.forward=-F;
            b.Strike(now-.4,0,.54,.4);
            Assert(TryDodge(now,-F),"empty reserve lunge");
            b.T.position+=b.T.forward*LungeSpeed*.13f;now=b.hit;Resolve(b,p);
            Assert(p.hp==100&&now<perfectUntil,"lunge at edge");
            ResetFight();balance=40;recoverAt=now-.1;
            b.T.position=p.T.position+F*1.65f;b.T.forward=-F;
            b.Strike(now-.4,0,.54,.4);TryDodge(now,-F);now=b.hit;Resolve(b,p);
            Assert(Mathf.Abs(StaminaAt(now)-47.2f)<.001f,"preserve ongoing recovery");
            ResetFight();b.T.position=p.T.position+F*1.7f;b.T.forward=-F;StartDraw();
            now=b.hit-.15;Assert(TryDodge(now,-F),"draw evade");now=b.hit;Resolve(b,p);
            Assert(StaminaAt(now)==100&&now<perfectUntil&&p.hp==100,"perfect draw");
            ResetFight();b.T.position=p.T.position+F*1.7f;b.T.forward=-F;StartGround(Sweep);
            now=b.hit-.1;TryDodge(now,-F);now=b.hit;Resolve(b,p);SettleDodge();
            Assert(p.hp==72&&StaminaAt(now)==80,"jump still required");
        }
        Debug.Log("Stamina checks OK: "+staminaCases+" timing cases");
        savio=oldMode;ResetFight();Animate();
        Debug.Log("Savio checks OK");
        Debug.Log("MareSmoke gameplay OK");
    }
}
}
#endif


