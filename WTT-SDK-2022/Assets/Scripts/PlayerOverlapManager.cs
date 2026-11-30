public class PlayerOverlapManager : global::UnityEngine.MonoBehaviour
{
	[global::UnityEngine.SerializeField]
	private global::ColliderExtrusion _headColliderExtrusion;
	[global::UnityEngine.SerializeField]
	private global::ColliderExtrusion _cameraColliderExtrusion;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Collider[] _headColliders;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Transform _proneColliderPivot;
}
