using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000A0C RID: 2572
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class VolumetricLightRenderer : MonoBehaviour
{

	// Token: 0x04003F5C RID: 16220
	public bool IsOn = true;

	// Token: 0x04003F5D RID: 16221
	public bool IsOptic;

	// Token: 0x04003F76 RID: 16246
	public VolumetricLightRenderer.VolumtericResolution Resolution = VolumetricLightRenderer.VolumtericResolution.Half;

	// Token: 0x04003F77 RID: 16247
	public Texture DefaultSpotCookie;

	// Token: 0x02000A0D RID: 2573
	public enum VolumtericResolution
	{
		// Token: 0x04003F81 RID: 16257
		Full,
		// Token: 0x04003F82 RID: 16258
		Half,
		// Token: 0x04003F83 RID: 16259
		Quarter
	}
}
