using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000788 RID: 1928
public abstract class BetterSource : MonoBehaviour
{
	// Token: 0x04002D48 RID: 11592
	private const float TOO_CLOSE_FOR_BINAURAL = 1.5f;


	public enum EPlayBackState
	{
		Playing = 0,
		Stopped = 1,
		Scheduled = 2,
	}

	[global::UnityEngine.SerializeField]
	private global::BetterSource.EPlayBackState _playbackState;
}