using System;
using System.Collections;
using System.Collections.Generic;
using EFT;
using EFT.Ballistics;
using EFT.CameraControl;
using UnityEngine;

public class FlyingBulletSoundPlayer : BulletSoundPlayer
{
	[SerializeField]
	private AudioClip[] _sources;

	[MinMaxVec2Attribute(0f, 10f, -1f)]
	[SerializeField]
	private Vector2 _minMaxRadius = new Vector2(0f, 10f);

	[SerializeField]
	private AnimationCurve _vignette;

	[SerializeField]
	private float _vignetteTime = 0.4f;

	[SerializeField]
	private float _vignetteDelta = 0.2f;
}
