namespace RootMotion.FinalIK
{
	[global::System.Serializable]
	public class IKSolverLimb : global::RootMotion.FinalIK.IKSolverTrigonometric
	{
		public global::UnityEngine.AvatarIKGoal goal;
		public global::RootMotion.FinalIK.IKSolverLimb.BendModifier bendModifier;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float maintainRotationWeight;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float bendModifierWeight;
		public global::UnityEngine.Transform bendGoal;

		public enum BendModifier
		{
			Animation = 0,
			Target = 1,
			Parent = 2,
			Arm = 3,
			Goal = 4,
			Custom = 5,
		}
	}
}
