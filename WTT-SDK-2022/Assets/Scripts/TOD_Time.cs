using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x020000BD RID: 189
public class TOD_Time : MonoBehaviour, global::ITOD_Time
{

	[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("LockCurrentTime")]
	[global::UnityEngine.SerializeField]
	private bool _lockCurrentTime;

	// Token: 0x04000463 RID: 1123
	[global::UnityEngine.TooltipAttribute("Length of one day in minutes.")]
	[global::TOD_MinAttribute(1f)]
	public float DayLengthInMinutes = 30f;

	// Token: 0x04000464 RID: 1124
	[Tooltip("Set the date to the current device date on start.")]
	public bool UseDeviceDate;

	// Token: 0x04000465 RID: 1125
	[Tooltip("Set the time to the current device time on start.")]
	public bool UseDeviceTime;

	// Token: 0x04000466 RID: 1126
	[Tooltip("Apply the time curve when progressing time.")]
	public bool UseTimeCurve;

	// Token: 0x04000467 RID: 1127
	[Tooltip("Time progression curve.")]
	public AnimationCurve TimeCurve = AnimationCurve.Linear(0f, 0f, 24f, 24f);
}
