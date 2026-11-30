namespace EFT
{
	[global::System.Serializable]
	[global::EFT.BinarySerialization.GenerateBinarySerializationAttribute]
	public class SceneResourceKey : global::EFT.ResourceKey, global::EFT.ISceneResource
	{
		[global::UnityEngine.SerializeField]
		private bool _onlyOffline;
	}
}
