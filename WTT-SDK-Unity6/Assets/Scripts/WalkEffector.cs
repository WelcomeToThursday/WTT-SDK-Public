[global::System.Serializable]
public class WalkEffector
{
	public float StepFrequency;
	public float Intensity;
	public float SideSpeedMultyplyer;
	public float BackSpeedMultyplyer;
	public float Treshold;
	public global::WalkPreset[] Presets;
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
