using System;
using UnityEngine;

// Token: 0x020000AE RID: 174
[Serializable]
public class TOD_NightParameters
{
	[global::UnityEngine.TooltipAttribute("Color of the light that hits the atmosphere at night.\nInterpolates from left (day) to right (night).")]
	public global::UnityEngine.Gradient SkyColor;
	[global::UnityEngine.TooltipAttribute("Color of the light that hits the ground at night.\nInterpolates from left (day) to right (night).")]
	public global::UnityEngine.Gradient LightColor;
	[global::UnityEngine.TooltipAttribute("Color of the god rays at night.\nInterpolates from left (day) to right (night).")]
	public global::UnityEngine.Gradient RayColor;
	[global::UnityEngine.TooltipAttribute("Color of the clouds at night.\nInterpolates from left (day) to right (night).")]
	public global::UnityEngine.Gradient CloudColor;
	[global::UnityEngine.TooltipAttribute("Color of the ambient light at night.\nInterpolates from left (day) to right (night).")]
	public global::UnityEngine.Gradient AmbientColor;

	// Token: 0x04000393 RID: 915
	[global::UnityEngine.TooltipAttribute("Intensity of the light source at night.")]
	[global::TOD_MinAttribute(0f)]
	public float LightIntensity = 0.1f;

	// Token: 0x04000394 RID: 916
	[global::UnityEngine.TooltipAttribute("Opacity of the shadows dropped by the light source at night.")]
	[global::TOD_RangeAttribute(0f, 1f)]
	public float ShadowStrength = 1f;

	// Token: 0x04000395 RID: 917
	[Range(0f, 1f)]
	[Tooltip("Brightness multiplier of the color gradients at night.")]
	public float ColorMultiplier = 1f;

	// Token: 0x04000396 RID: 918
	[Range(0f, 1f)]
	[Tooltip("Brightness multiplier of the ambient light at night.")]
	public float AmbientMultiplier = 1f;

	// Token: 0x04000397 RID: 919
	[Tooltip("Brightness multiplier of the reflection probe at night.")]
	[Range(0f, 1f)]
	public float ReflectionMultiplier = 1f;
}
