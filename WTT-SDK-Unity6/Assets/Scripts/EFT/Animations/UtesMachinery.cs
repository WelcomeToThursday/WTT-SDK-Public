using EFT.Animations;
using System;
using UnityEngine;
namespace EFT.Animations
{
	public class UtesMachinery : global::EFT.Animations.WeaponMachinery
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _hingeJoint1;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _hingeJoint2;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _hingeJoint2DirectionTransform;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _weaponJoint;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _verticalJoint;
		public override void SetTransforms(TransformLinks hierarchy) { }
		public override void UpdateJoints() { }
		public override void OnRotation() { }
	}
}
