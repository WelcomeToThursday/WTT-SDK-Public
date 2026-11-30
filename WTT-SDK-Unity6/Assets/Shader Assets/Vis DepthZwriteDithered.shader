// Stand-in for the game's shader. The bundle build swaps it for the one in the client's shaders bundle
Shader "Visualizer/Transparent/DepthZwriteDithered"
{
    Properties
    {
        [MaterialEnum(Off,0,Front,1,Back,2)] _Cull ("Cull", Float) = 2
        [MaterialEnum(Transparent, 0, Tinted, 1)] _Tinted ("Tint", Float) = 0
        [Toggle(_ALPHA_PARALLAX_ON)] _UseDetailMaps ("Use parallax for alpha", Float) = 0
        _FrontParallax ("Front face parallax scale", Range(0, 20)) = 3
        _BackParallax ("Back face parallax scale", Range(0, 20)) = 2
        _Color ("Main Color", Color) = (1, 1, 1, 1)
        _OpacityScale ("Opacity scale", Range(0, 4)) = 1
        _SpecColor ("Specular Color", Color) = (0.5, 0.5, 0.5, 1)
        _ReflectColor ("Reflection Color", Color) = (1, 1, 1, 0.5)
        _MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
        _SpecTex ("Specular (R), Gloss (A)", 2D) = "white" {}
        _BumpMap ("Normalmap", 2D) = "bump" {}
        _Cube ("Reflection Cubemap", Cube) = "" {}
        _SpecPower ("Specular Power", Range(0.01, 10)) = 1
        _Glossness ("Glossness", Range(0.01, 50)) = 1
        _SpecVals ("Specular Vals", Vector) = (1.1, 2, 0, 0)
        _DefVals ("Defuse Vals", Vector) = (0.5, 0.7, 0, 0)
        _GlobalReflectionStrength ("_GlobalReflectionStrength", Float) = 1
        [Toggle(_ADDITIONAL_REFLECTION)] _AdditionalReflection ("Add fake reflection", Float) = 0
        _AdditionalReflectionStrength ("_AdditionalReflectionStrength", Float) = 0
        _Temperature ("_Temperature", Vector) = (0.1, 0.5, 0.5, 0)
    }

    SubShader
    {
        Tags { "Queue" = "AlphaTest" "RenderType" = "TransparentCutout" }

        Pass
        {
            Cull [_Cull]

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 color = tex2D(_MainTex, i.uv) * _Color;
                clip(color.a - 0.5);
                return color;
            }
            ENDCG
        }
    }
}
