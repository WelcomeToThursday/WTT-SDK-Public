namespace RootMotion.FinalIK
{
	[global::System.Serializable]
	public class IKMappingBone : global::RootMotion.FinalIK.IKMapping
	{
		public global::UnityEngine.Transform bone;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float maintainRotationWeight = 1f;
	}
}
