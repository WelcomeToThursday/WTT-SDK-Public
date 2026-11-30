namespace Systems.Effects
{
	public sealed class FlareShotEffectAnimator : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _fadeCurve;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _flareParticleSystem;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _smokeParticleSystem;
		[global::UnityEngine.SerializeField]
		private global::CullingLightObject _cullingLightObject;
		[global::UnityEngine.SerializeField]
		private float _lightIntensity = 1f;
	}
}
