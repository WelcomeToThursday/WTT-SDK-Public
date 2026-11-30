[global::System.Serializable]
public class TurnAwayEffector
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
	private float _blendSpeed;
	[global::UnityEngine.SerializeField]
	private float _turnAwayThreshold;
	[global::UnityEngine.SerializeField]
	private float _turnAwayLeftStanceThreshold;
	[global::UnityEngine.SerializeField]
	private float _playerOverlapThreshold;
	[global::UnityEngine.SerializeField]
	private float _playerLeftStanceOverlapThreshold;
	[global::UnityEngine.SerializeField]
	private float _inSmoothTime;
	[global::UnityEngine.SerializeField]
	private float _outSmoothTime;
	public bool IsDirty;
	public bool OverlapsWithPlayer;
	public float OverlapDepth;
	public float OriginZShift;
	public float Overlap;
	public global::UnityEngine.AnimationCurve CameraShiftCurve;
	[global::UnityEngine.SerializeField]
	private float _cameraShiftAtMaxOverlap;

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
