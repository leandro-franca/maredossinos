using UnityEngine;
using static UnityEngine.Mathf;

namespace MareDosSinos {
public sealed partial class Duel {
    // Timestamped samples keep the same trail duration at 60 and 165 Hz.
    sealed class Arc {
        public readonly Vector3[] blade=new Vector3[28],guard=new Vector3[28];
        public readonly double[] when=new double[28];
        public int index,count;
    }
    readonly Arc playerArc=new Arc(),masterArc=new Arc();
    void WindAndSteel(){
        Vector3 eye=cam.transform.position;
        Vector3 wind=new Vector3(-.75f,.21f,-.37f);
        float t=Time.time;
        for(int j=0;j<180;j++){
            Vector3 seed=new Vector3(Repeat(j*1.117f-t*.81f,23)-11.5f,
              .16f+Repeat(j*.742f,3)+.31f*Sin(j+t*1.3f),
              Repeat(j*5.43f-t*.42f,23)-11.5f);
            float d=(seed-eye).sqrMagnitude;
            if(d<8||d>245||Vector3.Dot(cam.transform.forward,seed-eye)<2)continue;
            float bright=(.48f+.37f*Sin(j*5+t*2.4f))*Clamp01((d-8)/19f);
            if(j%4==0){
                var drift=cam.transform.right*Cos(t*4+j)+Vector3.up*Sin(t*2+j);
                seed+=drift*.039f;
                Stroke(seed-drift*.02f,seed+drift*.022f,.006f,new Color(1,.76f,.46f,bright));
                continue;
            }
            Stroke(seed,seed+wind*.049f,.009f,new Color(1,.59f,.23f,bright));
        }
        if(classic)return;
        Trace(p,playerArc);if(!final&&!ritual)Trace(b,masterArc);
    }
    void Trace(Fighter f,Arc arc){
        if(f.hit<0||now<f.hit-.16||now>f.hit+.23||f.deflected>=f.start||now<f.stun){
            arc.count=0;return;
        }
        int N=arc.when.Length;
        int k=arc.index;
        if(arc.count==0||now>arc.when[k]+.002){
            k=arc.index=(arc.index+1)%N;
            arc.when[k]=now;arc.blade[k]=f.art.Tip;arc.guard[k]=f.art.Heel;
            arc.count=Min(N,arc.count+1);
        }
        for(int j=1;j<arc.count;j++){
            int prev=(k+N-1)%N;
            float fade=1-(float)(now-arc.when[prev])/.086f;
            if(fade<=0)break;
            Vector3 a=arc.blade[k],v=arc.blade[prev]-a;
            if(v.sqrMagnitude>.0001f&&v.sqrMagnitude<1.62f){
                if(Edition.Level>=17){
                    var tint=showAssists&&f==b&&Danger(f.style)?new Color(1,.156f,.046f,.36f*fade):new Color(.84f,.78f,.67f,.163f*fade);
                    var inner=Vector3.Lerp(a,arc.guard[k],.14f);
                    var last=Vector3.Lerp(arc.blade[prev],arc.guard[prev],.14f);
                    Vector3 flow=last-inner;
                    if(j%2==1&&v.sqrMagnitude>.001f){
                        var grain=Vector3.Lerp(a,arc.guard[k],.32f);
                        Stroke(grain-.43f*flow,grain+flow*1.85f,.027f*fade,new Color(.98f,.74f,.54f,.19f*fade));
                    }
                    Stroke(inner-flow*.22f,last+flow*.08f,.094f*fade,tint);
                }
                if(f==b&&f.style==4){
                    // The draw leaves a thin cold edge inside the warm streak.
                    Vector3 steel=Vector3.Lerp(a,arc.guard[k],.24f);
                    Vector3 end=Vector3.Lerp(arc.blade[prev],arc.guard[prev],.24f);
                    Stroke(steel,end,.024f*fade,new Color(.57f,.75f,1,.74f*fade));
                }
                Stroke(a-v*.36f,a+v*1.36f,.053f,new Color(.94f,.68f,.41f,.22f*fade));
                Stroke(a-v*.25f,a+v*1.25f,.014f,new Color(1,.92f,.78f,.6f*fade));
            }
            k=prev;
        }
    }
}
}
