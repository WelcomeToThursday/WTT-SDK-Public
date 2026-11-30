namespace EFT.Tripwire
{
	public class TripwireSoundStorageSO : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private global::Audio.Data.SurfaceSoundContainers _plantingSounds;
		[global::UnityEngine.SerializeField]
		private global::EFT.AudioSingleClipContainer _tripwireGrenadeDefuseLoop;
		[global::UnityEngine.SerializeField]
		private global::EFT.AudioSingleClipContainer _tripwireGrenadeDefuseEnd;
		[global::UnityEngine.SerializeField]
		private global::EFT.AudioSingleClipContainer _tripwireGrenadePin;
		[global::UnityEngine.SerializeField]
		private global::EFT.AudioMultipleClipContainer _defuseGrenadeCollisionSound;
		[global::UnityEngine.SerializeField]
		private global::EFT.AudioMultipleClipContainer _grenadeFuze;
		[global::UnityEngine.SerializeField]
		private float _fuzeDelaySec;
	}
}
