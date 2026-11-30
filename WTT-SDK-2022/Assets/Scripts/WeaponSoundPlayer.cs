using System;
using EFT;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x020007F8 RID: 2040
[global::System.Reflection.ObfuscationAttribute(Exclude = true)]
public class WeaponSoundPlayer : BaseSoundPlayer
{
	// Token: 0x04002F8E RID: 12174
	public SoundBank Body;

	// Token: 0x04002F90 RID: 12176
	public SoundBank Doublet;

	// Token: 0x04002F91 RID: 12177
	public SoundBank BodySilenced;

	// Token: 0x04002F93 RID: 12179
	public SoundBank DoubletSilenced;

	// Token: 0x04002F9B RID: 12187
	public bool Non_auto;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.AnimationCurve _pitchByAmmoCurve;
	[global::UnityEngine.SerializeField]
	private global::Audio.BackendSettings.ClientAudioWeaponSettings.WeaponPlaybackSettings _playbackSettings;
	[global::UnityEngine.SerializeField]
	private global::Audio.BackendSettings.ClientAudioWeaponSettings.WeaponPoolSettings _poolSettings;

	// Token: 0x04002F94 RID: 12180
	private bool _isSilenced;

	[global::UnityEngine.SerializeField]
	private global::EFT.WeaponTemplateAudioSettings _templateSettings;
}
