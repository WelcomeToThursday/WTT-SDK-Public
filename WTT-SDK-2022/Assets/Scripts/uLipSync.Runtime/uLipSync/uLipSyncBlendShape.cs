namespace uLipSync
{
	[global::UnityEngine.ExecuteAlways]
	public class uLipSyncBlendShape : global::uLipSync.AnimationBakableMonoBehaviour
	{
		public global::uLipSync.UpdateMethod updateMethod;
		public global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer;
		public global::System.Collections.Generic.List<global::uLipSync.uLipSyncBlendShape.BlendShapeInfo> blendShapes = new global::System.Collections.Generic.List<global::uLipSync.uLipSyncBlendShape.BlendShapeInfo>();
		public float maxBlendShapeValue = 100f;
		public float minVolume = -2.5f;
		public float maxVolume = -1.5f;
		[global::UnityEngine.RangeAttribute(0f, 0.3f)]
		public float smoothness = 0.05f;
		public bool usePhonemeBlend;

		[global::System.Serializable]
		public class BlendShapeInfo
		{
			public string phoneme;
			public int index = -1;
			public float maxWeight = 1f;
		}
	}
}
