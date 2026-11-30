using System;
using UnityEngine;

namespace EFT.Weather
{
	// Token: 0x02001634 RID: 5684
	[Serializable]
	public class WeatherDebug
	{
		// Token: 0x04007DFF RID: 32255
		[SerializeField]
		private bool isEnabled;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Fog")]
		[global::UnityEngine.RangeAttribute(0f, 0.005f)]
		[global::UnityEngine.SerializeField]
		private float _fog;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("CloudDensity")]
		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _cloudDensity;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Rain")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _rain;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("LightningThunderProbability")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _lightningThunderProbability;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("WindMagnitude")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _windMagnitude;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("WindDirection")]
		[global::UnityEngine.SerializeField]
		private global::EFT.Weather.EWindDirection _windDirection = global::EFT.Weather.EWindDirection.North;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Date")]
		[global::UnityEngine.SerializeField]
		private global::TOD_CycleParameters _date;

		// Token: 0x04007E00 RID: 32256
		public bool IsDynamicSunWeatherDebug;

		// Token: 0x04007E03 RID: 32259
		public Vector2 TopWindDirection;

		// Token: 0x04007E05 RID: 32261
		[global::System.NonSerialized]
		[Range(0f, 1f)]
		public float Fog;

		// Token: 0x04007E06 RID: 32262
		[global::System.NonSerialized]
		[Range(0f, 1f)]
		public float Rain;

		// Token: 0x04007E07 RID: 32263
		[global::System.NonSerialized]
		[Range(0f, 1f)]
		public float LightningThunderProbability;

		// Token: 0x04007E08 RID: 32264
		[Range(-50f, 50f)]
		public float Temperature;

		public bool DebugMieMultiplier;
		[global::UnityEngine.RangeAttribute(0f, 10f)]
		public float MieMultiplier = -1f;
		public bool MBOITFog;
		public bool DebugMBOITFog;
		public global::UnityEngine.Color MBOITScatterColorMultiplier = global::UnityEngine.Color.white;
		public float MBOITScatterDensityMultiplier = 2.15f;
		public float MBOITScatterDensityPower = 3.19f;
		public float ScatterDensityBias = 0.56f;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float ScatterGreyscale = 1f;
		[global::UnityEngine.RangeAttribute(0.0001f, 0.5f)]
		public float MBOITScatterSlicesFar = 0.006f;
		public float MBOITScatterSlicesDistributionExp = 1.27f;
		public float MBOITFogSoftScale = 1627f;
		public float MBOITFogSoftPower = 1f;

		// Token: 0x04007E0A RID: 32266
		private static WeatherDebug cachedWeather;

	}
}
