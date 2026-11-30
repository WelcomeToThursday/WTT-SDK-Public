using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeferredDecals
{
	// Token: 0x02000B4A RID: 2890
	public class DeferredDecalRenderer : MonoBehaviour
	{
		// Token: 0x0400488F RID: 18575
		[Range(0.001f, 3f)]
		[SerializeField]
		private float _decalProjectorHeight;

		// Token: 0x04004890 RID: 18576
		[SerializeField]
		[Range(0.001f, 3f)]
		private float _decalProjectorHeightForGrenade;

		// Token: 0x04004891 RID: 18577
		[Range(1f, 1024f)]
		[SerializeField]
		private int _maxDecals;

		// Token: 0x04004892 RID: 18578
		[Range(1f, 1024f)]
		[SerializeField]
		private int _maxDynamicDecals;

		// Token: 0x04004893 RID: 18579
		[Range(1f, 1000f)]
		[SerializeField]
		private int _cullDistance;

		// Token: 0x04004894 RID: 18580
		[SerializeField]
		private global::DeferredDecals.DeferredDecalRenderer.SingleDecal[] _decals;

		// Token: 0x04004895 RID: 18581
		[SerializeField]
		private global::DeferredDecals.DeferredDecalRenderer.SingleDecal _environmentBlood;

		// Token: 0x04004896 RID: 18582
		[SerializeField]
		private global::DeferredDecals.DeferredDecalRenderer.SingleDecal _bleedingDecal;

		// Token: 0x04004897 RID: 18583
		[SerializeField]
		private global::DeferredDecals.DeferredDecalRenderer.SingleDecal _grenadeDecal;

		// Token: 0x04004898 RID: 18584
		[SerializeField]
		private global::DeferredDecals.DeferredDecalRenderer.SingleDecal _genericDecal;

		// Token: 0x04004899 RID: 18585
		[SerializeField]
		private Mesh _cube;

		// Token: 0x02000B4C RID: 2892
		[Serializable]
		public class SingleDecal
		{
			// Token: 0x040048BA RID: 18618
			public bool RandomizeRotation;

			// Token: 0x040048BB RID: 18619
			[MinMaxVec2Attribute(0f, 2f, -1f)]
			public Vector2 DecalSize = new global::UnityEngine.Vector2(0.1f, 0.15f);

			// Token: 0x040048BC RID: 18620
			[global::UnityEngine.RangeAttribute(1f, 10f)]
			public int TileSheetRows = 1;

			// Token: 0x040048BD RID: 18621
			[global::UnityEngine.RangeAttribute(1f, 10f)]
			public int TileSheetColumns = 1;

			// Token: 0x040048BE RID: 18622
			public MaterialType[] DecalMaterialType;

			// Token: 0x040048BF RID: 18623
			public Material DecalMaterial;

			// Token: 0x040048C0 RID: 18624
			public Material DynamicDecalMaterial;

			// Token: 0x040048C1 RID: 18625
			[HideInInspector]
			public float TileUSize;

			// Token: 0x040048C2 RID: 18626
			[HideInInspector]
			public float TileVSize;

			// Token: 0x040048C3 RID: 18627
			[HideInInspector]
			public bool IsTiled;
		}

	}
}
