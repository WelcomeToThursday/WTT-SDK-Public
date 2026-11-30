namespace EFT.InventoryLogic
{
	public class NightVisionComponent : global::EFT.InventoryLogic.ItemComponent, global::EFT.InventoryLogic.ITogglableComponentContainer<global::EFT.InventoryLogic.TogglableComponent>, global::EFT.InventoryLogic.ITogglableComponentContainer, global::EFT.InventoryLogic.IItemComponent
	{
		public NightVisionComponent(global::EFT.InventoryLogic.Item item, global::EFT.InventoryLogic.INightVisionComponentTemplate template, global::EFT.InventoryLogic.TogglableComponent togglable) : base(item)
		{
		}

		public enum EMask
		{
			Thermal = 0,
			Anvis = 1,
			Binocular = 2,
			GasMask = 3,
			OldMonocular = 4,
		}
	}
}
