[global::System.Serializable]
public class ForceEffector
{
	public float Intensity;
	public global::ForceEffector.Val[] Vals;
	[global::UnityEngine.SerializeField]
	private float _eulersNoiseXYMaxValue;
	[global::UnityEngine.SerializeField]
	private float _eulersNoiseZMaxValue;
	[global::UnityEngine.SerializeField]
	private float _deltaRandom;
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
