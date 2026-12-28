Shader "Mare/Tinta" {
 SubShader {
    Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+3"}
    Pass {
        Cull Off ZWrite Off ZTest LEqual
        HLSLPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Mechas.hlsl"
        struct In {float4 pos:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;};
        struct Out {float4 pos:SV_POSITION;float facing:TEXCOORD0;float exposure:TEXCOORD1;float ivory:TEXCOORD2;};
        Out vert(In i){
            Out o;
            if(i.uv.y<-.8 && i.uv.x>0){
                i.pos.xyz=PoenteLocks(i.pos.xyz,i.uv.x,_Time.y);
            }
            float3 world=TransformObjectToWorld(i.pos.xyz);
            float3 eye=normalize(_WorldSpaceCameraPos-world);
            float3 normal=TransformObjectToWorldNormal(i.n);
            o.facing=dot(normal,eye);
            o.ivory=i.uv.y< -1.38 && i.uv.y> -1.5 ? 1:0;
            float2 across=mul((float3x3)UNITY_MATRIX_V,normal).xy;
            float4 c=TransformWorldToHClip(world-eye*.009);
            o.exposure=saturate(dot(normal,normalize(float3(.28,.49,.83))));
            float size=lerp(1.19,.39,o.exposure)*clamp(_ScreenParams.y/980,.69,1.75);
            c.xy+=across*size*(2-.77*o.ivory)*c.w/_ScreenParams.xy;
            o.pos=c;return o;
        }
        half4 frag(Out i):SV_Target{
            clip(.048-i.facing);
            float3 inkStroke=lerp(float3(.024,.012,.023),float3(.146,.063,.031),i.exposure);
            return half4(lerp(inkStroke,float3(.195,.111,.089),i.ivory*.83),1);
        }
        ENDHLSL
    }
 }
}

