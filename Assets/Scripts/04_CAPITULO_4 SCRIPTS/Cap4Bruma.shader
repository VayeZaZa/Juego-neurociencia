// Franja de neblina del horizonte: se pinta justo después del fondo y antes de los caminos, para no taparlos.
Shader "Cap4/Bruma"
{
    Properties { _BaseMap ("Imagen", 2D) = "white" {} _BaseColor ("Color", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Geometry-45" "IgnoreProjector"="True" }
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
            float4 _BaseColor;
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert (float4 v : POSITION, float2 uv : TEXCOORD0) { v2f o; o.pos = UnityObjectToClipPos(v); o.uv = uv; return o; }
            float4 frag (v2f i) : SV_Target { return tex2D(_BaseMap, i.uv) * _BaseColor; }
            ENDHLSL
        }
    }
}
