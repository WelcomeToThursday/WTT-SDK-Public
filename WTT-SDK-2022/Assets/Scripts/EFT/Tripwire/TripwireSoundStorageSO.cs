namespace EFT.Tripwire
{
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "Scriptable objects/Audio/TripwireSoundStorage", fileName = "TripwireSoundStorage")]
	public class TripwireSoundStorageSO : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private global::Audio.Data.SurfaceSoundContainers _plantingSounds;
		[global::UnityEngine.HeaderAttribute("Tripwire Interactions")]
		[global::UnityEngine.SpaceAttribute]
		[global::UnityEngine.SerializeField]
		private global::EFT.AudioSingleClipContainer _tripwireGrenadeDefuseLoop;
		[global::UnityEngine.SerializeField]
		private global::EFT.AudioSingleClipContainer _tripwireGrenadeDefuseEnd;
		[global::UnityEngine.SerializeField]
		private global::EFT.AudioSingleClipContainer _tripwireGrenadePin;
		[global::UnityEngine.SerializeField]
		private global::EFT.AudioMultipleClipContainer _defuseGrenadeCollisionSound;
		[global::UnityEngine.HeaderAttribute("Fuze Settings")]
		[global::UnityEngine.SpaceAttribute]
		[global::UnityEngine.SerializeField]
		private global::EFT.AudioMultipleClipContainer _grenadeFuze;
		[global::UnityEngine.RangeAttribute(0f, 5f)]
		[global::UnityEngine.SerializeField]
		private float _fuzeDelaySec;
	}
}
