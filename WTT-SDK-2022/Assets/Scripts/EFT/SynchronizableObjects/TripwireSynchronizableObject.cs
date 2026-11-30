namespace EFT.SynchronizableObjects
{
	public sealed class TripwireSynchronizableObject : global::EFT.SynchronizableObjects.SynchronizableObject
	{
		[global::UnityEngine.SpaceAttribute]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _firstStake;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _firstStakeWireEnd;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _secondStake;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _firstStakePivot;
		[global::UnityEngine.SerializeField]
		private global::EFT.SynchronizableObjects.TripwireProceduralMesh _line;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CapsuleCollider _collisionCollider;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CapsuleCollider _ballisticCapsule;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SphereCollider _interactionCollider;
		[global::UnityEngine.SerializeField]
		private global::EFT.Ballistics.BallisticCollider _ballisticCollider;
	}
}
