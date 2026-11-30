namespace EFT
{
	[global::System.Serializable]
	[global::EFT.BinarySerialization.GenerateBinarySerializationAttribute]
	public class ResourceKey
	{
		[global::EFT.BinarySerialization.NullableAttribute]
		public string path;
		[global::EFT.BinarySerialization.NullableAttribute]
		public string rcid;
	}
}
