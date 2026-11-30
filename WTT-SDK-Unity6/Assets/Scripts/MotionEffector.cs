[global::System.Serializable]
public class MotionEffector
{
	public global::UnityEngine.Vector3 Motion;
	public global::UnityEngine.Vector3 Velocity;
	public float RotationInputClamp;
	public global::UnityEngine.Vector3 PositionVelocity;
	public global::UnityEngine.Vector2 RotationVelocity;
	public global::UnityEngine.Vector3 PositionAcceleration;
	public global::UnityEngine.Vector2 RotationAcceleration;
	public global::UnityEngine.Vector3 SwayFactors;
	public float Intensity;
	public float BipodModifier;
	public global::MotionEffectorParameters MouseParameters;
	public global::MotionEffectorParameters MovementParameters;
}
