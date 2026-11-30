namespace RootMotion.FinalIK
{
	[global::System.Serializable]
	public class Grounding
	{
		[global::UnityEngine.TooltipAttribute("Layers to ground the character to. Make sure to exclude the layer of the character controller.")]
		public global::UnityEngine.LayerMask layers;
		[global::UnityEngine.TooltipAttribute("Max step height. Maximum vertical distance of Grounding from the root of the character.")]
		public float maxStep = 0.5f;
		[global::UnityEngine.TooltipAttribute("The height offset of the root.")]
		public float heightOffset;
		[global::UnityEngine.TooltipAttribute("The speed of moving the feet up/down.")]
		public float footSpeed = 2.5f;
		[global::UnityEngine.TooltipAttribute("CapsuleCast radius. Should match approximately with the size of the feet.")]
		public float footRadius = 0.15f;
		[global::UnityEngine.TooltipAttribute("Amount of velocity based prediction of the foot positions.")]
		public float prediction = 0.05f;
		[global::UnityEngine.TooltipAttribute("Weight of rotating the feet to the ground normal offset.")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float footRotationWeight = 1f;
		[global::UnityEngine.TooltipAttribute("Speed of slerping the feet to their grounded rotations.")]
		public float footRotationSpeed = 7f;
		[global::UnityEngine.TooltipAttribute("Max Foot Rotation Angle. Max angular offset from the foot's rotation.")]
		[global::UnityEngine.RangeAttribute(0f, 90f)]
		public float maxFootRotationAngle = 45f;
		[global::UnityEngine.TooltipAttribute("If true, solver will rotate with the character root so the character can be grounded for example to spherical planets. For performance reasons leave this off unless needed.")]
		public bool rotateSolver;
		[global::UnityEngine.TooltipAttribute("The speed of moving the character up/down.")]
		public float pelvisSpeed = 5f;
		[global::UnityEngine.TooltipAttribute("Used for smoothing out vertical pelvis movement (range 0 - 1).")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float pelvisDamper;
		[global::UnityEngine.TooltipAttribute("The weight of lowering the pelvis to the lowest foot.")]
		public float lowerPelvisWeight = 1f;
		[global::UnityEngine.TooltipAttribute("The weight of lifting the pelvis to the highest foot. This is useful when you don't want the feet to go too high relative to the body when crouching.")]
		public float liftPelvisWeight;
		[global::UnityEngine.TooltipAttribute("The radius of the spherecast from the root that determines whether the character root is grounded.")]
		public float rootSphereCastRadius = 0.1f;
		[global::UnityEngine.TooltipAttribute("The raycasting quality. Fastest is a single raycast per foot, Simple is three raycasts, Best is one raycast and a capsule cast per foot.")]
		public global::RootMotion.FinalIK.Grounding.Quality quality = global::RootMotion.FinalIK.Grounding.Quality.Best;

		public enum Quality
		{
			Fastest = 0,
			Simple = 1,
			Best = 2,
		}
	}
}
