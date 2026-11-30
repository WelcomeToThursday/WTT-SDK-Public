[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.AudioSource))]
public class MetaXRAudioSource : global::UnityEngine.MonoBehaviour
{
	[global::UnityEngine.TooltipAttribute("Enables HRTF Spatialization.")]
	[global::UnityEngine.SerializeField]
	private bool enableSpatialization = true;
	[global::UnityEngine.TooltipAttribute("Additional gain beyond 0dB")]
	[global::UnityEngine.RangeAttribute(0f, 20f)]
	[global::UnityEngine.SerializeField]
	private float gainBoostDb;
	[global::UnityEngine.TooltipAttribute("Enables room acoustics simulation (early reflections and reverberation) for this audio source only")]
	[global::UnityEngine.SerializeField]
	private bool enableAcoustics = true;
	[global::UnityEngine.TooltipAttribute("Additional gain applied to reverb send for this audio source only")]
	[global::UnityEngine.RangeAttribute(-60f, 20f)]
	[global::UnityEngine.SerializeField]
	private float reverbSendDb;
}
