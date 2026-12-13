Shader "CG/Final/Rim"
{
    Properties
    {
        _BaseColor("Base Color", Color) = (0.08, 0.16, 0.25, 1)
        _RimColor("Rim Color", Color) = (0.1, 0.7, 1, 1)
        _RimPower("Rim Power", Range(0.25, 8)) = 2.5
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionHCS : SV_POSITION; float3 positionWS : TEXCOORD0; float3 normalWS : TEXCOORD1; };
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _RimColor;
                half _RimPower;
            CBUFFER_END
            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionHCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }
            half4 frag(Varyings input) : SV_Target
            {
                half3 n = normalize(input.normalWS);
                half3 v = normalize(GetWorldSpaceViewDir(input.positionWS));
                Light mainLight = GetMainLight();
                half diffuse = saturate(dot(n, normalize(mainLight.direction)));
                half rim = pow(1.0h - saturate(dot(n, v)), _RimPower);
                half3 color = _BaseColor.rgb * (0.16h + diffuse * 0.72h) + _RimColor.rgb * rim * 1.8h;
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
