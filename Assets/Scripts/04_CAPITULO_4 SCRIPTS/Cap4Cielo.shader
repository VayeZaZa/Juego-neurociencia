// Cielo pintado (una imagen panorámica en una esfera grande): sin neblina, para que se vean sus colores tal cual.
// Se pinta después del cielo de fondo, así puede aparecer fundiéndose encima (con el alfa de _BaseColor).
Shader "Cap4/Cielo"
{
    Properties { _BaseMap ("Imagen", 2D) = "white" {} _BaseColor ("Color", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent-100" "IgnoreProjector"="True" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _BaseMap;
            float4 _BaseMap_ST;
            float4 _BaseColor;
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert (float4 v : POSITION, float2 uv : TEXCOORD0) { v2f o; o.pos = UnityObjectToClipPos(v); o.uv = uv * _BaseMap_ST.xy + _BaseMap_ST.zw; return o; }
            float4 frag (v2f i) : SV_Target { return tex2D(_BaseMap, i.uv) * _BaseColor; }
            ENDHLSL
        }
    }
}
