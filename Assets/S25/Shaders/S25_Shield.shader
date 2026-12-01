Shader "CG/S25/Shield"
{
    Properties
    {
        _FresnelColor ("Fresnel Color", Color) = (0.1,0.55,1,1)
        _BorderOpacity ("Border Opacity", Range(0,1)) = 1
        _Opacity ("Opacity", Range(0,1)) = 0.65
        _WaterColor ("Water Color", Color) = (0.05,0.35,0.9,1)
        _FlowDirection ("Flow Direction", Vector) = (0.7,0.2,0,0)
        _WaveSpeed ("Wave Speed", Float) = 1.5
        _WaveWidth ("Wave Width", Float) = 0.16
        _ImpactPosition ("Impact Position", Vector) = (0,0,0,0)
        _ImpactTime ("Impact Time", Float) = -1000
        _ImpactColor ("Impact Color", Color) = (0.25,0.85,1,1)
        _RingFade ("Ring Fade", Float) = 1.6
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Name "Forward" Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes { float4 positionOS:POSITION; float3 normalOS:NORMAL; float2 uv:TEXCOORD0; };
            struct Varyings { float4 positionHCS:SV_POSITION; float3 positionWS:TEXCOORD0; float3 normalWS:TEXCOORD1; float2 uv:TEXCOORD2; };
            CBUFFER_START(UnityPerMaterial)
                half4 _FresnelColor, _WaterColor, _ImpactColor; float _BorderOpacity, _Opacity, _WaveSpeed, _WaveWidth, _ImpactTime, _RingFade; float4 _FlowDirection, _ImpactPosition;
            CBUFFER_END
            Varyings vert(Attributes IN) { Varyings OUT; VertexPositionInputs p=GetVertexPositionInputs(IN.positionOS.xyz); OUT.positionHCS=p.positionCS; OUT.positionWS=p.positionWS; OUT.normalWS=TransformObjectToWorldNormal(IN.normalOS); OUT.uv=IN.uv; return OUT; }
            half4 frag(Varyings IN) : SV_Target
            {
                float3 N=normalize(IN.normalWS), V=normalize(GetWorldSpaceViewDir(IN.positionWS)); float fresnel=pow(1.0-saturate(dot(N,V)),3.0); float t=_Time.y;
                float2 flow=IN.uv+_FlowDirection.xy*t*0.08; float waves=0.5+0.5*sin(flow.x*35.0+sin(flow.y*17.0+t*2.0)); float waterMask=smoothstep(0.56,0.82,waves)*(0.35+0.65*fresnel);
                float age=t-_ImpactTime, ring=0.0;
                if(age>=0.0 && age<_RingFade){float radius=age*_WaveSpeed; float d=distance(IN.positionWS,_ImpactPosition.xyz); float ringLine=1.0-smoothstep(_WaveWidth*0.2,_WaveWidth,abs(d-radius)); ring=ringLine*saturate(1.0-age/max(_RingFade,0.001));}
                float3 border=_FresnelColor.rgb*fresnel*_BorderOpacity, water=_WaterColor.rgb*waterMask*_Opacity*0.45, ripple=_ImpactColor.rgb*ring*_Opacity; float alpha=saturate(fresnel*_BorderOpacity+waterMask*_Opacity*0.35+ring*_Opacity);
                return half4(border+water+ripple,alpha);
            }
            ENDHLSL
        }
    }
}
