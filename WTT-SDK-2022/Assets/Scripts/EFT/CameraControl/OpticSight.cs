﻿using System;
using UnityEngine;

namespace EFT.CameraControl
{
	// Token: 0x02002BCD RID: 11213
	[ExecuteAlways]
	public class OpticSight : MonoBehaviour
	{
		public void OnEnable()
		{
            return;
        }
        public void OnDisable()
        {
			return;
        }

        private static readonly int int_0 = Shader.PropertyToID("_SwitchToSight");
		public Renderer LensRenderer;
		public global::UnityEngine.Renderer DecorLensRenderer;

		public Transform ScopeTransform;
		[SerializeField]
		public float DistanceToCamera;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings _opticSettings;
		public float DecorLensFadeDuration;
		public float DecorLensFadeMin;
		public float DecorLensFadeMax;

		[SerializeField]
		[Tooltip("ALARM! Consumes a lot of CPU!")]
		public bool IsThermalSightAvailableAt45Degrees;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _sightParams;
	}
}
