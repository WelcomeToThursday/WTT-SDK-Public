using System;
using System.Collections.Generic;
using JsonType;
using UnityEngine;

namespace EFT.ItemGameSounds
{
	// Token: 0x02001A92 RID: 6802
	[global::UnityEngine.CreateAssetMenuAttribute(fileName = "ItemDropSounds", menuName = "Audio/Item Drop Sounds")]
	public class ItemDropSounds : ScriptableObject
	{

		[global::UnityEngine.SerializeField]
		private global::BaseBallistic.ESurfaceSound _fallbackSurface;
		[global::UnityEngine.SerializeField]
		public global::UnityEngine.AnimationCurve ImpactToVolumeCurve;
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::EFT.ItemGameSounds.ItemImpactSoundProfile> _profiles;

	}
}
