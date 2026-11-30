namespace Sirenix.OdinInspector
{
	public abstract class SerializedMonoBehaviour : global::UnityEngine.MonoBehaviour, global::UnityEngine.ISerializationCallbackReceiver, global::Sirenix.Serialization.ISupportsPrefabSerialization
	{
		[global::UnityEngine.SerializeField]
		private global::Sirenix.Serialization.SerializationData serializationData;

		void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
