namespace RootMotion.FinalIK
{
	public abstract class Poser : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.Transform poseRoot;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float weight = 1f;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float localRotationWeight = 1f;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float localPositionWeight;
		public bool fixTransforms = true;
	}
}
