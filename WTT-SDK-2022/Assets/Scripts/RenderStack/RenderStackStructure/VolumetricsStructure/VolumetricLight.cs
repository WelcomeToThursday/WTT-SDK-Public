namespace RenderStackStructure.VolumetricsStructure
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Light))]
	public class VolumetricLight : global::RenderStackStructure.Core.RenderStackObject<global::RenderStackStructure.VolumetricsStructure.VolumetricLight, global::RenderStackStructure.VolumetricsStructure.IVolumetricLight>
	{
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("SampleCount")]
		[global::UnityEngine.RangeAttribute(1f, 64f)]
		[global::UnityEngine.SerializeField]
		private int _sampleCount = 8;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("ScatteringCoef")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _scatteringCoef = 0.5f;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("ExtinctionCoef")]
		[global::UnityEngine.RangeAttribute(0f, 0.1f)]
		[global::UnityEngine.SerializeField]
		private float _extinctionCoef = 0.01f;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("SkyboxExtinctionCoef")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _skyboxExtinctionCoef = 0.9f;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("MieG")]
		[global::UnityEngine.RangeAttribute(0f, 0.999f)]
		[global::UnityEngine.SerializeField]
		private float _mieG = 0.1f;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("HeightFog")]
		[global::UnityEngine.SerializeField]
		private bool _heightFog;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("HeightScale")]
		[global::UnityEngine.RangeAttribute(0f, 0.5f)]
		[global::UnityEngine.SerializeField]
		private float _heightScale = 0.1f;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("GroundLevel")]
		[global::UnityEngine.SerializeField]
		private float _groundLevel;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Noise")]
		[global::UnityEngine.SerializeField]
		private bool _noise;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("NoiseScale")]
		[global::UnityEngine.SerializeField]
		private float _noiseScale = 0.015f;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("NoiseIntensity")]
		[global::UnityEngine.SerializeField]
		private float _noiseIntensity = 1f;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("NoiseIntensityOffset")]
		[global::UnityEngine.SerializeField]
		private float _noiseIntensityOffset = 0.3f;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("NoiseVelocity")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _noiseVelocity = new global::UnityEngine.Vector2(3f, 3f);
	}
}
