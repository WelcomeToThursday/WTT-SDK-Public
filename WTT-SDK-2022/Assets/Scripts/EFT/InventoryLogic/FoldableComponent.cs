using System;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x02001DD7 RID: 7639
	public sealed class FoldableComponent : global::EFT.InventoryLogic.ItemComponent
	{
		// Token: 0x04009EAE RID: 40622
		[CanBeNull]
		public readonly Slot FoldedSlot;

		public bool Folded;
	}
}
