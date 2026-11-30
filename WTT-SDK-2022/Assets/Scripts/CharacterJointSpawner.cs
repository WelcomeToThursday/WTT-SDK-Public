[global::UnityEngine.DisallowMultipleComponent]
public class CharacterJointSpawner : global::JointSpawner
{
	public global::UnityEngine.Vector3 swingAxis;
	public global::CharacterJointSpawner.SoftJointLimitSpring_ twistLimitSpring;
	public global::CharacterJointSpawner.SoftJointLimit_ lowTwistLimit;
	public global::CharacterJointSpawner.SoftJointLimit_ highTwistLimit;
	public global::CharacterJointSpawner.SoftJointLimitSpring_ swingLimitSpring;
	public global::CharacterJointSpawner.SoftJointLimit_ swing1Limit;
	public global::CharacterJointSpawner.SoftJointLimit_ swing2Limit;
	public bool enableProjection;
	public float projectionDistance;
	public float projectionAngle;

	[global::System.Serializable]
	public struct SoftJointLimitSpring_
	{
		public float spring;
		public float damper;
	}

	[global::System.Serializable]
	public struct SoftJointLimit_
	{
		public float limit;
		public float bounciness;
		public float contactDistance;
	}
}
