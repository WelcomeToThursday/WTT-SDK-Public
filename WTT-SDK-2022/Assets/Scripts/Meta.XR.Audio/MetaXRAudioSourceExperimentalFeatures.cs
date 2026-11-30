[global::UnityEngine.RequireComponent(typeof(global::MetaXRAudioSource))]
public class MetaXRAudioSourceExperimentalFeatures : global::UnityEngine.MonoBehaviour
{
	[global::UnityEngine.TooltipAttribute("How much of the HRTF EQ is applied to the sound. Interaural time delay (ITD) and interaural level differences (ILD) are kept the same.")]
	[global::UnityEngine.RangeAttribute(0f, 1f)]
	[global::UnityEngine.SerializeField]
	private float hrtfIntensity = 1f;
	[global::UnityEngine.TooltipAttribute("Used to increase the spatial audio emitter radius. Useful for sounds that come from a large area rather than a precise point. If increased too large, users may end up inside the radius if the sound source is too close.")]
	[global::UnityEngine.SerializeField]
	private float volumetricRadius;
	[global::UnityEngine.TooltipAttribute("Additional gain applied to early reflections for this audio source only")]
	[global::UnityEngine.RangeAttribute(-60f, 20f)]
	[global::UnityEngine.SerializeField]
	private float earlyReflectionsSendDb;
	[global::UnityEngine.TooltipAttribute("Adjust how much the direct-to-reverberant ratio increases with distance")]
	[global::UnityEngine.RangeAttribute(0f, 1f)]
	[global::UnityEngine.SerializeField]
	private float reverbReach = 0.5f;
	[global::UnityEngine.TooltipAttribute("Adjust how much the direct-to-reverberant ratio increases with distance")]
	[global::UnityEngine.RangeAttribute(0f, 1f)]
	[global::UnityEngine.SerializeField]
	private float occlusionIntensity = 1f;
	[global::UnityEngine.TooltipAttribute("Intensity controller for Directvity , Value of 1 will apply full directivity")]
	[global::UnityEngine.RangeAttribute(0f, 1f)]
	[global::UnityEngine.SerializeField]
	private float directivityIntensity = 1f;
	[global::UnityEngine.TooltipAttribute("Option for human voice directivity pattern that makes this sound more muffled when the source is facing away from listener")]
	[global::UnityEngine.SerializeField]
	private global::MetaXRAudioSourceExperimentalFeatures.DirectivityPatternType directivityPattern;
	[global::UnityEngine.TooltipAttribute("This switch can disable direct sound propagation, so only late reverberations is heard from this source")]
	[global::UnityEngine.SerializeField]
	private bool directSoundEnabled = true;

	public enum DirectivityPatternType
	{
		None = 0,
		HumanVoice = 1,
	}
}
