namespace EFT.InventoryLogic
{
	public interface ITogglableComponentContainer : global::EFT.InventoryLogic.IItemComponent
	{
	}
}

namespace EFT.InventoryLogic
{
	public interface ITogglableComponentContainer<TITogglableComponent> : global::EFT.InventoryLogic.ITogglableComponentContainer, global::EFT.InventoryLogic.IItemComponent
	{
	}
}
