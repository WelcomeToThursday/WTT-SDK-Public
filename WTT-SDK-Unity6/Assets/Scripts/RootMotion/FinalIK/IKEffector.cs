namespace RootMotion.FinalIK
{
	[global::System.Serializable]
	public class IKEffector
	{
		public global::UnityEngine.Transform bone;
		public global::UnityEngine.Transform target;
		public float positionWeight;
		public float rotationWeight;
		public global::UnityEngine.Vector3 position;
		public global::UnityEngine.Quaternion rotation;
		public global::UnityEngine.Vector3 positionOffset;
		public bool effectChildNodes;
		public float maintainRelativePositionWeight;
		public global::UnityEngine.Transform[] childBones;
		public global::UnityEngine.Transform planeBone1;
		public global::UnityEngine.Transform planeBone2;
		public global::UnityEngine.Transform planeBone3;
		public global::UnityEngine.Quaternion planeRotationOffset;
	}
}
