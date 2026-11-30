namespace RootMotion.FinalIK
{
	public abstract class Poser : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.Transform poseRoot;
		public float weight;
		public float localRotationWeight;
		public float localPositionWeight;
		public bool fixTransforms;
	}
}
