using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using JsonType;

namespace EFT.InventoryLogic
{
	// Token: 0x0200198F RID: 6543
	public class Item
	{
		public Item(string id, global::EFT.InventoryLogic.ItemTemplate template)
		{
		}

		public bool UnlimitedCount;
		public int BuyRestrictionMax;
		[global::System.ComponentModel.DefaultValueAttribute(0)]
		[global::EFT.DiffableAttribute]
		public int BuyRestrictionCurrent;
		[global::System.ComponentModel.DefaultValueAttribute(1)]
		[global::EFT.DiffableAttribute]
		public int StackObjectsCount;
		public int Version;
		[global::EFT.DiffableAttribute]
		[global::System.ComponentModel.DefaultValueAttribute(global::EFT.InventoryLogic.EItemPinLockState.Free)]
		public global::EFT.InventoryLogic.EItemPinLockState PinLockState;

	}
}
