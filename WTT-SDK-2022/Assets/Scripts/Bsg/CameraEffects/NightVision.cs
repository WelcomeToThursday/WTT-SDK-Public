using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Rendering;

namespace BSG.CameraEffects
{
	// Token: 0x02000AF2 RID: 2802
	[RequireComponent(typeof(Camera))]
	public class NightVision : MonoBehaviour, global::BSG.CameraEffects.ITextureMaskHolder, global::BSG.CameraEffects.INightVision
	{

		// Token: 0x0400463C RID: 17980
		public Shader Shader;

		// Token: 0x0400463D RID: 17981
		public float Intensity;

		// Token: 0x0400463E RID: 17982
		public Texture Noise;

		// Token: 0x0400463F RID: 17983
		public Texture Mask;

		// Token: 0x04004640 RID: 17984
		public float MaskSize = 1f;

		// Token: 0x04004641 RID: 17985
		public float NoiseIntensity;

		// Token: 0x04004642 RID: 17986
		public float NoiseScale;

		// Token: 0x04004643 RID: 17987
		[ColorUsage(false)]
		public Color Color;

		public global::BSG.CameraEffects.TextureMask TextureMask;

		// Token: 0x04004645 RID: 17989
		public MonoBehaviour[] SwitchComponentsOn;

		// Token: 0x04004646 RID: 17990
		public MonoBehaviour[] SwitchComponentsOff;

		// Token: 0x04004647 RID: 17991
		public AnimationCurve BlackFlashGoingToOn;

		// Token: 0x04004648 RID: 17992
		public AnimationCurve BlackFlashGoingToOff;

		// Token: 0x04004649 RID: 17993
		public AudioClip SwitchOn;

		// Token: 0x0400464A RID: 17994
		public AudioClip SwitchOff;

		// Token: 0x0400464B RID: 17995
		public Texture ThermalMaskTexture;

		// Token: 0x0400464C RID: 17996
		public Texture AnvisMaskTexture;

		// Token: 0x0400464D RID: 17997
		public Texture BinocularMaskTexture;

		// Token: 0x0400464E RID: 17998
		public Texture GasMaskTexture;

		// Token: 0x0400464F RID: 17999
		public Texture OldMonocularMaskTexture;

		// Token: 0x04004650 RID: 18000
		public float ambientFactor = 1.2f;

		// Token: 0x04004651 RID: 18001
		[SerializeField]
		private bool _on;
	}
}
