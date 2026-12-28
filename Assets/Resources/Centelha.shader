Shader "Mare/Centelha" {
 SubShader{
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+30" "RenderType"="Transparent"}
 Pass {
 Cull Off ZWrite Off Blend One One
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V{float4 p:POSITION;float4 c:COLOR;float2 uv:TEXCOORD0;};
 struct F{float4 p:SV_POSITION;float4 c:COLOR;float2 uv:TEXCOORD0;};
 F vert(V i){F o;o.p=TransformObjectToHClip(i.p.xyz);o.c=i.c;o.uv=i.uv;return o;}
 half4 frag(F i):SV_Target{
 float intensity=pow(saturate(1-abs(i.uv.y)),2.0)*saturate(1-i.uv.x*i.uv.x);
 return half4(i.c.rgb*(i.c.a*intensity),0);
 }
 ENDHLSL
 }
 }
}
