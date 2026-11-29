Shader "CG/S20_Outline_Finish"
{
    Properties
    {
        _OutlineColor ("Outline Color", Color) = (0.01,0.015,0.02,1)
        _OutlineWidth ("Outline Width", Range(0,0.08)) = 0.025
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Name "Outline"
            Tags { "LightMode"="UniversalForward" }
            Cull Front
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _OutlineColor; half _OutlineWidth; CBUFFER_END
            float4 vert(float4 p:POSITION,float3 n:NORMAL):SV_POSITION { p.xyz+=normalize(n)*_OutlineWidth; return TransformObjectToHClip(p.xyz); }
            half4 frag():SV_Target { return _OutlineColor; }
            ENDHLSL
        }
    }
}
