namespace EFT
{
	public class PlayerBody : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _meshTransform;
		public global::PlayerBones PlayerBones;
		public global::EFT.BodyDetailTraumaMeshSwap DetailTraumaMeshSwap;
		public global::Diz.Skinning.Skeleton SkeletonRootJoint;
		public global::Diz.Skinning.Skeleton SkeletonHands;
		public bool IsRightLegPistolHolster;
		public global::EClippingCustoms CustomizationClipping;
	}
}
