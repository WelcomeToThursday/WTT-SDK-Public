namespace EFT.AnimationSequencePlayer
{
	public abstract class SerializedDictionary<TValue> : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::EFT.AnimationSequencePlayer.SerializableKeyValuePair<TValue>> entries;
	}
}
