namespace EFT
{
	public class TacticalRangeFinderController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::EFT.TacticalRangeFinderController.DistanceOutputFormat _distanceOutputFormat;
		[global::UnityEngine.SerializeField]
		private string _noDistanceText;
		[global::UnityEngine.SerializeField]
		private float _delayInSecsBetweenCasts;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Canvas _canvas;
		[global::UnityEngine.SerializeField]
		private global::TMPro.TMP_Text _textOnDisplay;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _boneToCastRay;
		[global::UnityEngine.SerializeField]
		private float _rayStartOffset;
		[global::UnityEngine.SerializeField]
		private float _maxCastDistance;
		[global::UnityEngine.SerializeField]
		private float _cullDistance;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.LayerMask _mask;

		public enum DistanceOutputFormat
		{
			FourDigits = 0,
			ThreeDigitsAndDot = 1,
		}
	}
}
