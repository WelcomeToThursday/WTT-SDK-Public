using System;
using UnityEngine;

// Token: 0x020000AC RID: 172
[Serializable]
public class TOD_AtmosphereParameters
{
	// Token: 0x0400037D RID: 893	
	[global::UnityEngine.TooltipAttribute("Intensity of the atmospheric Rayleigh scattering.")]
	[global::TOD_MinAttribute(0f)]
	public float RayleighMultiplier = 1f;

	// Token: 0x0400037E RID: 894
	[global::UnityEngine.TooltipAttribute("Intensity of the atmospheric Mie scattering.")]
	[global::TOD_MinAttribute(0f)]
	public float MieMultiplier = 1f;

	// Token: 0x0400037F RID: 895
	[global::UnityEngine.TooltipAttribute("Overall brightness of the atmosphere.")]
	[global::TOD_MinAttribute(0f)]
	public float Brightness = 1.5f;

	// Token: 0x04000380 RID: 896
	[global::UnityEngine.TooltipAttribute("Scattering brightness of the atmosphere.")]
	[global::TOD_MinAttribute(0f)]
	public float ScatteringBrightness = 1.5f;
	// Token: 0x04000381 RID: 897
	[global::UnityEngine.TooltipAttribute("Overall contrast of the atmosphere.")]
	[global::TOD_MinAttribute(0f)]
	public float Contrast = 1.5f;

	// Token: 0x04000382 RID: 898
	[global::UnityEngine.TooltipAttribute("Directionality factor that determines the size of the glow around the sun.")]
	[global::TOD_RangeAttribute(0f, 1f)]
	public float Directionality = 0.7f;

	// Token: 0x04000383 RID: 899
	[global::UnityEngine.TooltipAttribute("Density of the fog covering the sky.")]
	[global::TOD_RangeAttribute(0f, 1f)]
	public float Fogginess;
}
