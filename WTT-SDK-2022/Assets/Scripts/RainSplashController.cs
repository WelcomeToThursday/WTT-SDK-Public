using UnityEngine;

public class RainSplashController : MonoBehaviour
{

	[SerializeField]
	private ParticleSystem _splashes;

	[SerializeField]
	private float _splashLifetime = 0.3f;

	[SerializeField]
	private Vector2 _particleSizeRange = new Vector2(0.01f, 0.08f);

	[SerializeField]
	private float _splashesOffset;

	[SerializeField]
	private float _minDistance = 1.25f;

	[SerializeField]
	private float _maxDistance = 20f;

	[SerializeField]
	private float _maxGeneratedParticlesInFrame = 50f;

	[SerializeField]
	private AnimationCurve _falloffCurve;

	[SerializeField]
	private AnimationCurve _dispersionCurve;

	private Transform _target;

	private float _intensity;



	public float Intensity
	{
		get
		{
			return _intensity;
		}
		set
		{
			_intensity = Mathf.Clamp01(value);
		}
	}

	public void Init(Camera targetCamera)
	{
		_target = targetCamera.transform;
	}

	
}
