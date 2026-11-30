using UnityEngine;

public class BotZone : MonoBehaviour, global::IBotZone
{
	[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("DistanceCoef")]
	public float _distanceCoef = 1f;

	public int Id;

	[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("MaxPersons")]
	[global::UnityEngine.SerializeField]
	private int _maxPersons = -1;

	public bool CanSpawnBoss;

	public bool SnipeZone;

	[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("PatrolWays")]
	[global::UnityEngine.SerializeField]
	private global::PatrolWay[] _patrolWays;
	[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("SpawnPointMarkers")]
	[global::UnityEngine.SerializeField]
	private global::System.Collections.Generic.List<global::EFT.Game.Spawning.SpawnPointMarker> _spawnPointMarkers;
	[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("SpawnPointMarkers")]
	[global::UnityEngine.SerializeField]
	private global::UnspawnPoint[] _unSpawnPoints;
	public bool HasPmcBotSpawns;
	public bool HasSeason01BotSpawns;

	public BotZoneNavMeshCutter ZoneNavMeshCutters;

	[HideInInspector]
	public string CoverPointCreatorPresetName;
}
