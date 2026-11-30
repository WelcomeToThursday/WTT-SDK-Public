using System;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x02001DF8 RID: 7672
	public class SightComponent : global::EFT.InventoryLogic.ItemComponent
	{
		public SightComponent(global::EFT.InventoryLogic.Item item, global::EFT.InventoryLogic.ISightComponentTemplate template) : base(item)
		{
		}

		// Token: 0x04009E88 RID: 40584
		public Vector3[][] OpticCalibrationPoints;

		[global::EFT.DiffableAttribute]
		public int[] ScopesCurrentCalibPointIndexes;

		[global::EFT.DiffableAttribute]
		public int[] ScopesSelectedModes;

		[global::EFT.DiffableAttribute]
		public int SelectedScope;

		[global::EFT.DiffableAttribute]
		public float ScopeZoomValue;
	}
}
