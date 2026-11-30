public class TwistRelax : global::UnityEngine.MonoBehaviour
{
	public float weight;
	public float parentChildCrossfade;
	public global::UnityEngine.Transform parent;
	public global::UnityEngine.Transform child;
	public global::UnityEngine.Vector3 twistAxis;
	public global::UnityEngine.Vector3 axis;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Vector3 _axisRelativeToParentDefault;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Vector3 _axisRelativeToChildDefault;
}
