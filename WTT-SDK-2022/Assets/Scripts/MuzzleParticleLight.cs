[global::UnityEngine.ExecuteInEditMode]
[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Light))]
public class MuzzleParticleLight : global::UnityEngine.MonoBehaviour
{
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Light _light;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.ParticleSystem _particleSystem;
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Vector2 _minMaxIntensity = global::UnityEngine.Vector2.up;
	[global::UnityEngine.SerializeField]
	private float _time = 1f;
}
