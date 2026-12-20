Shader "Hidden/SDK/Inspection Workshop Backdrop"
{
    Properties
    {
        _MainTex ("Background Texture", 2D) = "black" {}
        _Tint ("Background Tint", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _Tint;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float4 screen : TEXCOORD0;
            };

            Varyings vert(float4 position : POSITION)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(position);
                output.screen = ComputeScreenPos(output.position);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 uv = input.screen.xy / input.screen.w;
                half4 background = tex2D(_MainTex, uv) * _Tint;
                // The UI image is translucent and displayed over a black preview area.
                return half4(background.rgb * background.a, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
