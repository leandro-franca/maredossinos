using UnityEngine;
using static UnityEngine.Mathf;
namespace MareDosSinos {
public sealed partial class Duel {
    void Afterglow(float age,Vector3 right,Vector3 up){
        if(age>=0&&age<.37f&&!blood){
            float fade=1-age/.37f;
            if(hitKind==1){
                // Two fine rotating arcs open away from the deflection.
                // Splinters fan out and bounce once on the stone path.
                for(int j=0;j<13;j++){
                    float a=2.39996f*j;
                    float fall=3.8f+.41f*(j%6);
                    float when=2*Max(0,origin.y)/(Sqrt(fall*fall+28*Max(0,origin.y))+fall);
                    float dt=age-when;
                    var drift=new Vector3(Sin(a),0,Cos(a))*(1.4f+.41f*(j%5));
                    var point=origin+drift*(age-.24f*Max(0,dt));
                    point.y=.024f+(dt<0?origin.y-age*(fall+7*age):dt*(1.8f-9*dt));
                    if(point.y<.018f)continue;
                    var trail=point-(drift+U*(dt<0?-fall:1.8f-18*dt))*.013f;
                    trail.y=Max(.024f,trail.y);
                    Stroke(trail,point,.014f*fade+.004f,new Color(1,.391f,.047f,fade*2));
                }
                // Thin copper filaments peel away from the white contact in two fans.
                for(int fan=-1;fan<=1;fan+=2){
                    for(int i=0;i<8;i++){
                        float t=age/(.205f+.019f*i);
                        if(t>=1)continue;
                        float angle=(.16f+.104f*i)*(b.style==1?-1:1);
                        var flight=right*(fan*Cos(angle))+up*(Sin(angle)*fan+.21f);
                        Vector3 AtTime(float u)=>origin+flight*((1.17f+.41f*Sin(i*3.3f))*u*(1-.32f*u))
                            -U*(.56f*u*u)+up*(.037f*Sin(u*5+i)*u);
                        float opacity=(1-t)*(.91f+.34f*Sin(68*age+i));
                        var tip=AtTime(t);
                        Stroke(AtTime(Max(0,t-.135f)),tip,.009f+.006f*fade,new Color(1,.35f,.033f,opacity));
                        Stroke(tip-.023f*flight,tip+.012f*flight,.009f,new Color(1,.91f,.54f,opacity*2));
                    }
                }
                float radius=.19f+.88f*(1-Pow(fade,4));
                for(int j=0;j<2;j++){
                    float a0=PI*j+.24f+age*3;
                    for(int i=0;i<20;i++){
                        float a=a0+i*.084f;
                        Vector3 At(float t)=>origin+radius*(right*Cos(t)+up*Sin(t)*.81f);
                        Stroke(At(a-.051f),At(a+.11f),.029f*fade,new Color(1,.53f,.126f,fade*Sin(PI*i/20)*1.38f));
                    }
                }
                // Glints travel out along each blade following a successful parry.
                if(!classic)foreach(var fighter in pair){
                    Vector3 point=Vector3.Lerp(origin,fighter.art.Tip,1-fade*fade);
                    Stroke(point-right*.29f,point+right*.29f,.034f,new Color(1,.87f,.47f,fade*2));
                    Stroke(point-up*.103f,point+up*.103f,.012f,new Color(1,.98f,.83f,fade*2));
                }
            }else if(hitKind==3){
                for(int j=-1;j<=1;j+=2){
                    var axis=(right+up*j)*.52f;
                    Stroke(origin-axis,origin+axis,.06f*fade,new Color(.52f,.79f,1,fade*1.4f));
                }
            }
            for(int i=0;i<(hitKind==1?22:7);i++){
                float t=age*(1.1f+.12f*(i%4));
                var c=origin+stars[i]*t*.4f-U*(t*t*6.5f);
                float size=.019f+.027f*fade;
                Stroke(c-right*size,c+right*size,.017f,new Color(1,.51f,.15f,fade*2));
            }
        }
        float elapsed=(float)(now-waveTime);
        if(elapsed>=0&&elapsed<.56f){
            float front=Clamp01(elapsed/.32f);
            if(front<1){
                float radius=QuakeRadius*(1-Pow(1-front,3));
                for(int i=0;i<68;i++){
                    if(i%7==0)continue;
                    float a=i*2*PI/68;
                    Vector3 radial=new Vector3(Cos(a),0,Sin(a));
                    Vector3 tangent=new Vector3(-Sin(a),0,Cos(a));
                    Vector3 c=wave.position+radial*(radius*(.89f+.031f*Sin(i*1.7f)));
                    c.y=.084f+.043f*Sin(i*2.61f);
                    Stroke(c-tangent*radius*.033f,c+tangent*radius*.047f,.026f,
                        new Color(1,.767f,.404f,(1-front)*1.3f));
                }
            }
            for(int j=0;j<48;j++){
                float a=j*2.39996f;
                float t=elapsed/.56f;
                var d=new Vector3(Sin(a),0,Cos(a));
                var pos=wave.position+d*(.32f+(QuakeRadius-.32f)*(1-Pow(1-t,4)));
                pos.y=.048f+(.17f+.08f*(j%4))*Sin(t*PI);
                Stroke(pos-d*.16f,pos+d*.25f,.071f*(1-t),new Color(.95f,.52f,.23f,1-t));
            }
        }
    }
}
}
