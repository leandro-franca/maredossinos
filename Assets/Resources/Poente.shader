Shader "Mare/Litoral" {
 Properties {
 _Mode ("Mode",Float)=0
 _MainTex ("Albedo",2D)="white"{}
 _West ("Arcadas",2D)="white"{}
 _East ("Lago",2D)="white"{}
 _Back ("Serra",2D)="white"{}
 }
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
 HLSLINCLUDE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float _Mode;
 sampler2D _MainTex,_Back,_East,_West;
 float4 _WindA,_WindB,_ShockFront,_CutA,_CutB;
 float4 _HeroFeet,_MasterFeet,_StepsA,_StepsB,_SoleAL,_SoleAR,_SoleBL,_SoleBR,_LiftA,_LiftB;
 struct V {float4 pos:POSITION;float2 uv:TEXCOORD0;float4 col:COLOR;};
 struct F {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 w:TEXCOORD1;float4 col:COLOR;};
 float sight(float2 x,float2 target){
    float2 start=_WorldSpaceCameraPos.xz;
    float2 ray=target-start;
    float nearPoint=saturate(dot(x-start,ray)/max(.001,dot(ray,ray)));
    return smoothstep(.45,1.23,distance(x,start+ray*nearPoint));
 }
 F vert(V v){
 F o;
 float3 p=TransformObjectToWorld(v.pos.xyz);
 float gustLight=0;
 if(_Mode>=2){
   float w=sin(p.z*1.4+p.x*.9+_Time.y*2.1)+.33*sin(_Time.y*3.4+p.z*4);
   float pulse=.5+.5*sin(dot(p.xz,float2(1.17,.51))-_Time.y*2.67+.58*sin(p.z*.92-_Time.y));
   float frontWind=smoothstep(.22,.91,sin(dot(p.xz,float2(.64,.38))-_Time.y*1.86));
   float gust=smoothstep(.48,.99,pulse)*(.71+.45*frontWind);gustLight=pulse*pulse;
   float nearCam=smoothstep(1.25,3.85,distance(p.xz,_WorldSpaceCameraPos.xz));
   float trample=smoothstep(.27,1.06,min(distance(p.xz,_HeroFeet.xz),distance(p.xz,_MasterFeet.xz)));
   float corridor=min(sight(p.xz,_HeroFeet.xz),sight(p.xz,_MasterFeet.xz));
   float2 between=_HeroFeet.xz-_MasterFeet.xz;
   float q=saturate(dot(p.xz-_MasterFeet.xz,between)/max(.001,dot(between,between)));
   float route=smoothstep(.37,1.05,distance(p.xz,_MasterFeet.xz+q*between));
   float visible=nearCam*min(trample,min(corridor,route));
   p.y*=lerp(.055,1,visible);
   if(_Mode==4)p.y-=.09*(1-visible);
   float bend=v.uv.y*v.uv.y*v.col.a;
   // A softened wake outlasts the footfall. It never affects collision.
   float2 da=p.xz-_WindA.xy,db=p.xz-_WindB.xy;
   float wa=saturate(1-dot(da,da)*.52);
   float wb=saturate(1-dot(db,db)*.52);
   float2 wake=wa*_WindA.zw+wb*_WindB.zw;
   // The tip of each low cut leaves a short displacement in nearby stalks.
   float2 qa=p.xz-_CutA.xy,qb=p.xz-_CutB.xy;
   float2 cutWind=saturate(1-dot(qa,qa)*1.59)*_CutA.zw+saturate(1-dot(qb,qb)*1.59)*_CutB.zw;
   p.xz+=bend*(wake*.28+cutWind*.41);
   p.y*=1-.19*saturate(dot(cutWind,cutWind));
   p.y*=1-.21*saturate(dot(wake,wake));
   if(_ShockFront.w>0){
       float2 outward=p.xz-_ShockFront.xy;
       float rangeToHit=length(outward);
       float push=(1-smoothstep(.03,1.22,abs(rangeToHit-_ShockFront.z)))*_ShockFront.w;
       p.xz+=outward*(push*.49*bend/max(.39,rangeToHit));
       p.y*=1-push*.31;
   }
   float secondary=sin(2.39*p.x-p.z*.49-_Time.y*3.3)*sin(p.z*2.1+p.x*.33-_Time.y*1.3);
   p.z+=bend*(secondary*.072);
   p.y+=bend*.039*secondary*visible;
   p.x+=bend*(w*.088+.037+gust*.19);
   p.y-=min(max(0,p.y)*.15,bend*gust*.092);
   p.z+=bend*.064*gust;
 }
 o.pos=TransformWorldToHClip(p);o.w=p;o.uv=v.uv;o.col=v.col;
 if(_Mode>=2){
    float patch=.5+.5*sin(p.x*1.47+sin(p.z*2.18)+p.z*.73);
    float shine=gustLight*gustLight;
    o.col.rgb*=lerp(float3(.77,.81,.83),float3(1.12,1.06,.99),patch)+.158*shine;
 }
 return o;
 }
 ENDHLSL
 Pass {
 Name "Litoral"
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 float4 _SteelLight;
 float shadow(float2 x,float4 foot){
   float2 a=x-foot.xz;
   float2 rot=float2(a.x*.96-a.y*.28,a.x*.28+a.y*.96);
   float contact=dot(a,a)*4.2;
   rot.y+=.63;
   return 1-(.56*exp(-contact)+.27*exp(-dot(rot*rot,float2(7,1.85))))*foot.w;
 }
 float soleShade(float2 x,float4 shoe,float2 heights){
    float2 axis=shoe.zw-shoe.xy;
    float t=saturate(dot(x-shoe.xy,axis)/max(.0001,dot(axis,axis)));
    float2 offset=x-shoe.xy-t*axis;
    float d=dot(offset,offset);
    float h=max(0,lerp(heights.x,heights.y,t));
    float grounded=exp2(-h*15);
    d/=1+min(1.65,h*7);
    float toe=1-.23*smoothstep(.78,1,t);
    return grounded*(.52*exp2(-d*168)+.21*exp2(-d*47)+.27*toe*exp2(-d*321));
 } 
 float footprints(float2 x,float4 steps,float4 l,float4 r,float4 height){
    float2 a=steps.xy-x,b=steps.zw-x;
    if(min(dot(a,a),dot(b,b))>.41)return 0;
    float left=dot(a,a)<.41?soleShade(x,l,height.xy):0;
    float right=dot(b,b)<.41?soleShade(x,r,height.zw):0;
    return max(left,right);
 }
 // Coordinates in the original panoramic painting, measured from top left.
 float2 millAxes(float2 delta,float angle){
    float sn,cs;sincos(angle,sn,cs);
    float2 q=abs(float2(cs*delta.x+sn*delta.y,cs*delta.y-sn*delta.x));
    return float2(max(q.x,q.y),min(q.x,q.y));
 }
 void mill(inout float3 c,float2 px,float2 hub,float radius,float original,float speed){
    float2 v=(px-hub)/radius;
    if(dot(v,v)>1.31)return;
    float2 old=millAxes(v,original);
    // Replace only the painted sails, preserving the roof and hillside.
    float mask=(1-smoothstep(.13,.18,old.y))*(1-smoothstep(1.025,1.09,old.x));
    mask*=smoothstep(.10,.17,old.x)*(1-smoothstep(.11,.37,c.r));
    if(v.y>0)mask*=smoothstep(.095+.21*v.y,.135+.21*v.y,abs(v.x));
    float2 sky=float2(hub.x+sign(v.x)*radius*1.14,px.y);
    sky.y=min(sky.y,hub.y+radius*.81);
    float3 clearSky=tex2Dlod(_MainTex,float4(sky.x/2172,1-sky.y/724,0,0)).rgb;
    c=lerp(c,clearSky,mask);
    float2 b=millAxes(v,original+speed*_Time.y);
    float rail=min(b.y-.014,abs(b.y-.083)-.012);
    float lattice=abs(frac(b.x*10+.5)-.5)*.1-.011;
    float blade=max(max(.217-b.x,b.x-1),max(b.y-.09,min(rail,lattice)));
    float axle=max(b.y-.019,b.x-.99);
    float aa=1.05/radius;
    float alpha=1-smoothstep(-aa,aa,min(min(axle,blade),length(v)-.06));
    c=lerp(c,float3(.021,.015,.027),alpha*.94);
 }
 float cascade(float2 p,float2 origin,float2 extent){
    float2 st=(p-origin)/extent;
    [branch] if(any(st<0)||any(st>1))return 0;
    float x=st.x+.22*exp(-9*st.y);
    float flow=sin(x*37+1.6*sin(17*x)+.6*st.y);
    float drops=sin(24*st.y-_Time.y*12+sin(x*29)*4);
    drops=.68*drops+.32*sin(44*st.y-_Time.y*18+cos(x*41));
    float spray=smoothstep(.61,.93,st.y)*(1-smoothstep(.93,1,st.y));
    flow+=spray*(.35+.24*sin(x*17+_Time.y*2));
    return smoothstep(0,.14,st.y)*(1-smoothstep(.78,1,st.y))*smoothstep(.04,.24,x)*
        (1-smoothstep(.88,1,x))*smoothstep(.1,1,flow)*(.5+.5*drops);
 }
 half4 frag(F i):SV_Target {
 float3 d=normalize(i.w-_WorldSpaceCameraPos);
 if(_Mode==1){
   float a=atan2(d.x,d.z)+.567;
   a-=a>3.141593?6.283185:0;
   float h=asin(d.y);
   float2 front=float2(.49+a*.607,.276+h*1.71);
   // Each flank has its own painting. Continuous filtering through north and south.
   float arc=abs(a);
   float2 rear=float2(.5+(a-sign(a)*3.141593)*.549,.332+h*1.58);
   float2 flank=float2(.5+sign(a)*(arc-1.573)*.55,(a>0?.279:.326)+h*1.62);
   float2 shoreUV=clamp(flank,.001,.999);
   float2 sz=float2(2172,724);
   float2 sidePx=sz*float2(shoreUV.x,1-shoreUV.y);
   float tide=smoothstep(551,565,sidePx.y)*(1-smoothstep(.28,.39,abs(shoreUV.x-.5)));
   float ripples=sin(sidePx.y*1.51+_Time.y*1.74+sin(shoreUV.x*58));
   float2 dx=float2(length(ddx(d.xz))*.55,0);
   float2 dy=float2(0,length(float2(ddx(h),ddy(h)))*1.62);
   dx.x=max(dx.x,.00015);
   if(a>0)shoreUV.x+=.00064*ripples*tide;
   float3 side=0,distant=0;
   [branch] if(arc>.63 && arc<2.445){
   side=a>0?tex2Dgrad(_East,shoreUV,dx,dy).rgb:tex2Dgrad(_West,shoreUV,dx,dy).rgb;
   float drops=a>0?cascade(sidePx,float2(1557,350),float2(58,154)):cascade(sidePx,float2(716,439),float2(33,73));
   side+=float3(.125,.107,.117)*drops;
   if(a>0)side+=float3(.072,.032,.016)*tide*smoothstep(.62,1,ripples)*saturate(side.r*2);
   }
   [branch] if(arc>2.28){
   distant=tex2Dgrad(_Back,clamp(rear,.001,.999),dx,dy).rgb;
   float2 backPx=sz*float2(rear.x,1-rear.y);
   distant+=float3(.098,.085,.11)*(cascade(backPx,float2(1816,411),float2(31,99))+cascade(backPx,float2(1365,506),float2(26,72)));
   }
   // Recover the painted edges on the rock faces, without sharpening cloud seams.
   float join=smoothstep(2.285,2.443,arc);
   float3 mountain=lerp(side,distant,join);
   float slopes=smoothstep(.01,.065,h)*(1-smoothstep(.213,.346,h));
   float crags=slopes*(1-smoothstep(.13,.31,mountain.r-mountain.b));
   float3 broad=0;
   [branch] if(crags>.01 && arc>.63){
      if(arc<2.445) broad=(a>0?tex2Dgrad(_East,shoreUV,dx*3,dy*3):tex2Dgrad(_West,shoreUV,dx*3,dy*3)).rgb;
      if(arc>2.28)broad=lerp(broad,tex2Dgrad(_Back,clamp(rear,.001,.999),dx*3,dy*3).rgb,join);
      mountain+=crags*clamp((mountain-broad)*.39,-.027,.037);
   }
   float windowGlow=smoothstep(.3,.65,mountain.r)*smoothstep(.065,.28,mountain.g)*(1-smoothstep(.07,.14,h));
   mountain+=float3(.091,.033,.005)*windowGlow*(.7+.3*sin(_Time.y*1.92+sin(arc*164)*4));
   float2 uv=clamp(front,.003,.997);
   float water=(1-smoothstep(.20,.273,uv.y))*smoothstep(.40,.53,uv.x)*(1-smoothstep(.68,.82,uv.x));
   uv.x+=water*.00028*sin(_Time.y*1.6+uv.y*476);
   float3 bay=0;
   float2 du=ddx(uv),dv=ddy(uv);
   [branch] if(arc<.86){
   bay=tex2Dgrad(_MainTex,uv,du,dv).rgb;
   float2 px=float2(uv.x,1-uv.y)*float2(2172,724);
   if(px.x>1600){
      mill(bay,px,float2(2000,274),105,-.57,.263);
      mill(bay,px,float2(1802,399),49,.49,.32);
      mill(bay,px,float2(1654,461),33,.50,.36);
   }
   float spray=cascade(px,float2(450,380),float2(58,125))+cascade(px,float2(769,445),float2(37,86));
   bay+=float3(.095,.085,.105)*spray;
   float gleam=sin(px.y*2.36+sin(px.x*.049+_Time.y*1.73)*1.4+_Time.y*2.1);
   bay+=water*smoothstep(.65,1,gleam)*smoothstep(.32,.84,bay.r)*float3(.107,.076,.031);

   }
   // Small glints break up the reflected column below the sun.
   float reflection=1-smoothstep(.013,.079,abs(uv.x-.61+.009*sin(uv.y*171)));
   float flicker=sin(uv.y*771+1.6*sin(uv.x*152+_Time.y*.87)+_Time.y*2.3);
   bay+=float3(.24,.084,.019)*reflection*water*smoothstep(.61,.94,flicker);
   float ragged=.014*sin(35*h+sin(67*h))+.009*sin(71*h+1.3)+.005*sin(201*h);
   float blendArc=arc+ragged*(a<0?1:.38);
   float mixH=a<0?smoothstep(.728,.803,blendArc):smoothstep(.768,.827,blendArc);
   // Spread the colour change across the cloud bank without erasing the mill vanes.
   float high=smoothstep(.193,.325,h);
   float hue=smoothstep(.438,1.078,arc);
   float scarlet=1-smoothstep(.69,1.11,arc);
   float cloud=saturate((mountain.r-.098)*2.9)*smoothstep(.072,.214,h);
   mountain=lerp(mountain,mountain*float3(1.22,.94,.41)+float3(.094,.012,.001),scarlet*cloud);
   bay*=lerp(float3(1,1,1),float3(.86,.87,1.21),high*hue);
   mixH=lerp(mixH,smoothstep(.66,.814,arc+ragged*.38),high);
   // Follow the western ridge up to its crest. Keep cloud colour off the rock face.
   if(a<0){
     float ledge=.785-.066*smoothstep(.097,.228,h)-.040*smoothstep(.23,.303,h);
     float crag=arc-ledge+.57*ragged+.002*sin(480*h);
     float ridge=smoothstep(.046,.103,h)*(1-smoothstep(.275,.314,h));
     mixH=lerp(mixH,smoothstep(-.004,.004,crag),ridge);
   }
   float3 c=lerp(bay,mountain,mixH);
   float mist2=1-smoothstep(.006,.044,abs(h-.087-.007*sin(17*a+_Time.y*.077)));
   c=lerp(c,float3(.466,.314,.346),mist2*.073*smoothstep(.25,.52,arc)*(1-smoothstep(.24,.48,c.r)));
   float altitude=lerp(front.y,lerp(flank.y,rear.y,join),mixH);
   // Fade into the upper sky before the texture ends, avoiding vertical stripes.
   float upper=smoothstep(.853,.998,altitude);
   c=lerp(c,lerp(float3(.279,.041,.05),float3(.099,.021,.071),hue),upper);
   float bank=sin(a*19+_Time.y*.147)+.55*sin(a*41-_Time.y*.19);
   float fog=1-smoothstep(.005,.052,abs(h-.029-.007*bank));
   float shore=smoothstep(.09,.28,abs(a-.20));
   // Low, wind-driven banks just above the shores. Preserve the disc and sails.
   float lower=1-smoothstep(.006,.032,abs(h-.061+.005*bank-.003*sin(a*73+_Time.y*.13)));
   float folds=smoothstep(-.89,.87,sin(31*a-.096*_Time.y)+.41*bank);
   float veil=shore*(fog*.182+lower*(.035+.079*folds))*(1-smoothstep(.26,.53,c.r));
   c=lerp(c,lerp(float3(.425,.273,.31),float3(.627,.363,.257),scarlet),veil);
   c=lerp(c,float3(.08,.029,.075),smoothstep(1,2.15,altitude));
   c=lerp(c,float3(.135,.063,.11),1-smoothstep(.005,.09,lerp(front.y,lerp(flank.y,rear.y,join),mixH)));
   float sunDist=length((front-float2(.61,.522))*float2(3,1));
   c+=float3(.235,.068,.012)*exp(-sunDist*6.95);
   c+=float3(.021,.006,.002)*exp(-abs(h-.025)*16);
   float heat=exp(-7*abs(h-.072))*exp(-1.73*abs(a-.24));
   c+=heat*float3(.044,.013,.006); c.g*=1-.14*smoothstep(.56,.88,c.r);
   c*=float3(1.045,.984,.99);
   return half4(c,1);
 }
 float3 fromSteel=_SteelLight.xyz-i.w;
 float steelFade=_SteelLight.w/(1+dot(fromSteel,fromSteel)*2.37);
 float3 copper=steelFade*float3(.94,.36,.085);
 float direct=MainLightRealtimeShadow(TransformWorldToShadowCoord(i.w+float3(0,.019,0)));
 float3 key=lerp(float3(.46,.48,.61),float3(1.12,1.028,.941),direct);
 if(_Mode==4){
    clip(i.w.y-.004);
    return half4(i.col.rgb*key*lerp(.36,.86,smoothstep(.016,.33,i.w.y)),1);
 }
 if(_Mode==3){
    float q=saturate((i.uv.y-.65)/.35);
    float featherPhase=66*q-abs(i.uv.x)*4+i.col.r*8;
    float strand=sin(featherPhase)*(1-smoothstep(1.2,3.14,fwidth(featherPhase)));
    float strands=1-smoothstep(.2,.97,fwidth(q)*66);
    strand*=strands;
    float feather=1-smoothstep(.58,1.09,abs(i.uv.x)+strand*.125);
    clip(feather-.27);
    float3 stem=i.col.b<.10 ? i.col.rgb : float3(.19,.14,.045)*(.5+i.col.r);
    float3 plume=i.col.rgb*(.72+.26*q+strand*.082+.13*feather);
    float rachis=1-smoothstep(.012,.092,abs(i.uv.x-.065*sin(8*q)));
    plume+=float3(.123,.083,.052)*rachis;
    float edgeSun=pow(saturate(dot(normalize(i.w-_WorldSpaceCameraPos),normalize(float3(.2,.12,1)))),6);
    plume+=float3(.201,.109,.068)*edgeSun*q;
    plume*=float3(1.057,.943,.892);
    float warmRim=smoothstep(.49,.88,abs(i.uv.x))*(1-smoothstep(.91,1,q));
    plume+=float3(.141,.086,.046)*warmRim*edgeSun;
    plume*=.86+.14*smoothstep(.05,.63,q);
    float inkLine=smoothstep(.50,.93,abs(i.uv.x)+.062*strand);
    plume*=1-.26*inkLine;
    plume+=float3(.071,.043,.024)*smoothstep(.5,.91,strand)*q;
    return half4(copper+key*lerp(stem,plume,smoothstep(.635,.735,i.uv.y)*smoothstep(.12,.48,i.w.y)),1);
 }
 float2 x=i.w.xz;
 float shade=shadow(x,_HeroFeet)*shadow(x,_MasterFeet);
 shade*=1-.27*exp(-dot(x-_HeroFeet.xz,x-_HeroFeet.xz)*3)*_HeroFeet.w;
 shade*=1-.31*exp(-dot(x-_MasterFeet.xz,x-_MasterFeet.xz)*3)*_MasterFeet.w;
 if(_Mode==2){
    half4 tuft=tex2D(_MainTex,i.uv);
    clip(tuft.a-.4);
    float3 t=tuft.rgb*i.col.rgb*shade;
    float goldTips=smoothstep(.57,.97,i.uv.y);
    t=lerp(t,t*float3(1.1,.98,.93),goldTips);
    float sunward=pow(saturate(dot(normalize(i.w-_WorldSpaceCameraPos),normalize(float3(.2,.15,1)))),8);
    t+=float3(.063,.023,.01)*goldTips*sunward;
    float glimmer=smoothstep(.71,.91,i.uv.y)*smoothstep(.46,.81,tuft.r);
    t+=float3(.123,.081,.05)*glimmer;
    t*=float3(.96,.985,1.012);
    t*=lerp(float3(.26,.39,.24),float3(.94,.86,.77),smoothstep(.27,1.22,i.w.y));
    return half4(t*key+copper*.86,1);
 }
 shade*=1-.78*max(footprints(x,_StepsA,_SoleAL,_SoleAR,_LiftA)*_HeroFeet.w,footprints(x,_StepsB,_SoleBL,_SoleBR,_LiftB)*_MasterFeet.w);
 float2 uv=x*.131;
 float3 stone=tex2D(_MainTex,uv).rgb;
 float3 glaze=tex2D(_MainTex,float2(x.y,-x.x)*.047+float2(.22,.31)).rgb;
 float lane=length(x*float2(.95,.73))+.52*sin(x.y*1.8+x.x*.8)+sin(x.x*2.5+x.y*.37)*.24;
 float3 detail=tex2D(_MainTex,float2(x.x*.717-x.y*.35,x.y*.712+x.x*.35)).rgb;
 float3 c=stone*float3(.73,.824,.99)*(.76+glaze.r*.54);
 float pebble=smoothstep(.174,.297,detail.r+.37*detail.g);
 c*=.84+.21*pebble+.29*detail.g;
 c=lerp(c,c*float3(.97,1.18,.81),smoothstep(.15,.23,detail.g)*.38);
 float2 stoneNoise=x*float2(.52,.67);
 float light=.85+.15*sin(stoneNoise.x*2.8+cos(stoneNoise.y*3))+.08*sin(4*stoneNoise.y+stoneNoise.x);
 c*=light*lerp(float3(.9,.92,1.04),float3(1.055,.98,.89),direct);
 float brush=sin(x.x*13+sin(8*x.y))*sin(x.y*17+sin(12*x.x));
 c*=1+.048*brush;
 float patch=smoothstep(.127,.21,detail.g+.038*brush+.039*cos(x.y*4+x.x));
 float3 dry=lerp(c,float3(.155,.125,.078),.33);
 c=lerp(dry,c*float3(.57,.78,.49),patch*.61);
 float stipple=smoothstep(.276,.37,detail.r)*smoothstep(.08,.19,glaze.g);
 c+=float3(.053,.039,.019)*stipple;
 float moss=smoothstep(.14,.36,glaze.g+.04*brush)*smoothstep(1.45,4.2,lane);
 c=lerp(c,c*float3(.49,.83,.45),moss*.68);
 float sideLight=smoothstep(.7,4.7,lane);
 c*=lerp(float3(1.08,1.02,.99),float3(.87,.965,.863),sideLight);
 c+=float3(.038,.021,.009)*smoothstep(.33,.48,detail.r)*direct;
 c*=lerp(1,float3(.42,.66,.48),smoothstep(2.4,9.0,lane));
 float3 flash=_SteelLight.xyz-i.w;
 float impact=_SteelLight.w/(1+dot(flash,flash)*2.5);
 return half4(c*shade*key+impact*float3(.65,.245,.05),1);
 }
 ENDHLSL
 }
 Pass {
 Name "ShadowCaster"
 Tags { "LightMode"="ShadowCaster" }
 Cull Off ZWrite On ZTest LEqual ColorMask 0
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment silhouette
 half4 silhouette(F i):SV_Target{
    if(_Mode<1.5)discard;
    if(_Mode<2.5)clip(tex2D(_MainTex,i.uv).a-.51);
    return 0;
 }
 ENDHLSL
 }
 }
}

