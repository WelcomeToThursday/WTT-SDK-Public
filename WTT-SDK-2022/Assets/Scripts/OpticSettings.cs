public sealed class OpticSettings : global::UnityEngine.MonoBehaviour
{
	[global::UnityEngine.SerializeField]
	private global::OpticSettings.AimModule _aimModule;
	[global::UnityEngine.SerializeField]
	private global::OpticSettings.CameraModule _camera;
	[global::UnityEngine.SerializeField]
	private global::OpticSettings.NightVisionModule _nightVision;
	[global::UnityEngine.SerializeField]
	private global::OpticSettings.ThermalVisionModule _thermalVision;
	[global::UnityEngine.SerializeField]
	private global::OpticSettings.PostEffectsModule _postEffects;

	[global::System.Serializable]
	public sealed class AimModule
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Mesh _mesh;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 _position;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 _rotation;
		[global::UnityEngine.SerializeField]
		private float _scale;
	}

	[global::System.Serializable]
	public sealed class CameraModule : global::EFT.CameraControl.IScopeCameraData, global::EFT.InventoryLogic.IAdjustableOpticData
	{
		[global::UnityEngine.SerializeField]
		private bool _isAdjustableOptic;
		[global::UnityEngine.SerializeField]
		private float _nearClipPlane;
		[global::UnityEngine.SerializeField]
		private float _farClipPlane;
		[global::UnityEngine.SerializeField]
		private bool _opticCullingMask;
		[global::UnityEngine.SerializeField]
		private float _opticCullingMaskScale;
		[global::UnityEngine.SerializeField]
		private bool _cameraLodBiasController;
		[global::UnityEngine.SerializeField]
		private float _lodBiasFactor;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _depthBias;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.CameraModule.Discrete _discrete;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.CameraModule.Adjustable _adjustable;

		[global::System.Serializable]
		public sealed class Discrete
		{
			[global::UnityEngine.SerializeField]
			private float _fieldOfView;
		}

		[global::System.Serializable]
		public sealed class Adjustable
		{
			[global::UnityEngine.SerializeField]
			private global::UnityEngine.Vector3 _minMaxFieldOfView;
			[global::UnityEngine.SerializeField]
			private global::UnityEngine.AnimationCurve _fieldOfViewCurve;
			[global::UnityEngine.SerializeField]
			private global::UnityEngine.AnimationCurve _reticleBlendCurve;
			[global::UnityEngine.SerializeField]
			private float _zoomSensitivity;
			[global::UnityEngine.SerializeField]
			private float _adjustableOpticSensitivity;
			[global::UnityEngine.SerializeField]
			private float _adjustableOpticSensitivityMax;
			[global::UnityEngine.SerializeField]
			private global::ScopeZoomHandler _scopeZoomHandler;
		}

		public bool IsAdjustableOptic
		{
			get
			{
				return default;
			}
		}

		global::UnityEngine.Vector3 EFT.InventoryLogic.IAdjustableOpticData.MinMaxFov
		{
			get
			{
				return default;
			}
		}

		float EFT.InventoryLogic.IAdjustableOpticData.ZoomSensitivity
		{
			get
			{
				return default;
			}
		}

		float EFT.InventoryLogic.IAdjustableOpticData.AdjustableOpticSensitivity
		{
			get
			{
				return default;
			}
		}

		float EFT.InventoryLogic.IAdjustableOpticData.AdjustableOpticSensitivityMax
		{
			get
			{
				return default;
			}
		}
	}

	[global::System.Serializable]
	public sealed class NightVisionModule : global::EFT.InventoryLogic.INightVisionComponentTemplate
	{
		[global::UnityEngine.SerializeField]
		private bool _isEnabled;
		[global::UnityEngine.SerializeField]
		private float _intensity = 7f;
		[global::UnityEngine.SerializeField]
		private float _noiseIntensity = 0.03f;
		[global::UnityEngine.SerializeField]
		private float _noiseScale = 5f;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color _color = new global::UnityEngine.Color(0.3700259f, 0.8529412f, 0.3700259f, 1f);
		[global::UnityEngine.SerializeField]
		private float _diffuseIntensity;
	}

	[global::System.Serializable]
	public sealed class ThermalVisionModule : global::EFT.InventoryLogic.IThermalVisionComponentTemplate
	{
		[global::UnityEngine.SerializeField]
		private bool _isEnabled;
		[global::UnityEngine.SpaceAttribute]
		[global::UnityEngine.SerializeField]
		private global::EFT.InventoryLogic.ThermalVisionComponent.SelectablePalette _rampPalette;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.ThermalVisionModule.RampPaletteSettings _rampPaletteSettings;
		[global::UnityEngine.SpaceAttribute]
		[global::UnityEngine.SerializeField]
		private float _depthFade;
		[global::UnityEngine.SerializeField]
		private float _mainTexColorCoef;
		[global::UnityEngine.SerializeField]
		private float _minimumTemperatureValue;
		[global::UnityEngine.SerializeField]
		private float _rampShift;
		[global::UnityEngine.SpaceAttribute]
		[global::UnityEngine.SerializeField]
		private bool _isNoisy;
		[global::UnityEngine.SerializeField]
		private float _noiseIntensity;
		[global::UnityEngine.SpaceAttribute]
		[global::UnityEngine.SerializeField]
		private bool _isFpsStuck;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.ThermalVisionModule.StuckFpsSettings _stuckFpsSettings;
		[global::UnityEngine.SpaceAttribute]
		[global::UnityEngine.SerializeField]
		private bool _isGlitch;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.ThermalVisionModule.GlitchSettings _glitchSettings;
		[global::UnityEngine.SpaceAttribute]
		[global::UnityEngine.SerializeField]
		private bool _isMotionBlurred;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.ThermalVisionModule.MotionBlurSettings _motionBlurSettings;
		[global::UnityEngine.SpaceAttribute]
		[global::UnityEngine.SerializeField]
		private bool _isPixelated;
		[global::UnityEngine.SerializeField]
		private int _pixelationBlockCount;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _pixelationAlpha;
		[global::UnityEngine.SpaceAttribute]
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.ThermalVisionModule.UnsharpSettings _unsharpSettings;

		[global::System.Serializable]
		public sealed class RampPaletteSettings
		{
			[global::UnityEngine.SerializeField]
			private global::System.Collections.Generic.List<global::RampTexPalletteConnector> _connectors = new global::System.Collections.Generic.List<global::RampTexPalletteConnector>();
		}

		[global::System.Serializable]
		public sealed class StuckFpsSettings
		{
			[global::UnityEngine.MinAttribute(1f)]
			[global::UnityEngine.SerializeField]
			private int _minFramerate = 60;
			[global::UnityEngine.MinAttribute(1f)]
			[global::UnityEngine.SerializeField]
			private int _maxFramerate = 60;
		}

		[global::System.Serializable]
		public sealed class GlitchSettings
		{
			[global::UnityEngine.HeaderAttribute("Digital Mistake")]
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			[global::UnityEngine.SerializeField]
			private float _digitalMistakeIntensity;
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			[global::UnityEngine.SerializeField]
			private float _digitalMistakeFrequency = 1f;
			[global::UnityEngine.HeaderAttribute("Vertical Flip")]
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			[global::UnityEngine.SerializeField]
			private float _verticalFlipIntensity;
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			[global::UnityEngine.SerializeField]
			private float _verticalFlipFrequency = 1f;
			[global::UnityEngine.HeaderAttribute("Color Switch")]
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			[global::UnityEngine.SerializeField]
			private float _colorSwitchIntensity;
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			[global::UnityEngine.SerializeField]
			private float _colorSwitchFrequency = 1f;
			[global::UnityEngine.HeaderAttribute("Vertical Jump")]
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			[global::UnityEngine.SerializeField]
			private float _verticalJumpCoef;
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			[global::UnityEngine.SerializeField]
			private float _verticalJumpFrequency = 1f;
			[global::UnityEngine.SerializeField]
			private float _verticalJumpTimeScale = 11.3f;
			[global::UnityEngine.HeaderAttribute("Scan Line Jitter")]
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			[global::UnityEngine.SerializeField]
			private float _scanLineJitterCoef;
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			[global::UnityEngine.SerializeField]
			private float _scanLineJitterFrequency = 1f;
			[global::UnityEngine.HeaderAttribute("Horizontal Shake")]
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			[global::UnityEngine.SerializeField]
			private float _horizontalShake;
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			[global::UnityEngine.SerializeField]
			private float _horizontalShakeFrequency = 1f;
			[global::UnityEngine.HeaderAttribute("Color Drift")]
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			[global::UnityEngine.SerializeField]
			private float _colorDriftCoef;
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			[global::UnityEngine.SerializeField]
			private float _colorDriftFrequency = 1f;
			[global::UnityEngine.SerializeField]
			private float _maxColorDrift = 0.06f;
		}

		[global::System.Serializable]
		public sealed class MotionBlurSettings
		{
			[global::UnityEngine.RangeAttribute(0f, 0.92f)]
			[global::UnityEngine.SerializeField]
			private float _blurAmount = 0.8f;
		}

		[global::System.Serializable]
		public sealed class UnsharpSettings
		{
			[global::UnityEngine.SerializeField]
			private float _radiusBlur = 5f;
			[global::UnityEngine.MinAttribute(0f)]
			[global::UnityEngine.SerializeField]
			private float _bias = 2f;
		}
	}

	[global::System.Serializable]
	public sealed class PostEffectsModule
	{
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.PostEffectsModule.ChromaticAberrationSettings _chromaticAberrationSettings;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.PostEffectsModule.FastBloomSettings _fastBloomSettings;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.PostEffectsModule.UltimateBloomSettings _ultimateBloomSettings;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.PostEffectsModule.FastVignetteSettings _fastVignetteSettings;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.PostEffectsModule.FisheyeSettings _fisheyeSettings;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.PostEffectsModule.TonemappingSettings _tonemappingSettings;

		[global::System.Serializable]
		public sealed class ChromaticAberrationSettings : global::IChromaticAberrationSettings
		{
			[global::UnityEngine.SerializeField]
			private bool _isEnabled;
			[global::UnityEngine.SerializeField]
			private int _aniso = 3;
			[global::UnityEngine.SerializeField]
			private float _shift = 0.00325f;
		}

		[global::System.Serializable]
		public sealed class FastBloomSettings : global::IFastBloomSettings
		{
			[global::UnityEngine.SerializeField]
			private bool _isEnabled;
			[global::UnityEngine.SerializeField]
			private float _intensity = 0.75f;
			[global::UnityEngine.SerializeField]
			private float _threshold = 0.25f;
			[global::UnityEngine.SerializeField]
			private float _blurSize = 1f;
			[global::UnityEngine.SerializeField]
			private int _iterations = 1;
		}

		[global::System.Serializable]
		public sealed class UltimateBloomSettings : global::IUltimateBloomSettings
		{
			[global::UnityEngine.SerializeField]
			private bool _isEnabled;
		}

		[global::System.Serializable]
		public sealed class FastVignetteSettings : global::IFastVignetteSettings
		{
			[global::UnityEngine.SerializeField]
			private bool _isEnabled;
			[global::UnityEngine.SerializeField]
			private global::UnityEngine.Vector2 _center = new global::UnityEngine.Vector2(0.5f, 0.5f);
			[global::UnityEngine.SerializeField]
			private float _sharpness = 58f;
			[global::UnityEngine.SerializeField]
			private float _darkness = 40f;
			[global::UnityEngine.SerializeField]
			private bool _desaturate;
		}

		[global::System.Serializable]
		public sealed class FisheyeSettings : global::IFisheyeSettings
		{
			[global::UnityEngine.SerializeField]
			private bool _isEnabled;
			[global::UnityEngine.SerializeField]
			private float _strengthX = 0.5f;
			[global::UnityEngine.SerializeField]
			private float _strengthY = 0.5f;
		}

		[global::System.Serializable]
		public sealed class TonemappingSettings : global::ITonemappingSettings
		{
			[global::UnityEngine.SerializeField]
			private bool _isEnabled;
			[global::UnityEngine.SerializeField]
			private float _white = 1.76f;
			[global::UnityEngine.SerializeField]
			private float _adaptionSpeed = 3f;
			[global::UnityEngine.SerializeField]
			private float _exposureAdjustment = 1.5f;
			[global::UnityEngine.SerializeField]
			private float _middleGrey = 0.15f;
			[global::UnityEngine.SerializeField]
			private global::RenderStackStructure.ImageEffects.PhotographicTonemapperStructure.AdaptiveTexSize _adaptiveTextureSize = global::RenderStackStructure.ImageEffects.PhotographicTonemapperStructure.AdaptiveTexSize.Square256;
			[global::UnityEngine.SerializeField]
			private global::RenderStackStructure.ImageEffects.PhotographicTonemapperStructure.Mode _type = global::RenderStackStructure.ImageEffects.PhotographicTonemapperStructure.Mode.AdaptiveReinhard;
		}
	}
}
