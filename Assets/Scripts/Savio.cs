using UnityEngine;
using static UnityEngine.Mathf;

namespace MareDosSinos {
public sealed partial class Duel {
    bool savio;
    bool Savio=>savio&&!training;
    bool FastApproach=>Stage==2||Savio&&Stage==1;
    bool FinalRush=>Savio&&Stage==2;
    bool BellAllowed=>!FinalRush;
    double SequenceGap=>Savio?(Stage==0?.79:Stage==1?.33:.055):(Stage==0?.79:Stage==1?.54:.288);
    double AfterSpecial(double normal)=>!Savio||Stage==0?normal:Stage==1?.24:.065;

    // Ranges refer to the start of the tell, not the sword's contact radius.
    static readonly (int style,int phase,float reach)[] closers={
        (Sweep,0,6.6f),(Quake,1,8.4f),(DrawCut,2,18f)
    };
    readonly System.Random decisions=new System.Random();
    int MasterHealth=>Savio?350:250;
    float MasterGuard=>!Savio||Stage==0?100:Stage==1?150:300;
    float PosturePercent=>b.posture*100/MasterGuard;
    void SwitchDuel(){
        float fraction=b.posture/MasterGuard;
        int oldMax=b.maxHp;
        savio=!savio;
        b.maxHp=MasterHealth;
        // Preserve the current phase even if rounding lands exactly on a threshold.
        int floor=Stage==0?b.maxHp*7/10+1:Stage==1?b.maxHp*4/10+1:1;
        b.hp=Max(floor,RoundToInt((float)b.hp*b.maxHp/oldMax));
        b.posture=fraction*MasterGuard;
        ResetPursuit();
    }

    float closeWait,burstWait;
    const int RushRight=16,RushLeft=17;
    const double Commit=.12;
    bool RushCut=>form==RushRight||form==RushLeft;
    Vector3 rushOrigin,rushAim;
    bool committed,leftCut;
    void StartRush(){
        leftCut=!leftCut;
        form=leftCut?RushLeft:RushRight;
        var cut=forms[form].steps[0];
        rushOrigin=b.T.position;committed=false;
        // Longer crossings need extra travel time. The last 120 ms never track.
        double delay=cut.ms*.001+Max(0,Distance-7.5f)/24;
        b.Strike(now,cut.cut,delay,.28);
        combo=0;retreat=sprintLeft=flightTime=0;counterUntil=-1;
        burstWait=.78f;next=b.end+SequenceGap;
        exchanges++;untilDraw--;groundWait--;
        if(foley)foley.PlayOneShot(cues[3],.32f);
    }
    void MoveRush(double t){
        float u=Clamp01((float)((t-b.start)/(b.hit-b.start-Commit)));
        if(!committed){
            Vector3 line=p.T.position-rushOrigin;
            Vector3 heading=line.sqrMagnitude>.0001f?line.normalized:b.T.forward;
            rushAim=rushOrigin+heading*Max(0,line.magnitude-1.88f);
            b.T.forward=heading;
            committed=u>=1;
        }
        float v=Clamp01((float)(1-(b.hit-t)/Commit));
        // Decelerate into the forward step of the cut, without a stationary wind-up.
        float blend=u*(1+.8f*(1-u));
        b.T.position=Vector3.ClampMagnitude(Vector3.Lerp(rushOrigin,rushAim,blend)
            +b.T.forward*(.65f*v*(1+.32f*(1-v))),11.3f);
    }
    int lastCloser;
    void ResetPursuit(){
        leftCut=false;burstWait=closeWait=0;lastCloser=-1;
    }
    void TrackSpecial(int style){
        if(!Savio)return;
        lastCloser=style;
        closeWait=Stage==0?3.9f:Stage==1?3.25f:2.25f;
    }
    int PickCloser(float distance,float chance,float choice){
        float probability=Lerp(.26f,.81f,InverseLerp(3,7,distance));
        if(chance>=probability)return -1;
        int count=0;
        foreach(var move in closers)
            if(Stage>=move.phase&&distance<=move.reach&&move.style!=lastCloser)count++;
        if(count==0){
            foreach(var move in closers)
                if(Stage>=move.phase&&distance<=move.reach)return move.style;
            return -1;
        }
        int index=Min(count-1,(int)(choice*count));
        foreach(var move in closers)
            if(Stage>=move.phase&&distance<=move.reach&&move.style!=lastCloser&&index--==0)return move.style;
        return -1;
    }
    bool Pursue(float dt,bool sees){
        if(!Savio)return false;
        if(!sees||Distance<3.15f)return false;
        combo=0;
        if(now>=next&&now>=counterUntil&&closeWait<=0){
            // One roll per decision, independent of render rate.
            closeWait=.85f;
            int style=PickCloser(Distance,(float)decisions.NextDouble(),(float)decisions.NextDouble());
            if(style==DrawCut){StartDraw();return true;}
            if(GroundAttack(style)){StartGround(style);return true;}
        }
        if(!FinalRush||burstWait>0||Distance<3.45f||now<next||now<counterUntil)return false;
        StartRush();
        return true;
    }
}
}
