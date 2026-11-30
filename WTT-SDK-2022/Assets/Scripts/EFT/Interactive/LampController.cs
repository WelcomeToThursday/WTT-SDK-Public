using UnityEngine;
using MultiFlare;

namespace EFT.Interactive
{
	public sealed class LampController : Turnable
	{
		// Token: 0x0400ACC4 RID: 44228
		private const float float_0 = 30f;

		// Token: 0x0400ACC8 RID: 44232
		[global::UnityEngine.HeaderAttribute("Lists")]
		[global::UnityEngine.TooltipAttribute("Перечень источников освещения, имеющих Light-компонент")]
		[Space(32f)]
		public Light[] Lights = new Light[0];

		// Token: 0x0400ACC9 RID: 44233
		[global::UnityEngine.TooltipAttribute("Перечень источников освещения, имеющих Light Area компонент. Внутри строчки аналогичны Lights")]
		public global::RenderStackStructure.Features.CustomLights.BaseLight[] AreaAndTubeLights;

		// Token: 0x0400ACCA RID: 44234
		[global::UnityEngine.TooltipAttribute("Не используется")]
		public AdvancedLight[] CustomLights = new AdvancedLight[0];
		// Token: 0x0400ACCB RID: 44235
		[global::UnityEngine.TooltipAttribute("Перечень источников освещения, имеющих Multi Flare Light компонент. Внутри строчки аналогичны Lights")]
		[SerializeField]
		private global::RenderStackStructure.FlaresStructure.FlareLight[] MultiFlareLights;

