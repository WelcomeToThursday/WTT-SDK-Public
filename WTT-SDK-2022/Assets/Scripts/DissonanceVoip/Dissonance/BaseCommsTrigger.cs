namespace Dissonance
{
	public abstract class BaseCommsTrigger : global::UnityEngine.MonoBehaviour, global::Dissonance.IAccessTokenCollection
	{
		[global::UnityEngine.SerializeField]
		private global::Dissonance.TokenSet _tokens = new global::Dissonance.TokenSet();
	}
}
