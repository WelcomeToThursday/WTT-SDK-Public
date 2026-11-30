public class OpticSettings : global::UnityEngine.MonoBehaviour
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
	public class AimModule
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
	public class CameraModule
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
		[global::UnityEngine.SerializeField]
		private float _depthBias;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.CameraModule.Discrete _discrete;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.CameraModule.Adjustable _adjustable;

		[global::System.Serializable]
		public class Discrete
		{
			[global::UnityEngine.SerializeField]
			private float _fieldOfView;
		}

		[global::System.Serializable]
		public class Adjustable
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
	}

	[global::System.Serializable]
	public class NightVisionModule
	{
		[global::UnityEngine.SerializeField]
		private bool _isEnabled;
		[global::UnityEngine.SerializeField]
		private float _intensity;
		[global::UnityEngine.SerializeField]
		private float _noiseIntensity;
		[global::UnityEngine.SerializeField]
		private float _noiseScale;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color _color;
		[global::UnityEngine.SerializeField]
		private float _diffuseIntensity;
	}

	[global::System.Serializable]
	public class ThermalVisionModule
	{
		[global::UnityEngine.SerializeField]
		private bool _isEnabled;
		[global::UnityEngine.SerializeField]
		private global::EFT.InventoryLogic.ThermalVisionComponent.SelectablePalette _rampPalette;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.ThermalVisionModule.RampPaletteSettings _rampPaletteSettings;
		[global::UnityEngine.SerializeField]
		private float _depthFade;
		[global::UnityEngine.SerializeField]
		private float _mainTexColorCoef;
		[global::UnityEngine.SerializeField]
		private float _minimumTemperatureValue;
		[global::UnityEngine.SerializeField]
		private float _rampShift;
		[global::UnityEngine.SerializeField]
		private bool _isNoisy;
		[global::UnityEngine.SerializeField]
		private float _noiseIntensity;
		[global::UnityEngine.SerializeField]
		private bool _isFpsStuck;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.ThermalVisionModule.StuckFpsSettings _stuckFpsSettings;
		[global::UnityEngine.SerializeField]
		private bool _isGlitch;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.ThermalVisionModule.GlitchSettings _glitchSettings;
		[global::UnityEngine.SerializeField]
		private bool _isMotionBlurred;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.ThermalVisionModule.MotionBlurSettings _motionBlurSettings;
		[global::UnityEngine.SerializeField]
		private bool _isPixelated;
		[global::UnityEngine.SerializeField]
		private int _pixelationBlockCount;
		[global::UnityEngine.SerializeField]
		private float _pixelationAlpha;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings.ThermalVisionModule.UnsharpSettings _unsharpSettings;

		[global::System.Serializable]
		public class RampPaletteSettings
		{
			[global::UnityEngine.SerializeField]
			private global::System.Collections.Generic.List<global::RampTexPalletteConnector> _connectors;
		}

		[global::System.Serializable]
		public class StuckFpsSettings
		{
			[global::UnityEngine.SerializeField]
			private int _minFramerate;
			[global::UnityEngine.SerializeField]
			private int _maxFramerate;
		}

		[global::System.Serializable]
		public class GlitchSettings
		{
			[global::UnityEngine.SerializeField]
			private float _digitalMistakeIntensity;
			[global::UnityEngine.SerializeField]
			private float _digitalMistakeFrequency;
			[global::UnityEngine.SerializeField]
			private float _verticalFlipIntensity;
			[global::UnityEngine.SerializeField]
			private float _verticalFlipFrequency;
			[global::UnityEngine.SerializeField]
			private float _colorSwitchIntensity;
			[global::UnityEngine.SerializeField]
			private float _colorSwitchFrequency;
			[global::UnityEngine.SerializeField]
			private float _verticalJumpCoef;
			[global::UnityEngine.SerializeField]
			private float _verticalJumpFrequency;
			[global::UnityEngine.SerializeField]
			private float _verticalJumpTimeScale;
			[global::UnityEngine.SerializeField]
			private float _scanLineJitterCoef;
			[global::UnityEngine.SerializeField]
			private float _scanLineJitterFrequency;
			[global::UnityEngine.SerializeField]
			private float _horizontalShake;
			[global::UnityEngine.SerializeField]
			private float _horizontalShakeFrequency;
			[global::UnityEngine.SerializeField]
			private float _colorDriftCoef;
			[global::UnityEngine.SerializeField]
			private float _colorDriftFrequency;
			[global::UnityEngine.SerializeField]
			private float _maxColorDrift;
		}

		[global::System.Serializable]
		public class MotionBlurSettings
		{
			[global::UnityEngine.SerializeField]
			private float _blurAmount;
		}

		[global::System.Serializable]
		public class UnsharpSettings
		{
			[global::UnityEngine.SerializeField]
			private float _radiusBlur;
			[global::UnityEngine.SerializeField]
			private float _bias;
		}
	}

	[global::System.Serializable]
	public class PostEffectsModule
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
		public class ChromaticAberrationSettings
		{
			[global::UnityEngine.SerializeField]
			private bool _isEnabled;
			[global::UnityEngine.SerializeField]
			private int _aniso;
			[global::UnityEngine.SerializeField]
			private float _shift;
		}

		[global::System.Serializable]
		public class FastBloomSettings
		{
			[global::UnityEngine.SerializeField]
			private bool _isEnabled;
			[global::UnityEngine.SerializeField]
			private float _intensity;
			[global::UnityEngine.SerializeField]
			private float _threshold;
			[global::UnityEngine.SerializeField]
			private float _blurSize;
			[global::UnityEngine.SerializeField]
			private int _iterations;
		}

		[global::System.Serializable]
		public class UltimateBloomSettings
		{
			[global::UnityEngine.SerializeField]
			private bool _isEnabled;
		}

		[global::System.Serializable]
		public class FastVignetteSettings
		{
			[global::UnityEngine.SerializeField]
			private bool _isEnabled;
			[global::UnityEngine.SerializeField]
			private global::UnityEngine.Vector2 _center;
			[global::UnityEngine.SerializeField]
			private float _sharpness;
			[global::UnityEngine.SerializeField]
			private float _darkness;
			[global::UnityEngine.SerializeField]
			private bool _desaturate;
		}

		[global::System.Serializable]
		public class FisheyeSettings
		{
			[global::UnityEngine.SerializeField]
			private bool _isEnabled;
			[global::UnityEngine.SerializeField]
			private float _strengthX;
			[global::UnityEngine.SerializeField]
			private float _strengthY;
		}

		[global::System.Serializable]
		public class TonemappingSettings
		{
			[global::UnityEngine.SerializeField]
			private bool _isEnabled;
			[global::UnityEngine.SerializeField]
			private float _white;
			[global::UnityEngine.SerializeField]
			private float _adaptionSpeed;
			[global::UnityEngine.SerializeField]
			private float _exposureAdjustment;
			[global::UnityEngine.SerializeField]
			private float _middleGrey;
			[global::UnityEngine.SerializeField]
			private global::RenderStackStructure.ImageEffects.PhotographicTonemapperStructure.AdaptiveTexSize _adaptiveTextureSize;
			[global::UnityEngine.SerializeField]
			private global::RenderStackStructure.ImageEffects.PhotographicTonemapperStructure.Mode _type;
		}
	}
}
