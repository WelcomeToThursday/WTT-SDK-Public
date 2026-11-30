using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.ItemGameSounds
{
	// Token: 0x02001A92 RID: 6802
	public class ItemDropSounds : ScriptableObject
	{

		[global::UnityEngine.SerializeField]
		private global::BaseBallistic.ESurfaceSound _fallbackSurface;
		public global::UnityEngine.AnimationCurve ImpactToVolumeCurve;
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::EFT.ItemGameSounds.ItemImpactSoundProfile> _profiles;

	}
}
