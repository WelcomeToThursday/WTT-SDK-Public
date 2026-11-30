using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000788 RID: 1928
public abstract class BetterSource : MonoBehaviour, global::Audio.SpatialSystem.ISpatialized, global::Audio.ReverbSubsystem.IReverberated, global::Audio.IAudioEngineResetListener, global::TimeQueue.ITimeQueueItem
{


	public enum EPlayBackState
	{
		Playing = 0,
		Stopped = 1,
		Scheduled = 2,
	}

	[global::UnityEngine.SerializeField]
	private global::BetterSource.EPlayBackState _playbackState;
}