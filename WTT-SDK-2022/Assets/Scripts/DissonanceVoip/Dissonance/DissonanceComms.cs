namespace Dissonance
{
	[global::UnityEngine.HelpURLAttribute("https://placeholder-software.co.uk/dissonance/docs/Reference/Components/Dissonance-Comms/")]
	public class DissonanceComms : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private string _lastPrefabError;
		[global::UnityEngine.SerializeField]
		private bool _isMuted;
		[global::UnityEngine.SerializeField]
		private bool _isDeafened;
		[global::UnityEngine.SerializeField]
		private float _oneMinusBaseRemoteVoiceVolume;
		[global::UnityEngine.SerializeField]
		private global::Dissonance.Audio.Playback.VoicePlayback _playbackPrefab;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _playbackPrefab2;
		[global::UnityEngine.SerializeField]
		private string _micName;
		[global::UnityEngine.SerializeField]
		private global::Dissonance.ChannelPriority _playerPriority;
		[global::UnityEngine.SerializeField]
		private global::Dissonance.TokenSet _tokens;
	}
}
