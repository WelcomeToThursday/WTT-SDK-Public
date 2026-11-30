namespace RootMotion.FinalIK
{
	[global::System.Serializable]
	public class IKMappingLimb : global::RootMotion.FinalIK.IKMapping
	{
		public global::UnityEngine.Transform parentBone;
		public global::UnityEngine.Transform bone1;
		public global::UnityEngine.Transform bone2;
		public global::UnityEngine.Transform bone3;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float maintainRotationWeight;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float weight;
	}
}
