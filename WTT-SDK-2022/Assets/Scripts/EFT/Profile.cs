namespace EFT
{
	public class Profile : global::EFT.IPlayerProfileDataContainer, global::EFT.IProfileDataContainer, global::EFT.InventoryLogic.IInventoryProfileInfo
	{
		public Profile(global::EFT.ProfileDescriptor descriptor)
		{
		}

		public string Id;

		public enum ETraderType
		{
			None = -1,
			Lightkeeper = 0,
			Btr = 1,
			Ragman = 2,
			ArenaManager = 3,
			Prapor = 4,
			Terapevt = 5,
			Fence = 6,
			Mechanic = 7,
			Skier = 8,
			Peacekeeper = 9,
			MrKerman = 10,
			Voivode = 11,
			Jaeger = 12,
			Taran = 13,
			Radio = 14,
			Scientist = 15,
		}
	}
}
