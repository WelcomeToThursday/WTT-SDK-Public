using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SonicBulletSoundPlayer : BulletSoundPlayer
{
	public enum SonicType
	{
		Sonic9 = 0,
		Sonic545 = 1,
		Sonic762 = 2,
		SonicShotgun = 3
	}

	[Serializable]
	public class SonicAudio
	{
		public SonicType Type;

		public AudioClip Clip;
	}

	private readonly float float_0 = 340.29f;

	[SerializeField]
	private List<SonicAudio> _sources;

	[SerializeField]
	private AnimationCurve _soundCurve;

	[SerializeField]
	private float _minDistance = 1.5f;
}
