namespace EFT
{
	public class NPCEyeLookBlendshapes : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;
		[global::UnityEngine.SerializeField]
		private string _curveName;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SkinnedMeshRenderer _faceMeshRenderer;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _headBone;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _targetTransform;
		[global::UnityEngine.SerializeField]
		private string _leftEyeLookInName;
		[global::UnityEngine.SerializeField]
		private string _leftEyeLookOutName;
		[global::UnityEngine.SerializeField]
		private string _leftEyeLookUpName;
		[global::UnityEngine.SerializeField]
		private string _leftEyeLookDownName;
		[global::UnityEngine.SerializeField]
		private string _rightEyeLookInName;
		[global::UnityEngine.SerializeField]
		private string _rightEyeLookOutName;
		[global::UnityEngine.SerializeField]
		private string _rightEyeLookUpName;
		[global::UnityEngine.SerializeField]
		private string _rightEyeLookDownName;
		[global::UnityEngine.SerializeField]
		private global::EFT.NPCEyeLookBlendshapes.ForwardAxis _forwardAxis;
		[global::UnityEngine.SerializeField]
		private float _maxHorizontalAngle;
		[global::UnityEngine.SerializeField]
		private float _maxHorizontalBlendshapeWeight;
		[global::UnityEngine.SerializeField]
		private float _maxVerticalAngle;
		[global::UnityEngine.SerializeField]
		private float _maxVerticalBlendshapeWeight;
		[global::UnityEngine.SerializeField]
		private float _blendshapeMultiplier;
		[global::UnityEngine.SerializeField]
		private float _smoothSpeed;
		[global::UnityEngine.SerializeField]
		private bool _enableIdleMovement;
		[global::UnityEngine.SerializeField]
		private float _idleHorizontalRange;
		[global::UnityEngine.SerializeField]
		private float _idleVerticalRange;
		[global::UnityEngine.SerializeField]
		private float _idleMovementSpeed;
		[global::UnityEngine.SerializeField]
		private float _idleChangeInterval;
		[global::UnityEngine.SerializeField]
		private float _idleChangeVariation;
		[global::UnityEngine.SerializeField]
		private float _idleStrengthDuringTracking;
		[global::UnityEngine.SerializeField]
		private bool _enableGizmos;
		[global::UnityEngine.SerializeField]
		private bool _debugMode;
		[global::UnityEngine.SerializeField]
		private float _debugCurveValue;

		public enum ForwardAxis
		{
			PositiveX = 0,
			NegativeX = 1,
			PositiveY = 2,
			NegativeY = 3,
			PositiveZ = 4,
			NegativeZ = 5,
		}
	}
}
