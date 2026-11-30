namespace RenderStackStructure.FlaresStructure
{
	[global::System.Serializable]
	public class Flare
	{
		[global::UnityEngine.TooltipAttribute("Размер выбранной флары - ширина и высота")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Scale")]
		[global::UnityEngine.MinAttribute(0.01f)]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _scale;
		[global::UnityEngine.TooltipAttribute("Прозрачность выбранной флары")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Alpha")]
		[global::UnityEngine.RangeAttribute(0.01f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _alpha;
		[global::UnityEngine.TooltipAttribute("Цвет выбранной флары")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Color")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color _color;
		[global::UnityEngine.TooltipAttribute("Тип выбранной флары. В зависимости от типа, флары могут иметь специфическую логику отображения или материал. Общие настройки каждого типа можно найти в FlareSceneSettings внутри скриптовой сцены. Более опдробно о типах флар можно узнать из документации")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Type")]
		[global::UnityEngine.SerializeField]
		private global::RenderStackStructure.FlaresStructure.FlareType _flareType;
		[global::UnityEngine.TooltipAttribute("Расстояние, которое определяет размер и прозрачность флары. Когда расстояние от камеры до флары больше или равно End, ее размер(Scale) будет умножен на MaxScale. Когда расстояние от камеры до флары меньше или равно Start, ее размер(Scale) будет умножен на MinScale. Промежуточные значения будут линейно интерполированные между этими граничными значениями. Аналогично будет вычислена прозрачность.")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("MinDist")]
		[global::UnityEngine.SerializeField]
		private float _minDist;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("MaxDist")]
		[global::UnityEngine.SerializeField]
		private float _maxDist;
		[global::UnityEngine.TooltipAttribute("Диапазон изменения размера флары в зависимости от знвчения DistanceRange")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("MinScale")]
		[global::UnityEngine.SerializeField]
		private float _minScale;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("MaxScale")]
		[global::UnityEngine.SerializeField]
		private float _maxScale;
		[global::UnityEngine.TooltipAttribute("Диапазон изменения прозрачности флары в зависимости от знвчения DistanceRange")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("MinAlpha")]
		[global::UnityEngine.SerializeField]
		private float _minAlpha;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("MaxAlpha")]
		[global::UnityEngine.SerializeField]
		private float _maxAlpha;
		[global::UnityEngine.TooltipAttribute("Текстура флары. Все текстуры собранны в атлас. Значения атласа можно найти в FlareSceneSettings")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("TextureId")]
		[global::UnityEngine.SerializeField]
		private int _texId;
	}
}
