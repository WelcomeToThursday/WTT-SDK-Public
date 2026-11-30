namespace AnimationSystem.RootMotionTable
{
	[global::UnityEngine.CreateAssetMenuAttribute]
	public class RootMotionBlendTable : global::UnityEngine.ScriptableObject, global::AnimationSystem.RootMotionTable.IBlendParametersKeeper
	{
		public global::UnityEngine.TextAsset GeneratedData;
		public string AnimatorPath;
		public string ClipsKeeperPath;
		public string RootBoneName;
		public global::System.Collections.Generic.List<global::AnimationSystem.RootMotionTable.RootMotionBlendTable.ParameterSettings> Parameters;
		public global::System.Collections.Generic.List<string> StoreRotationStatesWhitelist;
		public global::System.Collections.Generic.List<string> UsingCurvesForDPClipNames;

		[global::System.Serializable]
		public class ParameterSettings
		{
			public string ParamName;
			public float MinValue;
			public float MaxValue;
			public float StepDensity;
		}

		[global::System.Serializable]
		public struct ParameterRelatedCurve
		{
			public global::UnityEngine.AnimationCurve curve;
			public int parameterHash;
		}
	}
}
