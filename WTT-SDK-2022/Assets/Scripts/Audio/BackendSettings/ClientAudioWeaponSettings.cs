namespace Audio.BackendSettings
{
	public class ClientAudioWeaponSettings
	{
		public global::Audio.BackendSettings.ClientAudioWeaponSettings.WeaponPlaybackSettings PlaybackSettings;
		public global::Audio.BackendSettings.ClientAudioWeaponSettings.WeaponPoolSettings PoolSettings;

		[global::System.Serializable]
		public class WeaponPlaybackSettings
		{
			public float FireLoopBreakMultiplier = 4f;
			public float BurstFireFadeMultiplier = 4f;
			public float MinRandomPitch = -0.015f;
			public float MaxRandomPitch = 0.015f;
			public float MinClampPitch = 0.98f;
			public float MaxClampPitch = 1.03f;
			public float OcclusionThreshold = 0.5f;
			public bool AdaptiveFadeEnabled = true;
			public float AdaptiveFadeLeadBeatsThreshold = 1.5f;
			public float AdaptiveFadeMaxMultiplier = 2f;
			public float AdaptiveFadeMaxSeconds = 0.25f;
		}

		[global::System.Serializable]
		public class WeaponPoolSettings
		{
			public int DefaultPoolSize = 5;
			public int MinPoolSize = 2;
			public int MaxPoolSize = 15;
		}
	}
}
