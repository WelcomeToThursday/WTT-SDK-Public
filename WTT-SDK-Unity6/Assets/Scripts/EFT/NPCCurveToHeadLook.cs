namespace EFT
{
	public class NPCCurveToHeadLook : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _headBone;
		[global::UnityEngine.SerializeField]
		private string _curveName;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _targetTransform;
		[global::UnityEngine.SerializeField]
		private global::EFT.NPCCurveToHeadLook.ForwardAxis _forwardAxis;
		[global::UnityEngine.SerializeField]
		private float _maxHorizontalAngle;
		[global::UnityEngine.SerializeField]
		private float _maxVerticalAngle;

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
