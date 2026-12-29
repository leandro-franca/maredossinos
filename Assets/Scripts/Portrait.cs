using UnityEngine;
using static UnityEngine.Mathf;
namespace MareDosSinos {
internal sealed partial class Duelist {
    Transform brows,eyes,fringe,backHair;
    Transform looseLocks,veil,flyaways,templeLocks;
    float tension;
    float tuftAngle,tuftSpeed,impactFocus;
    public float VeilProgress;
    float Pull=>Ease((VeilProgress-.29f)/.42f);
    // The two layers of the folded blindfold unroll into a strip of linen.
    Mesh trailingLinen;
    MeshRenderer linenRenderer;
    const int LinenRows=25;
    readonly Vector3[] linenPoints=new Vector3[4*LinenRows];
    void SewLinen(Transform skull){
        var knot=Joint(skull,"Linho ao vento");
        trailingLinen=new Mesh{name="Ponta da venda"};
        trailingLinen.MarkDynamic();
        var indices=new int[(LinenRows-1)*18];
        var palette=new Color[linenPoints.Length];
        var tags=new Vector2[palette.Length];
        for(int i=0;i<LinenRows;i++)for(int j=0;j<4;j++){
            int a=i*4+j;
            palette[a]=Meadow.Tint(j==0||j==3?"996A4D":j==1?"DFC19C":"ECD2B4").linear;
            tags[a]=new Vector2(0,-1);
            if(i==LinenRows-1||j==3)continue;
            int k=(3*i+j)*6;
            indices[k]=a;indices[k+1]=a+4;indices[k+2]=a+1;
            indices[k+3]=a+1;indices[k+4]=a+4;indices[k+5]=a+5;
        }
        trailingLinen.vertices=linenPoints;trailingLinen.colors=palette;
        trailingLinen.uv=tags;trailingLinen.triangles=indices;
        trailingLinen.bounds=new Bounds(Vector3.zero,Vector3.one*4);
        knot.gameObject.AddComponent<MeshFilter>().sharedMesh=trailingLinen;
        linenRenderer=knot.gameObject.AddComponent<MeshRenderer>();
        linenRenderer.sharedMaterial=silk;linenRenderer.enabled=false;
    }
    void ReleaseLinen(){
        float spread=Ease((VeilProgress-.49f)/.25f);
        bool visible=spread>0&&VeilProgress<.999f;
        if(linenRenderer.enabled!=visible)linenRenderer.enabled=visible;
        if(!visible)return;
        float flight=Ease((VeilProgress-.72f)/.28f);
        float width=.041f*spread*(1-Ease((VeilProgress-.87f)/.13f));
        for(int row=0;row<LinenRows;row++){
            float t=row/(LinenRows-1f),a=7*t-9*VeilProgress;
            var center=veil.localPosition+spread*V(-.51f*t+.048f*t*Sin(a),
                t*(.164f+.22f*flight)+.078f*Sin(t*PI)*Sin(a),.067f*t*Cos(a));
            float twist=.79f*Sin(.75f*a)+.11f;
            var across=V(.155f,Cos(twist),Sin(twist))*width*(.69f+.31f*t);
            for(int j=0;j<4;j++)linenPoints[row*4+j]=center+across*(j==0?-1:j==1?-.86f:j==2?.86f:1);
        }
        trailingLinen.SetVertices(linenPoints,0,linenPoints.Length,UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
        trailingLinen.RecalculateNormals();
    }
    void Unwrap(){
        float u=Pull;
        bool bare=VeilProgress>.49f;
        if(eyes.gameObject.activeSelf!=bare)silk.SetFloat(Uncovered,bare?1:0);
        if(eyes.gameObject.activeSelf!=bare){eyes.gameObject.SetActive(bare);brows.gameObject.SetActive(bare);}
        if(veil.gameObject.activeSelf!=(VeilProgress<.99f))veil.gameObject.SetActive(VeilProgress<.99f);
        veil.localPosition=V(-.365f*u-.32f*Ease((VeilProgress-.72f)/.28f),-.24f*u*u-.52f*Ease((VeilProgress-.74f)/.26f),.16f*Sin(PI*u)+.154f*u);
        ReleaseLinen();
        veil.localRotation=Quaternion.Euler(15*u,0,-70*u);
        veil.localScale=V(1-.33f*u,1,.999f-.87f*u)*(1-Ease((VeilProgress-.82f)/.18f));
    }
    float focusBlend,flinch,glance;
    static readonly int Uncovered=Shader.PropertyToID("_Uncovered");
    static readonly int Expression=Shader.PropertyToID("_Expression");
    void FinishingTouches(Transform skull){
        var detail=New(skull,"Traços");
        if(master){
            SewLinen(skull);
            var linen=New(veil,"Linho");
            // Frayed edges of linen, traced around the face rather than through it.
            for(int j=0;j<3;j++){
                var line=new Vector3[39];
                for(int k=0;k<line.Length;k++){
                    float angle=(k/38f-.5f)*2.81f;
                    float y=-.029f+j*.025f+.006f*Sin(angle)+.004f*Cos(2*angle+j);
                    line[k]=V((.167f+j*.002f)*Sin(angle),y,(.181f+j*.002f)*Cos(angle));
                }
                linen.Cord(j==1?"C1A58A":"ECD6B8",.00145f,line);
            }
            linen.Bake();
            for(int s=-1;s<=1;s+=2){
                detail.Tress("B17C61",V(s*.033f,-.061f,.156f),V(s*.052f,-.068f,.158f),
                    V(s*.067f,-.089f,.134f),V(s*.068f,-.103f,.119f),X,.0011f);
                detail.Tress("B27557",V(s*.058f,-.052f,.148f),V(s*.084f,-.058f,.135f),
                    V(s*.097f,-.055f,.122f),V(s*.102f,-.05f,.115f),Y,.0016f);
            }
        }else{
            for(int s=-1;s<=1;s+=2){
                detail.Tress("C38063",V(s*.045f,-.026f,.162f),V(s*.063f,-.028f,.154f),
                    V(s*.085f,-.023f,.142f),V(s*.091f,-.02f,.131f),Y,.0017f);
                for(int k=0;k<3;k++){
                    float x=.064f+.009f*k;
                    detail.Bead("BB765B",V(s*x,-.041f+.003f*Sin(k*4+s),.162f-1.61f*x*x),.0016f,.0014f,.002f,7);
                }
            }
        }
        detail.Bake();
        var strands=New(skull,"Fios soltos");
        for(int s=-1;s<=1;s+=2)for(int j=0;j<4;j++){
            float f=j*.009f;
            string tint=master?(j==0?"B49480":"F5E1C5"):(j==0?"49323B":"241D2A");
            strands.Tress(tint,V(s*(.119f+f),.131f,.102f),V(s*(.156f+f),.067f,.156f-f),
                V(s*(.197f+f),-.039f,.071f),V(s*(.134f+f),-.102f-f*1.9f,.097f+f),X,master?.0017f+.00055f*j:.0024f+.001f*j);
        }
        looseLocks=strands.Bake();
    }
    void WindLocks(){
        var locks=New(backHair,"Mechas ao vento");
        if(master){
            for(int side=-1;side<=1;side+=2){
                var a=V(.03f,.181f,.12f);
                for(int i=0;i<3;i++){
                    float f=i*.012f;
                    locks.Tress(i==1?"FFEDD0":"AE8B74",a+Y*f,V(side*.114f,.199f-f,.181f),
                        V(.184f*side,.065f+f,.108f),V(.173f*side,.036f+f,-.056f),Y,.0024f);
                }
                locks.Tress("F5DEC1",V(.129f*side,.115f,.098f),V(.214f*side,.061f,.089f),
                    V(.169f*side,-.067f,.092f),V(.191f*side,-.104f,.069f),X,.007f);
            }
        }else{
            for(int i=0;i<11;i++){
                float f=i/10f;
                var root=V(.059f-.22f*f,.132f,-.146f);
                var tip=V(-.22f-.138f*f,-.161f+.154f*f+.026f*Sin(i*3),-.145f+.055f*f);
                var middle=V(-.108f-.159f*f,-.198f+.142f*f,-.272f+.037f*f);
                locks.Tress(i%2==0?"211A22":"30232D",root,V(-.061f-f*.139f,.058f,-.256f),middle,tip,Y,.012f+.009f*Sin(i*6.7f));
            }
        }
        templeLocks=locks.Bake();
        var tips=New(backHair,"Fios de contraluz");
        for(int i=0;i<7;i++){
            float f=i/6f;
            if(master){
                float sign=i%2==0?1:-1;
                tips.Tress(i%3==0?"C19773":"F7DFBC",
                    V(sign*.061f,.18f,.071f),V(sign*(.184f+f*.041f),.189f,.119f),
                    V(sign*.195f,.019f,.094f-.063f*f),V(sign*(.204f+.038f*f),-.077f+.073f*f,-.055f),X,.0021f);
            }else{
                // Warm, fine contours leave the silhouette at different heights.
                tips.Tress(i==3?"56353A":"251C29",
                    V(.063f-.152f*f,.092f,-.153f),V(-.058f-.221f*f,.01f,-.31f),
                    V(-.197f-.134f*f,-.227f+.188f*f,-.247f),V(-.255f-.152f*f,-.137f+.169f*f+.023f*Sin(i*2),-.122f),Y,.0027f+.0013f*Cos(i*4));
            }
        }
        flyaways=tips.Bake();
    }
    void HairMotion(float time,float turn,float air,float pain,float effort,float snap){
        float breeze=Sin(time*3.6f)+.39f*Sin(time*5.71f);
        float dt=Min(Time.unscaledDeltaTime,.05f);
        focusBlend=Lerp(focusBlend,Clamp01(.91f*effort+snap+.31f*guardBlend),1-Exp(-18*dt));
        flinch=Lerp(flinch,pain,1-Exp(-24*dt));
        glance=Lerp(glance,Clamp(-turn*.021f-.21f*weightShift,-1,1),1-Exp(-21*dt));
        if(master)focusBlend=Max(.65f+.28f*(1-Ease((VeilProgress-.5f)*2)),focusBlend);
        float glanceBeat=Sin(time*2.41f)+.32f*Sin(time*5.71f);
        float reveal=master?Sin(PI*Ease((VeilProgress-.49f)/.5f)):0;
        // A short eye movement precedes the return to a steady gaze.
        float glanceTime=Repeat(time+(master?1.74f:.82f),3.67f);
        float refocus=Ease(glanceTime/.064f)*(1-Ease((glanceTime-.18f)/.125f));
        float tracking=(glance+(.061f*glanceBeat+.16f*refocus)*(1-focusBlend))*(1-reveal);
        focusBlend=Max(focusBlend,.98f*reveal);
        // The same expression must drive both the painted irises and the geometry.
        float intent=focusBlend,shock=flinch;
        if(nightPose){
            float resolve=Ease((nightTime-19.1f)/3.7f);
            float catchBreath=Ease((nightTime-13.15f)/.42f)*(1-Ease((nightTime-14.3f)/3.7f));
            tracking=Clamp(tracking*.61f+.38f*nightStep*nightCoil-.17f*nightStep*nightRecoil,-1,1);
            intent=Clamp01(intent+.15f*resolve+.21f*nightLoad-.38f*catchBreath);
            shock=Max(shock,Max(.82f*catchBreath,.52f*Sin(PI*nightParried)));
        }
        silk.SetVector(Expression,new Vector4(intent,shock,tracking,drive));
        float lag=Clamp(response[2].x-response[0].x,-1,1);
        float lift=Clamp(response[1].y-response[3].y,-1,1);
        float target=Clamp(3*breeze+6*lag+4*lift+.012f*twistVelocity,-12,12);
        tuftAngle=SmoothDamp(tuftAngle,target,ref tuftSpeed,.125f,150,dt);
        flyaways.localRotation=Quaternion.Euler(.48f*tuftAngle,tuftAngle,-.41f*tuftAngle);
        looseLocks.localRotation=Quaternion.Euler(2*air+3*drive+4*lift,breeze*2+5*lag,1.34f*breeze+sway*11+glance*2);
        if(eyes){
            float cycle=master?4.6f:3.73f;
            float blink=Repeat(time+(master?1.39f:.41f),cycle);
            float lid=blink<.063f?1-Ease(blink/.063f):Ease((blink-.063f)/.108f);
            float focus=intent;
            // The eyebrow follows the shock, then settles after the eyelids reopen.
            impactFocus=Lerp(impactFocus,Max(snap,.58f*effort),1-Exp(-(snap>impactFocus?39:9)*dt));
            float strain=Max(pain,shock*.82f);
            // Tension persists briefly as the lids relax after contact.
            float tighten=Clamp01(.67f*effort+.84f*snap+.45f*strain);
            tension=Lerp(tension,tighten,1-Exp(-dt*(tighten>tension?28:6)));
            float open=Lerp(lid,1,Clamp01(effort*2+snap+reveal*3))*(1-.86f*strain)*(1-.16f*focus);
            open*=1-.075f*refocus*(1-focus)+.14f*reveal;
            if(master){
                float uncover=Ease((VeilProgress-.49f)/.24f);
                float narrow=Ease((VeilProgress-.72f)/.18f);
                open*=uncover*(1.08f-.21f*narrow);
                focus=Clamp01(focus+.17f*narrow);
            }
            if(nightPose){
                float closed=Ease((nightTime-12.6f)/.69f)*(1-Ease((nightTime-17.6f)/1.54f));
                float awakening=Ease((nightTime-17.82f)/1.13f)*(1-Ease((nightTime-19.4f)/2.8f));
                open*=1-.949f*closed-.15f*nightLoad+.26f*awakening;
                open=Lerp(open,.71f,.72f*nightDrive*(1-strain));
                focus=Clamp01(focus+.46f*nightDrive+.26f*Ease((nightTime-22)/2));
                strain=Clamp01(strain+.63f*closed+.22f*nightLand);
            }
            eyes.localScale=V(1,Max(.064f,open*(1-.13f*impactFocus-.11f*tension)),1);
            eyes.localPosition=V(.0018f*tracking,-.0016f*strain,0);
            brows.localPosition=V(0,.006f-.012f*focus+.009f*strain+.004f*reveal+.0014f*glanceBeat-.0036f*impactFocus-.0031f*tension,0);
            brows.localRotation=Quaternion.Euler(0,0,.86f*tracking+.49f*flinch+(1.21f*impactFocus+1.27f*tension)*(master?-1:1));
            brows.localScale=V(1,1+.115f*focus+.082f*tension,1);
        }
        fringe.localRotation=Quaternion.Euler(breeze*1.18f+air*3+snap*2+lift*1.4f,lag*2,1.65f*breeze+Clamp(twistVelocity*.009f,-3,3));
        backHair.localRotation=Quaternion.Euler(3*drive+air*6+lift*2,breeze*2-turn*.055f+lag*3,master?0:-4+2*breeze+sway*22);
    }
}
}
