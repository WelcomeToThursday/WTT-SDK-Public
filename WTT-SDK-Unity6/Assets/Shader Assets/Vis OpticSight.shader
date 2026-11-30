// Stand-in for the game's shader. The bundle build swaps it for the one in the client's shaders bundle
Shader "Vis OpticSight"
{
    Properties
    {
        _MarkTex ("Mark Texture", 2D) = "white" {}
        _MaskTex ("Mask Texture(A)", 2D) = "white" {}
        _MaskTex2 ("Mask Texture2(A)", 2D) = "white" {}
        _MarkLightness ("Mark Lightness", Range(0, 0.1)) = 0.015
        _ShiftDirection ("_ShiftDirection", Vector) = (0, 0, 1, 0)
        _Shifts ("_Shifts", Vector) = (0, 0, 0, 0)
        _Scales ("_Scales", Vector) = (100, 100, 100, 100)
        _NormalHideness ("_NormalHideness", Range(1, 256)) = 6
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MarkTex;
            float4 _MarkTex_ST;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.texcoord, _MarkTex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                return tex2D(_MarkTex, i.uv);
            }
            ENDCG
        }
    }
}
