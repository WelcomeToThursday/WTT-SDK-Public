namespace EFT.AnimationSequencePlayer
{
	[global::System.Serializable]
	public class AnimationElement
	{
		[global::UnityEngine.TextAreaAttribute]
		public string info;
		public float minDuration = 1f;
		public string triggerName;
		public string intName;
		public int intValue;
		public string speedName = "AnimSpeed";
		public string exitTriggerName;
		public string exitIntName;
		public int exitIntValue;
		public float exitTriggerOffset;
		public global::UnityEngine.GameObject[] props;
		public float propsStartOffset;
		public float propsEndOffset;
	}
}
