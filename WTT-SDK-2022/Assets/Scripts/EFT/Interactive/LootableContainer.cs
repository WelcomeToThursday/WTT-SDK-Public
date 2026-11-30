using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001C53 RID: 7251
	public class LootableContainer : global::EFT.Interactive.WorldInteractiveObject, global::IStaticLoot
	{
		// Token: 0x04009296 RID: 37526
		// Token: 0x04009297 RID: 37527
		public string Template;

		// Token: 0x04009298 RID: 37528
		public Vector3 ClosedPosition;

		// Token: 0x04009299 RID: 37529
		public Vector3 OpenPosition;

		public string LootableContainersGroupId;
		public bool IsAlwaysLootable;
		public bool IsAlwaysSpawn;
		[global::UnityEngine.SerializeField]
		private bool _isConverted;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("SpawnModifier")]
		public global::EFT.Interactive.ELootableContainerSpawnType SpawnType;
		[global::UnityEngine.RangeAttribute(0f, 100f)]
		public byte SpawnChance = 100;
		[global::ClassStateStorageIgnoreAttribute]
		public global::System.Collections.Generic.List<global::UnityEngine.GameObject> GameObjectsToDestroy;
		[global::UnityEngine.HeaderAttribute("Interactions")]
		[global::UnityEngine.SerializeField]
		private global::EInteraction _openInteraction;
		[global::UnityEngine.SerializeField]
		private global::EInteraction _closeInteraction;

		// Token: 0x0400929B RID: 37531
		[global::UnityEngine.SpaceAttribute(10f)]
		public float ChanceModifier;

		[global::ClassStateStorageIgnoreAttribute]
		public global::System.Collections.Generic.List<global::EFT.Interactive.LootableContainerParameters> FilterExtended;
	}
}
