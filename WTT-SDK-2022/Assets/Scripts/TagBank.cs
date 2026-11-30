using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TagBank : ScriptableObject
{

	// Token: 0x060033AC RID: 13228 RVA: 0x000E66E8 File Offset: 0x000E48E8
	public void OnValidate()
	{
		this.Clips = this.SpreadGroups.SelectMany(g => g.Clips).ToArray<TaggedClip>();
		for (int i = 0; i < this.Clips.Length; i++)
		{
			this.Clips[i].NetId = i;
			if (this.Clips[i].Clip != null)
			{
				this.Clips[i].Length = this.Clips[i].Clip.length;
			}
		}
	}

	// Token: 0x060033AD RID: 13229 RVA: 0x000E6780 File Offset: 0x000E4980
	public static bool Compare(int mask1, int @event)
	{
		int num = 0;
		for (int i = 0; i < TagBank.Sizes.Length; i++)
		{
			int num2 = TagBank.Sizes[i];
			if (i > 0)
			{
				num += TagBank.Sizes[i - 1];
			}
			int bits = TagBank.GetBits(mask1, num, num2);
			int bits2 = TagBank.GetBits(@event, num, num2);
			if (bits != 0 && bits2 != 0 && (bits & bits2) == 0)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060033AE RID: 13230 RVA: 0x000E67DC File Offset: 0x000E49DC
	public static int GetBits(int mask, int offset, int width)
	{
		return ((1 << width) - 1 << offset) & mask;
	}

	// Token: 0x04002B5D RID: 11101
	public EPhraseTrigger Trigger;

	// Token: 0x04002B5E RID: 11102
	public SpreadGroup[] SpreadGroups = Array.Empty<SpreadGroup>();

	// Token: 0x04002B5F RID: 11103
	public TaggedClip[] Clips;

	// Token: 0x04002B60 RID: 11104
	public Chain ChainEvent;

	// Token: 0x04002B61 RID: 11105
	public static int[] Sizes = new int[] { 3, 2, 3, 2, 4, 3 };

	// Token: 0x04002B62 RID: 11106
	public int Importance;

	// Token: 0x04002B63 RID: 11107
	public float Blocker;

	// Token: 0x04002B64 RID: 11108
	public bool IgnoreTags;
}
