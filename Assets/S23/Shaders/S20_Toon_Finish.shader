Shader "CG/S20_Toon_Finish"
{
    Properties
    {
        _BaseMap ("Base Map", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (0.1,0.75,0.9,1)
        _ShadeColor ("Shade Color", Color) = (0.04,0.12,0.18,1)
        _Steps ("Toon Steps", Range(2,6)) = 3
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Name "Toon"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct Attributes { float4 positionOS:POSITION; float3 normalOS:NORMAL; float2 uv:TEXCOORD0; };
            struct Varyings { float4 positionCS:SV_POSITION; half3 normalWS:TEXCOORD0; float2 uv:TEXCOORD1; };
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST; half4 _BaseColor; half4 _ShadeColor; half _Steps;
            CBUFFER_END
            Varyings vert(Attributes i) { Varyings o; o.positionCS=TransformObjectToHClip(i.positionOS.xyz); o.normalWS=TransformObjectToWorldNormal(i.normalOS); o.uv=TRANSFORM_TEX(i.uv,_BaseMap); return o; }
            half4 frag(Varyings i):SV_Target { Light l=GetMainLight(); half n=abs(dot(normalize(i.normalWS),l.direction)); half s=floor(n*max(2.0h,_Steps))/(max(2.0h,_Steps)-1.0h); half4 t=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv); return half4(t.rgb*_BaseColor.rgb*lerp(_ShadeColor.rgb,l.color,saturate(s)),t.a*_BaseColor.a); }
            ENDHLSL
        }
    }
}
