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
		public FoldableComponent(global::EFT.InventoryLogic.Item item, global::EFT.InventoryLogic.IFoldableComponentTemplate template) : base(item)
		{
		}

		// Token: 0x04009EAE RID: 40622
		[CanBeNull]
		public readonly Slot FoldedSlot;

		[global::EFT.DiffableAttribute]
		public bool Folded;
	}
}
