using UnityEngine;
using static UnityEngine.Mathf;
namespace MareDosSinos {
internal sealed partial class Lacquer {
    // Closed, tapered sweep along a cubic centre line. Parallel transport the width axis.
    public void Tress(string hex,Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 across,float radius){
        int start=vertices.Count;
        var color=Meadow.Tint(hex).linear;
        for(int j=0;j<=12;j++){
            float t=j/12f,u=1-t;
            var pos=a*(u*u*u)+b*(3*u*u*t)+c*(3*u*t*t)+d*(t*t*t);
            var tangent=((b-a)*(u*u)+(c-b)*(2*u*t)+(d-c)*(t*t)).normalized;
            across=Vector3.ProjectOnPlane(across,tangent).normalized;
            Vector3 normal=Vector3.Cross(tangent,across);
            float w=radius*(.018f+Pow(Max(0,Sin(PI*t)),.65f));
            for(int k=0;k<8;k++){
                float angle=k*PI*.25f;
                vertices.Add(pos+w*(across*Cos(angle)+normal*(.55f*Sin(angle))));
                colors.Add(color);
                if(j>0)Quad(start+(j-1)*8+k,start+(j-1)*8+(k+1)%8,8);
            }
        }
    }
}
internal sealed partial class Duelist {
    sealed class Chain {
        public Transform baseJoint,hinge,tip;
    }
    readonly Chain[] arms=new Chain[2],legs=new Chain[2];
    Transform pelvis,spine,chest,neck;
    static Transform Joint(Transform parent,string name){
        var joint=new GameObject(name).transform;joint.SetParent(parent,false);
        return joint;
    }
    void Skeleton(){
        pelvis=Joint(rig,"Quadril");spine=Joint(pelvis,"Coluna");chest=Joint(spine,"Tórax");neck=Joint(chest,"Pescoço");
        body.SetParent(chest,false);head.SetParent(neck,false);
        for(int j=0;j<2;j++){
            string side=j==0?" E":" D";
            Chain Link(Transform parent,string a,string b,string c,Transform first,Transform second,Transform tip){
                var chain=new Chain();
                chain.baseJoint=Joint(parent,a+side);chain.hinge=Joint(chain.baseJoint,b+side);chain.tip=Joint(chain.hinge,c+side);
                first.SetParent(chain.baseJoint,false);second.SetParent(chain.hinge,false);tip.SetParent(chain.tip,false);
                return chain;
            }
            arms[j]=Link(chest,"Ombro","Cotovelo","Pulso",upper[j],lower[j],hand[j]);
            legs[j]=Link(pelvis,"Coxa","Joelho","Tornozelo",thigh[j],calf[j],foot[j]);
        }
    }
    void Torso(Vector3 hip,Quaternion bend,Quaternion gaze){
        pelvis.localPosition=hip;
        pelvis.localRotation=Quaternion.Slerp(Quaternion.identity,bend,.22f);
        spine.localPosition=Y*.103f;
        spine.localRotation=Quaternion.Slerp(Quaternion.identity,bend,.41f);
        chest.localPosition=Y*.194f;
        chest.localRotation=Quaternion.Slerp(Quaternion.identity,bend,.37f);
        body.localPosition=-Y*.297f;body.localRotation=Quaternion.identity;
        neck.localPosition=V(0,.216f,.012f);
        neck.localRotation=Quaternion.Slerp(Quaternion.identity,gaze,.55f);
        head.localPosition=V(0,.098f,.012f);head.localRotation=Quaternion.Slerp(Quaternion.identity,gaze,.45f);
    }
    void Segment(Transform joint,Transform skinPart,Vector3 top,Vector3 bottom,float length){
        Vector3 v=top-bottom;
        joint.SetPositionAndRotation(rig.TransformPoint(top),rig.rotation*Quaternion.FromToRotation(Y,v));
        skinPart.localPosition=Y*(-.5f*v.magnitude);
        skinPart.localRotation=Quaternion.identity;
        float cut=master&&(skinPart==lower[0]||skinPart==lower[1])?.83f:1;
        skinPart.localScale=V(cut,(v.magnitude+.024f)/length,cut);
    }
    void Limb(Chain chain,Transform first,Transform second,Vector3 a,Vector3 b,Vector3 c,float l0,float l1,Quaternion endRotation){
        Segment(chain.baseJoint,first,a,b,l0);Segment(chain.hinge,second,b,c,l1);
        chain.tip.SetPositionAndRotation(rig.TransformPoint(c),rig.rotation*endRotation);
    }
    void AdjustHands(){
        for(int i=0;i<2;i++){
            var chain=arms[i];
            Vector3 fist=rig.InverseTransformPoint(sword.TransformPoint(i==0?-Y*.144f:Vector3.zero));
            Vector3 shoulder=rig.InverseTransformPoint(chain.baseJoint.position);
            var elbow=Hinge(shoulder,fist,V((2*i-1)*.87f,-1,-.36f),.327f);
            Grip(i,shoulder,elbow,fist,sword.localRotation,0,1,true);
        }
    }
}
}
