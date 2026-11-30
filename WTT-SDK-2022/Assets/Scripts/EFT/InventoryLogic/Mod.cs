using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace EFT.InventoryLogic
{
	// Token: 0x0200212B RID: 8491
	public class Mod : global::EFT.InventoryLogic.CompoundItem 
	{
		[global::System.NonSerialized]
		public bool UnlimitedCount;
		[global::System.NonSerialized]
		public int BuyRestrictionMax;
		[global::System.NonSerialized]
		public int BuyRestrictionCurrent;
		[global::System.NonSerialized]
		public int StackObjectsCount;
		[global::System.NonSerialized]
		public int Version;
		[global::System.NonSerialized]
		public global::EFT.InventoryLogic.EItemPinLockState PinLockState;
		[global::System.NonSerialized]
		public bool ForbidMissingVitalParts;
		[global::System.NonSerialized]
		public bool ForbidNonEmptyContainers;

	
	}
}
