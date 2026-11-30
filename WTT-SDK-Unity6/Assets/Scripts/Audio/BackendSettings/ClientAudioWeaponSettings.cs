namespace Audio.BackendSettings
{
	public class ClientAudioWeaponSettings
	{
		public global::Audio.BackendSettings.ClientAudioWeaponSettings.WeaponPlaybackSettings PlaybackSettings;
		public global::Audio.BackendSettings.ClientAudioWeaponSettings.WeaponPoolSettings PoolSettings;

		[global::System.Serializable]
		public class WeaponPlaybackSettings
		{
			public float FireLoopBreakMultiplier;
			public float BurstFireFadeMultiplier;
			public float MinRandomPitch;
			public float MaxRandomPitch;
			public float MinClampPitch;
			public float MaxClampPitch;
			public float OcclusionThreshold;
			public bool AdaptiveFadeEnabled;
			public float AdaptiveFadeLeadBeatsThreshold;
			public float AdaptiveFadeMaxMultiplier;
			public float AdaptiveFadeMaxSeconds;
		}

		[global::System.Serializable]
		public class WeaponPoolSettings
		{
			public int DefaultPoolSize;
			public int MinPoolSize;
			public int MaxPoolSize;
		}
	}
}
