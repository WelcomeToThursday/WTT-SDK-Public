namespace EFT.SynchronizableObjects
{
	public class AirdropSynchronizableObject : global::EFT.SynchronizableObjects.SynchronizableObject
	{
		public global::EFT.SynchronizableObjects.AirdropSynchronizableObject.AirdropViewData[] AirdropViews;
		public global::EFT.Airdrop.EAirdropType AirdropType;
		public global::TaggedClip SqueakClip;
		public global::TaggedClip FlareSound;
		public global::UnityEngine.GameObject AirdropFlare;
		public global::UnityEngine.GameObject AirdropDust;
		public global::UnityEngine.GameObject Parachute;
		public global::UnityEngine.GameObject ParachuteJoint;
		public global::UnityEngine.BoxCollider CollisionCollider;
		public global::UnityEngine.MeshRenderer[] DecalRenderers;
		public global::UnityEngine.Material GunDecal;
		public global::UnityEngine.Material MedicineDecal;
		public global::UnityEngine.Material SupplyDecal;

		[global::System.Serializable]
		public struct AirdropViewData
		{
			public global::EFT.SynchronizableObjects.AirdropSynchronizableObject.EAirdropViewType ViewType;
			public global::UnityEngine.GameObject[] EnableGameObjects;
			public global::UnityEngine.BoxCollider LootContainerCollider;
		}

		public enum EAirdropViewType
		{
			Default = 0,
			NewYear = 1,
		}
	}
}
