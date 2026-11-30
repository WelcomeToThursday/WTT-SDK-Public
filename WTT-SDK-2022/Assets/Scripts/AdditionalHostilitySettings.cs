[global::System.Serializable]
public class AdditionalHostilitySettings
{
	public global::EFT.WildSpawnType BotRole;
	public global::EFT.WildSpawnType[] AlwaysEnemies;
	public global::AdditionalHostilitySettings.ChancedEnemy[] ChancedEnemies;
	public global::EFT.WildSpawnType[] Warn;
	public global::EFT.WildSpawnType[] Neutral;
	public global::EFT.WildSpawnType[] AlwaysFriends;
	public global::EWarnBehaviour SavagePlayerBehaviour;
	public int SavageEnemyChance;
	public global::EWarnBehaviour BearPlayerBehaviour;
	public int BearEnemyChance;
	public global::EWarnBehaviour UsecPlayerBehaviour;
	public int UsecEnemyChance;

	[global::System.Serializable]
	public class ChancedEnemy
	{
		public int EnemyChance;
		public global::EFT.WildSpawnType Role;
	}
}
