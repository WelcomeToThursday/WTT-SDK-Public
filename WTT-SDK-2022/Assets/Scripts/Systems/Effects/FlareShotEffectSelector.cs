namespace Systems.Effects
{
	public class FlareShotEffectSelector : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Systems.Effects.FlareShotEffectSelector.FlareParameters _lightFlareParameters;
		[global::UnityEngine.SerializeField]
		private global::Systems.Effects.FlareShotEffectSelector.FlareParameters _redAirdropFlareParameters;
		[global::UnityEngine.SerializeField]
		private global::Systems.Effects.FlareShotEffectSelector.FlareParameters _greenExitActivateFlareParameters;
		[global::UnityEngine.SerializeField]
		private global::Systems.Effects.FlareShotEffectSelector.FlareParameters _yellowQuestFlareParameters;
		[global::UnityEngine.SerializeField]
		private global::Systems.Effects.FlareShotEffectSelector.FlareParameters _acidGreenFlareParameters;
		[global::UnityEngine.SerializeField]
		private global::Systems.Effects.FlareShotEffectSelector.FlareParameters _blueFlareParameters;
		[global::UnityEngine.SpaceAttribute(10f)]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _flareParticleSystem;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _smokeParticleSystem;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Light _flareLight;
		[global::UnityEngine.SerializeField]
		private global::Systems.Effects.FlareShotEffectAnimator _flareAnimator;
		[global::UnityEngine.SpaceAttribute(10f)]
		[global::UnityEngine.SerializeField]
		protected global::EFT.Airdrop.FlarePatronSound _flarePatronSound;

		[global::System.Serializable]
		private struct FlareParameters
		{
			public global::UnityEngine.Color32 Color;
			public float LightIntensity;
			public float LightRange;
			public bool CastShadows;
		}
	}
}
