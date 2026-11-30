namespace AnimationSystem.RootMotionTable
{
	public sealed class CharacterClipsKeeper : global::UnityEngine.ScriptableObject
	{
		public global::AnimationSystem.RootMotionTable.CharacterClipsKeeper.LayerData[] Clips;

		[global::System.Serializable]
		public struct LayerData
		{
			public global::AnimationSystem.RootMotionTable.CharacterClipsKeeper.AnimationClipData[] clips;
		}

		[global::System.Serializable]
		public struct AnimationClipData
		{
			public global::UnityEngine.AnimationClip clip;
			public global::AnimationSystem.RootMotionTable.RootMotionBlendTable.ParameterRelatedCurve[] parameterRelatedCurves;
		}
	}
}
