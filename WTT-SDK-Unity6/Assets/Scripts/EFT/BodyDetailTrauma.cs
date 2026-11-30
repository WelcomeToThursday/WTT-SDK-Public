namespace EFT
{
	public class BodyDetailTrauma : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::EFT.BodyDetailTrauma.DetailTraumaSlotSetup[] _setupSlots;

		[global::System.Serializable]
		public class DetailTraumaSlotSetup
		{
			public global::EFT.EDetailTraumaSlot Slot;
			public global::UnityEngine.Collider[] Colliders;
			public float Threshold;
			public int MaxStage;
		}
	}
}
