namespace EFT.ClientItems.ClientSpecItems
{
	public class RadioTransmitterView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.HeaderAttribute("Light signals")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Light _greenLight;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Light _yellowLight;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Light _redLight;
		[global::UnityEngine.HeaderAttribute("Sound signals")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AudioClip _greenSoundSignal;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AudioClip _yellowSoundSignal;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AudioClip _redSoundSignal;
	}
}
