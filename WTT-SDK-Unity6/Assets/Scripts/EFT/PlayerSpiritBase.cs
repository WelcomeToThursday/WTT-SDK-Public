namespace EFT
{
	public abstract class PlayerSpiritBase : global::EFT.AssetsManager.AssetPoolObject
	{
		public global::UnityEngine.Animator BodyAnimator;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _bodyTransform;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _animatedTransform;
		[global::UnityEngine.SerializeField]
		private global::AnimationSystem.RootMotionTable.RootMotionBlendTable RootMotionTable;
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Vector2 LookRotation;
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Vector2 PreviousLookRotation;
		[global::UnityEngine.SerializeField]
		private global::CharacterControllerSpawner _characterControllerSpawner;
		public global::PlayerSpiritAura PlayerSpiritAura;
		public global::UnityEngine.AI.NavMeshAgent NavMeshAgent;
		public global::EFT.PlayerSpiritBones Bones;
		[global::UnityEngine.HideInInspector]
		public global::EFT.Player _player;
	}
}
