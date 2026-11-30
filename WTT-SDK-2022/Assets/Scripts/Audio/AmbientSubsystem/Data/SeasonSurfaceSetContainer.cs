namespace Audio.AmbientSubsystem.Data
{
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "Scriptable objects/Audio/SeasonSurfaceSetContainer", fileName = "SeasonSurfaceSetContainer")]
	public class SeasonSurfaceSetContainer : global::Audio.Data.SoundContainerBase<global::ESeasonStatus, global::EFT.SurfaceSet>
	{
		[global::UnityEngine.SerializeField]
		private global::Audio.AmbientSubsystem.Data.SeasonSurfaceSetContainer.SeasonMovementSounds SeasonPlayerMovementSounds;

		[global::System.Serializable]
		public class SeasonMovementSounds : global::SerializableEnumDictionary<global::ESeasonStatus, global::EFT.SurfaceSet>
		{
			[global::System.NonSerialized]
			private global::System.Collections.Generic.List<string> _keys;
		}
	}
}
