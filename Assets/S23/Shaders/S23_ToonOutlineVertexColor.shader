Shader "CG/S23_ToonOutlineVertexColor"
{
    Properties
    {
        _BaseMap ("Base Map", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1,1,1,1)
        _ShadeColor ("Shade Color", Color) = (0.15,0.22,0.25,1)
        _OutlineColor ("Outline Color", Color) = (0.015,0.02,0.025,1)
        _OutlineWidth ("Outline Width", Range(0,0.08)) = 0.018
        _Steps ("Toon Steps", Range(2,6)) = 3
        _VertexColorStrength ("Vertex Color Strength", Range(0,1)) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }

        Pass
        {
            Name "ToonAndVertexColor"
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float4 color : COLOR;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half4 _ShadeColor;
                half4 _OutlineColor;
                half _OutlineWidth;
                half _Steps;
                half _VertexColorStrength;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs positionInputs = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = positionInputs.positionCS;
                output.positionWS = positionInputs.positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.color = input.color;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half3 normalWS = normalize(input.normalWS);
                Light mainLight = GetMainLight();
                half ndl = abs(dot(normalWS, mainLight.direction));
                half steps = max(2.0h, _Steps);
                half toon = floor(ndl * steps) / (steps - 1.0h);
                toon = saturate(toon);
                half3 lighting = lerp(_ShadeColor.rgb, mainLight.color, toon);
                half4 textureColor = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
                half3 vertexTint = lerp(half3(1,1,1), input.color.rgb, _VertexColorStrength);
                half3 color = textureColor.rgb * _BaseColor.rgb * vertexTint * lighting;

                // URP normally selects one forward pass. This view-rim keeps the outline
                // readable while the explicit second pass below preserves the S20 2-pass method.
                half3 viewDirection = normalize(GetWorldSpaceViewDir(input.positionWS));
                half rim = smoothstep(0.58h, 0.92h, 1.0h - abs(dot(normalWS, viewDirection)));
                color = lerp(color, _OutlineColor.rgb, rim * 0.78h);
                return half4(color, textureColor.a * _BaseColor.a);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ExpandedBackfaceOutline"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Front
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vertOutline
            #pragma fragment fragOutline
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half4 _ShadeColor;
                half4 _OutlineColor;
                half _OutlineWidth;
                half _Steps;
                half _VertexColorStrength;
            CBUFFER_END

            float4 vertOutline(float4 positionOS : POSITION, float3 normalOS : NORMAL) : SV_POSITION
            {
                positionOS.xyz += normalize(normalOS) * _OutlineWidth;
                return TransformObjectToHClip(positionOS.xyz);
            }

            half4 fragOutline() : SV_Target
            {
                return _OutlineColor;
            }
            ENDHLSL
        }
    }
}