		[global::UnityEngine.TooltipAttribute("Ссылки на гейм-объекты, в которых указаны материалы с новыми шейдерами")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_materialEmissions")]
		public global::EFT.Interactive.MaterialEmission[] _materialsWithEmission;

		[global::UnityEngine.TooltipAttribute("Ссылки на гейм-объекты, в которых указаны материалы с новыми шейдерами (устаревший вариант)")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Materials")]
		public global::EFT.Interactive.MaterialColor[] _legacyMaterialsWithEmission;

		// Token: 0x0400ACCE RID: 44238
		[global::UnityEngine.TooltipAttribute("Список гейм-объектов с геометрией включенного состояния источника овещения")]
		[SerializeField]
		private GameObject[] OnObjects;

		// Token: 0x0400ACCF RID: 44239
		[global::UnityEngine.TooltipAttribute("Всегда повторяет объекты On Objects, должен быть заполнен у компонентов с активированным Working interval")]
		[SerializeField]
		private GameObject[] OffObjects;

		// Token: 0x0400ACD0 RID: 44240
		[global::UnityEngine.TooltipAttribute("Список гейм-объектов с геометрией разбитого состояния источника овещения")]
		[SerializeField]
		private GameObject[] DestroyedObjects;

		// Token: 0x0400ACCD RID: 44237
		[global::System.NonSerialized]
		private MaterialColor[] Materials;

		// Token: 0x0400ACD1 RID: 44241
		[global::UnityEngine.HeaderAttribute("Working Interval (hours)")]
		[global::UnityEngine.TooltipAttribute("Если установлено - источник будет работать ночью и выключаться днем")]
		public bool isTimeOfDayDependant;
		// Token: 0x0400ACD2 RID: 44242
		[global::UnityEngine.TooltipAttribute("Если установлено - источник будет работать в указанном временном диапазоне")]
		public bool isCertainInterval;

		[global::UnityEngine.TooltipAttribute("Показывает время работы с 0 до 12 часов в игровом времени. Числа показывают диапазон часов, когда состояние источника будет On")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("MinMaxAmount1")]
		public global::UnityEngine.Vector2Int Am;

		[global::UnityEngine.TooltipAttribute("Аналогично Min Max Amount 1 для времени работы с 12 до 24 часов в игровом времени")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("MinMaxAmount2")]
		public global::UnityEngine.Vector2Int Pm = new global::UnityEngine.Vector2Int(22, 0);

		// Token: 0x0400ACC7 RID: 44231
		[global::UnityEngine.HeaderAttribute("Audio")]
		[global::UnityEngine.TooltipAttribute("Ссылка на компонент звука (добавляется в гейм-объект после Lamp Controller)")]
		[SerializeField]
		private AudioSource AudioSource;

		// Token: 0x0400ACD5 RID: 44245
		[global::UnityEngine.TooltipAttribute("Резкость появления звука источника.")]
		[Header("Audio")]
		public int Rolloff = 60;

		// Token: 0x0400ACD6 RID: 44246
		[global::UnityEngine.TooltipAttribute("Одиночный звук выключения лампы, при переходе в стейт Off")]
		[SerializeField]
		private AudioClip TurnOffClip;

		// Token: 0x0400ACD7 RID: 44247
		[global::UnityEngine.TooltipAttribute("Одиночный звук включения лампы при переходе в стейт On")]
		[SerializeField]
		private AudioClip TurnedOnClipStart;

		// Token: 0x0400ACD8 RID: 44248
		[global::UnityEngine.TooltipAttribute("Зацикленный звук работы лампы, включается при переходе в стейт On")]
		[SerializeField]
		private AudioClip TurnedOnClipLoop;

		// Token: 0x0400ACD9 RID: 44249
		[global::UnityEngine.TooltipAttribute("Зацикленный звук работы лампы. Работает в состоянии ConstantFlickering")]
		[SerializeField]
		private AudioClip FlickeringClipLoop;

		// Token: 0x0400ACDA RID: 44250
		[global::UnityEngine.TooltipAttribute("Диапазон случайных значений тональности, при каждом воспроизведении, стандартное значение - 0.05, максимальное - 0.3")]
		[SerializeField]
		private float PitchRandom;

		// Token: 0x0400ACE7 RID: 44263
		[global::UnityEngine.TooltipAttribute("Случайный звук из списка, проигрываемый во включенном состоянии")]
		[Header("Flick Audio")]
		[Space(32f)]
		[SerializeField]
		private AudioClip[] TurnOnClips;

		// Token: 0x0400ACE8 RID: 44264
		[global::UnityEngine.TooltipAttribute("Порог максимальной интенсивности лампы, при которой будут воспроизводиться звуки щелчков")]
		[SerializeField]
		private float FlickHighTreshold = 0.8f;

		// Token: 0x0400ACE9 RID: 44265
		[global::UnityEngine.TooltipAttribute("Порог минимальной интенсивности лампы, при которой будут воспроизводиться звуки щелчков")]
		[SerializeField]
		private float FlickLowTreshold = 0.35f;

		// Token: 0x0400ACEA RID: 44266
		[global::UnityEngine.TooltipAttribute("Диапазон громкости от минимальной до максимальной, по X выставляется мин. значение, по Y - макс")]
		[SerializeField]
		private Vector2 FlickVolume = new Vector2(0.3f, 0.7f);

		// Token: 0x0400ACC5 RID: 44229
		[global::UnityEngine.HeaderAttribute("Blinking")]
		[SerializeField]
		private AnimationCurve _animationCurve;

		// Token: 0x0400ACC6 RID: 44230
		[SerializeField]
		private bool _useCurve = true;

		// Token: 0x0400ACE3 RID: 44259
		[Space(32f)]
		public float FlickeringFreq;

		// Token: 0x0400ACDB RID: 44251
		[Space(32f)]
		[SerializeField]
		private Vector2 TurnedOnLengthMinMax;

		// Token: 0x0400ACDC RID: 44252
		[SerializeField]
		private Vector2 TurnedOffLengthMinMax;

		// Token: 0x0400ACDD RID: 44253
		[SerializeField]
		private float FadeInPower;

		// Token: 0x0400ACDE RID: 44254
		[SerializeField]
		private float FadeOutPower;

		// Token: 0x0400ACE4 RID: 44260
		[SerializeField]
		private float TurningOnFlickering;

		// Token: 0x0400ACE5 RID: 44261
		[SerializeField]
		private float TurningOffFlickering;

		// Token: 0x0400ACE6 RID: 44262
		[SerializeField]
		private float TurnedOnFlickering;

		// Token: 0x0400ACEB RID: 44267
		[global::UnityEngine.HeaderAttribute("Damage")]
		[global::UnityEngine.TooltipAttribute("Поле с названием эффекта искр")]
		[SerializeField]
		private string SparksEffect = "Glass";

		// Token: 0x0400ACEC RID: 44268
		[global::UnityEngine.TooltipAttribute("Интервал в котором будут проигрываться эффекты искр. Случайное число")]
		[SerializeField]
		private Vector2 SparksFreq = new Vector2(2f, 3f);

		// Token: 0x0400ACED RID: 44269
		[global::UnityEngine.TooltipAttribute("Поле с названием эффекта разрушения источника")]
		[SerializeField]
		private string DestroyEffect = "Lamp";

		// Token: 0x0400ACEE RID: 44270
		[global::UnityEngine.TooltipAttribute("Оставить по умолчанию")]
		[SerializeField]
		private float IntactTime;

		// Token: 0x0400ACF0 RID: 44272
		[global::UnityEngine.TooltipAttribute("Ссылка на гейм-объект, от позиции которого будет проигрываться эффект искр")]
		[SerializeField]
		private Transform SparksEmmiterTransform;

		// Token: 0x0400ACF1 RID: 44273
		[global::UnityEngine.TooltipAttribute("Ссылка на гейм-объект, от позиции которого будет проигрываться эффект разрушения")]
		[SerializeField]
		private Transform DestroyEffectPivot;

		// Token: 0x0400ACF2 RID: 44274
		[global::UnityEngine.TooltipAttribute("Направление распространения эффектов (на сцене выглядит, как белая стрелка)")]
		[SerializeField]
		private Vector3 EffectDirection;
	}
}