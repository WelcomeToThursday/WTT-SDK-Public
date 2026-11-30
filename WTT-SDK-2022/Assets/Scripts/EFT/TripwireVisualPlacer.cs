namespace EFT
{
	public sealed class TripwireVisualPlacer : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _firstTripwire;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _secondTripwire;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _firstTripwirePivot;
		[global::UnityEngine.SerializeField]
		private global::PreviewMaterialSetter _firstMaterialSetter;
		[global::UnityEngine.SerializeField]
		private global::EFT.SynchronizableObjects.TripwireProceduralMesh _line;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color _validPlaceColor = new global::UnityEngine.Color(0f, 1f, 0f, 0.5f);
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color _invalidPlaceColor = new global::UnityEngine.Color(1f, 0f, 0f, 0.5f);
	}
}
