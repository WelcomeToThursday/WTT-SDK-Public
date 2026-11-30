using System;
using System.Runtime.CompilerServices;
using Diz.Skinning;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x02001DB4 RID: 7604
	public sealed class ArmBandView : Dress
	{
		// Token: 0x04008DD6 RID: 36310
		[SerializeField]
		private ArmBandView.MeshCustomizationIdPair[] _customizationIdPair;

		// Token: 0x04008DD7 RID: 36311
		[SerializeField]
		private Skin[] _main;

		// Token: 0x02001DB5 RID: 7605
		[Serializable]
		private sealed class MeshCustomizationIdPair
		{
			// Token: 0x04008DD8 RID: 36312
			public string CustomizationId;

			// Token: 0x04008DD9 RID: 36313
			public Mesh[] Meshes;
		}

	}
}
