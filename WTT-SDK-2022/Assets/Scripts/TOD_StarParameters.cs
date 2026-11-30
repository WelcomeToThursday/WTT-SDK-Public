using System;
using UnityEngine;

// Token: 0x020000B1 RID: 177
[Serializable]
public class TOD_StarParameters
{
	// Token: 0x040003A3 RID: 931
	[global::UnityEngine.TooltipAttribute("Tiling of the stars texture.")]
	[global::TOD_MinAttribute(0f)]
	public float Tiling = 6f;

	// Token: 0x040003A4 RID: 932
	[global::UnityEngine.TooltipAttribute("Brightness of the stars.")]
	[global::TOD_MinAttribute(0f)]
	public float Brightness = 3f;

	// Token: 0x040003A5 RID: 933
	[Tooltip("Type of the stars position calculation.")]
	public TOD_StarsPositionType Position = TOD_StarsPositionType.Rotating;
}
