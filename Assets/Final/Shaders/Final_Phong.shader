Shader "CG/Final/Phong"
{
    Properties
    {
        _BaseColor("Base Color", Color) = (0.12, 0.32, 0.45, 1)
        _SpecularColor("Specular Color", Color) = (0.8, 0.95, 1, 1)
        _Shininess("Shininess", Range(1, 128)) = 48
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
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionHCS : SV_POSITION; float3 positionWS : TEXCOORD0; float3 normalWS : TEXCOORD1; float2 uv : TEXCOORD2; };
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _SpecularColor;
                half _Shininess;
            CBUFFER_END
            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionHCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                return output;
            }
            half4 frag(Varyings input) : SV_Target
            {
                Light mainLight = GetMainLight();
                half3 n = normalize(input.normalWS);
                half3 l = normalize(mainLight.direction);
                half3 v = normalize(GetWorldSpaceViewDir(input.positionWS));
                half3 h = normalize(l + v);
                half diffuse = saturate(dot(n, l));
                half specular = pow(saturate(dot(n, h)), _Shininess);
                half3 color = _BaseColor.rgb * (0.18h + mainLight.color * diffuse) + _SpecularColor.rgb * specular * 0.65h;
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
