namespace NPC
{
	public abstract class NPCSoundPlayerBase : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::EFT.NPC.NPCAnimationsEventReceiver _animationsEventReceiver;
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Transform _transformForPlaySounds;
	}
}
