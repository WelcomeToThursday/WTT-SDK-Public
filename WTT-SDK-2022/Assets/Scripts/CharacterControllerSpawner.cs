public class CharacterControllerSpawner : global::UnityEngine.MonoBehaviour
{
	[global::UnityEngine.SerializeField]
	private float _slopeLimit;
	[global::UnityEngine.SerializeField]
	private float _stepOffset;
	[global::UnityEngine.SerializeField]
	private float _skinWidth;
	[global::UnityEngine.SerializeField]
	private float _minMoveDistance;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Vector3 _center;
	[global::UnityEngine.SerializeField]
	private float _radius;
	[global::UnityEngine.SerializeField]
	private float _height;
	[global::UnityEngine.RangeAttribute(-5f, 5f)]
	[global::UnityEngine.SerializeField]
	private float _tilt;
	[global::UnityEngine.RangeAttribute(-1f, 1f)]
	[global::UnityEngine.SerializeField]
	private float _step;
	[global::UnityEngine.SerializeField]
	private global::EFT.PlayerSpiritBones.PoseType _pose;
}
