namespace EFT
{
	[global::UnityEngine.DisallowMultipleComponent]
	public class BodyDetailTrauma : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::EFT.BodyDetailTrauma.DetailTraumaSlotSetup[] _setupSlots;

		[global::System.Serializable]
		public class DetailTraumaSlotSetup
		{
			public global::EFT.EDetailTraumaSlot Slot;
			[global::UnityEngine.TooltipAttribute("Colliders defining this trauma region. A hit on or inside any of them counts for this slot. A custom volume that must not participate in hit detection should be a trigger, not use the HitCollider layer, and have no BodyPartCollider.")]
			public global::UnityEngine.Collider[] Colliders;
			[global::UnityEngine.TooltipAttribute("0 means a single hit is enough to advance the trauma stage.")]
			public float Threshold;
			public int MaxStage = 1;
		}
	}
}
