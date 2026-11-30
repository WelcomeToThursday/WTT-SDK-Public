using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000A5D RID: 2653
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class Tracers : MonoBehaviour
{
	// Token: 0x040040E4 RID: 16612
	public float MaxDistance = 20f;

	// Token: 0x040040E5 RID: 16613
	public float Probobility = 1f;

	// Token: 0x040040E6 RID: 16614
	public int Count = 250;
}
