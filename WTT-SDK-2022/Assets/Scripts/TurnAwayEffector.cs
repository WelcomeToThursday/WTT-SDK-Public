[global::System.Serializable]
public class TurnAwayEffector : global::EFT.Animations.IEffector
{
	public float OverlapValue;
	[global::UnityEngine.SerializeField]
	private global::TurnAwayPose _rifleShift;
	[global::UnityEngine.SerializeField]
	private global::TurnAwayPose _pistolShift;
	[global::UnityEngine.SerializeField]
	private global::TurnAwayPose _proneShift;
	[global::UnityEngine.SerializeField]
	private global::TurnAwayPose[] _elbows;
	[global::UnityEngine.SerializeField]
	private float _blendSpeed = 10f;
	[global::UnityEngine.SerializeField]
	private float _turnAwayThreshold = 0.5f;
	[global::UnityEngine.SerializeField]
	private float _turnAwayLeftStanceThreshold = 0.09f;
	[global::UnityEngine.SerializeField]
	private float _playerOverlapThreshold = 0.6f;
	[global::UnityEngine.SerializeField]
	private float _playerLeftStanceOverlapThreshold = 0.09f;
	[global::UnityEngine.SerializeField]
	private float _inSmoothTime = 5f;
	[global::UnityEngine.SerializeField]
	private float _outSmoothTime = 5f;
	public bool IsDirty = true;
	public bool OverlapsWithPlayer;
	public float OverlapDepth;
	public float OriginZShift;
	public float Overlap;
	public global::UnityEngine.AnimationCurve CameraShiftCurve;
	[global::UnityEngine.SerializeField]
	private float _cameraShiftAtMaxOverlap = 0.02f;

	[global::System.Serializable]
	public class AnimVal
	{
		public float Intensity;
		public float AltIntensity;
		public float Intensity1;
		public float AltIntensity1;
		public global::UnityEngine.AnimationCurve Curve;
		public global::TurnAwayEffector.AnimVal.ComponentType Component;

		public enum ComponentType
		{
			X = 0,
			Y = 1,
			Z = 2,
		}
	}
}
