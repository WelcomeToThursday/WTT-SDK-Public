namespace EFT
{
	public class AnimatorResetter : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::EFT.AnimatorResetter.LayerState> _entryStates;
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::EFT.AnimatorResetter.ParameterDefault> _defaultParameters;

		[global::System.Serializable]
		public class LayerState
		{
			public string layerName;
			public string stateName;
		}

		[global::System.Serializable]
		public class ParameterDefault
		{
			public string name;
			public global::UnityEngine.AnimatorControllerParameterType type;
			public float floatValue;
			public int intValue;
			public bool boolValue;
		}
	}
}
