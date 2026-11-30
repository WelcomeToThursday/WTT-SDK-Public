using System;
using JsonType;

namespace EFT.Interactive
{
	[Serializable]
	public class LootPointParameters
	{

		public string Id;

		public bool Enabled;

		public bool useGravity = true;

		public bool randomRotation;

		public float ChanceModifier;

		public bool IsAlwaysSpawn;

		public bool isAlwaysTrySpawnLoot;

		public ELootRarity Rarity;


		public bool IgnoreRarity;

		[global::Newtonsoft.Json.JsonPropertyAttribute(NullValueHandling = global::Newtonsoft.Json.NullValueHandling.Ignore)]
		public string[] LootSets;


		[global::Newtonsoft.Json.JsonPropertyAttribute(NullValueHandling = global::Newtonsoft.Json.NullValueHandling.Ignore)]
		public string[] FilterInclusive;



		[global::Newtonsoft.Json.JsonPropertyAttribute(NullValueHandling = global::Newtonsoft.Json.NullValueHandling.Ignore)]
		public string[] FilterExclusive;

	
		[global::Newtonsoft.Json.JsonPropertyAttribute(NullValueHandling = global::Newtonsoft.Json.NullValueHandling.Ignore)]
		public LootableContainerParameters[] FilterExtended;

		public ClassVector3 Position;

		public ClassVector3 Rotation;


		[global::Newtonsoft.Json.JsonPropertyAttribute(NullValueHandling = global::Newtonsoft.Json.NullValueHandling.Ignore)]
		public WeightedLootPointSpawnPosition[] GroupPositions;

		public bool IsStatic;

		public bool IsContainer;

		public byte SpawnChance;

		public string LootableContainersGroupId;
	}
}
