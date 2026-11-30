using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;

namespace EFT.InventoryLogic
{
	// Token: 0x02001E55 RID: 7765
	public class Slot : global::EFT.InventoryLogic.IContainer, global::EFT.InventoryLogic.IItemContainer
	{
		public Slot(global::EFT.InventoryLogic.Slot slot, global::EFT.InventoryLogic.CompoundItem parentItem)
		{
		}
		public Slot(string id, global::EFT.InventoryLogic.ItemFilter[] filters, bool required, global::EFT.InventoryLogic.EParentMergeType mergeSlotWithChildren)
		{
		}

		public bool Deleted;
	
	}
}
