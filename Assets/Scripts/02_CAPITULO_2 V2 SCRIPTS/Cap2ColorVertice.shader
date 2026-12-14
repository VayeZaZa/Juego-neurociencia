// Shader sin luz que pinta el color de cada vértice tal cual.
// Lo usa el tablero de Adelson: así la casilla A y la B salen en pantalla EXACTAMENTE del mismo gris
// (la sombra está "pintada" en los colores, no la calcula la luz).
Shader "Cap2/ColorVertice"
{
    Properties { }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Cull Back
            ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float4 color : COLOR; };
            struct v2f { float4 pos : SV_POSITION; float4 color : COLOR; };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                return o;
            }

            float4 frag (v2f i) : SV_Target { return i.color; }
            ENDHLSL
        }
    }
}
