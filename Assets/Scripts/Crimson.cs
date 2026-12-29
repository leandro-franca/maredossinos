
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using static UnityEngine.Mathf;

namespace MareDosSinos {
public sealed partial class Duel {
    // The clock remains continuous across speed changes, including queued input timestamps.
    double epoch,gameEpoch,ritualStart,nightStart;
    float rate=1;
    double Clock(double wall)=>gameEpoch+(wall-epoch)*rate;
    void Speed(float speed){
        double t=InputState.currentTime;
        gameEpoch=Clock(t);epoch=t;rate=speed;
    }
    bool ritual,final,lab,god,endless,geometry,aimFixed;
    int selectedAttack=-1,family=-1,step,lastFamily=-1;
    Vector3 departure,landingPoint,focusPoint,headingIn;
    float pursuitVelocity;
    
    float SceneTime=>ritual?(float)(now-ritualStart):final?29:0;
    const float NightReach=2.84f;
    static readonly string[] names={"Lamento da Lua","Dança Carmesim","Procissão dos Mortos","Julgamento do Eclipse","Último Poente"};
    string AttackName=>family<0?"Eclipse":names[family]+"  "+(step+1)+"/"+scores[family].Length;
    // Hand: -1 left, +1 right, 0 paired. Pitch controls the cut plane.
    internal readonly struct Beat {
        public readonly float delay,pitch,lift,flank,spin;
        public readonly int side,damage;
        public readonly bool low,ray,fall;
        public Beat(float seconds,int hand,float inclination,int hp,float height=0,float offset=0,float rotation=0,bool sweep=false,bool beam=false,bool drop=false){
            delay=seconds;side=hand;pitch=inclination;damage=hp;lift=height;flank=offset;spin=rotation;low=sweep;ray=beam;fall=drop;
        }
    }
    static readonly Beat[][] scores={
        new[]{new Beat(.76f,1,-62,23),new Beat(.46f,-1,-48,20,.43f),new Beat(.94f,0,81,38,1.85f,0,360)},
        new[]{new Beat(.63f,1,78,18,.68f),new Beat(.81f,-1,64,19,1.19f),new Beat(.56f,0,0,28,0,0,360,true),new Beat(.99f,0,83,34,1.63f)},
        new[]{new Beat(.74f,1,18,18),new Beat(.48f,-1,8,16),new Beat(.56f,1,-37,18,0,0,360),new Beat(.44f,-1,73,21),new Beat(.285f,1,48,14),new Beat(.84f,-1,32,31,1.03f,0,-360)},
        new[]{new Beat(.98f,1,24,18,0,0,0,false,true),new Beat(.32f,-1,-18,16,0,0,0,false,true),
            new Beat(.65f,1,65,20,1.32f),new Beat(.58f,-1,37,19),new Beat(.69f,1,0,19,0,0,360),new Beat(.57f,-1,53,19,.86f),new Beat(.88f,0,86,35,0,0,0,false,false,true)},
        new[]{new Beat(.91f,1,15,14,0,-1.9f),new Beat(.31f,-1,26,14,0,1.7f),new Beat(.62f,1,-37,18,.62f,-2.2f),
            new Beat(.49f,-1,-29,15,0,2),new Beat(.45f,1,11,14,0,-1.4f),new Beat(.285f,-1,15,13,0,1.3f),
            new Beat(.275f,1,32,14,0,-1.4f),new Beat(.98f,-1,48,21,1.08f,2.45f,-360),new Beat(.3f,1,-26,15,0,-1.6f),new Beat(1.18f,0,80,42,2.36f,0,360)}
    };
    Beat beat=>family<0?default:scores[family][step];
    void ResetNight(){
        foreach(var trail in crimsonTrails)trail.count=0;
        if(rate!=1)Speed(1);
        lab=final=ritual=god=endless=geometry=false;nightFraming=pursuitVelocity=0;
        family=selectedAttack=lastFamily=-1;
        if(b!=null)b.art.EndNight();
        p.T.gameObject.SetActive(true);
        Lighting(0);ResetTracks();
    }
    void StartRitual(){
        if(classic)ToggleLook();
        yaw=-21.15f;pitch=10;SetStage(2);revealQueued=revealing=false;
        ritual=true;ritualStart=now;finisher=false;form=combo=0;family=-1;
        p.Cancel();b.Cancel();ClearGuard();events.Clear();
        SettleDodge();heal=dodge=air=queued=counterAir=-50;consumed=true;
        remainingEnergy=StaminaAt(now);savedPosture=p.posture;
        cameraIn=cam.transform.position;rotationIn=cam.transform.rotation;fovIn=cam.fieldOfView;
        facingIn=b.T.rotation;cueIndex=0;foley.Stop();stillUntil=-100;
        ritualOrigin=b.T.position;heroOrigin=p.T.position;
        feedback=now;restUntil=counterUntil=-1;
    }
    float remainingEnergy,savedPosture;
    Vector3 ritualOrigin,heroOrigin;
    Quaternion facingIn;
    static readonly Vector3 towardSun=Quaternion.Euler(0,-21.15f,0)*Vector3.forward;
    void StageActors(float f){
        b.T.position=Vector3.Lerp(ritualOrigin,towardSun*2.3f,f);
        p.T.position=Vector3.Lerp(heroOrigin,-towardSun*2.3f,f);
        b.T.rotation=Quaternion.Slerp(facingIn,Quaternion.LookRotation(-towardSun),f);
        p.T.forward=Vector3.Slerp(p.T.forward,towardSun,f);
    }
    void RitualTick(bool skip){
        events.Clear();
        if(skip||SceneTime>=28){EnterNight();Animate();return;}
        StageActors(EaseScene((SceneTime-1.38f)/.59f));
        p.speed=b.speed=0;RitualAudio();Animate();
    }
    void EnterNight(){
        p.T.gameObject.SetActive(true);StageActors(1);ritual=false;final=engaged=true;nightStart=now;
        b.hp=b.maxHp=MasterHealth;b.posture=0;p.posture=savedPosture;p.regen=now+.3;
        balance=remainingEnergy;recoverAt=now+.3;
        b.stun=p.stun=b.block=p.block=-100;chain=0;
        ClearGuard();events.Clear();guardHeld=Mouse.current?.rightButton.isPressed??false;
        locked=true;yaw=Bearing;next=now+1.34;field.volume=.08f;
        foley.PlayOneShot(cues[0],.52f);veilHeard=true;soundedPhase=2;
    }
    void PracticeNight(bool preview){
        training=false;practice=0;ResetFight();lab=true;
        engaged=true;StartRitual();
        if(!preview)EnterNight();
        Animate();
    }
    bool NightKeys(Keyboard k){
        if(k.f4Key.wasPressedThisFrame){PracticeNight(false);return true;}
        if(!lab||ritual||Done)return false;
        if(k.gKey.wasPressedThisFrame){lab=false;selectedAttack=-1;god=geometry=endless=false;Speed(1);Message("DUELO FINAL",1);return true;}
        if(k.backspaceKey.wasPressedThisFrame){PracticeNight(true);return true;}
        if(k.iKey.wasPressedThisFrame)god=!god;
        if(k.oKey.wasPressedThisFrame){endless=!endless;if(endless)ResetStamina();}
        if(k.hKey.wasPressedThisFrame)geometry=!geometry;
        if(k.tabKey.wasPressedThisFrame)Speed(rate<=.25f?1:rate-.25f);
        int key=k.digit1Key.wasPressedThisFrame?0:k.digit2Key.wasPressedThisFrame?1:k.digit3Key.wasPressedThisFrame?2:
            k.digit4Key.wasPressedThisFrame?3:k.digit5Key.wasPressedThisFrame?4:k.digit0Key.wasPressedThisFrame?-1:-2;
        if(key>=-1){selectedAttack=key;family=-1;b.Cancel();next=now+.48;}
        return false;
    }
    void NightPanel(float h){
        if(paused)return;
        if(!lab){
            if(!engaged)Text("F4    Treino do eclipse",1120,105,430,17,TextAnchor.MiddleRight,gold);
            return;
        }
        Box(493,92,614,137,dark);
        Center("G   lutar valendo     F4   recomeçar treino",193,15,ivory);
        Center("ECLIPSE   /   "+(selectedAttack<0?"Livre":names[selectedAttack])+"    "+rate.ToString("0%")+"    "+AttackName,97,17,ivory);
        Center("1–5   golpe     0   livre     Tab   ritmo     H   contato "+(geometry?"✓":""),131,16,gold);
        Center("I   invencível "+(god?"SIM":"NÃO")+"     O   stamina "+(endless?"∞":"normal")+"     Backspace   cena     F5   sair",163,16,ivory);
    }
    void Schedule(int index){
        step=index;
        var a=beat;
        departure=b.T.position;headingIn=b.T.forward;aimFixed=false;pursuitVelocity=0;
        double delay=a.delay*(Savio?.94:1);
        b.Strike(now,a.low?Sweep:9,delay,index==scores[family].Length-1?(family>=3?.84:.61):.087);
        MoveNight(now);
        if(index==0&&family>=3)foley.PlayOneShot(cues[2],.5f);
        if(a.flank!=0)foley.PlayOneShot(cues[3],.24f);
        if(a.fall||family==4&&index==9)foley.PlayOneShot(pulse,.41f);
        if(a.ray)foley.PlayOneShot(cues[6],.23f);
        if(family==1&&a.spin!=0)foley.PlayOneShot(cues[3],.21f);
        if(family==2&&index==5)foley.PlayOneShot(cues[2],.31f);
        if(family==0&&index==2)foley.PlayOneShot(pulse,.26f);
    }
    float BeatProgress(double t)=>Clamp01((float)((t-b.start)/(b.hit-b.start)));
    float NightHeight(double t){
        if(family<0||!b.pending)return 0;
        float u=BeatProgress(t);
        float top=family==1&&step==0?.53f:family==0&&step==1?.65f:.44f;
        float descent=family==1?step==0?.57f:step==1?.71f:.77f:family==4&&step==9?.8f:.704f;
        // Smooth departure, hang, then accelerate all the way to the strike.
        float drop=Clamp01((u-descent)/(1-descent));
        return beat.lift*EaseScene((u-.12f)/(top-.12f))*(1-drop*drop);
    }
    void MoveNight(double t){
        var a=beat;
        float u=BeatProgress(t);
        if(!aimFixed){
            focusPoint=p.T.position;
            var axis=(focusPoint-departure).normalized;
            if(axis.sqrMagnitude<.01f)axis=b.T.forward;
            var flank=Vector3.Cross(U,axis)*a.flank;
            float separation=a.low?1.56f:family==2?1.61f+.15f*Cos(step*PI):1.64f;
            var target=focusPoint-axis*separation+flank*.44f;
            if(a.ray||a.fall)target=departure;
            landingPoint=Vector3.ClampMagnitude(departure+Vector3.ClampMagnitude(target-departure,family==4?14:step==0?7:4),11.25f);
            aimFixed=b.hit-t<=(a.low?.31:a.fall?.4:.155);
        }
        Vector3 offset=Vector3.Cross(U,(focusPoint-departure).normalized)*a.flank;
        float charge=a.flank!=0?Min(.62f,.13f/Max(.16f,a.delay)+.12f):a.lift>0?.148f:.265f;
        float travel=Clamp01((u-charge)/(1-charge));
        float v=a.flank!=0?travel*travel*(2.52f-1.52f*travel):EaseScene(travel);
        if(family==2)offset=Vector3.Cross(U,headingIn)*(.34f*a.side);
        if(a.flank!=0)offset*=.84f;
        var load=-headingIn*(Sin(PI*Clamp01(u/(charge+.18f)))*(a.flank!=0?.31f:a.ray||a.fall?0:.14f));
        b.T.position=Vector3.ClampMagnitude(Vector3.Lerp(departure,landingPoint,v)+offset*Sin(PI*v)+load,11.3f);
        var look=focusPoint-b.T.position;
        if(look.sqrMagnitude>.001f)
            b.T.forward=Vector3.Slerp(headingIn,look.normalized,EaseScene(u/.38f));
    }
    bool NightContact(Vector3 point){
        if(beat.fall)return (point-focusPoint).sqrMagnitude<=1.45f*1.45f;
        return b.art.Touches(point,beat);
    }
    void NightAI(float dt){
        if(now<b.stun){family=-1;return;}
        if(b.pending){MoveNight(now);return;}
        if(now<b.end)return;
        if(family>=0){
            if(step+1<scores[family].Length){Schedule(step+1);return;}
            lastFamily=family;family=-1;
            next=now+(lab?.85:Savio?.085:.23);
        }
        Face(b,-Delta,dt);
        pursuitVelocity=MoveTowards(pursuitVelocity,Distance>3.1f?(Savio?7.6f:5.8f):0,dt*24);
        if(Distance>3)b.T.position-=Delta.normalized*Min(Distance-3,dt*pursuitVelocity);
        if(now<next)return;
        family=selectedAttack;
        if(family<0){
            bool chase=Distance>5||Healing;
            do family=chase?decisions.Next(3,5):decisions.Next(5);while(family==lastFamily);
        }
        Schedule(0);
    }
}
}