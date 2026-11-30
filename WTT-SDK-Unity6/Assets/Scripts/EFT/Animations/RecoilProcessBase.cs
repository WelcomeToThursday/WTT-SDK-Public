namespace EFT.Animations
{
	[global::System.Serializable]
	public class RecoilProcessBase
	{
		public float ReturnSpeed;
		public float Damping;
		public float Intensity;
		public bool UseOffset;
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Vector3 Offset;
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Vector3 Velocity;
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Vector3 Current;
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Vector3 ForceAccumulatorLimitless;
		[global::UnityEngine.HideInInspector]
		public bool NeedUpdate;
		[global::UnityEngine.HideInInspector]
		public bool StableOn;
	}
}
