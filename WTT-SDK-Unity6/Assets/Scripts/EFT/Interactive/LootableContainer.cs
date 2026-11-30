using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001C53 RID: 7251
	public class LootableContainer : global::EFT.Interactive.WorldInteractiveObject
	{
		// Token: 0x04009296 RID: 37526
		// Token: 0x04009297 RID: 37527
		public string Template;

		// Token: 0x04009298 RID: 37528
		public Vector3 ClosedPosition;

		// Token: 0x04009299 RID: 37529
		public Vector3 OpenPosition;

		public string LootableContainersGroupId;
		[global::UnityEngine.HideInInspector]
		public bool IsAlwaysLootable;
		[global::UnityEngine.HideInInspector]
		public bool IsAlwaysSpawn;
		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private bool _isConverted;
		public global::EFT.Interactive.ELootableContainerSpawnType SpawnType;
		public byte SpawnChance;
		public global::System.Collections.Generic.List<global::UnityEngine.GameObject> GameObjectsToDestroy;
		[global::UnityEngine.SerializeField]
		private global::EInteraction _openInteraction;
		[global::UnityEngine.SerializeField]
		private global::EInteraction _closeInteraction;

		// Token: 0x0400929B RID: 37531
		public float ChanceModifier;

		public global::System.Collections.Generic.List<global::EFT.Interactive.LootableContainerParameters> FilterExtended;
	}
}
