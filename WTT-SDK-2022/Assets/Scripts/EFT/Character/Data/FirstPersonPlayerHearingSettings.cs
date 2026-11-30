namespace EFT.Character.Data
{
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "Scriptable objects/Audio/FirstPersonPlayerHearingSettings", fileName = "FirstPersonPlayerHearingSettings")]
	public class FirstPersonPlayerHearingSettings : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private global::Audio.Effects.HearingPreset _tearGas = new global::Audio.Effects.HearingPreset();
		[global::UnityEngine.SerializeField]
		private global::Audio.Effects.ZombieInfectionHearingPreset _zombieInfection = new global::Audio.Effects.ZombieInfectionHearingPreset();
		[global::UnityEngine.SerializeField]
		private global::Audio.Effects.TinnitusHearingPreset _tinnitus;
	}
}
