namespace RootMotion.FinalIK
{
	public class HitReaction : global::RootMotion.FinalIK.OffsetModifier
	{
		public global::System.Collections.Generic.List<global::RootMotion.FinalIK.HitReaction.HitPoint> Recoil;
		[global::UnityEngine.SerializeField]
		private global::RootMotion.FinalIK.HitReaction.HitPointEffector[] effectorHitPointsRecoil;
		[global::UnityEngine.SerializeField]
		private global::RootMotion.FinalIK.HitReaction.HitPointBone[] boneHitPointsRecoil;
		public global::RootMotion.FinalIK.HitReaction.HitPointEffector[] effectorHitPoints;
		public global::RootMotion.FinalIK.HitReaction.HitPointBone[] boneHitPoints;

		[global::System.Serializable]
		public abstract class HitPoint
		{
			public string name;
			public global::UnityEngine.Collider collider;
			public global::EBodyPartColliderType[] colliderTypes;
			public global::EBodyPart[] bodyParts;
			[global::UnityEngine.SerializeField]
			private float crossFadeTime;
		}

		[global::System.Serializable]
		public class HitPointEffector : global::RootMotion.FinalIK.HitReaction.HitPoint
		{
			public global::UnityEngine.AnimationCurve offsetInForceDirection;
			public global::UnityEngine.AnimationCurve offsetInUpDirection;
			public global::RootMotion.FinalIK.HitReaction.HitPointEffector.EffectorLink[] effectorLinks;

			[global::System.Serializable]
			public class EffectorLink
			{
				public global::RootMotion.FinalIK.FullBodyBipedEffector effector;
				public float weight;
			}
		}

		[global::System.Serializable]
		public class HitPointBone : global::RootMotion.FinalIK.HitReaction.HitPoint
		{
			public global::UnityEngine.AnimationCurve aroundCenterOfMass;
			public global::RootMotion.FinalIK.HitReaction.HitPointBone.BoneLink[] boneLinks;

			[global::System.Serializable]
			public class BoneLink
			{
				public global::UnityEngine.Transform bone;
				public float weight;
			}
		}
	}
}
