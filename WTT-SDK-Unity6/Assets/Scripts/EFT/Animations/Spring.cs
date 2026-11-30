namespace EFT.Animations
{
	[global::System.Serializable]
	public class Spring
	{
		public global::UnityEngine.Vector3 Zero;
		public float InputIntensity;
		public float ReturnSpeed;
		public float Damping;
		public global::UnityEngine.Vector3 Min;
		public global::UnityEngine.Vector3 Max;
		public float AccelerationMax;
		public bool Refrash;
		public float Softness;
		public global::EFT.Animations.Spring.VecComponent X;
		public global::EFT.Animations.Spring.VecComponent Y;
		public global::EFT.Animations.Spring.VecComponent Z;
		public global::UnityEngine.Vector3 Velocity;
		public global::UnityEngine.Vector3 Current;
		public bool _update;

		public enum VecComponent
		{
			X = 0,
			Y = 1,
			Z = 2,
		}
	}
}
