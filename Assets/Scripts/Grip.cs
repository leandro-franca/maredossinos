using UnityEngine;
using static UnityEngine.Mathf;
namespace MareDosSinos {
internal sealed partial class Duelist {
    float cuffWind;
    readonly float[] roll=new float[2];
    readonly bool[] hasGrip=new bool[2];
    static readonly int ReleaseHand=Shader.PropertyToID("_ReleaseHand");
    // A palm wraps around the handle. Only the wrist socket belongs to the sleeve.
    void Grip(int i,Vector3 shoulder,Vector3 elbow,Vector3 fist,Quaternion basis,float free,float pressure,bool correction=false){
        int sign=i*2-1;
        Vector3 local=Quaternion.Inverse(basis)*(elbow-fist);
        float projection=local.x*local.x+local.z*local.z;
        float target=Atan2(-local.x,-local.z)*Rad2Deg+sign*19;
        if(!hasGrip[i]){
            roll[i]=target;hasGrip[i]=true;
        }else if(!correction){
            // Relax during idle motion and follow the handle closely on contact.
            float rate=Lerp(24,43,Clamp01(pressure));
            float factor=(1-Exp(-rate*Min(.05f,Time.unscaledDeltaTime)))*Ease(projection/.009f);
            roll[i]+=Clamp(DeltaAngle(roll[i],target),-65,65)*factor;
        }
        Quaternion pose=basis*Quaternion.AngleAxis(roll[i],Y);
        if(free>0){
            Vector3 reach=(fist-elbow).normalized;
            var up=Vector3.ProjectOnPlane(Y,reach);
            if(up.sqrMagnitude>.001f)
                pose=Quaternion.Slerp(pose,Quaternion.LookRotation(reach,up),free);
        }
        var wrist=fist+pose*V(sign*.023f,-.006f,-.048f);
        var chain=arms[i];
        Limb(chain,upper[i],lower[i],shoulder,elbow,wrist,.32f,.305f,pose);
        chain.tip.position=rig.TransformPoint(fist);
        if(master){
            var cuff=lower[i];
            // Pull the cuff back toward the elbow, keeping the knuckles clear in a cut.
            float gather=.065f+.073f*Abs(cuffWind)+.046f*pressure;
            cuff.localPosition*=1-gather;
            cuff.localScale=Vector3.Scale(cuff.localScale,V(1,1-gather,1));
            cuff.localRotation=Quaternion.AngleAxis((i==1?17:-12)*cuffWind,Y);
            cuff.localScale=Vector3.Scale(cuff.localScale,V(1+.065f*Abs(cuffWind),1,1-.032f*cuffWind));
        }
        hand[i].localScale=V(1-.029f*pressure,.984f,1-.034f*pressure);
        if(i==0)silk.SetFloat(ReleaseHand,master?free*(1-.57f*Sin(PI*Pull)):.42f*free);
    }
}
}
