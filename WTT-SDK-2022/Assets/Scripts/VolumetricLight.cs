using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000948 RID: 2376
[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Light))]
[global::UnityEngine.ExecuteInEditMode]
public class VolumetricLight : MonoBehaviour
{

	// Token: 0x04003AFF RID: 15103
	[Range(1f, 64f)]
	public int SampleCount = 8;

	// Token: 0x04003B00 RID: 15104
	[Range(0f, 1f)]
	public float ScatteringCoef = 0.5f;

	// Token: 0x04003B01 RID: 15105
	[global::UnityEngine.RangeAttribute(0f, 0.1f)]
	public float ExtinctionCoef = 0.01f;

	// Token: 0x04003B02 RID: 15106
	[global::UnityEngine.RangeAttribute(0f, 1f)]
	public float SkyboxExtinctionCoef = 0.9f;

	// Token: 0x04003B03 RID: 15107
	[global::UnityEngine.RangeAttribute(0f, 0.999f)]
	public float MieG = 0.1f;

	// Token: 0x04003B04 RID: 15108
	public bool HeightFog;

	// Token: 0x04003B05 RID: 15109
	[Range(0f, 0.5f)]
	public float HeightScale = 0.1f;

	// Token: 0x04003B06 RID: 15110
	public float GroundLevel;

	// Token: 0x04003B07 RID: 15111
	public bool Noise;

	// Token: 0x04003B08 RID: 15112
	public float NoiseScale = 0.015f;

	// Token: 0x04003B09 RID: 15113
	public float NoiseIntensity = 1f;

	// Token: 0x04003B0A RID: 15114
	public float NoiseIntensityOffset = 0.3f;

	// Token: 0x04003B0B RID: 15115
	public Vector2 NoiseVelocity = new Vector2(3f, 3f);

	// Token: 0x04003B0C RID: 15116
	[global::UnityEngine.TooltipAttribute("")]
	public float MaxRayLength = 400f;
}
