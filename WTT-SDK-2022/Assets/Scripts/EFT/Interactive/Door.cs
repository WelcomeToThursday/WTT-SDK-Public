using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

namespace EFT.Interactive
{
	// Token: 0x02002201 RID: 8705
	public class Door : WorldInteractiveObject
	{
		[global::UnityEngine.HeaderAttribute("---Anti cheat trigger---")]
		[global::UnityEngine.SerializeField]
		private global::PhysicsTriggerHandler _relatedTrigger;
		// Token: 0x0400AC84 RID: 44164
		public AudioClip HitClip;

		// Token: 0x0400AC85 RID: 44165
		public AudioClip BreachSound;

		[global::UnityEngine.SerializeField]
		private int _hitSoundRolloff;

		[global::UnityEngine.SerializeField]
		private int _breachSoundRolloff;

		// Token: 0x0400AC7F RID: 44159
		[global::UnityEngine.SpaceAttribute]
		public bool IsBroken;
		// Token: 0x0400AC80 RID: 44160
		public bool CanBeBreached = true;
		// Token: 0x0400AC81 RID: 44161
		public bool CanInteractWithBreach = true;
		public bool CanBeSealed;
		[global::UnityEngine.SerializeField]
		private float _sealDuration;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _sealingHandle;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 _unsealedRotation;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 _sealedRotation;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _sealingHandleAnimationCurve;
		[global::UnityEngine.SpaceAttribute]
		[global::UnityEngine.HeaderAttribute("Seal Sounds")]
		[global::UnityEngine.SerializeField]
		private global::EFT.AudioMultipleClipContainer _startSealSounds;
		[global::UnityEngine.SerializeField]
		private global::EFT.AudioMultipleClipContainer _loopSealSounds;
		[global::UnityEngine.SerializeField]
		private global::EFT.AudioMultipleClipContainer _loopUnsealSounds;

		[global::UnityEngine.SerializeField]
		private global::EFT.AudioMultipleClipContainer _endSealSounds;

		[global::UnityEngine.SerializeField]
		private global::EFT.AudioMultipleClipContainer _dropSealSounds;

		[global::UnityEngine.SerializeField]
		private bool _disableOperationsAfterOpen;

		// Token: 0x0400AC82 RID: 44162
		[Space(10f)]
		[global::ClassStateStorageIgnoreAttribute]
		public AnimationCurve KickCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f, 1f, 1f),
			new Keyframe(0.5f, 1f, 1f, 1f)
		});

		// Token: 0x0400AC83 RID: 44163
		public ParticleSystem HitEffect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.OcclusionPortal _occlusionPortal;
	}
}