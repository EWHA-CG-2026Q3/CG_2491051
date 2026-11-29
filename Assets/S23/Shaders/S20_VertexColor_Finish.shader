Shader "CG/S20_VertexColor_Finish"
{
    Properties { _BaseColor ("Base Color", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Name "VertexColor"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes { float4 positionOS:POSITION; float4 color:COLOR; };
            struct Varyings { float4 positionCS:SV_POSITION; float4 color:COLOR; };
            CBUFFER_START(UnityPerMaterial) half4 _BaseColor; CBUFFER_END
            Varyings vert(Attributes i) { Varyings o; o.positionCS=TransformObjectToHClip(i.positionOS.xyz); o.color=i.color; return o; }
            half4 frag(Varyings i):SV_Target { return i.color*_BaseColor; }
            ENDHLSL
        }
    }
}
