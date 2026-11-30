using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.Weather
{
	public class WeatherController : object
	{
		public static WeatherController Instance;

		[global::System.NonSerialized]
		public WindController WindController;

		[global::System.NonSerialized]
		public RainController RainController;

		[CompilerGenerated]
		private float float_0;

		[global::System.NonSerialized]
		public WeatherDebug WeatherDebug;



	

		private TOD_Scattering tod_Scattering_0;


		private static readonly int int_0 = Shader.PropertyToID("_CubemapNightMultiplier");

		private static readonly int int_1 = Shader.PropertyToID("_CubemapDayMultiplier");

		private static readonly int int_2 = Shader.PropertyToID("_TopHorizontSkyColor");

		private static readonly int int_3 = Shader.PropertyToID("_ForceIndoor");

		private static readonly int int_4 = Shader.PropertyToID("_MinAmbientColor");

		public float SunHeight
		{
			[CompilerGenerated]
			get
			{
				return float_0;
			}
			[CompilerGenerated]
			set
			{
				float_0 = value;
			}
		}




		
	}
}
