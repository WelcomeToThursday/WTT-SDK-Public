namespace NPC
{
	public abstract class NPCSoundPlayerBase : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::EFT.NPC.NPCAnimationsEventReceiver _animationsEventReceiver;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _transformForPlaySounds;
	}
}
