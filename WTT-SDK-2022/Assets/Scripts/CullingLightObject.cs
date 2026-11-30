using EFT.Visual;
using UnityEngine;

[ExecuteInEditMode]
public class CullingLightObject : CullingObject
{
	[SerializeField]
	private Light _light;

	[SerializeField]
	private float _fadeStartDistance = 50f;

	[SerializeField]
	private float _fadeEndDistance = 80f;

	[SerializeField]
	private AnimationCurve _fadeCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

	[SerializeField]
	private bool _useLightIntensityFromEditor;

	[Range(0f, 8f)]
	[SerializeField]
	private float _maxLightIntensity = 5f;

	[SerializeField]
	private bool _takeFlareParametersFromThisScript;

	[SerializeField]
	private bool _cullShadowsByDistance = true;

	[global::UnityEngine.HeaderAttribute("Shadows")]
	[SerializeField]
	private float _shadowsFadeStartDistance = 12f;

	[SerializeField]
	private float _shadowsFadeEndDistance = 17f;

	private float _maxIntensityFinal;

	private bool _isEnabled = true;

	private float _intensityMultiplier = 1f;

	private LightFlicker _flicker;

	[SerializeField]
	private LightShadows _initialShadowsMode;

	public float IntensityMultiplier
	{
		get
		{
			return _intensityMultiplier;
		}
		set
		{
			_intensityMultiplier = value;
		}
	}

	public float CurrentLightIntensity => _maxLightIntensity * _intensityMultiplier;

	public bool IsLightEnabled => _isEnabled;

	public bool TakeFlareParametersFromCullingLight => _takeFlareParametersFromThisScript;

	public bool CullShadowsByDistance => _cullShadowsByDistance;

	protected override void Awake()
	{

	}

	public float getMaxIntensityFinal()
	{
		return _maxIntensityFinal;
	}

	public LightFlicker GetFlicker()
	{
		return _flicker;
	}

	public Light GetLight()
	{
		return _light;
	}

	public bool GetCullShadowsByDistance()
	{
		return _cullShadowsByDistance;
	}

	public LightShadows GetInitialShadowsMode()
	{
		return _initialShadowsMode;
	}

	public float GetFadeStartDistance()
	{
		return _fadeStartDistance;
	}

	public float GetFadEndDistance()
	{
		return _fadeEndDistance;
	}

	public override void SetVisibility(bool isVisible)
	{

	}

	public override void CustomUpdate()
	{

	}

	protected virtual void UpdateCullingObject(float multiplier, float shadowMultiplier)
	{

	}

	protected float CalculateShadowMultiplier()
	{
		return 1f;
	}

	public void Switch(bool enable)
	{
	}

	protected virtual void OnDisable()
	{

	}

	protected override void OnDestroy()
	{

	}

	public Light GetEditorLight()
	{
		return _light;
	}
}
