namespace EFT
{
	[global::UnityEngine.DisallowMultipleComponent]
	public abstract class PlayerSpiritBase : global::EFT.AssetsManager.AssetPoolObject
	{
		public global::UnityEngine.Animator BodyAnimator;
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Transform _bodyTransform;
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Transform _animatedTransform;
		[global::UnityEngine.SerializeField]
		protected global::AnimationSystem.RootMotionTable.RootMotionBlendTable RootMotionTable;
		public global::UnityEngine.Vector2 LookRotation;
		public global::UnityEngine.Vector2 PreviousLookRotation;
		[global::UnityEngine.SerializeField]
		protected global::CharacterControllerSpawner _characterControllerSpawner;
		[global::UnityEngine.SerializeField]
		public global::PlayerSpiritAura PlayerSpiritAura;
		public global::UnityEngine.AI.NavMeshAgent NavMeshAgent;
		public global::EFT.PlayerSpiritBones Bones;
		public global::EFT.Player _player;
	}
}
