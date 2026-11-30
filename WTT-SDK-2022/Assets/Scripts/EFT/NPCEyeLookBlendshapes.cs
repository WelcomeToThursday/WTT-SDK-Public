namespace EFT
{
	[global::UnityEngine.DefaultExecutionOrder(2)]
	public class NPCEyeLookBlendshapes : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;
		[global::UnityEngine.SerializeField]
		private string _curveName = "LookToPlayer";
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SkinnedMeshRenderer _faceMeshRenderer;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _headBone;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _targetTransform;
		[global::UnityEngine.HeaderAttribute("Left Eye Blendshapes")]
		[global::UnityEngine.SerializeField]
		private string _leftEyeLookInName = "ARKIT_Blendshapes.eyeLookInLeft";
		[global::UnityEngine.SerializeField]
		private string _leftEyeLookOutName = "ARKIT_Blendshapes.eyeLookOutLeft";
		[global::UnityEngine.SerializeField]
		private string _leftEyeLookUpName = "ARKIT_Blendshapes.eyeLookUpLeft";
		[global::UnityEngine.SerializeField]
		private string _leftEyeLookDownName = "ARKIT_Blendshapes.eyeLookDownLeft";
		[global::UnityEngine.HeaderAttribute("Right Eye Blendshapes")]
		[global::UnityEngine.SerializeField]
		private string _rightEyeLookInName = "ARKIT_Blendshapes.eyeLookInRight";
		[global::UnityEngine.SerializeField]
		private string _rightEyeLookOutName = "ARKIT_Blendshapes.eyeLookOutRight";
		[global::UnityEngine.SerializeField]
		private string _rightEyeLookUpName = "ARKIT_Blendshapes.eyeLookUpRight";
		[global::UnityEngine.SerializeField]
		private string _rightEyeLookDownName = "ARKIT_Blendshapes.eyeLookDownRight";
		[global::UnityEngine.HeaderAttribute("Eye Settings")]
		[global::UnityEngine.SerializeField]
		private global::EFT.NPCEyeLookBlendshapes.ForwardAxis _forwardAxis = global::EFT.NPCEyeLookBlendshapes.ForwardAxis.PositiveY;
		[global::UnityEngine.RangeAttribute(10f, 90f)]
		[global::UnityEngine.SerializeField]
		private float _maxHorizontalAngle = 35f;
		[global::UnityEngine.RangeAttribute(0f, 100f)]
		[global::UnityEngine.SerializeField]
		private float _maxHorizontalBlendshapeWeight = 50f;
		[global::UnityEngine.RangeAttribute(10f, 90f)]
		[global::UnityEngine.SerializeField]
		private float _maxVerticalAngle = 30f;
		[global::UnityEngine.RangeAttribute(0f, 100f)]
		[global::UnityEngine.SerializeField]
		private float _maxVerticalBlendshapeWeight = 100f;
		[global::UnityEngine.RangeAttribute(0f, 100f)]
		[global::UnityEngine.SerializeField]
		private float _blendshapeMultiplier = 100f;
		[global::UnityEngine.SerializeField]
		private float _smoothSpeed = 10f;
		[global::UnityEngine.HeaderAttribute("Idle Eye Movement")]
		[global::UnityEngine.SerializeField]
		private bool _enableIdleMovement = true;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _idleHorizontalRange = 0.6f;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _idleVerticalRange = 0.5f;
		[global::UnityEngine.RangeAttribute(0.1f, 5f)]
		[global::UnityEngine.SerializeField]
		private float _idleMovementSpeed = 1f;
		[global::UnityEngine.RangeAttribute(0f, 10f)]
		[global::UnityEngine.SerializeField]
		private float _idleChangeInterval = 2f;
		[global::UnityEngine.RangeAttribute(0f, 5f)]
		[global::UnityEngine.SerializeField]
		private float _idleChangeVariation = 1f;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _idleStrengthDuringTracking = 0.5f;
		[global::UnityEngine.HeaderAttribute("Debug")]
		[global::UnityEngine.SerializeField]
		private bool _enableGizmos = true;
		[global::UnityEngine.SerializeField]
		private bool _debugMode;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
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
