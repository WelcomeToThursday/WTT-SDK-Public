using System;
using UnityEngine;

// Token: 0x02002BCC RID: 11212
public class ScopeThermalVisionData : MonoBehaviour, global::EFT.InventoryLogic.IThermalVisionComponentTemplate
{
	public bool ThermalVision;
	public bool ThermalVisionIsGlitch;
	public bool ThermalVisionIsPixelated;
	public bool ThermalVisionIsNoisy;
	public bool ThermalVisionIsMotionBlurred;
	public bool ThermalVisionIsFpsStuck;
	public ThermalVisionUtilities ThermalVisionUtilities;
	public StuckFPSUtilities StuckFPSUtilities;
	public MotionBlurUtilities MotionBlurUtilities;
	public GlitchUtilities GlitchUtilities;
	public PixelationUtilities PixelationUtilities;
	public float ChromaticAberrationThermalShift;
	public float UnsharpBias;
	public float UnsharpRadiusBlur;

	public float HeatMin;
	public float ColdMax;
	public global::EFT.InventoryLogic.NightVisionComponent.EMask Mask;
}
