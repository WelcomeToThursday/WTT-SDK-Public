using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using UnityEngine;

namespace EFT.Interactive
{

	[global::ScriptOrder(22000)]
	public sealed class WindowBreakerManager : MonoBehaviour
	{
		public interface IBreakable
		{
		}

		[SerializeField]
		private BrokenWindowPieceTemplate _stuckPiecePrefab;



		public static WindowBreakerManager Instance { get; private set; }

		

		

	}
}
