using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Systems.Effects;
using EFT;
using EFT.EnvironmentEffect;
using UnityEngine;

public class GrenadeEmission : MonoBehaviour
{

	[SerializeField]
	private ParticleSystem _particleSystem;

	[SerializeField]
	private ParticleSystem[] _crucialSystems;

	[SerializeField]
	private ParticleSystem _fillSystem;

	[global::UnityEngine.SerializeField]
	private global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> _otherParticlesSystem;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.ParticleSystemRenderer[] _particleSystemRenderers;

	[SerializeField]
	private float _defaultStartFillDelay = 25f;

	[SerializeField]
	private float _startFillSize = 3.5f;

	[SerializeField]
	private float _startFillDistance = 1f;

	[global::UnityEngine.SpaceAttribute]
	[global::UnityEngine.HeaderAttribute("Sound Settings")]
	[global::UnityEngine.RangeAttribute(0f, 1f)]
	[global::UnityEngine.SerializeField]
	private float _emissionSoundVolume;
	[global::UnityEngine.SerializeField]
	private float _emissionSoundRolloff;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.AnimationCurve _spreadCurve;

	[SerializeField]
	private AudioClip _startAudioClip;

	[SerializeField]
	private AudioClip _audioClip;

	[SerializeField]
	private AudioClip _endAudioClip;

	[global::UnityEngine.SpaceAttribute]
	[SerializeField]
	private float _removalDelay = 90f;

	[SerializeField]
	[Header("Auto-fill parameters")]
	private ColliderExtrusion _extrusion;

	[SerializeField]
	private Vector2[] _startSpeed;
}
