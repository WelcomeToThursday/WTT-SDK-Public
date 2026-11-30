namespace uLipSync
{
	[global::System.Serializable]
	public class MfccData
	{
		public MfccData(string name)
		{
		}

		public string name;
		public global::System.Collections.Generic.List<global::uLipSync.MfccCalibrationData> mfccCalibrationDataList;
		public global::Unity.Collections.NativeArray<float> mfccNativeArray;
	}
}
