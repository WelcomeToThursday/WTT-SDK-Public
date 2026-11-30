namespace RootMotion.FinalIK
{
	[global::System.Serializable]
	public class IKMappingSpine : global::RootMotion.FinalIK.IKMapping
	{
		public global::UnityEngine.Transform[] spineBones;
		public global::UnityEngine.Transform leftUpperArmBone;
		public global::UnityEngine.Transform rightUpperArmBone;
		public global::UnityEngine.Transform leftThighBone;
		public global::UnityEngine.Transform rightThighBone;
		[global::UnityEngine.RangeAttribute(1f, 3f)]
		public int iterations;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float twistWeight;
	}
}
