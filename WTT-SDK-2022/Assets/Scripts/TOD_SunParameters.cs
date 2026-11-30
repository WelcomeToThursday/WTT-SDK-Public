using System;
using UnityEngine;

// Token: 0x020000AF RID: 175
[Serializable]
public class TOD_SunParameters
{
	[global::UnityEngine.TooltipAttribute("Color of the sun spot.\nInterpolates from left (day) to right (night).")]
	public global::UnityEngine.Gradient MeshColor;

	// Token: 0x04000399 RID: 921
	[global::UnityEngine.TooltipAttribute("Size of the sun spot in degrees.")]
	[global::TOD_MinAttribute(0f)]
	public float MeshSize = 1f;

	// Token: 0x0400039A RID: 922
	[global::UnityEngine.TooltipAttribute("Brightness of the sun spot.")]
	[global::TOD_MinAttribute(0f)]
	public float MeshBrightness = 2f;

	// Token: 0x0400039B RID: 923
	[global::UnityEngine.TooltipAttribute("Contrast of the sun spot.")]
	[global::TOD_MinAttribute(0f)]
	public float MeshContrast = 1f;
}
