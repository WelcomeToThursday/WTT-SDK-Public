using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using UnityEngine;

namespace EFT.Interactive
{

	public sealed class WindowBreakerManager : MonoBehaviour
	{

		private const int int_0 = 5000;

		[CompilerGenerated]
		private static WindowBreakerManager windowBreakerManager_0;

		[SerializeField]
		private BrokenWindowPieceTemplate _stuckPiecePrefab;



		public static WindowBreakerManager Instance
		{
			[CompilerGenerated]
			get
			{
				return windowBreakerManager_0;
			}
			[CompilerGenerated]
			private set
			{
				windowBreakerManager_0 = value;
			}
		}

		

		

	}
}
