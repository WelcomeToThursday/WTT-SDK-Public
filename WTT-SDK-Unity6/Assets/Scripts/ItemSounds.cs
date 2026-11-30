public class ItemSounds : global::UnityEngine.ScriptableObject
{
	public global::ItemSounds.ClipsByEInventorySoundType[] Clips;
	public global::UnityEngine.AudioClip[] LootingClips;

	[global::System.Serializable]
	public class ClipsByEInventorySoundType
	{
		public global::UnityEngine.AudioClip[] Clips;
	}
}
