Shader "Hidden/SDK/EFT Preview Sharpen"
{
    Properties
    {
        _MainTex ("Source", 2D) = "white" {}
        _Strength ("Strength", Range(0, 5)) = 0.6
        _Clamp ("Clamp", Range(0, 1)) = 0.05
    }

    SubShader
    {
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _Strength;
            float _Clamp;

            float4 frag(v2f_img input) : SV_Target
            {
                float2 uv = input.uv;
                float2 texel = abs(_MainTex_TexelSize.xy);
                float4 center = tex2D(_MainTex, uv);
                float3 neighbors =
                    tex2D(_MainTex, uv + texel * float2( 0.5, -1.0)).rgb +
                    tex2D(_MainTex, uv + texel * float2(-1.0, -0.5)).rgb +
                    tex2D(_MainTex, uv + texel * float2( 1.0,  0.5)).rgb +
                    tex2D(_MainTex, uv + texel * float2(-0.5,  1.0)).rgb;

                // CC_Sharpen's ordinary color pass uses a clamped luma detail signal.
                const float3 lumaWeights = float3(0.141591594, 0.476323217, 0.048085202);
                float detail = dot(center.rgb - 0.25 * neighbors, lumaWeights);
                return center + clamp(detail * _Strength, -_Clamp, _Clamp);
            }
            ENDCG
        }
    }
    Fallback Off
}
