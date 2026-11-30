[global::UnityEngine.DisallowMultipleComponent]
public class RigidbodySpawner : global::UnityEngine.MonoBehaviour
{
	public float mass;
	public float drag;
	public float angularDrag;
	public bool useGravity;
	public bool isKinematic;
	public global::UnityEngine.RigidbodyInterpolation interpolation;
	public global::UnityEngine.CollisionDetectionMode collisionDetectionMode;
	[global::EnumBitMaskAttribute(typeof(global::UnityEngine.RigidbodyConstraints))]
	public global::UnityEngine.RigidbodyConstraints constraints;
}
