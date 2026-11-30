using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000A17 RID: 2583
public class ParticleSystemAdapter : Emitter
{
	// Token: 0x04003EB5 RID: 16053
	public ParticleSystem ParticleSystemObject;

	// Token: 0x04003EB6 RID: 16054
	public RundomRange Lifetime;

	// Token: 0x04003EB7 RID: 16055
	public RundomRange Speed;

	// Token: 0x04003EB8 RID: 16056
	public RundomRange Size;

	// Token: 0x04003EB9 RID: 16057
	public bool RotationRandom;

	// Token: 0x04003EBA RID: 16058
	public float Rotation;

	// Token: 0x04003EBB RID: 16059
	public Color32 Color;
}
