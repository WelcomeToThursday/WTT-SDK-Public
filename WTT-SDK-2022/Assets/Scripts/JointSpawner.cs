[global::UnityEngine.DisallowMultipleComponent]
public abstract class JointSpawner : global::UnityEngine.MonoBehaviour
{
	public global::RigidbodySpawner connectedBody;
	public global::UnityEngine.Vector3 anchor;
	public global::UnityEngine.Vector3 axis;
	public bool autoConfigureConnectedAnchor;
	public global::UnityEngine.Vector3 connectedAnchor;
	public bool enableCollision;
	public bool enablePreprocessing;
}
