using System;
using UnityEngine;

// Token: 0x020000B7 RID: 183
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Time of Day/Camera God Rays")]
[ExecuteInEditMode]
public class TOD_Rays : TOD_ImageEffect
{
	// Token: 0x040003B8 RID: 952
	public Shader GodRayShader;

	// Token: 0x040003B9 RID: 953
	public Shader ScreenClearShader;

	// Token: 0x040003BA RID: 954
	public TOD_Rays.ResolutionType Resolution = TOD_Rays.ResolutionType.Normal;

	// Token: 0x040003BB RID: 955
	public TOD_Rays.BlendModeType BlendMode;

	// Token: 0x040003BC RID: 956
	[global::TOD_RangeAttribute(0f, 4f)]
	public int BlurIterations = 2;

	// Token: 0x040003BD RID: 957
	[global::TOD_MinAttribute(0f)]
	public float BlurRadius = 2f;

	// Token: 0x040003BE RID: 958
	[global::TOD_MinAttribute(0f)]
	public float Intensity = 1f;

	// Token: 0x040003BF RID: 959
	[global::TOD_MinAttribute(0f)]
	public float MaxRadius = 0.5f;

	// Token: 0x040003C0 RID: 960
	public bool UseDepthTexture = true;

	// Token: 0x020000B8 RID: 184
	public enum ResolutionType
	{
		// Token: 0x040003CD RID: 973
		Low,
		// Token: 0x040003CE RID: 974
		Normal,
		// Token: 0x040003CF RID: 975
		High
	}

	// Token: 0x020000B9 RID: 185
	public enum BlendModeType
	{
		// Token: 0x040003D1 RID: 977
		Screen,
		// Token: 0x040003D2 RID: 978
		Add
	}
}
