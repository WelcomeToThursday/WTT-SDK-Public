namespace EFT.UI
{
	[global::UnityEngine.CreateAssetMenuAttribute(fileName = "New PocketMapConfig", menuName = "Scriptable objects/PocketMapConfig")]
	public class PocketMapConfig : global::UnityEngine.ScriptableObject
	{
		public int ScalePreset;
		public global::UnityEngine.Texture[] Textures;
		public global::EFT.UI.PocketMapConfig.TileInfo[] Tiles;

		[global::System.Serializable]
		public struct TileInfo
		{
			public global::UnityEngine.Texture Tile;
			public int X;
			public int Y;
			public int Scale;
		}
	}
}
