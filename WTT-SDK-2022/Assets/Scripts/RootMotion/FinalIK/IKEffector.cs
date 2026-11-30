namespace RootMotion.FinalIK
{
	[global::System.Serializable]
	public class IKEffector
	{
		public global::UnityEngine.Transform bone;
		public global::UnityEngine.Transform target;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float positionWeight;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float rotationWeight;
		public global::UnityEngine.Vector3 position;
		public global::UnityEngine.Quaternion rotation = global::UnityEngine.Quaternion.identity;
		public global::UnityEngine.Vector3 positionOffset;
		public bool effectChildNodes = true;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float maintainRelativePositionWeight;
		public global::UnityEngine.Transform[] childBones;
		public global::UnityEngine.Transform planeBone1;
		public global::UnityEngine.Transform planeBone2;
		public global::UnityEngine.Transform planeBone3;
		public global::UnityEngine.Quaternion planeRotationOffset = global::UnityEngine.Quaternion.identity;
	}
}
