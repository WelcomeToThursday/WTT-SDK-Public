using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.AssetsManager
{
	// Token: 0x0200231E RID: 8990
	[DisallowMultipleComponent]
	public class AmmoPoolObject : AssetPoolObject
	{		
		// Token: 0x0400B2AD RID: 45741
		public Shell Shell;

		// Token: 0x0400B2B0 RID: 45744
		[SerializeField]
		private ECaliber _caliber;
	}
}
