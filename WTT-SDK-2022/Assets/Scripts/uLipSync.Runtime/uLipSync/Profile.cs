namespace uLipSync
{
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "uLipSync/Profile")]
	public class Profile : global::UnityEngine.ScriptableObject
	{
		public string jsonPath = "";
		[global::UnityEngine.TooltipAttribute("The number of MFCC")]
		public int mfccNum = 12;
		[global::UnityEngine.TooltipAttribute("The number of MFCC data to calculate the average MFCC values")]
		public int mfccDataCount = 16;
		[global::UnityEngine.TooltipAttribute("The number of Mel Filter Bank channels")]
		public int melFilterBankChannels = 30;
		[global::UnityEngine.TooltipAttribute("Target sampling rate to apply downsampling")]
		public int targetSampleRate = 16000;
		[global::UnityEngine.TooltipAttribute("Number of audio samples after downsampling is applied")]
		public int sampleCount = 1024;
		[global::UnityEngine.TooltipAttribute("Whether to perform standardization of each coefficient of MFCC")]
		public bool useStandardization;
		[global::UnityEngine.TooltipAttribute("The comparison method for MFCC")]
		public global::uLipSync.CompareMethod compareMethod = global::uLipSync.CompareMethod.L2Norm;
		public global::System.Collections.Generic.List<global::uLipSync.MfccData> mfccs = new global::System.Collections.Generic.List<global::uLipSync.MfccData>();
	}
}
