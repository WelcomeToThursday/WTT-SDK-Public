public class AnimatorDefaultStateCache : global::UnityEngine.MonoBehaviour
{
	[global::UnityEngine.SerializeField]
	private global::AnimatorDefaultStateCache.AnimatorParameterDefaultValue[] _parameters;
	[global::UnityEngine.SerializeField]
	private global::AnimatorDefaultStateCache.DefaultLayerState[] _layersState;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Animator _animator;

	[global::System.Serializable]
	private struct AnimatorParameterDefaultValue
	{
		[global::UnityEngine.SerializeField]
		private int _parameterNameHash;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimatorControllerParameterType _type;
		[global::UnityEngine.SerializeField]
		private int _defaultIntValue;
		[global::UnityEngine.SerializeField]
		private float _defaultFloatValue;
		[global::UnityEngine.SerializeField]
		private bool _defaultBoolValue;
	}

	[global::System.Serializable]
	private struct DefaultLayerState
	{
		[global::UnityEngine.SerializeField]
		private int _layerIndex;
		[global::UnityEngine.SerializeField]
		private float _weight;
		[global::UnityEngine.SerializeField]
		private int _defaultStateHash;
	}
}
