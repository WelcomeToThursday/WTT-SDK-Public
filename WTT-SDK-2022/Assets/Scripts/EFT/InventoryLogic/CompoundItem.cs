namespace EFT.InventoryLogic
{
	public class CompoundItem : global::EFT.InventoryLogic.ContainerCollection, global::EFT.InventoryLogic.IApplicable
	{
		public CompoundItem(string id, global::EFT.InventoryLogic.CompoundItemTemplate template) : base(id, template)
		{
		}

		public bool ForbidMissingVitalParts;
		public bool ForbidNonEmptyContainers;
	}
}
