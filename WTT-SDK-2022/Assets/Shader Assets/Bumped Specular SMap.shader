// Reconstructed from Reflect-BumpSpecSMap ShaderLab and YAML exports.
// Unity 2022 built-in renderer. Keeps original property names and texture channels.
// The game passes HotObject.HeatBounds.size directly to the heat ellipsoid denominator.
Shader "p0/Reflective/Bumped Specular SMap"
{
	Properties {
		[MaterialEnum(Static, 0, Characters, 1, Hands, 2)] _StencilType ("_StencilType", Float) = 0
		_Color ("Main Color", Color) = (1,1,1,1)
		_BaseTintColor ("Tint Color", Color) = (1,1,1,1)
		_SpecMap ("GlossMap", 2D) = "white" {}
		_SpecColor ("Specular Color", Color) = (0.5,0.5,0.5,1)
		_Glossness ("Specularness", Range(0.01, 10)) = 1
		_Specularness ("Glossness", Range(0.01, 10)) = 0.078125
		_ReflectColor ("Reflection Color", Color) = (1,1,1,0.5)
		_MainTex ("Base (RGB) Specular (A)", 2D) = "white" {}
		[Toggle(TINTMASK)] _HasTint ("Has tint", Float) = 0
		_TintMask ("Tint mask", 2D) = "black" {}
		_Cube ("Reflection Cubemap", Cube) = "" {}
		_BumpMap ("Normalmap", 2D) = "bump" {}
		_SpecVals ("Specular Vals", Vector) = (1.1,2,0,0)
		_DefVals ("Defuse Vals", Vector) = (0.5,0.7,0,0)
		_BumpTiling ("_BumpTiling", Float) = 1
		_NormalIntensity ("Normal intensity", Float) = 1
		_NormalUVMultiplier ("Normal UV tiling", Float) = 1
		_Factor ("Z Offset Angle", Float) = 0
		_Units ("Z Offset Forward", Float) = 0
		_DropsSpec ("Drops spec", Float) = 128
		_Temperature ("_Temperature", Vector) = (0.1,0.2,0.28,0)
		[Space(30)] [Header(Wetting)] _RippleTexScale ("_RippleTexScale", Float) = 4
		_RippleFakeLightIntensityOffset ("Ripple fake light offset", Float) = 0.7
		_NightRippleFakeLightOffset ("Night fake light offset", Float) = 0.2
		_NdotLOffset ("Normal dot light offset", Float) = 0.4
		[Toggle(USERAIN)] _USERAIN ("Is material affected by rain", Float) = 0
		[HideInInspector] _SkinnedMeshMaterial ("Skinned Mesh Material", Float) = 0
		[Toggle(USEHEAT)] USEHEAT ("Use metal heat glow", Float) = 0
		_HeatVisible ("_HeatVisible([0-1] for thermalVision only)", Float) = 1
		[HDR] _HeatColor1 ("_HeatColor1", Color) = (1,0,0,1)
		[HDR] _HeatColor2 ("_HeatColor2", Color) = (1,0.34,0,1)
		_HeatCenter ("_HeatCenter", Vector) = (0,0,0,1)
		_HeatSize ("_HeatSize", Vector) = (0.02,0.04,0.02,1)
		_HeatTemp ("_HeatTemp", Float) = 0
	}

SubShader
{
 Tags { "RenderType"="Opaque" }
 Offset [_Factor], [_Units]
 Stencil { Ref [_StencilType] ReadMask 3 WriteMask 3 Comp Always Pass Replace }
 CGPROGRAM
 #pragma target 3.0
 #pragma surface surf Restored fullforwardshadows addshadow vertex:vert
 #pragma multi_compile_instancing
 #pragma multi_compile __ USEHEAT
 #pragma multi_compile __ USERAIN
 #pragma multi_compile __ Rain
 #pragma shader_feature __ TINTMASK
 #pragma multi_compile __ LOD_FADE_CROSSFADE
 #include "UnityCG.cginc"
 #include "Lighting.cginc"
 sampler2D _MainTex, _SpecMap, _BumpMap, _TintMask, _RippleTexture;
 samplerCUBE _Cube;
 float4 _Color, _BaseTintColor, _ReflectColor, _Temperature;
 float _Glossness, _Specularness, _NormalIntensity, _NormalUVMultiplier, _BumpTiling;
 float3 _SpecVals, _DefVals;
 float3 _HeatCenter, _HeatSize, _HeatColor1, _HeatColor2;
 float _HeatTemp, _HeatVisible, _ThermalVisionOn;
 // These are game globals. Do not put them in Properties: that masks global values.
 float _HeatVisibleFactor, _HeatThermalFactor;
 float3 _LocalRain, _LocalRainAverage, _EnvironmentRippleCycle;
 float _RainIntensity, _RainIntensityRippleScale, _RippleTexScale, _SkinnedMeshMaterial;
 float _WetDropGlossness, _WetDropSpecular, _WetDropAlbedo, _WetDropNormal;
 struct Input
 {
  float2 uv_MainTex;
  float3 worldPos;
  float3 worldNormal;
  float3 viewDir;
  float3 localPosition;
  INTERNAL_DATA
 };
 void vert(inout appdata_full v, out Input o)
 {
  UNITY_INITIALIZE_OUTPUT(Input,o);
  o.localPosition=v.vertex.xyz;
 }
 inline half4 LightingRestored(SurfaceOutput s, half3 viewDir, UnityGI gi)
 {
  return LightingBlinnPhong(s,viewDir,gi);
 }
 inline void LightingRestored_GI(SurfaceOutput s, UnityGIInput data, inout UnityGI gi)
 {
  LightingBlinnPhong_GI(s,data,gi);
 }
 inline half4 LightingRestored_Deferred(SurfaceOutput s, half3 viewDir, UnityGI gi,
 out half4 g0,out half4 g1,out half4 g2)
 {
  // Game deferred lighting expects legacy Blinn-Phong gloss, without Standard's /PI.
  g0=half4(s.Albedo,1);
  g1=half4(_SpecColor.rgb*s.Gloss,s.Specular);
  g2=half4(s.Normal*0.5+0.5,1);
  return half4(s.Emission+s.Albedo*gi.indirect.diffuse,1);
 }
 void surf(Input IN, inout SurfaceOutput o)
 {
  float4 baseSample=tex2D(_MainTex,IN.uv_MainTex);
  float3 albedo=baseSample.rgb*_Color.rgb;
  #if defined(TINTMASK)
   albedo=lerp(albedo,_BaseTintColor.rgb,tex2D(_TintMask,IN.uv_MainTex).rgb);
  #endif
  float gloss=baseSample.a*_Glossness;
  float spec=tex2D(_SpecMap,IN.uv_MainTex).r*_Specularness;
  // Preserve the decompiled normal unpacking, including the legacy UV multiplier.
  float4 packed=tex2D(_BumpMap,IN.uv_MainTex*_BumpTiling);
  packed.xyw*=_NormalUVMultiplier;
  float2 xy=float2(packed.x*packed.a,packed.y)*2-1;
  float3 n=float3(xy*_NormalIntensity,sqrt(1-min(dot(xy,xy),1)));
  #if defined(Rain) && defined(USERAIN)
   float3 geometricNormal=normalize(WorldNormalVector(IN,float3(0,0,1)));
   float exposure=saturate(max(dot(geometricNormal,_LocalRain),0)+max(dot(geometricNormal,_LocalRainAverage),0));
   float amount=exposure*saturate(_RainIntensity*_RainIntensityRippleScale);
   float4 ripple=tex2D(_RippleTexture,IN.uv_MainTex/max(abs(_RippleTexScale),0.00001));
   float cycleLength=max(abs(_EnvironmentRippleCycle.y),0.00001);
   float phase=ripple.a+_EnvironmentRippleCycle.x/cycleLength;
   // HLSL fmod preserves the sign used by the decompiled abs/frac sequence.
   float pulse=ripple.r*saturate(1-fmod(phase,1)*cycleLength);
   float strength=pulse*_EnvironmentRippleCycle.z;
   float2 rippleXY=saturate(strength-0.5)*(ripple.gb*2-1)*7;
   float3 rippleNormal=normalize(float3(rippleXY,1));
   float weight=amount*strength*(_SkinnedMeshMaterial>0 ? 0.35 : 1);
   albedo*=1-weight*_WetDropAlbedo;
   gloss=lerp(gloss,1,weight*_WetDropGlossness);
   spec=lerp(spec,1,weight*_WetDropSpecular);
   n=lerp(n,rippleNormal,weight*_WetDropNormal);
  #endif
  float3 V=normalize(IN.viewDir);
  float angle=pow(1-dot(V,n),2)*0.5;
  float specResponse=(_SpecVals.x+_SpecVals.y*angle)*0.5;
  albedo*=(_DefVals.x+_DefVals.y*angle);
  gloss*=specResponse;
  o.Normal=n;
  float3 worldN=WorldNormalVector(IN,n);
  float3 worldV=normalize(_WorldSpaceCameraPos-IN.worldPos);
  float3 radiance=texCUBE(_Cube,reflect(-worldV,worldN)).rgb*baseSample.a*_ReflectColor.rgb;
  #if defined(USEHEAT)
   float3 radius=max(abs(_HeatSize),float3(0.000001,0.000001,0.000001));
   float temperature=max((_HeatTemp-30)*0.1,0);
   float heat=max(1-length((IN.localPosition-_HeatCenter)/radius),0)*temperature*temperature;
   // Original interpolation deliberately extrapolates for heat above one.
   radiance+=lerp(_HeatColor1,_HeatColor2,heat)*heat*_HeatVisibleFactor;
  #endif
  radiance*=specResponse;
  if(_ThermalVisionOn>0)
  {
   #if defined(USEHEAT)
    albedo=min(max(albedo+radiance*10,_Temperature.x*_HeatThermalFactor),_Temperature.y)+_Temperature.w;
   #else
    albedo=min(max(albedo*_Temperature.z,_Temperature.x*_HeatThermalFactor),_Temperature.y)+_Temperature.w;
   #endif
  }
  o.Albedo=albedo;
  o.Specular=spec;
  o.Gloss=gloss;
  #if defined(USEHEAT)
   o.Emission=radiance*_HeatVisible;
  #else
   o.Emission=radiance;
  #endif
  o.Alpha=1;
 }
 ENDCG
}
Fallback "Reflective/Bumped Specular"
}
