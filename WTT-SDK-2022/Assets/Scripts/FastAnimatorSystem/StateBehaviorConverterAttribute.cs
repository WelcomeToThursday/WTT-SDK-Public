namespace FastAnimatorSystem
{
	public class StateBehaviorConverterAttribute : global::System.Attribute
	{
		public StateBehaviorConverterAttribute(global::System.Type convertedType)
		{
			this._convertedType = convertedType;
		}

		private readonly global::System.Type _convertedType;
	}
}
