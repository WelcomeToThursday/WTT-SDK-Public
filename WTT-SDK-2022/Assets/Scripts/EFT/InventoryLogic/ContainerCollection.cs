namespace EFT.InventoryLogic
{
	public abstract class ContainerCollection : global::EFT.InventoryLogic.Item, global::EFT.InventoryLogic.IItemContainer
	{
		protected ContainerCollection(string id, global::EFT.InventoryLogic.ItemTemplate template) : base(id, template)
		{
		}

	}
}
