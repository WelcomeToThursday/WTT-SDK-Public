namespace RootMotion.FinalIK
{
	public abstract class OffsetModifier : global::UnityEngine.MonoBehaviour
	{
		public float weight;
		[global::UnityEngine.SerializeField]
		private global::RootMotion.FinalIK.FullBodyBipedIK ik;
	}
}
