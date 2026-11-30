namespace Dissonance
{
	[global::UnityEngine.HelpURLAttribute("https://placeholder-software.co.uk/dissonance/docs/Reference/Components/Dissonance-Comms/")]
	public sealed class DissonanceComms : global::UnityEngine.MonoBehaviour, global::Dissonance.Audio.Playback.IPriorityManager, global::Dissonance.IAccessTokenCollection, global::Dissonance.Audio.Capture.IChannelPriorityProvider, global::Dissonance.Audio.Playback.IVolumeProvider
	{
		[global::UnityEngine.SerializeField]
		[global::JetBrains.Annotations.UsedImplicitlyAttribute]
		private string _lastPrefabError;
		[global::UnityEngine.SerializeField]
		[global::JetBrains.Annotations.UsedImplicitlyAttribute]
		private bool _isMuted;
		[global::UnityEngine.SerializeField]
		[global::JetBrains.Annotations.UsedImplicitlyAttribute]
		private bool _isDeafened;
		[global::UnityEngine.SerializeField]
		[global::JetBrains.Annotations.UsedImplicitlyAttribute]
		private float _oneMinusBaseRemoteVoiceVolume;
		[global::UnityEngine.SerializeField]
		[global::JetBrains.Annotations.UsedImplicitlyAttribute]
		private global::Dissonance.Audio.Playback.VoicePlayback _playbackPrefab;
		[global::UnityEngine.SerializeField]
		[global::JetBrains.Annotations.UsedImplicitlyAttribute]
		private global::UnityEngine.GameObject _playbackPrefab2;
		[global::UnityEngine.SerializeField]
		[global::JetBrains.Annotations.UsedImplicitlyAttribute]
		private string _micName;
		[global::UnityEngine.SerializeField]
		[global::JetBrains.Annotations.UsedImplicitlyAttribute]
		private global::Dissonance.ChannelPriority _playerPriority;
		[global::UnityEngine.SerializeField]
		[global::JetBrains.Annotations.UsedImplicitlyAttribute]
		private global::Dissonance.TokenSet _tokens;
	}
}
