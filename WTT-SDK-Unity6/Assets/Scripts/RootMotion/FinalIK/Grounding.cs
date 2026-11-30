namespace RootMotion.FinalIK
{
	[global::System.Serializable]
	public class Grounding
	{
		public global::UnityEngine.LayerMask layers;
		public float maxStep;
		public float heightOffset;
		public float footSpeed;
		public float footRadius;
		public float prediction;
		public float footRotationWeight;
		public float footRotationSpeed;
		public float maxFootRotationAngle;
		public bool rotateSolver;
		public float pelvisSpeed;
		public float pelvisDamper;
		public float lowerPelvisWeight;
		public float liftPelvisWeight;
		public float rootSphereCastRadius;
		public global::RootMotion.FinalIK.Grounding.Quality quality;

		public enum Quality
		{
			Fastest = 0,
			Simple = 1,
			Best = 2,
		}
	}
}
