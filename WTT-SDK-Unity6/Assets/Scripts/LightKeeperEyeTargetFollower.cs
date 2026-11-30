public class LightKeeperEyeTargetFollower : global::UnityEngine.MonoBehaviour
{
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Transform _transformToLookAt;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.SkinnedMeshRenderer _headMesh;
	[global::UnityEngine.SerializeField]
	private float _lerpToTargetRotationSpeed;
	[global::UnityEngine.SerializeField]
	private float _angleDifForStartRotation;
	[global::UnityEngine.SerializeField]
	private float _angleDifForStopRotation;
	[global::UnityEngine.SerializeField]
	private bool _returnStartRotationOnEnd;
	[global::UnityEngine.SerializeField]
	private int angleToBlendShapeMultiplier;
	[global::UnityEngine.SerializeField]
	private global::LightKeeperEyeTargetFollower.EEditorToggleEye _eyeToShow;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Transform _leftEye;
	[global::UnityEngine.SerializeField]
	private string _leBlendOnRight;
	[global::UnityEngine.SerializeField]
	private string _leBlendOnLeft;
	[global::UnityEngine.SerializeField]
	private string _leBlendOnUp;
	[global::UnityEngine.SerializeField]
	private string _leBlendOnDown;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Vector3 _leAdditionalRotation;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Space _leAdditionalRotSpace;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Transform _rightEye;
	[global::UnityEngine.SerializeField]
	private string _reBlendOnRight;
	[global::UnityEngine.SerializeField]
	private string _reBlendOnLeft;
	[global::UnityEngine.SerializeField]
	private string _reBlendOnUp;
	[global::UnityEngine.SerializeField]
	private string _reBlendOnDown;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Vector3 _reAdditionalRotation;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Space _reAdditionalRotSpace;

	public enum EEditorToggleEye
	{
		Left = 0,
		Right = 1,
	}
}
