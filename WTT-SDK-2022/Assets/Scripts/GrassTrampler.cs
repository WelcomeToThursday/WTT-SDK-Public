using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020009AD RID: 2477
public class GrassTrampler : MonoBehaviour
{
	// Token: 0x04003B6D RID: 15213
	[SerializeField]
	private AnimationCurve _angleCurve;

	// Token: 0x04003B6E RID: 15214
	[SerializeField]
	public float TransitionTimeBetweenStates;

	// Token: 0x04003B6F RID: 15215
	[SerializeField]
	public GrassValues StandGrassValues;

	// Token: 0x04003B70 RID: 15216
	[SerializeField]
	public GrassValues DuckGrassValues;

	// Token: 0x04003B71 RID: 15217
	[SerializeField]
	public GrassValues ProneGrassValues;
}
