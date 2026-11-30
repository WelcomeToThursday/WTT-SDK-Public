using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000A5E RID: 2654
public class TracersLight : MonoBehaviour
{
	// Token: 0x040040F0 RID: 16624
	[ColorUsage(true, true, 0f, 8f, 0.125f, 3f)]
	public Color Color;

	// Token: 0x040040F1 RID: 16625
	[SerializeField]
	private float _maxFlyingTime = 7f;

	// Token: 0x040040F2 RID: 16626
	[SerializeField]
	private AnimationCurve _sizeTimeCurve;

	// Token: 0x040040F3 RID: 16627
	[SerializeField]
	private AnimationCurve _colorAlphaCurve;

	// Token: 0x040040F4 RID: 16628
	[SerializeField]
	private float _grenadeFlyingMaxTime = 0.25f;

	// Token: 0x040040F5 RID: 16629
	[SerializeField]
	private float _grenadeSizeCoef = 0.15f;

	// Token: 0x040040F6 RID: 16630
	[SerializeField]
	private MeshFilter _tracersMF;

	// Token: 0x040040F7 RID: 16631
	[SerializeField]
	private float _speedModifier = 0.005f;

	// Token: 0x040040F8 RID: 16632
	[SerializeField]
	private float _grenadeSpeedModifier = 0.02f;

	// Token: 0x040040FB RID: 16635
	private bool bool_0;

	// Token: 0x040040FC RID: 16636
	private bool bool_1;

	// Token: 0x040040FD RID: 16637
	private static readonly float float_0;

}
