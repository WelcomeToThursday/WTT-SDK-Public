public class LightKeeperEyesBlinking : global::UnityEngine.MonoBehaviour
{
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.SkinnedMeshRenderer _headMesh;
	[global::UnityEngine.SerializeField]
	private global::LightKeeperEyeTargetFollower _eyeTargetFollower;
	[global::UnityEngine.SerializeField]
	private float minDelayBetweenBlinking;
	[global::UnityEngine.SerializeField]
	private float maxDelayBetweenBlinking;
	[global::UnityEngine.SerializeField]
	private float minBlinkTime;
	[global::UnityEngine.SerializeField]
	private float maxBlinkTime;
	[global::UnityEngine.SerializeField]
	private float minTimeForClosedEyes;
	[global::UnityEngine.SerializeField]
	private float maxTimeForClosedEyes;
	[global::UnityEngine.SerializeField]
	private string leftEyeBlinkShape;
	[global::UnityEngine.SerializeField]
	private string rightEyeBlinkShape;
}
