[global::System.Serializable]
public class MotionEffector : global::EFT.Animations.IEffector
{
	public global::UnityEngine.Vector3 Motion;
	public global::UnityEngine.Vector3 Velocity;
	public float RotationInputClamp = 300f;
	public global::UnityEngine.Vector3 PositionVelocity;
	public global::UnityEngine.Vector2 RotationVelocity;
	public global::UnityEngine.Vector3 PositionAcceleration;
	public global::UnityEngine.Vector2 RotationAcceleration;
	public global::UnityEngine.Vector3 SwayFactors = global::UnityEngine.Vector3.one;
	public float Intensity = 0.45f;
	public float BipodModifier = 0.15f;
	public global::MotionEffectorParameters MouseParameters;
	public global::MotionEffectorParameters MovementParameters;
}
