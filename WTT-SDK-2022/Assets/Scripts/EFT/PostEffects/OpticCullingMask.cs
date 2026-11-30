using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.PostEffects
{
	// Token: 0x020016E3 RID: 5859
	[DisallowMultipleComponent]
	[RequireComponent(typeof(Camera))]
	public class OpticCullingMask : MonoBehaviour
	{
		// Token: 0x04008138 RID: 33080
		[SerializeField]
		private Shader _cullingMaskShader;

		// Token: 0x04008139 RID: 33081
		[SerializeField]
		[Range(0f, 2f)]
		public float _maskScale = 1f;
	}
}
