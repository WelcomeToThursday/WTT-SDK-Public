namespace EFT
{
	public class TripwireVisualPlacer : global::UnityEngine.MonoBehaviour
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
		private global::UnityEngine.Color _validPlaceColor;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color _invalidPlaceColor;
	}
}
