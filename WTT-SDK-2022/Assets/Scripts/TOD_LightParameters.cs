using System;
using UnityEngine;

// Token: 0x020000B3 RID: 179
[Serializable]
public class TOD_LightParameters
{
	// Token: 0x040003AD RID: 941
	[global::UnityEngine.TooltipAttribute("Refresh interval of the light source position in seconds.")]
	[global::TOD_MinAttribute(0f)]
	public float UpdateInterval;

	// Token: 0x040003AE RID: 942
	[global::UnityEngine.TooltipAttribute("Controls how low the light source is allowed to go.\n = -1 light source can go as low as it wants.\n = 0 light source will never go below the horizon.\n = +1 light source will never leave zenith.")]
	[global::TOD_RangeAttribute(-1f, 1f)]
	public float MinimumHeight;
}
