Shader "Hidden/SDK/Inspection Environment"
{
    Properties
    {
        _Tex ("Environment", Cube) = "grey" {}
        _Tint ("Tint", Color) = (0.5, 0.5, 0.5, 1)
        _Exposure ("Exposure", Range(0, 8)) = 1
        _EnvironmentRotation ("Inverse Environment Rotation", Vector) = (0, 0, 0, 1)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            samplerCUBE _Tex;
            half4 _Tex_HDR;
            half4 _Tint;
            half _Exposure;
            float4 _EnvironmentRotation;
            struct appdata { float4 vertex : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 position : SV_POSITION; float3 direction : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            v2f vert(appdata input)
            {
                v2f output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.position = UnityObjectToClipPos(input.vertex);
                output.direction = input.vertex.xyz;
                return output;
            }
            half4 frag(v2f input) : SV_Target
            {
                float3 d = input.direction;
                float4 q = _EnvironmentRotation;
                d += 2 * cross(q.xyz, cross(q.xyz, d) + q.w * d);
                half3 color = DecodeHDR(texCUBE(_Tex, d), _Tex_HDR);
                return half4(color * _Tint.rgb * unity_ColorSpaceDouble.rgb * _Exposure, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
