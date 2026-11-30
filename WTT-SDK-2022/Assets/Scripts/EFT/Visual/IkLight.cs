using System;
using JetBrains.Annotations;
using UnityEngine;
using MultiFlare;

namespace EFT.Visual
{
	public class IkLight : MonoBehaviour
	{
		[CanBeNull]
		[SerializeField]
		public Light Light;

		private float _prevIntensity;

		[global::UnityEngine.SerializeField]
		public global::RenderStackStructure.FlaresStructure.FlareLight FlareLight;


		private void OnValidate()
		{
			if (!Application.isPlaying && Light != null)
			{
				Light.color = Color.red;
			}
		}

		private void Awake()
		{
			if (Light != null)
			{
				Light.color = Color.red;
				_prevIntensity = Light.intensity;
			}
		}

		private void OnEnable()
		{
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(OnPreCullLight));
		}

		private void OnDisable()
		{
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(OnPreCullLight));
		}

		private void OnPreCullLight(Camera cam)
		{

		}
	}
}
