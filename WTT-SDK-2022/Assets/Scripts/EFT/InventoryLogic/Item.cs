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
		public bool UnlimitedCount;
		public int BuyRestrictionMax;
		public int BuyRestrictionCurrent;
		public int StackObjectsCount;
		public int Version;
		public global::EFT.InventoryLogic.EItemPinLockState PinLockState;

	}
}
