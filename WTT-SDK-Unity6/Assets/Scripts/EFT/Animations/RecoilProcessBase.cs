namespace EFT.Animations
{
	[global::System.Serializable]
	public class RecoilProcessBase
	{
		public float ReturnSpeed;
		public float Damping;
		public float Intensity;
		public bool UseOffset;
		public global::UnityEngine.Vector3 Offset;
		public global::UnityEngine.Vector3 Velocity;
		public global::UnityEngine.Vector3 Current;
		public global::UnityEngine.Vector3 ForceAccumulatorLimitless;
		public bool NeedUpdate;
		public bool StableOn;
	}
}
