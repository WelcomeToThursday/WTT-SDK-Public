[global::System.Serializable]
public class ForceEffector : global::EFT.Animations.IEffector
{
	public float Intensity = 1f;
	[global::UberDrawAttribute("From 60;To 120;Component 60;Intensity 80", false)]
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
