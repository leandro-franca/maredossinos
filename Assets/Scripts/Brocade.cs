using UnityEngine;
using static UnityEngine.Mathf;
namespace MareDosSinos {
internal sealed partial class Duelist {
    const int Strips=88,Rows=13;
    Mesh hem;
    Vector3[] pleats;
    float trailing;
    float formerJump,hemLag,hemRate;
    Color[] hemInk;
    Color robeTone,paintedTone;
    Vector3 paintedKey;
    static readonly Vector3 eveningKey=new Vector3(-.27f,.46f,.96f).normalized;
    // Smooth velocity response keeps the skirt descending briefly after the hip stops.
    void FollowJump(float jump,float dt){
        float velocity=dt>.0001f?Clamp((jump-formerJump)/dt,-8,8):0;
        formerJump=jump;
        float lift=Clamp01(jump*2.7f);
        float goal=lift*(.049f-.014f*velocity);
        int count=Max(1,CeilToInt(dt*120));
        float h=dt/count;
        for(int n=0;n<count;n++){
            hemRate+=h*(342*(goal-hemLag)-23*hemRate);
            hemLag+=h*hemRate;
        }
    }
    Transform Robe(){
        var obj=Joint(rig,master?"Quimono de folhas de ouro":"Túnica de viagem");
        hem=new Mesh{name="Pregas"};hem.MarkDynamic();
        pleats=new Vector3[(Rows+1)*(Strips+1)];
        var cols=new Color[pleats.Length];var uv=new Vector2[cols.Length];var ids=new int[Rows*Strips*6];
        var dye=Meadow.Tint(blue).linear;
        if(master){hemInk=cols;robeTone=dye;dye.a=0;}
        for(int j=0;j<=Rows;j++)for(int i=0;i<=Strips;i++){
            int k=j*(Strips+1)+i;
            cols[k]=dye;uv[k]=new Vector2(i/(float)Strips,2+j/(float)Rows);
            if(j==Rows||i==Strips)continue;
            int m=(j*Strips+i)*6;
            ids[m]=k;ids[m+1]=k+Strips+1;ids[m+2]=k+1;
            ids[m+3]=k+1;ids[m+4]=k+Strips+1;ids[m+5]=k+Strips+2;
        }
        hem.vertices=pleats;hem.uv=uv;hem.colors=cols;hem.triangles=ids;
        obj.gameObject.AddComponent<MeshFilter>().sharedMesh=hem;
        Painted(obj.gameObject.AddComponent<MeshRenderer>());
        hem.bounds=new Bounds(V(0,-.49f,0),V(3.9f,2.7f,3.4f));
        if(master)MakeWrap(obj);
        return obj;
    }
    void Drape(float time,float dt,float force,float jump,float turn){
        trailing=Lerp(trailing,turn*.006f+sway*.8f,1-Exp(-6*dt));
        var left=rig.InverseTransformPoint(legs[0].hinge.position)-coat.localPosition;
        var right=rig.InverseTransformPoint(legs[1].hinge.position)-coat.localPosition;
        float length=master?Clamp(coat.localPosition.y-jump-.035f,.34f,.91f):.223f;
        if(master)FollowJump(jump,dt);
        var sun=master?coat.InverseTransformDirection(eveningKey):Vector3.zero;
        bool relight=master && (robeTone!=paintedTone || (sun-paintedKey).sqrMagnitude>.000076f);
        for(int i=0;i<=Strips;i++){
            float a=i*2*PI/Strips-.29f;
            float x=Sin(a),z=Cos(a);
            Vector3 knee=x>0?right:left;
            float flounce=Sin(time*3.1f+2*a)+.48f*Sin(time*5-3*a);
            float reach=master?.505f+.078f*drive+.07f*force:.287f;
            float h=length-(master?.017f:.021f)*flounce-.032f*drive;
            float ridge=.059f*Sin(a*11)+.015f*Sin(a*18);
            float pleat=.043f*Sin(a*11+.72f+trailing)+.026f*Cos(a*19);
            float light=Clamp01(.5f+.54f*(sun.x*x+sun.z*z));
            float billow=hemLag*(.81f-.26f*z+.14f*Sin(4*a+trailing));
            float settleSpread=landingTilt*(.108f-.041f*z);
            for(int j=0;j<=Rows;j++){
                float u=j/(float)Rows,w=u*u;
                float r=.155f+(reach-.155f)*(master?u*(.78f+.22f*u):u)+u*Lerp(ridge,pleat,u);
                float y=.016f-u*(h+.016f);
                if(master)y+=w*(.037f*Max(0,x)*Sin(time*2.3f+a)+.043f*force*Cos(3*a));
                else y+=w*.027f*Sin(a*5+.3f);
                float forward=z*(r-.03f)-w*(.093f+drive*.18f);
                float outwards=x*r-w*((master?.127f:.061f)+.027f*flounce+trailing*.23f);
                if(master){
                    float gust=.5f+.28f*Sin(time*2.1f-.73f*u)+.22f*Sin(time*3.4f+a);
                    float train=Max(0,-z)*w*w;
                    forward-=train*(.069f+.088f*drive+.045f*gust);
                    float freeEdge=w*Max(0,x)*(.063f+gust*.131f+.057f*force);
                    outwards+=freeEdge;
                    y+=freeEdge*(.43f+.21f*Sin(4*a+time*3));
                    // Let the bottom pleats fan out instead of compressing against the floor.
                    y+=w*(billow+.018f*landingTilt*Sin(5*a));
                    float floor=.014f-coat.localPosition.y;
                    float excess=Max(0,floor+.022f-y);
                    float fan=w*(settleSpread+.56f*billow+.63f*excess);
                    outwards+=x*fan;
                    forward+=z*fan;
                    y=Max(y,floor);
                    if(relight){
                        float rim=light*light*w;
                        float value=(.82f+.32f*light)*(1-.18f*w+.075f*Sin(a*11+u*.82f));
                        hemInk[j*(Strips+1)+i]=new Color(
                            robeTone.r*value+.023f*rim,robeTone.g*value+.011f*rim,
                            robeTone.b*(value+.105f*(1-light))+.006f*rim,1);
                    }
                    float nearest=1-Clamp01(Abs(y-knee.y)/.38f);
                    float bulge=nearest*nearest*(3-2*nearest);
                    forward+=Max(0,knee.z+.146f-forward)*bulge*SmoothStep(0,1,Clamp01(z*2));
                    outwards+=x*Max(0,Abs(knee.x)+.132f-r)*bulge;
                }else{
                    y+=w*(.069f*z+.031f*Sin(3*a)+.079f*Max(0,-x)*Max(0,-z)+.044f*drive);
                    outwards+=.028f*w*Sin(4*a+.33f+trailing);
                    forward-=w*(.056f*Sin(time*3.2f+a)+.037f*response[4].y);
                    forward+=Max(0,z)*w*.059f;
                }
                pleats[j*(Strips+1)+i]=V(outwards,y,forward);
            }
        }
        if(master){
            FlutterWrap(time,force);
            if(relight){
                hem.SetColors(hemInk);
                paintedTone=robeTone;
                paintedKey=sun;
            }
        }
        hem.SetVertices(pleats,0,pleats.Length,UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
        hem.RecalculateNormals();
    }
}
}
