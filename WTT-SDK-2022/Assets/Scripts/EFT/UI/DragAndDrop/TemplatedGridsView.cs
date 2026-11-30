using System;
using UnityEngine;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002407 RID: 9223
	public class TemplatedGridsView : ContainedGridsView
	{
		[SerializeField]
		private GridView[] _presetGridViews;

		[global::UnityEngine.SerializeField]
		private global::EFT.UI.DragAndDrop.SlotView[] _presetSlotViews;
		[global::UnityEngine.SerializeField]
		private global::UI.LocalizedFilterButton _generalSortButton;
		[global::UnityEngine.SerializeField]
		public global::UnityEngine.Transform SwitchZoneTabsPosition;
		[global::UnityEngine.SerializeField]
		public global::TMPro.TMP_Text MaxItemsText;
	}
}
