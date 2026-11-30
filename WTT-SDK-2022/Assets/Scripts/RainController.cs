using UnityEngine;

public sealed class RainController : MonoBehaviour, global::IRainController
{
	public static bool IsCameraUnderRain { get; }

	public static float Intensity { get; }

	public static Vector3 FallingVectorV3 { get; }
}
