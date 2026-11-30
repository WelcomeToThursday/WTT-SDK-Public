using System;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x02001DF8 RID: 7672
	public class SightComponent : global::EFT.InventoryLogic.ItemComponent
	{
		// Token: 0x04009E88 RID: 40584
		public Vector3[][] OpticCalibrationPoints;

		public int[] ScopesCurrentCalibPointIndexes;

		public int[] ScopesSelectedModes;

		public int SelectedScope;

		public float ScopeZoomValue;
	}
}
