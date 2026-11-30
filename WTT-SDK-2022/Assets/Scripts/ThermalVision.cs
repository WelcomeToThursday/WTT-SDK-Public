using System;
using System.Runtime.CompilerServices;
using BSG.CameraEffects;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020009FA RID: 2554
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class ThermalVision : MonoBehaviour, global::BSG.CameraEffects.ITextureMaskHolder, global::IThermalVision
{

	[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("On")]
	[global::UnityEngine.SerializeField]
	private bool _on;

	// Token: 0x04003E63 RID: 15971
	public bool IsNoisy;

	// Token: 0x04003E64 RID: 15972
	public bool IsFpsStuck;

	// Token: 0x04003E65 RID: 15973
	public bool IsMotionBlurred;

	// Token: 0x04003E66 RID: 15974
	public bool IsGlitch;

	// Token: 0x04003E67 RID: 15975
	public bool IsPixelated;

	// Token: 0x04003E69 RID: 15977
	public ThermalVisionUtilities ThermalVisionUtilities;

	// Token: 0x04003E6A RID: 15978
	public StuckFPSUtilities StuckFpsUtilities;

	// Token: 0x04003E6B RID: 15979
	public MotionBlurUtilities MotionBlurUtilities;

	// Token: 0x04003E6C RID: 15980
	public GlitchUtilities GlitchUtilities;

	// Token: 0x04003E6D RID: 15981
	public PixelationUtilities PixelationUtilities;

	public global::BSG.CameraEffects.TextureMask TextureMask;

	// Token: 0x04003E6F RID: 15983
	public MonoBehaviour[] SwitchComponentsOn;

	// Token: 0x04003E70 RID: 15984
	public MonoBehaviour[] SwitchComponentsOff;

	// Token: 0x04003E71 RID: 15985
	public float ChromaticAberrationThermalShift = 0.013f;

	// Token: 0x04003E72 RID: 15986
	public AnimationCurve BlackFlashGoingToOn;

	// Token: 0x04003E73 RID: 15987
	public AnimationCurve BlackFlashGoingToOff;

	// Token: 0x04003E74 RID: 15988
	public AudioClip SwitchOn;

	// Token: 0x04003E75 RID: 15989
	public AudioClip SwitchOff;

	// Token: 0x04003E76 RID: 15990
	[Header("Unsharp Mask")]
	public float UnsharpRadiusBlur = 5f;

	// Token: 0x04003E77 RID: 15991
	public float UnsharpBias = 2f;
}
