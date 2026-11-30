using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Weather;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.EnvironmentEffect
{
	// Token: 0x02001612 RID: 5650
	public class EnvironmentManager : global::EnvironmentManagerBase
	{

		// Token: 0x0400A9F5 RID: 43509
		[Header("Outdoor")]
		[SerializeField]
		private float OutdoorFadeTime = 0.25f;

		// Token: 0x0400A9F6 RID: 43510
		[SerializeField]
		private float OutdoorExposureSpeed = 2f;

		// Token: 0x0400A9F7 RID: 43511
		[SerializeField]
		private float OutdoorExposureOffset = 0.23f;

		// Token: 0x0400A9F9 RID: 43513
		[Header("Long Shadow Reduising")]
		public bool EnableLongShadowsCorrection = true;

		// Token: 0x0400A9FA RID: 43514
		[SerializeField]
		[MinMaxVec2Attribute(0f, 24f, -1f)]
		private Vector2 ShadowInterval1 = new Vector2(5f, 10f);

		// Token: 0x0400A9FB RID: 43515
		[SerializeField]
		[MinMaxVec2Attribute(0f, 24f, -1f)]
		private Vector2 ShadowInterval2 = new Vector2(17f, 23f);

		// Token: 0x0400A9FC RID: 43516
		[SerializeField]
		private float ShadowDecreaseFactor = 3f;

		// Token: 0x0400A9FD RID: 43517
		[SerializeField]
		private float ShadowMinDistance = 20f;
	}
}
