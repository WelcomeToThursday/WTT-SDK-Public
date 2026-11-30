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
		public int iterations;
		public float twistWeight;
	}
}
