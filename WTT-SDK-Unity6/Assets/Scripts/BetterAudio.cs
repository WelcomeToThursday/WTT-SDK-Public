public class BetterAudio : global::MonoBehaviourSingleton<global::BetterAudio>
{
	public enum AudioSourceGroupType
	{
		None = -1,
		Gunshots = 0,
		Weaponry = 1,
		Impacts = 2,
		Character = 3,
		Environment = 4,
		Collisions = 5,
		Speech = 6,
		Distant = 7,
		NonspatialBypass = 8,
		Nonspatial = 9,
		Voip = 10,
		Grenades = 11,
		Windows = 12,
		VehicleInSpeech = 13,
		Lamp = 14,
		InteractiveObjects = 15,
		OutEnvironment = 16,
		PropagatedExclusive = 17,
		LightOcclusion = 18,
		NonSpatialReverbBypass = 19,
		ItemDrop = 20,
		NonSpatialReverb = 21,
		GrenadeEmission = 22,
	}
}
