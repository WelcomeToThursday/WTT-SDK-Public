Shader "Hidden/SDK/EFT Deferred Lighting"
{
    Properties
    {
        _LightTexture0 ("Light Cookie", any) = "" {}
        _LightTextureB0 ("Light Attenuation", 2D) = "" {}
        _ShadowMapTexture ("Shadow Map", any) = "" {}
        _SrcBlend ("Source Blend", Float) = 1
        _DstBlend ("Destination Blend", Float) = 1
    }

    SubShader
    {
        Pass
        {
            Tags { "ShadowSupport" = "true" }
            ZWrite Off
            Blend [_SrcBlend] [_DstBlend]

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert_deferred
            #pragma fragment frag
            #pragma multi_compile_lightpass
            #pragma multi_compile ___ UNITY_HDR_ON

            #include "UnityCG.cginc"
            #include "UnityDeferredLibrary.cginc"
            #include "UnityGBuffer.cginc"
            #include "UnityPBSLighting.cginc"

            sampler2D _CameraGBufferTexture0;
            sampler2D _CameraGBufferTexture1;
            sampler2D _CameraGBufferTexture2;
            float _NightVisionOn;

            half4 frag(unity_v2f_deferred input) : SV_Target
            {
                float3 worldPosition;
                float2 uv;
                half3 lightDirection;
                float attenuation;
                float fadeDistance;
                UnityDeferredCalculateLightParams(input, worldPosition, uv, lightDirection, attenuation, fadeDistance);

                UnityStandardData surface = UnityStandardDataFromGbuffer(
                    tex2D(_CameraGBufferTexture0, uv),
                    tex2D(_CameraGBufferTexture1, uv),
                    tex2D(_CameraGBufferTexture2, uv));

                // EFT reserves pure red lights for infrared. Its deferred pass clamps
                // their diffuse input and suppresses the specular lobe.
                float3 intensityAsRed = float3(length(_LightColor.rgb), 0.0, 0.0);
                bool infrared = distance(_LightColor.rgb, intensityAsRed) < 0.0001;
                if (infrared)
                {
                    surface.diffuseColor = min(surface.diffuseColor, 0.4);
                    surface.specularColor = 0;
                }

                UnityLight light;
                light.color = infrared && _NightVisionOn < 1.0 ? 0 : _LightColor.rgb * attenuation;
                light.dir = lightDirection;
                light.ndotl = saturate(dot(surface.normalWorld, lightDirection));

                UnityIndirect indirect;
                indirect.diffuse = 0;
                indirect.specular = 0;
                float3 viewDirection = normalize(_WorldSpaceCameraPos - worldPosition);
                half4 color = BRDF1_Unity_PBS(surface.diffuseColor, surface.specularColor, 1,
                    surface.smoothness, surface.normalWorld, viewDirection, light, indirect);

                #if defined(UNITY_HDR_ON)
                    return color;
                #else
                    return exp2(-color);
                #endif
            }
            ENDCG
        }

        Pass
        {
            ZTest Always
            ZWrite Off
            Cull Off

            Stencil
            {
                Ref [_StencilNonBackground]
                ReadMask [_StencilNonBackground]
                CompFront Equal
                CompBack Equal
            }

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            UNITY_DECLARE_SCREENSPACE_TEXTURE(_LightBuffer);

            half4 frag(v2f_img input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                return -log2(UNITY_SAMPLE_SCREENSPACE_TEXTURE(_LightBuffer, UnityStereoTransformScreenSpaceTex(input.uv)));
            }
            ENDCG
        }
    }
    Fallback Off
}
