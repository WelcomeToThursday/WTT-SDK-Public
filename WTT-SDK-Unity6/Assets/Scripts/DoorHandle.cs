using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000577 RID: 1399
[ExecuteInEditMode]
public class DoorHandle : MonoBehaviour
{
	// Token: 0x0600245F RID: 9311 RVA: 0x000AB958 File Offset: 0x000A9B58
	[ContextMenu("Open Position")]
	public void OpenPos()
	{
		base.transform.localRotation = Quaternion.Slerp(this.DefaultRotation, this.OpenRotation, 1f);
		if (this.pos)
		{
			base.transform.localPosition = Vector3.Lerp(this.DefaultPosition, this.OpenPosition, 1f);
		}
	}

	// Token: 0x06002460 RID: 9312 RVA: 0x000AB9B0 File Offset: 0x000A9BB0
	[ContextMenu("Default Position")]
	public void DefPos()
	{
		base.transform.localRotation = Quaternion.Slerp(this.OpenRotation, this.DefaultRotation, 1f);
		if (this.pos)
		{
			base.transform.localPosition = Vector3.Lerp(this.OpenPosition, this.DefaultPosition, 1f);
		}
	}

	// Token: 0x06002461 RID: 9313 RVA: 0x000ABA07 File Offset: 0x000A9C07
	public void Awake()
	{
		if (this.pos)
		{
			base.transform.localPosition = this.DefaultPosition;
			base.transform.localRotation = this.DefaultRotation;
		}
	}

	// Token: 0x04001FF9 RID: 8185
	private const int int_0 = 14;

	// Token: 0x04001FFA RID: 8186
	public Quaternion OpenRotation;

	// Token: 0x04001FFB RID: 8187
	public Quaternion DefaultRotation;

	// Token: 0x04001FFC RID: 8188
	public AnimationCurve OpenAnimation;

	// Token: 0x04001FFD RID: 8189
	public AnimationCurve LockedAnimation;

	// Token: 0x04001FFE RID: 8190
	public bool pos;

	// Token: 0x04001FFF RID: 8191
	public Vector3 OpenPosition;

	// Token: 0x04002000 RID: 8192
	public Vector3 DefaultPosition;

	// Token: 0x04002001 RID: 8193
	public AudioClip[] DownSound;

	// Token: 0x04002002 RID: 8194
	public AudioClip[] UpSound;

	// Token: 0x04002003 RID: 8195
	private float float_0;
}