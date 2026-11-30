using System;
using UnityEngine;

// Token: 0x020000AD RID: 173
[Serializable]
public class TOD_DayParameters
{
	[global::UnityEngine.HeaderAttribute("left (day) to right (night) (2 hours)")]
	[global::UnityEngine.TooltipAttribute("Color of the light that hits the atmosphere at day.\nInterpolates from left (day) to right (night).")]
	public global::UnityEngine.Gradient SkyColor;
	[global::UnityEngine.TooltipAttribute("Color of the light that hits the ground at day.\nInterpolates from left (day) to right (night).")]
	public global::UnityEngine.Gradient LightColor;
	[global::UnityEngine.TooltipAttribute("Color of the god rays at day.\nInterpolates from left (day) to right (night).")]
	public global::UnityEngine.Gradient RayColor;
	[global::UnityEngine.TooltipAttribute("Color of the clouds at day.\nInterpolates from left (day) to right (night).")]
	public global::UnityEngine.Gradient CloudColor;
	[global::UnityEngine.TooltipAttribute("Color of the ambient light at day.\nInterpolates from left (day) to right (night).")]
	public global::UnityEngine.Gradient AmbientColor;

	// Token: 0x04000389 RID: 905
	[global::UnityEngine.TooltipAttribute("Intensity of the light source.")]
	[global::TOD_MinAttribute(0f)]
	public float LightIntensity = 1f;

	// Token: 0x0400038A RID: 906
	[global::UnityEngine.TooltipAttribute("Opacity of the shadows dropped by the light source.")]
	[global::TOD_RangeAttribute(0f, 1f)]
	public float ShadowStrength = 1f;

	// Token: 0x0400038B RID: 907
	[Tooltip("Brightness multiplier of the color gradients at day.")]
	[Range(0f, 1f)]
	public float ColorMultiplier = 1f;

	// Token: 0x0400038C RID: 908
	[Tooltip("Brightness multiplier of the ambient light at day.")]
	[Range(0f, 1f)]
	public float AmbientMultiplier = 1f;

	// Token: 0x0400038D RID: 909
	[Tooltip("Brightness multiplier of the reflection probe at day.")]
	[Range(0f, 1f)]
	public float ReflectionMultiplier = 1f;
}
