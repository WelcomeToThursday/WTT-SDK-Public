namespace EFT.InventoryLogic
{
	public class LightComponent : global::EFT.InventoryLogic.ItemComponent
	{
		public LightComponent(global::EFT.InventoryLogic.Item item, global::EFT.InventoryLogic.ILightComponentTemplate template) : base(item)
		{
		}

		[global::EFT.DiffableAttribute]
		public bool IsActive;


	}
}
