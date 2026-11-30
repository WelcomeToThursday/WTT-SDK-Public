using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x02001AC3 RID: 6851
	public sealed class HoodedDress : MonoBehaviour
	{
		public bool IsHooded { get; private set; }
		[SerializeField]
		private GameObject[] _hooded;

		[SerializeField]
		private GameObject[] _notHooded;
	}
}
