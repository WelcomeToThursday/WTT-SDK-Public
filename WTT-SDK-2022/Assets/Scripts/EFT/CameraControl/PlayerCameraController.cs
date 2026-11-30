using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.CameraControl
{
	// Token: 0x02001AF6 RID: 6902
	public class PlayerCameraController : MonoBehaviour
	{
		// Token: 0x040094D1 RID: 38097
		[SerializeField]
		private EUpdateQueue _playerUpdateQueue;

		public bool ExternalControl;
	}
}
