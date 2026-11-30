namespace RootMotion.FinalIK
{
	public class HitReaction : global::RootMotion.FinalIK.OffsetModifier
	{
		public global::System.Collections.Generic.List<global::RootMotion.FinalIK.HitReaction.HitPoint> Recoil = new global::System.Collections.Generic.List<global::RootMotion.FinalIK.HitReaction.HitPoint>();
		[global::UnityEngine.SerializeField]
		private global::RootMotion.FinalIK.HitReaction.HitPointEffector[] effectorHitPointsRecoil;
		[global::UnityEngine.SerializeField]
		private global::RootMotion.FinalIK.HitReaction.HitPointBone[] boneHitPointsRecoil;
		[global::UnityEngine.TooltipAttribute("Hit points for the FBBIK effectors")]
		public global::RootMotion.FinalIK.HitReaction.HitPointEffector[] effectorHitPoints;
		[global::UnityEngine.TooltipAttribute(" Hit points for bones without an effector, such as the head")]
		public global::RootMotion.FinalIK.HitReaction.HitPointBone[] boneHitPoints;

		[global::System.Serializable]
		public abstract class HitPoint
		{
			[global::UnityEngine.TooltipAttribute("Just for visual clarity, not used at all")]
			public string name;
			[global::UnityEngine.TooltipAttribute("Linking this hit point to a collider")]
			public global::UnityEngine.Collider collider;
			public global::EBodyPartColliderType[] colliderTypes;
			public global::EBodyPart[] bodyParts;
			[global::UnityEngine.TooltipAttribute("Only used if this hit point gets hit when already processing another hit")]
			[global::UnityEngine.SerializeField]
			private float crossFadeTime = 0.1f;
		}

		[global::System.Serializable]
		public class HitPointEffector : global::RootMotion.FinalIK.HitReaction.HitPoint
		{
			[global::UnityEngine.TooltipAttribute("Offset magnitude in the direction of the hit force")]
			public global::UnityEngine.AnimationCurve offsetInForceDirection;
			[global::UnityEngine.TooltipAttribute("Offset magnitude in the direction of character.up")]
			public global::UnityEngine.AnimationCurve offsetInUpDirection;
			[global::UnityEngine.TooltipAttribute("Linking this offset to the FBBIK effectors")]
			public global::RootMotion.FinalIK.HitReaction.HitPointEffector.EffectorLink[] effectorLinks;

			[global::System.Serializable]
			public class EffectorLink
			{
				[global::UnityEngine.TooltipAttribute("The FBBIK effector type")]
				public global::RootMotion.FinalIK.FullBodyBipedEffector effector;
				[global::UnityEngine.TooltipAttribute("The weight of this effector (could also be negative)")]
				public float weight;
			}
		}

		[global::System.Serializable]
		public class HitPointBone : global::RootMotion.FinalIK.HitReaction.HitPoint
		{
			[global::UnityEngine.TooltipAttribute("The angle to rotate the bone around it's rigidbody's world center of mass")]
			public global::UnityEngine.AnimationCurve aroundCenterOfMass;
			[global::UnityEngine.TooltipAttribute("Linking this hit point to bone(s)")]
			public global::RootMotion.FinalIK.HitReaction.HitPointBone.BoneLink[] boneLinks;

			[global::System.Serializable]
			public class BoneLink
			{
				[global::UnityEngine.TooltipAttribute("Reference to the bone that this hit point rotates")]
				public global::UnityEngine.Transform bone;
				[global::UnityEngine.TooltipAttribute("Weight of rotating the bone")]
				[global::UnityEngine.RangeAttribute(0f, 1f)]
				public float weight;
			}
		}
	}
}
