namespace Audio.AmbientSubsystem.Data
{
	public class SeasonSurfaceSetContainer : global::Audio.Data.SoundContainerBase<global::ESeasonStatus, global::EFT.SurfaceSet>
	{
		[global::UnityEngine.SerializeField]
		private global::Audio.AmbientSubsystem.Data.SeasonSurfaceSetContainer.SeasonMovementSounds SeasonPlayerMovementSounds;

		[global::System.Serializable]
		public class SeasonMovementSounds : global::SerializableEnumDictionary<global::ESeasonStatus, global::EFT.SurfaceSet>
		{
		}
	}
}
