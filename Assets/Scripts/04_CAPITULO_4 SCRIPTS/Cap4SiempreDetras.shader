// Segundo material de los caminos locos: no pinta nada; donde se ve un camino lo marca como lejano (a 50 de la cámara), y
// así los personajes y los globos, que se pintan después, siempre quedan por delante aunque el camino pase más cerca.
Shader "Cap4/SiempreDetras"
{
    Properties { }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry-30" }
        Pass
        {
            Cull Off
            ColorMask 0
            ZWrite On
            ZTest Always
            Stencil { Ref 8 ReadMask 8 Comp Equal }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float4 vert (float4 v : POSITION) : SV_POSITION
            {
                float4 p = UnityObjectToClipPos(v), lejos = mul(UNITY_MATRIX_P, float4(0, 0, -50, 1));
                p.z = lejos.z / lejos.w * p.w;
                return p;
            }

            float4 frag () : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
