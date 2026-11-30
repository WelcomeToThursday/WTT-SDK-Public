namespace EFT.AnimationSequencePlayer
{
	public abstract class SerializedDictionary<TValue> : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::System.Collections.Generic.List<global::EFT.AnimationSequencePlayer.SerializableKeyValuePair<TValue>> entries;
	}
}
