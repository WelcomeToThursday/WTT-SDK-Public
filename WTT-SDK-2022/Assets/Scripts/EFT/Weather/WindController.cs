using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.SpeedTree;
using UnityEngine;

namespace EFT.Weather
{
	public class WindController : MonoBehaviour, global::EFT.Weather.IWindController
	{

		public ComputeShader _windShader;

		public WiresController Wires;

		public float RainWindMultiplier = 1f;

		public float CloudWindMultiplier = 1f;

		public float BilboardTreesWindMultiplier = 0.4f;

		[SerializeField]
		private Vector2 defaultWindVector = new Vector2(0.05f, 0.1f);

		

	}
}
