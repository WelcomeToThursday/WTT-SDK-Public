using EFT;
using EFT.Game.Spawning;

public static class BotConfigurationDataStore
{
	public static ESpawnCategoryMask SpawnCategoryMask = ESpawnCategoryMask.None;

	public static EPlayerSideMask PlayerSideMask = EPlayerSideMask.All;

	public static bool AlwaysDrawPatrolPoints = false;

	public static bool NoDrawSatelites = false;

	public static bool AIMine = false;

	public static bool DrawBounds = false;
}
