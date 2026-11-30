using System.Collections.Generic;
using EFT.EnvironmentEffect;
using Prism.Utils;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("PRISM/Prism Effects")]
public class PrismEffects : MonoBehaviour
{
	public PrismPreset currentPrismPreset;

	public bool isParentPrism;

	public bool isChildPrism;

	public Material m_Material;

	public Shader m_Shader;

	public Material m_Material2;

	public Shader m_Shader2;

	public PrismEffects m_MasterEffectExposure;

	public Material m_AOMaterial;

	public Shader m_AOShader;

	public Material m_Material3;

	public Shader m_Shader3;

	public bool doBigPass = true;

	public bool useSeparableBlur = true;

	public Texture2D lensDirtTexture;

	public bool useLensDirt = true;

	[Space(10f)]
	public bool useBloom;

	public bool bloomUseScreenBlend;

	public BloomType bloomType = BloomType.HDR;

	public bool debugBloomTex;

	[Range(1f, 12f)]
	public int bloomDownsample = 2;

	[Range(0f, 12f)]
	public int bloomBlurPasses = 4;

	public float bloomIntensity = 0.15f;

	[Range(-2f, 2f)]
	public float bloomThreshold = 0.01f;

	public float dirtIntensity = 1f;

	public bool useBloomStability = true;

	public bool useUIBlur;

	public int uiBlurGrabTextureFromPassNumber = 2;

	[Space(10f)]
	public bool useVignette;

	public float vignetteStart = 0.9f;

	public float vignetteEnd = 0.4f;

	public float vignetteStrength = 1f;

	public Color vignetteColor = Color.black;

	[Space(10f)]
	public bool useNightVision;

	[SerializeField]
	[Tooltip("The main color of the NV effect")]
	public Color m_NVColor = new Color(0f, 1f, 0.1724138f, 0f);

	[Tooltip("The color that the NV effect will 'bleach' towards (white = default)")]
	[SerializeField]
	public Color m_TargetBleachColor = new Color(1f, 1f, 1f, 0f);

	[Range(0f, 0.1f)]
	[Tooltip("How much base lighting does the NV effect pick up")]
	public float m_baseLightingContribution = 0.025f;

	[Range(0f, 128f)]
	[Tooltip("The higher this value, the more bright areas will get 'bleached out'")]
	public float m_LightSensitivityMultiplier = 100f;

	[Space(10f)]
	public bool useNoise;

	public Texture2D noiseTexture;

	public float noiseScale = 1f;

	public float noiseIntensity = 0.2f;

	public global::Prism.Utils.NoiseType noiseType = global::Prism.Utils.NoiseType.RandomTimeNoise;

	[Space(10f)]
	public bool useChromaticAberration;

	public AberrationType aberrationType = AberrationType.Vertical;

	[Range(0f, 1f)]
	public float chromaticDistanceOne = 0.29f;

	[Range(0f, 1f)]
	public float chromaticDistanceTwo = 0.599f;

	public float chromaticIntensity = 0.03f;

	public float chromaticBlurWidth = 1f;

	public bool useChromaticBlur;

	[Space(10f)]
	public bool useTonemap;

	public global::Prism.Utils.TonemapType tonemapType = global::Prism.Utils.TonemapType.RomB;

	public Vector3 toneValues = new Vector3(-1f, 2.72f, 0.15f);

	public Vector3 secondaryToneValues = new Vector3(0.59f, 0.14f, 0.14f);

	public global::UnityEngine.Vector4 shadowToneValues = new global::UnityEngine.Vector4(0.201f, 0.7f, 2f, 0.5f);

	public bool useExposure;

	public bool debugViewExposure;

	public float exposureMiddleGrey = 0.12f;

	public float exposureLowerLimit = -6f;

	public float exposureUpperLimit = 6f;

	public float exposureSpeed = 6f;

	public int histWidth = 1;

	public int histHeight = 1;

	public bool useGammaCorrection;

	public float gammaValue = 1f;

	[Space(10f)]
	public bool useDof;

	public bool dofForceEnableMedian;

	public bool useNearDofBlur;

	public bool useFullScreenBlur;

	public float dofNearFocusDistance = 15f;

	public float dofFocusPoint = 5f;

	public float dofFocusDistance = 15f;

	public float dofRadius = 0.6f;

	public float dofBokehFactor = 60f;

	public DoFSamples dofSampleAmount = DoFSamples.Medium;

	public bool dofBlurSkybox = true;

	public bool debugDofPass;

	public Transform dofFocusTransform;

	[Space(10f)]
	public bool useLut;

	public Texture2D twoDLookupTex;

	public Texture3D threeDLookupTex;

	public string basedOnTempTex = "";

	public float lutLerpAmount = 0.6f;

	public bool useSecondLut;

	public Texture2D secondaryTwoDLookupTex;

	public Texture3D secondaryThreeDLookupTex;

	public string secondaryBasedOnTempTex = "";

	public float secondaryLutLerpAmount;

	[Space(10f)]
	public bool useSharpen;

	public float sharpenAmount = 1f;

	public bool useFog;

	public bool fogAffectSkybox;

	public float fogIntensity;

	public float fogStartPoint = 50f;

	public float fogDistance = 170f;

	public Color fogColor = Color.white;

	public Color fogEndColor = Color.gray;

	public float fogHeight = 2f;

	public bool useAmbientObscurance;

	public global::Prism.Utils.SampleCount aoSampleCount = global::Prism.Utils.SampleCount.Low;

	public bool useAODistanceCutoff;

	public float aoDistanceCutoffLength = 50f;

	public float aoDistanceCutoffStart = 500f;

	public float aoIntensity = 0.7f;

	public float aoMinIntensity;

	public float aoRadius = 1f;

	public bool aoDownsample;

	public AOBlurType aoBlurType = AOBlurType.Fast;

	[Range(0f, 3f)]
	public int aoBlurIterations = 1;

	public float aoBias = 0.1f;

	public float aoBlurFilterDistance = 1.25f;

	public float aoLightingContribution = 1f;

	public bool aoShowDebug;

	public bool useRays;

	public Transform rayTransform;

	public float rayWeight = 0.58767f;

	public Color rayColor = Color.white;

	public Color rayThreshold = new Color(0.87f, 0.74f, 0.65f);

	public bool raysShowDebug;

	[Space(10f)]
	public bool advancedVignette;

	public bool advancedAO;
}
