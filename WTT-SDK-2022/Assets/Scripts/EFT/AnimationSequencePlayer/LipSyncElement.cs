namespace EFT.AnimationSequencePlayer
{
	[global::System.Serializable]
	public class LipSyncElement
	{
		[global::UnityEngine.TextAreaAttribute]
		public string info;
		public global::uLipSync.BakedData bakedData;
		[global::UnityEngine.RangeAttribute(0f, 2f)]
		public float volume = 1f;
	}
}
