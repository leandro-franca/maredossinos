Shader "Mare/Traço de Poente" {
 Properties { _Vista ("Vista",Float)=0
 _Votive ("Votive",Vector)=(0,0,0,0)
 _Cape ("Cape",Float)=0
 _Robe ("Robe",Vector)=(0,0,0,0) }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Mechas.hlsl"
 sampler2D _Ginkgo,_Mineral; float3 _HeadShade,_WristShade; float4 _HeroFeet,_MasterFeet,_SteelLight; float _Vista; float _Uncovered,_ReleaseHand; float _Cape; float4 _Robe,_Votive,_Expression;
 struct V {float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;float2 uv:TEXCOORD0;float2 weave:TEXCOORD1;float2 detail:TEXCOORD2;float3 openPos:TEXCOORD3;float3 openNormal:TEXCOORD4;};
 struct I {float4 p:SV_POSITION;float3 n:TEXCOORD0;float3 w:TEXCOORD1;float3 c:COLOR;float2 uv:TEXCOORD2;float2 weave:TEXCOORD3;float4 local:TEXCOORD4;};
 I vert(V v){I o;
 // Mesh UV channels fall back to UV0 when a dynamic garment has no feature stream.
 o.local=float4(v.p.xyz,v.uv.y<-.1 ? v.detail.x:0);
 if(v.uv.y<-.1){
 if(v.detail.x==1 || v.detail.x==7){
   v.p.z+=.0012;
   v.p.y+=.0025-.0025*_Robe.a+_Robe.a*(abs(v.p.x)-.055)*.069;
 }
 if(v.detail.x==4 && v.detail.y>.5){
    float flex=_ReleaseHand*step(.5,dot(v.openNormal,v.openNormal));
    v.p.xyz=lerp(v.p.xyz,v.openPos,flex);
    v.n=lerp(v.n,v.openNormal,flex);
    o.local.xyz=v.p.xyz;
 }
 if(v.detail.x==2) v.p.y+=(_Expression.x-.74*_Expression.y)*(abs(v.p.x)-.055)*.087;
 if(v.detail.x==3 && v.p.z>.10){
   float mouth=(1-smoothstep(.018,.053,abs(v.p.x)))*(1-smoothstep(.008,.034,abs(v.p.y+.092)));
   v.p.y+=mouth*(.003*_Expression.x-.006*_Expression.y);
 }

 }
 if(v.uv.y<-.8 && v.uv.x>0){
   v.p.xyz=PoenteLocks(v.p.xyz,v.uv.x,_Time.y);
 }
 if(_Vista>1.5){
    float2 p=TransformObjectToWorld(v.p.xyz).xz;
    float space=min(distance(p,_HeroFeet.xz),distance(p,_MasterFeet.xz));
    v.p.y-=.54*(1-smoothstep(.32,1.02,space));
 }
 o.p=TransformObjectToHClip(v.p.xyz);o.n=TransformObjectToWorldNormal(v.n);o.w=TransformObjectToWorld(v.p.xyz);o.c=(_Robe.a>.5 && v.c.a<.5)?_Robe.rgb:v.c.rgb;o.uv=v.uv;o.weave=v.weave;return o;}
 half4 frag(I i):SV_Target{
 if(_Vista>.5 && _Vista<1.5 && i.w.y>.064){
    float2 ray=_HeroFeet.xz-_WorldSpaceCameraPos.xz;
    float2 delta=i.w.xz-_WorldSpaceCameraPos.xz;
    float along=saturate(dot(delta,ray)/max(dot(ray,ray),.001));
    clip(min(length(delta)-3.65,length(delta-along*ray)-1.05));
 }
 float3 n=normalize(i.n),v=normalize(_WorldSpaceCameraPos-i.w);
 if(dot(n,v)<0)n=-n;
 float light=dot(n,normalize(float3(-.45,.82,.32)));
 float3 c=i.c;
 if(i.local.w>.9&&i.local.w<1.1){
    // The eye is painted on an almond surface, so even the brightest glints stop at the eyelid.
    float2 iris=float2(i.local.x-sign(i.local.x)*.0555-.005*_Expression.z,i.local.y-.0017)/float2(.0161,.0184);
    float r=length(iris);
    float aa=clamp(fwidth(r)*.58,.023,.34);
    float shadow=smoothstep(.22,.89,iris.y+.17*iris.x*iris.x);
    float3 white=lerp(float3(.932,.754,.56),float3(.399,.242,.206),shadow*.72);
    float3 color=lerp(float3(.38,.111,.023),float3(.054,.016,.015),smoothstep(-.94,.32,iris.y));
    if(_Robe.a>.5)color=lerp(float3(.24,.156,.065),float3(.027,.019,.032),smoothstep(-1,.34,iris.y));
    float filaments=sin(atan2(iris.y,iris.x+.00001)*21);
    color*=1+.11*filaments*(1-smoothstep(.04,.22,aa));
    color+=float3(.43,.194,.042)*(1-smoothstep(.03,.21,abs(r-.72)))*saturate(-iris.y);
    color=lerp(color,float3(.017,.006,.012),smoothstep(.71-aa,.93+aa,r));
    color=lerp(float3(.012,.006,.013),color,smoothstep(.39-aa,.43+aa,length(iris*float2(1.21,.78))));
    float3 eye=lerp(color,white,smoothstep(.996-aa,.996+aa,r));
    float shine=1-smoothstep(.167-aa,.195+aa,length(iris-float2(-.32,.32)));
    float speck=1-smoothstep(.067-aa,.083+aa,length(iris-float2(.45,-.35)));
    eye=lerp(eye,float3(1,.959,.819),shine+.85*speck);
    return half4(eye+float3(.27,.11,.035)*_SteelLight.w,1);
 }
 if(i.local.w>6.9&&i.local.w<7.1)return half4(i.c*.82,1);
 if(i.local.w>1.9&&i.local.w<2.1){
    float3 brow=lerp(i.c,float3(.131,.071,.052),_Robe.a*.68);
    return half4(brow,1);
 }
 if(i.uv.y<-.1) {
   float broad=dot(n,normalize(float3(-.48,.66,.43)));
   light=lerp(light,broad,.36);
   c*=.9+.19*saturate(n.y*.53+.54);
 }
 // Hair masses read as joined shapes at distance. Fine ink follows local coordinates.
 if(i.uv.y< -1.39 && i.uv.y> -1.49){
   float along=i.weave.y-.23*abs(i.weave.x);
   float ridge=sin(89*along+.53*sin(i.weave.x*25));
   float strand=smoothstep(.79,.99,ridge)*(1-smoothstep(.027,.085,fwidth(along)));
   c*=float3(1.08,1.014,.934)*(.98-.14*strand);
 }
 if(i.uv.y>-.7 && i.uv.y<-.1){
    float cheek=1-smoothstep(.026,.12,length(float2(abs(i.weave.x-.232)-.157,i.weave.y+.042)));
    c*=lerp(float3(1,1,1),float3(1.035,.82,.77),cheek);
    if(_Robe.a>.5 && _Uncovered<.5){
       float band=i.weave.y-.03*sin(7*i.weave.x);
       float shadow=smoothstep(-.115,-.034,band)*(1-smoothstep(-.033,-.018,band));
       c*=1-.27*shadow;
    }
 }
 // Broken reflected band across the curved locks.
 if(i.uv.y < -1.15 && i.uv.y > -1.35){
   float wave=sin(i.weave.x*61)+.42*sin(i.weave.x*117);
   float streak=abs(i.weave.y-.165+.022*wave-.065*n.y);
   float glint=(1-smoothstep(.017,.061,streak))*smoothstep(.1,.73,n.y+.24);
   c+=float3(.036,.019,.012)*glint+float3(.009,.006,.006)*saturate(n.y);
 }
 if(i.uv.y>5.5){
    float t=i.uv.y-6;
    float u=i.uv.x;
    float hem=min(1-t,min(1-u,u));
    float3 pattern=tex2D(_Ginkgo,float2(.021+u*.66,.014+.955*(1-t))).rgb;
    c=lerp(c*1.23,pattern*1.9,smoothstep(.019,.161,pattern.r));
    c*=.51+.49*smoothstep(.005,.032,hem);
    c=lerp(c,float3(.36,.194,.061),.65*(1-smoothstep(.001,.004,abs(hem-.014))));
 }
 if(i.uv.y>1.9 && i.uv.y<3.5){
   float t=i.uv.y-2;
   float u=i.uv.x;
   float seam=min(u,1-u);
   c*=.85+.15*smoothstep(.0,.009,seam);
   if(_Robe.a>.5){
      float3 brocade=tex2D(_Ginkgo,float2(u+.12,.028+(1-t)*.96)).rgb;
      float gold=smoothstep(.012,.135,brocade.r);
      // Offset sprays along the train, with a quiet interval at the front pleat.
      float drift=sin(6.283185*u+.74);
      float panel=smoothstep(-.85,.26,drift);
      c=lerp(c*(.91+4*brocade.b),brocade*1.59,gold*(.22+.78*panel));
      float height=saturate((.99-t)*2.34);
      float x=frac(3*u+.37)-.5;
      float stem=x+.29*height*(1.57-height);
      float aa=clamp(fwidth(stem),.002,.12);
      float reed=(1-smoothstep(.004,.008+aa,abs(stem)))*(1-smoothstep(.87,1.,height));
      float leaf=0;
      [unroll] for(int k=0;k<4;k++){
         float f=saturate((height-.12-.129*k)*3.1);
         float arc=(k%2==0?-.21:.17)*f*(1.8-f);
         float span=.031*4*f*(1-f);
         leaf=max(leaf,(1-smoothstep(span,span+aa,abs(stem-arc)))*saturate(span*97));
      }
      c=lerp(c,float3(.51,.294,.108),max(leaf,reed)*(.25+.62*(1-panel))*saturate(1-aa*11));
      float flap=abs(u-.166+.077*t+.019*sin(3.14*t));
      c*=.62+.38*smoothstep(.001,.014,flap);
      c+=float3(.056,.031,.017)*(1-smoothstep(.001,.003,abs(flap-.005)));
      c=lerp(c,float3(.56,.31,.106),step(.992,t)*.85);
   }else{
      c*=1-.45*step(.968,t);
      c=lerp(c,float3(.29,.169,.081),.65*(1-smoothstep(.003,.008,abs(t-.958))));
   }
 }
 if(i.uv.y< -1.5||_Cape>.5){
   float2 clothUV=_Cape>.5?i.uv*1.4:i.weave;
   float thread=tex2D(_Ginkgo,float2(clothUV.x,.44+abs(frac(clothUV.y)-.5))).b;
   float ink=sin(clothUV.x*39+sin(clothUV.y*19))*.037;
   c*=clamp(.76+thread*10+ink,.78,1.32);
 }
 if(_Cape>.5){
   float2 uv=i.uv;
   // Bias the weave across the diagonal pull of the shoulder seam.
   float2 emblem=uv-float2(.508,.29);
   emblem.x-=.55*emblem.y;
   float d=length(emblem*float2(1.04,.652));
   c=lerp(c,float3(.38,.135,.058),1-smoothstep(.112,.118,d));
   c=lerp(c,float3(.93,.619,.308),1-smoothstep(.107,.111,d));
   c*=1-.18*(1-smoothstep(.001,.003,abs(d-.098)));
   float stitchAA=min(.014,fwidth(d));
   float threadRadius=abs(d-.104);
   float gilt=1-smoothstep(.0007,.002+stitchAA,threadRadius);
   c=lerp(c,float3(.98,.74,.38),gilt*.57);
   float seam=min(uv.x,1-uv.x);
   float stitch=1-smoothstep(.001,.004,abs(seam-.024));
   float worn=smoothstep(.35,.72,frac(uv.y*47));
   c+=float3(.162,.074,.028)*stitch*worn*(1-smoothstep(.006,.024,fwidth(uv.y)));
   float crease=sin(uv.x*31+uv.y*6+.69*sin(uv.y*8));
   c*=.89+.11*smoothstep(-.82,-.49,crease);
   c*=.94+.06*sin(uv.x*23.0+uv.y*3.0);
   float foldLight=sin(uv.x*12+uv.y*2.1+.72*sin(uv.y*6.7));
   c*=.8+.2*smoothstep(-.8,-.46,foldLight);
   float lip=abs(uv.x-.68+.13*uv.y+.024*sin(uv.y*8));
   c*=1-.23*(1-smoothstep(.001,.008+fwidth(lip),lip))*smoothstep(.4,.71,uv.y);
   c+=float3(.075,.012,.005)*(1-smoothstep(.003,.033,abs(lip-.021)))*smoothstep(.46,.86,uv.y);
   c*=1-.32*smoothstep(.94+.018*sin(uv.x*59),.988,uv.y);
   c+=float3(.113,.036,.012)*(1-smoothstep(.003,.017,abs(d-.097)))*smoothstep(.3,.6,uv.x);
   c*=.67+.33*smoothstep(.006,.018,seam);
   c+=float3(.095,.024,.007)*(1-smoothstep(.001,.003,abs(uv.y-.929)));
 }
 // Directional sunset key and a cool skylight keep both sides readable.
 float3 key=normalize(float3(-.27,.46,.96));
 float sunlight=saturate(dot(n,key));
 float3 tone=lerp(float3(.62,.51,.63),float3(1.06,.99,.92),smoothstep(-.11,.08,light));
 tone+=float3(.24,.16,.08)*smoothstep(.69,.73,light);
 float facing=saturate(dot(n,v));
 float rim=smoothstep(.48,.85,dot(n,normalize(float3(.25,.48,.84))))*(1-smoothstep(.17,.5,facing));
 if(i.uv.y<-.1){
   float3 warm=float3(1.08,1.015,.954);
   tone*=lerp(float3(.92,.88,.92),warm,saturate(.53+.46*light));
   if(i.uv.y>-.7)tone=lerp(tone,warm,.28);
 }
 tone*=lerp(float3(.94,.92,1.025),float3(1.18,1.03,.91),sunlight);
 float3 rgb=c*tone+rim*float3(.28,.14,.062);
 // Warm reflected earth on the shadow plane. Keep the face and eyes on their own ramps.
 if(_Vista<.5 && (i.uv.y< -1.5 || _Cape>.5 || i.uv.y>5.5 || (i.uv.y>1.9 && i.uv.y<3.5))){
    float fold=smoothstep(-.31,-.239,light+.067*n.y);
    float sky=saturate(.5+.5*n.y);
    rgb*=lerp(float3(.745,.707,.856),float3(1.04,.976,.908),fold);
    rgb+=float3(.022,.009,.004)*(1-sky)*saturate(c.r*5);
    float edgeWarm=smoothstep(.05,.41,dot(n,normalize(float3(-.38,.24,.89))))*(1-smoothstep(.15,.425,facing));
    rgb+=float3(.223,.071,.021)*edgeWarm;
 }
 if(i.uv.y<-.1||_Cape>.5||i.uv.y>1.9){
   float3 sun=normalize(float3(-.38,.4,.86));
   float glow=smoothstep(.29,.85,dot(n,sun))*(1-smoothstep(.2,.58,facing));
   rgb+=float3(.32,.124,.039)*glow;
 }
 rgb=lerp(float3(.013,.007,.019),rgb,smoothstep(.105,.236,facing));
 if(_Vista>.5){
    float2 planes=i.w.xz+float2(i.w.y*.43,i.w.y*.74);
    if(_Vista>1.5)planes=i.w.xz+float2(i.w.y*.38,-i.w.y*.65);
    float3 grain=tex2D(_Mineral,planes*.69).rgb;
    float spots=tex2D(_Mineral,planes*.136).g;
    if(_Vista>1.5){
        float3 flecks=tex2D(_Mineral,planes.yx*1.31).rgb;
        float facet=saturate(dot(n,normalize(float3(-.41,.86,.26))));
        float veins=smoothstep(.148,.229,grain.r+.31*flecks.g);
        float lit=.49+.47*facet+.19*veins;
        float3 shale=lerp(float3(.068,.059,.071),float3(.31,.269,.226),saturate(.08+grain.r*2.56+flecks.g*.86))*lit;
        float patina=smoothstep(.23,.28,grain.g+spots*.53+.035*facet+flecks.r*.33);
        float3 moss=lerp(float3(.055,.068,.026),float3(.238,.228,.057),saturate(flecks.r*3+grain.g));
        float top=smoothstep(.1,.52,n.y);
        float exposure=grain.r*.48+flecks.r*.26+spots*.26;
        float strata=sin(planes.x*23+planes.y*18+grain.g*31);
        float crack=(1-smoothstep(.012,.085,abs(strata)))*smoothstep(.14,.38,grain.r);
        float cover=smoothstep(.225,.301,exposure+.053*strata);
        float3 bedrock=lerp(float3(.066,.051,.072),float3(.245,.189,.151),cover);
        float ridges=smoothstep(.18,.32,exposure+.11*sin(planes.y*27+planes.x*8+grain.r*19));
        float stain=smoothstep(.11,.22,spots+grain.g*.37);
        float3 strataRgb=lerp(float3(.094,.067,.068),float3(.224,.174,.163),ridges);
        bedrock=lerp(bedrock,strataRgb,.48);
        float3 rock=lerp(bedrock,moss*.76,saturate((patina+.37*stain)*top*(1-cover*.91)))*(.48+.47*facet);
        rock+=smoothstep(.21,.37,flecks.g)*stain*top*float3(.057,.046,.016);
        rock*=.79+.22*veins+.19*smoothstep(.17,.32,grain.r)-.37*crack;
        rock=lerp(rock,shale*.74,.21);
        rock*=.71+.29*smoothstep(.12,.36,facing);
        rock+=float3(.084,.071,.046)*smoothstep(.33,.41,flecks.r)*veins;
        rgb=lerp(rgb,rock,.92*smoothstep(.01,.066,i.w.y));
        rgb*=.6+.4*smoothstep(.0,.092,i.w.y);
        return half4(rgb,1);
    }
    float2 wall=float2(i.w.x+.74*i.w.z,i.w.y-.25*i.w.z);
    float3 grit=tex2D(_Mineral,wall*.79).rgb;
    float3 fleck=tex2D(_Mineral,wall.yx*1.74).rgb;
    grain=lerp(grain,grit,.79);
    float stone=1-smoothstep(.055,.15,abs(c.r-c.g)+abs(c.b-c.g));
    float humidity=smoothstep(.16,.235,grain.g+.38*spots+.066*n.y);
    rgb*=lerp(.97,clamp(.46+3.4*grain.g+.46*spots,.49,1.46),stone);
    float fissure=abs(sin(13*wall.y+7*wall.x+6*grain.g+2*spots));
    float speckle=smoothstep(.118,.182,grit.g+.64*fleck.g);
    float aged=(1-smoothstep(.018,.081,fissure))*smoothstep(.13,.25,grain.r+spots);
    rgb*=1-stone*(.32*aged+.14*(1-speckle));
    rgb+=stone*float3(.057,.045,.029)*smoothstep(.29,.39,grit.r+fleck.r*.47)*smoothstep(.016,.42,n.y);
    float wood=smoothstep(.018,.067,c.r-c.g)*(1-smoothstep(.24,.39,c.r));
    float woodStripe=sin(59*wall.x+sin(wall.y*2.6)+grain.r*11);
    rgb*=1-.17*wood*smoothstep(.58,.91,woodStripe);
    rgb*=lerp(.62,1,smoothstep(.01,.29,i.w.y));
    float lichen=smoothstep(.19,.7,n.y+spots)*humidity*stone*smoothstep(.045,.33,i.w.y);
    rgb=lerp(rgb,float3(.118,.13,.031)*(.43+grain.g*4),lichen*.57);
    float stratum=smoothstep(.137,.189,grit.r*.32+fleck.g*.43+spots*.27);
    rgb*=lerp(.86,1.12,stratum);
    rgb*=1-.29*stone*(1-smoothstep(.072,.119,grit.g*.58+fleck.g*.42));
    float bronze=smoothstep(.12,.25,c.r)*smoothstep(.053,.09,c.g-c.b);
    rgb=lerp(rgb,float3(.061,.093,.072),bronze*.47*smoothstep(.18,.24,grit.g+.32*fleck.g));
    if(_Votive.y>.5){
       float3 p=TransformWorldToObject(i.w);
       float side=sign(p.x);
       float flicker=sin(6*_Time.y+side)+.41*sin(13*_Time.y);
       float3 wick=p-float3(side*.595,.239+.009*flicker,.58);
       float halo=1/(1+dot(wick,wick)*102);
       rgb*=1-.38*smoothstep(.92,1.08,p.y)*(1-smoothstep(1.08,1.11,p.y));
       rgb+=float3(1,.395,.092)*(.34+.056*flicker)*halo;
       rgb+=float3(1,.78,.22)*(1-smoothstep(.025,.068,length(wick)))*smoothstep(.51,.89,c.r);
    }
    rgb+=float3(.08,.063,.038)*stone*smoothstep(.29,.37,grain.r)*smoothstep(.26,.67,n.y);
 }else{
    float fill=saturate((1.35-i.w.y)*.71)*saturate(.45-n.y);
    rgb+=fill*float3(.098,.046,.016)*(.14+c);
    rgb*=lerp(.54,1,smoothstep(.008,.22,i.w.y));
 }
 // Reflected light from the field. Vary the shadow boundary in cloth space.
 if(_Vista<.5){
    float pigment=tex2D(_Ginkgo,float2(i.weave.x*.46,.51+abs(frac(i.weave.y*.53)-.5)*.91)).b;
    float penumbra=smoothstep(-.26,.24,light+clamp(pigment*1.7-.05,-.065,.065));
    float edge=1-smoothstep(.19,.36,facing);
    float3 inkColor=lerp(float3(.024,.012,.029),c*.35,.48);
    rgb=lerp(rgb,inkColor,edge*.41);
    float sunset=smoothstep(.32,.84,dot(n,normalize(float3(.31,.45,.88))));
    rgb+=sunset*float3(.235,.098,.034)*smoothstep(.19,.38,facing)*(1-smoothstep(.39,.58,facing));
    rgb+=float3(.023,.016,.032)*(1-penumbra)*saturate(.53+.47*n.y);
    if(i.uv.y< -1.5 || _Cape>.5){
       rgb*=.91+.12*penumbra;
       rgb+=float3(.007,.004,.009)*smoothstep(.025,.06,pigment);
    }
    if(i.uv.y>-.7 && i.uv.y<-.1)rgb=lerp(rgb,c*float3(1.035,.95,.887),.16);
 }
 if(_Vista<.5){
    float charcoal=step(.5,_Robe.a)*(1-step(.073,max(_Robe.r,_Robe.g)))*(1-smoothstep(.041,.104,c.r+c.g));
    float grey=dot(rgb,float3(.28,.54,.18));
    rgb=lerp(rgb,float3(grey*1.04,grey*.95,grey*.96),.78*charcoal);
    float shadowFold=1-smoothstep(.14,.45,facing);
    rgb*=1-.31*shadowFold;
    if(_Cape>.5)rgb*=float3(.96,.88,.83);
    // Group backlit fabric into large cool shadow shapes and a narrow sunset rim.
    if(i.uv.y< -1.5 || _Cape>.5 || i.uv.y>5.5){
       float wrapLight=dot(n,float3(-.31,.73,.47));
       float aa=min(.12,fwidth(wrapLight));
       float wash=smoothstep(-.145-aa,-.07+aa,wrapLight);
       float3 shade=lerp(float3(.76,.71,.836),float3(1.055,1.013,.939),wash);
       rgb*=lerp(float3(1,1,1),shade,.72);
       float rimStroke=(1-smoothstep(.115,.31,facing))*smoothstep(.41,.72,sunlight);
       rgb+=float3(.237,.095,.032)*rimStroke;
    }
 }
 if(i.uv.y< -1.39 && i.uv.y> -1.49){
    rgb=lerp(rgb,c*float3(1.03,.925,.79),.29);
    rgb*=.77+.23*smoothstep(.19,.36,facing);
 }
 // Soft occlusion on the collar and under the wrists, attached to the rig.
 if(_Vista<.5 && _Cape<.5 && (i.uv.y< -1.5 || i.uv.y>1.9)){
    float3 beneath=_HeadShade-i.w;
    float chin=(1-smoothstep(.19,.38,length(beneath)))*smoothstep(.055,.16,beneath.y);
    float arms=1-smoothstep(.096,.325,length(_WristShade-i.w));
    rgb*=1-.42*chin-.31*arms;
 }
 if(i.local.w>2.9 && i.local.w<3.1 && i.local.z>.062){
    float2 face=float2(abs(i.local.x),i.local.y);
    float jaw=1-smoothstep(-.149,-.093,face.y);
    float cheek=1-smoothstep(.008,.046,length((face-float2(.076,-.044))*float2(.76,1.2)));
    float nose=1-smoothstep(.003,.023,length((face-float2(.005,-.043))*float2(1.7,1)));
    rgb*=1-.22*jaw;
    rgb*=lerp(float3(1,1,1),float3(1.065,.86,.78),cheek*(.52+.46*_Expression.w));
    rgb+=float3(.085,.038,.012)*nose;
    if(_Robe.a<.5){
       float inkStroke=.036+.013*sin(face.x*86)+.009*cos(face.x*139);
       rgb*=1-.21*smoothstep(inkStroke-.012,inkStroke+.001,face.y);
    }
 }
 if(i.local.w>3.9&&i.local.w<4.1){
    float curve=cos(261.799*(i.local.y-.037));
    float crease=(1-smoothstep(-.98,-.29,curve))*(1-smoothstep(.048,.057,abs(i.local.y)));
    float knuckle=smoothstep(.026,.046,i.local.z)*smoothstep(-.23,.9,curve);
    // Keep the ink on the outer edge, but avoid black bands across bent fingers.
    rgb=max(rgb,i.c*float3(.46,.36,.34)*smoothstep(.008,.135,facing));
    rgb*=1-.225*crease;
    rgb+=float3(.082,.035,.019)*knuckle;
    rgb*=.71+.29*smoothstep(.023,.049,length(i.local.xz));
 }
 if(_Vista<.5 && (i.uv.y<-.8 || _Cape>.5 || (i.uv.y>1.9 && i.uv.y<3.5) || i.uv.y>5.5)){
    float halo=smoothstep(.36,.84,dot(n,normalize(float3(-.36,.63,.72))));
    float silhouette=(1-smoothstep(.27,.51,facing))*smoothstep(.08,.19,facing);
    rgb+=float3(.31,.103,.021)*halo*silhouette;
 }
 if(i.local.w>2.9&&i.local.w<3.1&&i.local.z>.083&&i.c.r>.66){
    float2 xy=i.local.xy;
    float2 p=float2(abs(xy.x),xy.y);
    float lidShade=1-smoothstep(.018,.038,length((p-float2(.06,.011))*float2(.52,1)));
    float tip=(1-smoothstep(.004,.017,length((xy-float2(-.005,-.048))*float2(1.15,1.5))));
    float nosePlane=smoothstep(-.003,.001,xy.x)*(1-smoothstep(.003,.011,xy.x-(-xy.y)*.174))
                   *smoothstep(-.062,-.052,xy.y)*(1-smoothstep(-.041,.003,xy.y));
    float under=1-smoothstep(.007,.022,length((p-float2(.009,-.062))*float2(.92,2.4)));
    float lip=1-smoothstep(.003,.014,length((p-float2(.004,-.097))*float2(.42,1.36)));
    float jaw=1-smoothstep(-.146,-.113,p.y);
    float warm=1-smoothstep(.014,.064,length((p-float2(.083,-.049))*float2(.79,1.48)));
    float hairShade=smoothstep(.023,.064,p.y-.01*sin(xy.x*78));
    float3 paper=i.c*float3(1.04,.968,.917);
    float3 blush=lerp(paper,paper*float3(1.075,.743,.67),warm*.58+lip*.73);
    float3 paint=blush*lerp(float3(.755,.637,.655),float3(1.03,1,.952),smoothstep(-.25,-.072,light));
    paint*=1-.124*lidShade-.22*nosePlane-.17*under-.23*jaw-.258*hairShade;
    // Warmth returns slowly after a hit. Keep the lash shadow separate from the blush.
    paint*=lerp(float3(1,1,1),float3(1.065,.85,.81),warm*saturate(_Expression.y+.39*_Expression.x));
    paint*=1-.105*lidShade*_Expression.x;
    float cast=1-smoothstep(.002,.013,length((p-float2(.021,-.053))*float2(.81,1.83)));
    paint*=1-.12*cast;
    float bounced=smoothstep(.048,.089,p.x)*(1-smoothstep(-.105,-.063,p.y))*smoothstep(-.148,-.116,p.y);
    paint+=float3(.073,.029,.014)*bounced;
    paint+=tip*float3(.165,.108,.082);
    rgb=lerp(rgb,paint,.78*smoothstep(.105,.246,facing)*smoothstep(.083,.117,i.local.z));
 }
 if(i.local.w>7.9&&i.local.w<8.1){
    float linenWave=sin(697*i.local.y+3*sin(i.local.x*24));
    rgb*=.964+.047*linenWave*(1-smoothstep(.001,.007,fwidth(i.local.y)));
    rgb*=float3(1.036,1.027,1.02);
 }
 if(i.local.w>4.9&&i.local.w<6.1){
    float a=atan2(i.local.z,i.local.x);
    float crease=sin(a*6+2.4*i.local.y+1.3*sin(4*a+i.local.y*7));
    float fold=sin(i.local.y*54+sin(3*a)*1.39);
    float valley=smoothstep(.41,.85,-fold)*smoothstep(.03,.18,abs(i.local.y));
    float trouser=step(i.local.w,5.1)*(1-step(.5,_Robe.a));
    float shadowBand=smoothstep(.36,.88,crease);
    float recess=smoothstep(.79,.96,-fold)*valley;
    float3 oldFold=rgb*(.96-.191*valley+.067*fold-.143*shadowBand)*(1-.262*recess);
    // Group the light trousers into broad planes, with ink only at deep overlaps.
    float plane=smoothstep(-.27,-.09,light+.089*fold-.061*crease);
    float3 ochre=rgb*lerp(float3(.86,.79,.82),float3(1.06,1.035,.98),plane);
    ochre*=1-.137*shadowBand-.15*valley-.138*recess;
    ochre+=float3(.047,.024,.009)*smoothstep(.61,.92,fold)*plane;
    rgb=lerp(oldFold,ochre,trouser);
 }
 // Bent stalks between the embroidered fans on the master's cuffs.
 if(i.local.w>8.9 && length(i.local.xz)>.116){
    float h=saturate((i.local.y+.077)*6.25);
    float phase=atan2(i.local.x,i.local.z)*.95492966;
    float x=frac(phase)-.52+.19*h*h;
    float aa=min(.16,fwidth(x)+.003);
    float stem=1-smoothstep(.004,.009+aa,abs(x));
    float bladeA=abs(x-.117*sin((h-.24)*4.7));
    float bladeB=abs(x+.089*sin((h-.42)*6.8));
    float leafA=1-smoothstep(.001,.022*max(0,sin(6.28*(h-.24)))+.002+aa,bladeA);
    float leafB=1-smoothstep(.001,.017*max(0,sin(7.85*(h-.42)))+.002+aa,bladeB);
    float seed=length(float2(x*1.88,(h-.85)*.49));
    float gold=max(stem,1-smoothstep(.052,.061+aa,seed));
    gold=max(gold,max(leafA*step(.24,h)*step(h,.74),leafB*step(.42,h)*step(h,.82)));
    gold*=smoothstep(.01,.14,h)*(1-smoothstep(.94,1,h))*(1-smoothstep(.047,.156,aa));
    rgb=lerp(rgb,float3(.51,.258,.074)*(.61+.36*sunlight),gold*.78);
 }
 // A softer edge keeps the thin fabric folds visible against the sky.
 if(_Cape>.5){
    float lift=smoothstep(.48,.83,i.uv.y);
    float tip=i.uv.y+.023*sin(43*i.uv.x)+.014*sin(91*i.uv.x);
    float wear=smoothstep(.81,1,tip);
    rgb*=lerp(float3(1,1,1),float3(.72,.59,.66),wear);
    rgb*=1-.34*smoothstep(.969,1,i.uv.y);
    float seam=min(i.uv.x,1-i.uv.x);
    rgb*=.78+.22*smoothstep(.004,.016,seam);
    float diagonal=i.uv.x+.22*i.uv.y;
    float ridge=sin(19*diagonal+1.3*sin(5*i.uv.y));
    rgb*=1-.13*lift*(1-smoothstep(-.93,-.4,ridge));
    rgb+=float3(.036,.009,.003)*smoothstep(.61,.96,ridge)*lift;
 }
 if(i.uv.y< -1.39 && i.uv.y> -1.49 && i.weave.x==0 && i.weave.y==0){
    float soft=smoothstep(-.39,.07,light);
    float3 braidHue=lerp(float3(.61,.52,.52),float3(1.03,.971,.886),soft);
    rgb=lerp(rgb,i.c*braidHue,.59);
    rgb*=.56+.44*smoothstep(.035,.21,facing);
 }
 float3 halfSun=normalize(key+v);
 float shine=pow(saturate(dot(halfSun,n)),27);
 if(i.local.w>4.9 && i.local.w<5.1 && _Robe.a<.5){
    float2 fabric=i.local.xy;
    float seam=abs(i.local.z+.027*sin(19*fabric.y));
    float ink=(1-smoothstep(.001,.003+fwidth(seam),seam))*smoothstep(.091,.136,abs(fabric.x));
    rgb*=1-.41*ink;
    rgb+=float3(.043,.019,.004)*smoothstep(.35,.68,n.y);
 }
 float brass=smoothstep(.19,.48,c.r)*smoothstep(.04,.19,c.g-c.b);
 float blade=smoothstep(.48,.67,c.b)*step(-.05,i.uv.y);
 if(i.uv.y<-.8 && i.uv.y>-1.5){
    float hair=1-smoothstep(.008,.042,abs(i.uv.y+1.25));
    float silver=1-smoothstep(.008,.042,abs(i.uv.y+1.43));
    // A tapered reflection interrupted by dark locks. Filter out the fine strands in long shots.
    float x=i.local.x+.52*i.local.z;
    float crown=i.local.y-.108+.017*sin(x*26)+.008*sin(x*139);
    float width=fwidth(crown);
    float feather=1-smoothstep(.003,.022+width,abs(crown));
    float taper=smoothstep(-.63,.69,sin(x*82+1.2*sin(x*37)));
    float sheen=feather*(.23+.77*taper)*smoothstep(-.28,.54,n.y);
    float lock=x+.36*i.local.y*i.local.y;
    float stroke=smoothstep(.85,.995,sin(294*lock+sin(lock*116)))*(1-smoothstep(.002,.009,fwidth(lock)));
    float3 dark=lerp(i.c*float3(.73,.73,.76),rgb,.37);
    dark+=float3(.059,.027,.015)*sheen;
    dark+=float3(.098,.036,.013)*smoothstep(.52,.92,sunlight)*(1-smoothstep(.11,.56,facing));
    rgb=lerp(rgb,dark,hair);
    rgb*=1-(.24*hair+.075*silver)*stroke;
    rgb=lerp(rgb,lerp(i.c*float3(.86,.77,.71),i.c*float3(1.15,1.08,.949),smoothstep(-.05,.22,light)),.57*silver);
 }
 rgb+=float3(1,.59,.2)*(brass*.4+blade*.76)*shine*step(-.1,i.uv.y);
 rgb+=float3(.41,.24,.13)*blade*smoothstep(.66,.98,sunlight);
 if(i.uv.y>3.5 && i.uv.y<5.5){
    float t=i.uv.y-4;
    float polish=.54+.061*sin(t*49)+.035*sin(t*127);
    float wave=smoothstep(polish-.033,polish+.033,i.uv.x);
    float glint=abs(t-.58-.63*dot(v,n)-.41*dot(key,n));
    float hamon=1-smoothstep(.008,.039+fwidth(i.uv.x),abs(i.uv.x-polish));
    float brushed=sin(64*i.uv.x+t*9)*(1-smoothstep(.003,.064,fwidth(i.uv.x)));
    float3 metal=lerp(float3(.31,.294,.409),float3(.98,.847,.739),wave);
    metal=lerp(metal,float3(.098,.073,.119),1-smoothstep(-.95,-.45,i.uv.x));
    // The polished spine catches the sky. A narrower, warmer line runs along the bevel.
    float3 reflected=reflect(-v,n);
    float horizon=smoothstep(-.105,.14,reflected.y+.046*sin(12*t));
    float3 landscape=lerp(float3(.175,.126,.151),float3(.59,.502,.568),horizon);
    float hotSky=smoothstep(.55,.97,dot(reflected,normalize(float3(-.375,.243,.89))));
    float edgeAA=fwidth(i.uv.x);
    float glintAA=min(.15,fwidth(glint));
    metal=lerp(metal,landscape,.42*(1-wave)*smoothstep(-.94,-.31,i.uv.x));
    metal+=float3(.87,.57,.284)*(1-smoothstep(.006,.063+glintAA,glint))*(1-glintAA*2);
    metal+=float3(.58,.237,.062)*hotSky*(.38+.62*wave);
    metal+=float3(.27,.194,.133)*(1-smoothstep(.012,.054+edgeAA,abs(i.uv.x-.83)))*(1-smoothstep(.15,.57,edgeAA));
    metal+=float3(.43,.41,.39)*smoothstep(.78,.94,i.uv.x);
    metal+=float3(.14,.124,.104)*hamon+.023*brushed;
    float hot=1-smoothstep(.0,.035,abs(t-.905+.051*dot(v,key)));
    metal+=hot*float3(.13,.071,.024);
    float edgeFire=smoothstep(.60,.91,i.uv.x)*smoothstep(.18,.8,t);
    metal+=edgeFire*float3(.42,.19,.064);
    float sweepLight=1-smoothstep(.003,.074,abs(t-.72-.26*dot(v,n)));
    metal+=sweepLight*float3(.29,.16,.097);
    rgb=lerp(rgb,metal,.81)+float3(.46,.253,.085)*shine;
 }
 float3 l=_SteelLight.xyz-i.w;
 float bounce=saturate(dot(n,l*rsqrt(.001+dot(l,l))))*_SteelLight.w;
 rgb+=float3(1,.37,.074)*(.075+c)*bounce*3.1/(.28+dot(l,l)*3);
 return half4(rgb,1);
 }
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 }
}

