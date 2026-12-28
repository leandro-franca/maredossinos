using UnityEngine;
using static UnityEngine.Mathf;
namespace MareDosSinos {
public sealed partial class Duel {
    // Optional rules for comparing the same encounter with the previous build.
    bool variations,finisher;
    double counterAir=-50;
    const int Descending=7,LastCut=8;
    bool CanFinish=>variations&&!training&&b.hp>0&&b.hp<=26&&now<b.stun&&Distance<=2.17f;
    const float MaxStamina=100,AttackCost=14,JumpCost=16,DodgeCost=20,RecoveryRate=30;
    const double RecoveryDelay=.55;
    float balance;
    double recoverAt,shortageUntil,perfectUntil;
    bool dodgeReserved;
    Vector3 dodgeOrigin;
    float dashTravel;
    // Integrate the velocity profile up to the input-clock contact, then
    // advance just the remaining fraction at the end of the frame.
    void TravelDodge(double t){
        if(dodge<0||t<dodge||dashTravel>=1)return;
        float u=Clamp01((float)((t-dodge)/.36));
        if(u<=dashTravel)return;
        p.T.position=Vector3.ClampMagnitude(p.T.position+dash*(10.4f*.36f/PI)*(Cos(PI*dashTravel)-Cos(PI*u)),11.3f);
        dashTravel=u;
    }
    // Time is measured on the same unscaled event clock as deflection, not in frames.
    float StaminaAt(double t)=>Mathf.Min(MaxStamina,balance+RecoveryRate*(float)System.Math.Max(0,t-recoverAt));
    void ResetStamina(){
        balance=MaxStamina;recoverAt=shortageUntil=perfectUntil=-100;dodgeReserved=false;
    }
    bool Spend(float cost,double t){
        if(lab&&endless)return true;
        float available=StaminaAt(t);
        if(available+.00001f<cost){shortageUntil=now+.19;return false;}
        balance=Mathf.Max(0,available-cost);recoverAt=t+RecoveryDelay;
        return true;
    }
    bool TryJump(){
        if(now<air+.65||!Spend(JumpCost,now))return false;
        air=now;return true;
    }
    static bool InBladeArc(Fighter attacker,Vector3 point){
        var line=point-attacker.T.position;
        return line.magnitude<=2.17f*attacker.T.localScale.x&&Vector3.Dot(attacker.T.forward,line.normalized)>=.39f;
    }
    bool TryDodge(double t,Vector3 direction){
        if(Done||t<p.stun||t<p.end||t<heal+HealTime||t<=dodge+.5||t<=air+.65)return false;
        // At low stamina only commit to a real incoming cut, never a free travel dash.
        bool threat=b.pending&&!GroundAttack(b.style)&&b.hit>=t&&b.hit-t<=GuardTiming.BaseWindow+1e-8
            &&(final||b.style==DrawCut||RushCut||InBladeArc(b,p.T.position)
                ||InBladeArc(b,p.T.position-b.T.forward*(LungeSpeed*(float)(b.hit-t))));
        if(StaminaAt(t)<DodgeCost&&!threat){shortageUntil=now+.19;return false;}
        dashTravel=0;dodgeOrigin=p.T.position;
        dodgeReserved=true;
        dash=direction.sqrMagnitude>.01f?direction:-p.T.forward;
        dodge=t;StopBlock(t);
        if(foley)foley.PlayOneShot(cues[3],.53f);
        return true;
    }
    // No other stamina action can start during the 360 ms dodge. Settle once
    // after processing contacts, so even a hitch cannot turn a perfect into a paid dodge.
    void SettleDodge(){
        if(!dodgeReserved)return;
        dodgeReserved=false;
        Spend(DodgeCost,dodge);
    }
    void AvoidCut(double t){
        bool perfect=t-dodge<=GuardTiming.BaseWindow+1e-8;
        if(perfect){dodgeReserved=false;perfectUntil=now+.23;}
        else SettleDodge();
        string label=perfect?"ESQUIVA PERFEITA":"ESQUIVA";
        detail=label+"   ·   "+((t-dodge)*1000).ToString("0.0")+" ms";
        Message(label,.36);
    }
    bool PlayerCut(){
        if(!Spend(AttackCost,now))return false;
        bool diving=variations&&now<=counterAir&&now<air+.65;
        if(CanFinish)p.Strike(now,LastCut,.207,.49);
        else if(diving)p.Strike(now,Descending,.174,.269);
        else p.Strike(now,attacks++%2,.245,.235);
        counterAir=-50;return true;
    }
    bool CrossBlades(double t){
        if(!variations||training||!p.pending||!b.pending||b.style>=Bell||p.style>=Descending||
            System.Math.Abs(p.hit-b.hit)>.042||Distance>2.17f||Blocking(t)||t<guard.Opens+guard.Window||
            Vector3.Dot(p.T.forward,Delta.normalized)<.39f||Vector3.Dot(b.T.forward,-Delta.normalized)<.39f)return false;
        p.pending=b.pending=false;
        p.deflected=b.deflected=t;
        p.end=t+.19;b.end=t+.29;combo=0;next=t+.38;
        Impact(false,false,true);Message("CHOQUE DE LÂMINAS",.42);
        // A weapon clash is not a blocked hit.
        return true;
    }
}
}
