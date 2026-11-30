using System;
using System.Collections.Generic;
using UnityEngine;

namespace BSG.CameraEffects
{
	// Token: 0x02000AF5 RID: 2805
	[RequireComponent(typeof(Camera))]
	[ExecuteInEditMode]
	[AddComponentMenu("Image Effects/TextureMask")]
	public class TextureMask : MonoBehaviour
	{

		// Token: 0x0400466A RID: 18026
		public Shader Shader;

		// Token: 0x0400466B RID: 18027
		public Color Color;

		// Token: 0x0400466C RID: 18028
		public Texture Mask;

		// Token: 0x0400466D RID: 18029
		public bool Stretch;

		// Token: 0x0400466E RID: 18030
		public float Size = 1f;
	}
}
