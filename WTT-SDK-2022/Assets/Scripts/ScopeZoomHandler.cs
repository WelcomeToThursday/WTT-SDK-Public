using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Bsg.GameSettings;
using EFT.CameraControl;
using EFT.InputSystem;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000A5A RID: 2650
public class ScopeZoomHandler : MonoBehaviour
{
	public Transform ScopeSwitcher;
	public Transform StartPivot;
	public Transform EndPivot;
	[Space]
	public bool InverseRotation;
}