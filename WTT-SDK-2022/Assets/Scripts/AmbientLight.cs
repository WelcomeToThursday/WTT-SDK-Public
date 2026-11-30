using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

[ExecuteInEditMode]
[global::ScriptOrder(19000)]

public class AmbientLight: global::OnRenderObjectConnector
{

	[Serializable]
	public class CullingSettings
	{
		public float Distance = 100f;

		public float FadeLength = 5f;

		private float _maxSqrtDistance;

		private float _minSqrtDistance;

		private float _invSqrtDistRange;

		public void Update()
		{
			_maxSqrtDistance = Distance * Distance;
			_minSqrtDistance = (Distance - FadeLength) * (Distance - FadeLength);
			_invSqrtDistRange = 1f / (_minSqrtDistance - _maxSqrtDistance);
		}

		public bool PassCulling(float sqrtDistance, out float fadeValue)
		{
			if (sqrtDistance > _maxSqrtDistance)
			{
				fadeValue = 0f;
				return false;
			}
			if (sqrtDistance < _minSqrtDistance)
			{
				fadeValue = 1f;
				return true;
			}
			fadeValue = (sqrtDistance - _maxSqrtDistance) * _invSqrtDistRange;
			return true;
		}
	}

	
	public static bool UseSortedSources = true;


	[global::HelpAttribute("Use method SetSH to set spherical harmonics")]
	public Shader DepthWriteShader;

	public Shader ClearStencilShader;

	public Shader WriteStencilShader;

	public Shader ScreenAmbientShader;


	[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("AnalSourceShader")]
	public global::UnityEngine.Shader AnalyticSourceShader;

	[Space]
	public float AmbientBlur;

	[Header("Reflections")]
	public float ReflectionIntensity;

	public float ReflectionIntensitySSR = 1f;

	public float RenderDelay = 0.05f;

	public int QubemapResolution = 128;

	public LayerMask CullingMask;

	[Range(0f, 1f)]
	public float ReflectionBottomShade;

	public AnimationCurve _reflectionWettingFunc = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);



	
}
