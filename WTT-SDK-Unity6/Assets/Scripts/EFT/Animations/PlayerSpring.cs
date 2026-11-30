namespace EFT.Animations
{
	public class PlayerSpring : global::UnityEngine.MonoBehaviour
	{
		public global::EFT.Animations.Spring HandsPosition;
		public global::EFT.Animations.Spring HandsRotation;
		public global::EFT.Animations.Spring CameraRotation;
		public global::EFT.Animations.Spring CameraPosition;
		public global::BetterSpring SwaySpring;
		public global::UnityEngine.Transform TrackingTransform;
		public global::UnityEngine.Transform WeaponRootAnim;
		public global::UnityEngine.Transform CameraTransform;
		public global::UnityEngine.Transform WeaponRoot;
		public global::UnityEngine.Transform Weapon;
		public global::UnityEngine.Transform Fireport;
		public global::UnityEngine.Transform CameraAnimatedFP;
		public global::UnityEngine.Transform CameraAnimatedTP;
		public global::UnityEngine.Vector3 RotationCenter;
		public global::UnityEngine.Vector3 RotationCenterWoStock;
		public global::UnityEngine.Vector3 RecoilPivot;
		public global::UnityEngine.Vector3 MountingRotationCenter;
		public global::UnityEngine.Vector3 MountingRotationCenterBipods;
		public global::UnityEngine.Vector3 CameraOffset;
		public global::UnityEngine.Transform RootJoint;
	}
}
