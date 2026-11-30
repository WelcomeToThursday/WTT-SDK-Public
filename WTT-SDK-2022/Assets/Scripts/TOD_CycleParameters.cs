using System;
using UnityEngine;

// Token: 0x020000AA RID: 170
[Serializable]
public class TOD_CycleParameters
{

	[global::UnityEngine.TooltipAttribute("Current hour of the day.")]
	[global::UnityEngine.RangeAttribute(0f, 24f)]
	[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Hour")]
	[global::UnityEngine.SerializeField]
	private float _hour;

	// Token: 0x04000377 RID: 887
	[Tooltip("Current day of the month.")]
	[Range(0f, 31f)]
	public int Day = 15;

	// Token: 0x04000378 RID: 888
	[Range(0f, 11f)]
	[Tooltip("Current month of the year.")]
	public int Month = 6;

	// Token: 0x04000379 RID: 889
	[global::UnityEngine.TooltipAttribute("Current year.")]
	[global::TOD_RangeAttribute(1f, 9999f)]
	public int Year = 2000;
}
