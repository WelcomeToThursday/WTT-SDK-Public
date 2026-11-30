namespace EFT
{
	public sealed class JsonEnumNameAttribute : global::System.Attribute
	{
		public JsonEnumNameAttribute(string name)
		{
			this.Name = name;
		}

		public readonly string Name;
	}
}
