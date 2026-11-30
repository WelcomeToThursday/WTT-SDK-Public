namespace RootMotion.FinalIK
{
	public class GrounderFBBIK : global::RootMotion.FinalIK.Grounder
	{
		public global::RootMotion.FinalIK.FullBodyBipedIK ik;
		public float spineBend;
		public float spineSpeed;
		public global::RootMotion.FinalIK.GrounderFBBIK.SpineEffector[] spine;

		[global::System.Serializable]
		public class SpineEffector
		{
			public global::RootMotion.FinalIK.FullBodyBipedEffector effectorType;
			public float horizontalWeight;
			public float verticalWeight;
		}
	}
}
