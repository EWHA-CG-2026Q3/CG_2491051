Shader "CG/S25/PuddleSurface"
{
    Properties
    {
        _BaseColor ("Puddle Color", Color) = (0.015,0.08,0.16,0.82)
        _EdgeColor ("Wet Edge Color", Color) = (0.08,0.45,0.65,1)
        _Opacity ("Opacity", Range(0,1)) = 0.82
        _RippleScale ("Ripple Scale", Float) = 5
        _RippleSpeed ("Ripple Speed", Float) = 0.7
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Name "PuddleSurface" Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes { float4 positionOS:POSITION; float3 normalOS:NORMAL; float2 uv:TEXCOORD0; };
            struct Varyings { float4 positionHCS:SV_POSITION; float3 positionWS:TEXCOORD0; float2 uv:TEXCOORD1; };
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor, _EdgeColor; float _Opacity, _RippleScale, _RippleSpeed;
            CBUFFER_END
            Varyings vert(Attributes IN) { Varyings OUT; VertexPositionInputs p=GetVertexPositionInputs(IN.positionOS.xyz); OUT.positionHCS=p.positionCS; OUT.positionWS=p.positionWS; OUT.uv=IN.uv; return OUT; }
            half4 frag(Varyings IN) : SV_Target
            {
                float2 centered=IN.uv*2.0-1.0; float radial=length(centered); float ripple=0.5+0.5*sin(radial*_RippleScale-_Time.y*_RippleSpeed); float edge=smoothstep(0.55,0.98,radial); float highlight=smoothstep(0.62,0.88,ripple)*(1.0-edge*0.65); float3 col=lerp(_BaseColor.rgb,_EdgeColor.rgb,edge*0.8)+highlight*_EdgeColor.rgb*0.22; float alpha=saturate(_Opacity*(1.0-smoothstep(1.0,1.08,radial))); return half4(col,alpha);
            }
            ENDHLSL
        }
    }
}
