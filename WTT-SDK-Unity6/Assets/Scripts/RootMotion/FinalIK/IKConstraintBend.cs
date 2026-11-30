namespace RootMotion.FinalIK
{
	[global::System.Serializable]
	public class IKConstraintBend
	{
		public global::UnityEngine.Transform bone1;
		public global::UnityEngine.Transform bone2;
		public global::UnityEngine.Transform bone3;
		public global::UnityEngine.Transform bendGoal;
		public global::UnityEngine.Vector3 direction;
		public global::UnityEngine.Quaternion rotationOffset;
		public float weight;
		public global::UnityEngine.Vector3 defaultLocalDirection;
		public global::UnityEngine.Vector3 defaultChildDirection;
	}
}
