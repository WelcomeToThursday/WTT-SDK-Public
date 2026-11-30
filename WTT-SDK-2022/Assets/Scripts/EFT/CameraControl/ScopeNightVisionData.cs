using System;
using UnityEngine;

// Token: 0x02002BC9 RID: 11209
public class ScopeNightVisionData : MonoBehaviour, global::EFT.InventoryLogic.INightVisionComponentTemplate
{
	public bool NightVision;
	public float Intensity;
	public global::EFT.InventoryLogic.NightVisionComponent.EMask Mask;

	public float MaskSize;
	public float NoiseIntensity;
	public float NoiseScale;
	public Color Color;

	public float DiffuseIntensity;
}
