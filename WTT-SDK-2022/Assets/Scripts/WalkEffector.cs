[global::System.Serializable]
public class WalkEffector : global::EFT.Animations.IEffector
{
	public float StepFrequency = 1f;
	public float Intensity = 1f;
	public float SideSpeedMultyplyer = 1.6f;
	public float BackSpeedMultyplyer = 2f;
	public float Treshold = 0.01f;
	public global::WalkPreset[] Presets;
	[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("CameraPresets")]
	public global::WalkPreset[] OverweightPresets;
	public global::UnityEngine.Vector2[] IntensityMinMax;
	public float Overweight;
	public global::WalkEffector.EWalkPreset CurrentWalkPreset;

	public enum EWalkPreset
	{
		normal = 0,
		lame = 1,
		sprint = 2,
		duck = 3,
	}
}
