using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.AssetsManager
{
	// Token: 0x02001D37 RID: 7479
	[DisallowMultipleComponent]
	public class AssetPoolObject : MonoBehaviour
	{

		// Token: 0x04009711 RID: 38673

		// Token: 0x04009712 RID: 38674
		public List<string> PoolHistory = new List<string>();

		// Token: 0x04009713 RID: 38675
		public List<Collider> Colliders = new List<Collider>();

		public global::System.Collections.Generic.List<global::UnityEngine.Renderer> Renderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();

		// Token: 0x04009715 RID: 38677
		[SerializeField]
		private List<Component> _originallyEnabledComponents = new List<Component>();

		// Token: 0x04009716 RID: 38678
		[CompilerGenerated]
		private bool bool_0;
		// Token: 0x04009718 RID: 38680
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x0400971B RID: 38683
		private bool bool_2;

		// Token: 0x0400971C RID: 38684
		public List<Component> RegisteredComponentsToClean = new List<Component>();


	}
}
