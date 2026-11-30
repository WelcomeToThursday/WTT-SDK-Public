namespace CW2.Animations
{
	[global::System.Serializable]
	public class SmoothRandom
	{
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Amlitude")]
		[global::UnityEngine.RangeAttribute(0f, 5f)]
		public float Amplitude = 0.1f;
		[global::MinMaxVec2Attribute(0f, 1f, -1f)]
		public global::UnityEngine.Vector2 MinMaxDelay = new global::UnityEngine.Vector2(0.3f, 0.6f);
		[global::UnityEngine.RangeAttribute(0f, 2f)]
		public float Hardness = 0.1f;
	}
}
