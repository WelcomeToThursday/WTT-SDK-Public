[global::System.Serializable]
public class ForceEffector
{
	public float Intensity = 1f;
	public global::ForceEffector.Val[] Vals;
	[global::UnityEngine.SerializeField]
	private float _eulersNoiseXYMaxValue = 0.5f;
	[global::UnityEngine.SerializeField]
	private float _eulersNoiseZMaxValue = 1f;
	[global::UnityEngine.SerializeField]
	private float _deltaRandom = 0.3f;
	public float WiggleMagnitude;

	[global::System.Serializable]
	public class Val
	{
		public global::ComponentType From;
		public global::Target To;
		public global::ComponentType Component;
		public float Intensity;
	}
}
