namespace EFT.SynchronizableObjects
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.MeshFilter))]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.MeshRenderer))]
	[global::UnityEngine.DisallowMultipleComponent]
	public class TripwireProceduralMesh : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.RangeAttribute(0.1f, 5f)]
		public float Width = 1f;
		[global::UnityEngine.RangeAttribute(1f, 5f)]
		public float SegmentLength = 1f;
	}
}
