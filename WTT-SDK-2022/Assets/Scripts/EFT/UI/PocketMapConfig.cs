namespace EFT.UI
{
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
