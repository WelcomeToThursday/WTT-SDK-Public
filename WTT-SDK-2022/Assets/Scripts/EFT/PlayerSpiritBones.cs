namespace EFT
{
	public class PlayerSpiritBones : global::UnityEngine.MonoBehaviour, global::EFT.MovingPlatforms.MovingPlatform.IPlatformTransportee
	{
		public global::System.Collections.Generic.List<global::PlayerBoneType> SimpleBones = new global::System.Collections.Generic.List<global::PlayerBoneType>();
		[global::UnityEngine.SerializeField]
		private global::EFT.PlayerSpiritBones.PoseType _currentPose;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _vaultingGridRoot;
		[global::UnityEngine.SerializeField]
		private bool _isAiming;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 aimingOffsetLocal;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Quaternion aimingRotationLocal;
		[global::UnityEngine.SerializeField]
		private global::EFT.PlayerSpiritBones.PoseSkeleton[] _posesConfig;

		public enum PoseType : byte
		{
			None = 0,
			Stand = 1,
			Crouch = 2,
			Prone = 3,
			TiltLeft = 4,
			TiltRight = 5,
			SideStepLeft = 6,
			SideStepRight = 7,
			ProneSideStepLeft = 8,
			ProneSideStepRight = 9,
			ProneTiltLeft = 10,
			ProneTiltRight = 11,
			CrouchTiltLeft = 12,
			CrouchTiltRight = 13,
			CrouchSideStepLeft = 14,
			CrouchSideStepRight = 15,
		}

		[global::System.Serializable]
		public struct PoseSkeleton
		{
			public global::EFT.PlayerSpiritBones.PoseType type;
			public global::EFT.PlayerSpiritBones.BonePosition[] bones;
		}

		[global::System.Serializable]
		public struct BonePosition
		{
			public global::PlayerBoneType type;
			public global::UnityEngine.Vector3 position;
		}
	}
}
