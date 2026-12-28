Shader "Mare/Poeira" {
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" "RenderType"="Transparent"}
 Pass {
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V{float3 p:POSITION;float2 uv:TEXCOORD0; float4 tint:COLOR;};
 struct F{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float4 tint:COLOR;float h:TEXCOORD1;};
 F vert(V v){
   F o;
   o.p=TransformWorldToHClip(v.p);o.uv=v.uv;o.tint=v.tint;o.h=v.p.y;return o;
 }
 half4 frag(F i):SV_Target {
    float2 uv=i.uv;
    float r=dot(uv,uv)+.066*sin(uv.x*13+uv.y*4)*sin(uv.y*14-uv.x*5);
    float ink=(1-smoothstep(.15,.97,r))*.62+(1-smoothstep(.42,.52,r))*.38;
    float fill=smoothstep(.002,.05,i.h);
    float3 tone=lerp(float3(.29,.144,.071),float3(.91,.586,.296),saturate(.61+.48*uv.y));
    return half4(tone*i.tint.rgb,i.tint.a*ink*fill);
 }
 ENDHLSL
 }
 }
}
