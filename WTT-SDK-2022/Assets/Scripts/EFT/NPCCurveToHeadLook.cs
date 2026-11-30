namespace EFT
{
	[global::UnityEngine.DefaultExecutionOrder(1)]
	public class NPCCurveToHeadLook : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _headBone;
		[global::UnityEngine.SerializeField]
		private string _curveName = "HeadToPlayer";
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _targetTransform;
		[global::UnityEngine.HeaderAttribute("Rotation Settings")]
		[global::UnityEngine.SerializeField]
		private global::EFT.NPCCurveToHeadLook.ForwardAxis _forwardAxis = global::EFT.NPCCurveToHeadLook.ForwardAxis.PositiveY;
		[global::UnityEngine.RangeAttribute(0f, 180f)]
		[global::UnityEngine.SerializeField]
		private float _maxHorizontalAngle = 80f;
		[global::UnityEngine.RangeAttribute(0f, 180f)]
		[global::UnityEngine.SerializeField]
		private float _maxVerticalAngle = 60f;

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
