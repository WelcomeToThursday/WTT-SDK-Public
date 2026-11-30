namespace EFT
{
	public class NPCObject : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::EFT.Profile.ETraderType _npc;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Events.UnityEvent<global::EFT.EftGamePlayerOwner, global::UnityEngine.Transform> _onEnter;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Events.UnityEvent _onExit;
	}
}
