public class TwistRelax : global::UnityEngine.MonoBehaviour
{
	[global::UnityEngine.TooltipAttribute("The weight of relaxing the twist of this Transform")]
	[global::UnityEngine.RangeAttribute(0f, 1f)]
	public float weight = 1f;
	[global::UnityEngine.TooltipAttribute("If 0.5, this Transform will be twisted half way from parent to child. If 1, the twist angle will be locked to the child and will rotate with along with it.")]
	[global::UnityEngine.RangeAttribute(0f, 1f)]
	public float parentChildCrossfade = 0.5f;
	[global::UnityEngine.TooltipAttribute("The parent Transform, does not need to be the actual transform.parent.")]
	public global::UnityEngine.Transform parent;
	[global::UnityEngine.TooltipAttribute("The child Transform, does not need to be the direct child, you can skip bones in the hierarchy.")]
	public global::UnityEngine.Transform child;
	[global::UnityEngine.TooltipAttribute("The local axis of this Transform that it will be twisted around (the axis pointing towards the parent).")]
	public global::UnityEngine.Vector3 twistAxis = global::UnityEngine.Vector3.right;
	[global::UnityEngine.TooltipAttribute("Another axis, orthogonal to twistAxis.")]
	public global::UnityEngine.Vector3 axis = global::UnityEngine.Vector3.forward;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Vector3 _axisRelativeToParentDefault;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Vector3 _axisRelativeToChildDefault;
}
