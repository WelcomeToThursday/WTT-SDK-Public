namespace Dissonance
{
	[global::System.Serializable]
	public class TokenSet : global::System.Collections.Generic.IEnumerable<global::System.String>, global::System.Collections.IEnumerable
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<string> _tokens = new global::System.Collections.Generic.List<string>();

		public global::System.Collections.Generic.IEnumerator<string> GetEnumerator()
		{
			return default;
		}

		global::System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return default;
		}
	}
}
