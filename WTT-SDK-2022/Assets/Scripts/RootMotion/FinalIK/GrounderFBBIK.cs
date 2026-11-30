namespace RootMotion.FinalIK
{
	[global::UnityEngine.HelpURLAttribute("https://www.youtube.com/watch?v=9MiZiaJorws&index=6&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6")]
	[global::UnityEngine.AddComponentMenu("Scripts/RootMotion.FinalIK/Grounder/Grounder Full Body Biped")]
	public class GrounderFBBIK : global::RootMotion.FinalIK.Grounder
	{
		[global::UnityEngine.TooltipAttribute("Reference to the FBBIK componet.")]
		public global::RootMotion.FinalIK.FullBodyBipedIK ik;
		[global::UnityEngine.TooltipAttribute("The amount of spine bending towards upward slopes.")]
		public float spineBend;
		[global::UnityEngine.TooltipAttribute("The interpolation speed of spine bending.")]
		public float spineSpeed;
		public global::RootMotion.FinalIK.GrounderFBBIK.SpineEffector[] spine;

		[global::System.Serializable]
		public class SpineEffector
		{
			[global::UnityEngine.TooltipAttribute("The type of the effector.")]
			public global::RootMotion.FinalIK.FullBodyBipedEffector effectorType;
			[global::UnityEngine.TooltipAttribute("The weight of horizontal bend offset towards the slope.")]
			public float horizontalWeight = 1f;
			[global::UnityEngine.TooltipAttribute("The vertical bend offset weight.")]
			public float verticalWeight;
		}
	}
}
