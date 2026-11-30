using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using EFT.ItemGameSounds;
using JetBrains.Annotations;
using JsonType;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000771 RID: 1905
public sealed class BetterAudio : global::MonoBehaviourSingleton<global::BetterAudio>
{

	public const float TRANSITION_TIME = 0.25f;

	// Token: 0x04002CC0 RID: 11456
	public const float SOUND_SPEED = 340f;

	public WeaponSounds MiscCollisionSounds;

	// Token: 0x04002CC3 RID: 11459
	public ItemDropSounds ItemDropSounds;

	// Token: 0x04002CD2 RID: 11474
	public AudioMixer Master;

	// Token: 0x04002CD4 RID: 11476
	public AudioMixerSnapshot[] Snapshots;

	// Token: 0x04002CD5 RID: 11477
	public AudioMixerGroup MasterMixerGroup;

	// Token: 0x04002CD6 RID: 11478
	public AudioMixerGroup GunshotOccludedMixerGroup;

	// Token: 0x04002CD7 RID: 11479
	public AudioMixerGroup SimpleOccludedMixerGroup;

	// Token: 0x04002CD8 RID: 11480
	public AudioMixerGroup MutedGroup;

	// Token: 0x04002CD9 RID: 11481
	public AudioMixerGroup UpperOccluded;

	// Token: 0x04002CDA RID: 11482
	public AudioMixerGroup LowerOccluded;

	// Token: 0x04002CDB RID: 11483
	public AudioMixerGroup GunshotMixerGroup;

	public global::UnityEngine.Audio.AudioMixerGroup GunsInstrumentalMixer;
	public global::UnityEngine.Audio.AudioMixerGroup ImpactsMixerGroup;

	// Token: 0x04002CDC RID: 11484
	public AudioMixerGroup VeryStandartMixerGroup;

	// Token: 0x04002CDD RID: 11485
	public AudioMixerGroup SelfSpeechReverb;

	// Token: 0x04002CDE RID: 11486
	public AudioMixerGroup OutEnvironment;

	// Token: 0x04002CDF RID: 11487
	public AudioMixerGroup VoipMixer;

	public global::UnityEngine.Audio.AudioMixerGroup BypassMixer;
	public global::UnityEngine.Audio.AudioMixerGroup VehicleInSpeechMixer;
	public global::UnityEngine.Audio.AudioMixerGroup AmbientInMixer;
	public global::UnityEngine.Audio.AudioMixerGroup AmbientInRoomToneMixer;
	public global::UnityEngine.Audio.AudioMixerGroup AmbientOutMixer;
	public global::UnityEngine.Audio.AudioMixerGroup CommonAmbientInEffectsMixer;
	public global::UnityEngine.Audio.AudioMixerGroup CommonAmbientOutEffectsMixer;
	public global::UnityEngine.Audio.AudioMixerGroup CommonAmbientEffectsMixer;
	public global::UnityEngine.Audio.AudioMixerGroup ClientPlayerMixerGroup;
	public global::UnityEngine.Audio.AudioMixerGroup ClientPlayerMovementMixer;
	public global::UnityEngine.Audio.AudioMixerGroup ClientPlayerSpeechMixer;
	public global::UnityEngine.Audio.AudioMixerGroup ObservedPlayerMovementMixer;
	public global::UnityEngine.Audio.AudioMixerGroup ObservedPlayerSpeechMixer;
	public global::UnityEngine.Audio.AudioMixerGroup EnvNatureSoundsGroup;
	public global::UnityEngine.Audio.AudioMixerGroup EnvTechnicalSoundsGroup;
	public global::UnityEngine.Audio.AudioMixerGroup VehicleInMixer;
	public global::UnityEngine.Audio.AudioMixerGroup VehicleOutMixer;
	public global::UnityEngine.Audio.AudioMixerGroup WorldMixer;
	public global::UnityEngine.Audio.AudioMixerGroup AmbientFirefightMixer;
	public global::UnityEngine.Audio.AudioMixerGroup GunshotsVehicleInMixer;

	// Token: 0x04002CE3 RID: 11491
	public int OcclusionMask;

	public enum AudioSourceGroupType
	{
		None = -1,
		Gunshots = 0,
		Weaponry = 1,
		Impacts = 2,
		Character = 3,
		Environment = 4,
		Collisions = 5,
		Speech = 6,
		Distant = 7,
		NonspatialBypass = 8,
		Nonspatial = 9,
		Voip = 10,
		Grenades = 11,
		Windows = 12,
		VehicleInSpeech = 13,
		Lamp = 14,
		InteractiveObjects = 15,
		OutEnvironment = 16,
		PropagatedExclusive = 17,
		LightOcclusion = 18,
		NonSpatialReverbBypass = 19,
		ItemDrop = 20,
		NonSpatialReverb = 21,
		GrenadeEmission = 22,
	}
}
