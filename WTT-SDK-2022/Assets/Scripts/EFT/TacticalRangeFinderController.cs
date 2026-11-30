namespace EFT
{
	public class TacticalRangeFinderController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::EFT.TacticalRangeFinderController.DistanceOutputFormat _distanceOutputFormat;
		[global::UnityEngine.SerializeField]
		private string _noDistanceText = "----";
		[global::UnityEngine.SerializeField]
		private float _delayInSecsBetweenCasts = 0.5f;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Canvas _canvas;
		[global::UnityEngine.SerializeField]
		private global::TMPro.TMP_Text _textOnDisplay;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _boneToCastRay;
		[global::UnityEngine.SerializeField]
		private float _rayStartOffset = 0.1f;
		[global::UnityEngine.SerializeField]
		private float _maxCastDistance = 2500f;
		[global::UnityEngine.SerializeField]
		private float _cullDistance = 1f;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.LayerMask _mask;

		private enum DistanceOutputFormat
		{
			FourDigits = 0,
			ThreeDigitsAndDot = 1,
		}
	}
}
