using UnityEngine;
using static UnityEngine.Mathf;

namespace MareDosSinos {
public sealed partial class Duel {
    double unveilStart;
    bool revealQueued,revealing;
    const double UnveilDuration=.69;
    float Unveil=>Stage!=2||revealQueued?0:revealing?Clamp01((float)((now-unveilStart)/UnveilDuration)):1;
    bool UpdateReveal(){
        if(revealing){
            if(now<unveilStart+UnveilDuration)return true;
            revealing=false;
        }
        if(b.pending||now<b.stun||now<b.end||now<restUntil)return false;
        if(revealQueued){
            revealQueued=false;revealing=true;unveilStart=now;
            combo=0;next=now+UnveilDuration+.08;return true;
        }
        return false;
    }
}
}
