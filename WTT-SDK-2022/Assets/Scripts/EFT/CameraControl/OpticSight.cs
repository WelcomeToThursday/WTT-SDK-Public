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
		[global::System.NonSerialized]
		public ScopeData ScopeData;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings _opticSettings;
		public float DecorLensFadeDuration = 0.2f;
		public float DecorLensFadeMin;
		public float DecorLensFadeMax = 1f;

		[SerializeField]
		[Tooltip("ALARM! Consumes a lot of CPU!")]
		public bool IsThermalSightAvailableAt45Degrees;

		[global::UnityEngine.SpaceAttribute]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _sightParams = new global::UnityEngine.Vector2(0f, 0.97f);
	}
}
