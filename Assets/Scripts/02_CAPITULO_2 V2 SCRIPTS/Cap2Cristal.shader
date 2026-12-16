// Cristal de hielo low poly (Sala 4): deja ver un poco lo que hay detrás, los bordes brillan y cada
// cara refleja la luz distinto. El color del vértice aclara u oscurece cada faceta. Liviano para celular.
Shader "Cap2/Cristal"
{
    Properties
    {
        _ColorHondo ("Color de las caras en sombra", Color) = (0.30, 0.58, 0.90, 1)
        _ColorClaro ("Color de las caras con luz", Color) = (0.80, 0.94, 1, 1)
        _ColorBorde ("Brillo de los bordes", Color) = (1, 1, 1, 1)
        _Opacidad ("Opacidad", Range(0.2, 1)) = 0.72
        _Borde ("Fuerza del borde", Range(0, 2)) = 0.9
        _Destello ("Fuerza del destello", Range(0, 2)) = 0.8
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent-50" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _ColorHondo, _ColorClaro, _ColorBorde;
                half _Opacidad, _Borde, _Destello;
            CBUFFER_END

            struct Entrada { float4 pos : POSITION; float3 normal : NORMAL; half4 color : COLOR; };
            struct Salida { float4 pos : SV_POSITION; float3 mundo : TEXCOORD0; float3 normal : TEXCOORD1; half4 color : COLOR; };

            Salida vert(Entrada e)
            {
                Salida s;
                s.mundo = TransformObjectToWorld(e.pos.xyz);
                s.pos = TransformWorldToHClip(s.mundo);
                s.normal = TransformObjectToWorldNormal(e.normal);
                s.color = e.color;
                return s;
            }

            half4 frag(Salida s) : SV_Target
            {
                half3 n = normalize(s.normal);
                half3 v = normalize(GetWorldSpaceViewDir(s.mundo));
                Light luz = GetMainLight(TransformWorldToShadowCoord(s.mundo));
                half sombra = lerp(0.55, 1, luz.shadowAttenuation);
                half d = saturate(dot(n, luz.direction) * 0.5 + 0.5) * sombra;
                half borde = pow(1 - saturate(dot(n, v)), 2.5) * _Borde;
                half destello = pow(saturate(dot(n, normalize(v + luz.direction))), 40) * _Destello * luz.shadowAttenuation;
                half3 c = lerp(_ColorHondo.rgb, _ColorClaro.rgb, d * d * 1.1) * s.color.rgb;
                c = lerp(c, _ColorBorde.rgb, saturate(borde * 0.7)) + destello;
                return half4(c, saturate(_Opacidad + borde * 0.35 + destello));
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _ColorHondo, _ColorClaro, _ColorBorde;
                half _Opacidad, _Borde, _Destello;
            CBUFFER_END
            float3 _LightDirection;
            struct Entrada { float4 pos : POSITION; float3 normal : NORMAL; };
            float4 vert(Entrada e) : SV_POSITION
            {
                float4 p = TransformWorldToHClip(ApplyShadowBias(TransformObjectToWorld(e.pos.xyz), TransformObjectToWorldNormal(e.normal), _LightDirection));
                #if UNITY_REVERSED_Z
                p.z = min(p.z, UNITY_NEAR_CLIP_VALUE);
                #else
                p.z = max(p.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return p;
            }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
