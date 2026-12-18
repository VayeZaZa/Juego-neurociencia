// Caminos locos: color con sombreado suave. Cerca del suelo se deshacen en la neblina (no se ve el corte) y se pueden
// desvanecer enteros con _Nivel. Dejan una marca (stencil) para que «Cap4/SiempreDetras» los mande al fondo.
Shader "Cap4/Camino"
{
    Properties
    {
        _BaseMap ("Imagen", 2D) = "white" {}
        _BaseColor ("Color", Color) = (1,1,1,1)
        _Nivel ("Qué tanto se ve", Range(0,1)) = 1
        _Suelo ("Altura donde aparece y donde ya se ve completo", Vector) = (0.3, 6, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Geometry-40" "IgnoreProjector"="True" }
        Pass
        {
            Cull Back
            ZWrite On
            Blend SrcAlpha OneMinusSrcAlpha
            Stencil { Ref 8 WriteMask 8 Comp Always Pass Replace }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _BaseMap;
            float4 _BaseColor, _Suelo;
            float _Nivel;
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 n : TEXCOORD1; float y : TEXCOORD2; };
            v2f vert (float4 v : POSITION, float3 n : NORMAL, float2 uv : TEXCOORD0)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v);
                o.uv = uv;
                o.n = UnityObjectToWorldNormal(n);
                o.y = mul(unity_ObjectToWorld, v).y;
                return o;
            }
            float4 frag (v2f i) : SV_Target
            {
                float a = _Nivel * smoothstep(_Suelo.x, _Suelo.y, i.y);
                clip(a - 0.015);
                float luz = 0.74 + 0.24 * dot(normalize(i.n), normalize(float3(0.25, 0.75, 0.6)));
                return float4(tex2D(_BaseMap, i.uv).rgb * _BaseColor.rgb * float3(1, 0.93, 1) * luz, a);
            }
            ENDHLSL
        }
    }
}
