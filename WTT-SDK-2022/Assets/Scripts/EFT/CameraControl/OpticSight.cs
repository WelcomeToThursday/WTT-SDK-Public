﻿using System;
using UnityEngine;

namespace EFT.CameraControl
{
	// Token: 0x02002BCD RID: 11213
	[ExecuteAlways]
	public class OpticSight : MonoBehaviour, global::RenderStackStructure.ScopeMaskRenderingStructure.IOpticSight
	{
		private void OnEnable()
		{
            return;
        }
        private void OnDisable()
        {
			return;
        }
		public Renderer LensRenderer;
		public global::UnityEngine.Renderer DecorLensRenderer;

		public Transform ScopeTransform;
		[SerializeField]
		public float DistanceToCamera;
		[global::UnityEngine.SerializeField]
		private global::OpticSettings _opticSettings;
		[global::UnityEngine.SerializeField]
		public float DecorLensFadeDuration = 0.2f;
		[global::UnityEngine.SerializeField]
		public float DecorLensFadeMin;
		[global::UnityEngine.SerializeField]
		public float DecorLensFadeMax = 1f;

		[SerializeField]
		[Tooltip("ALARM! Consumes a lot of CPU!")]
		public bool IsThermalSightAvailableAt45Degrees;

		[global::UnityEngine.SpaceAttribute]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _sightParams = new global::UnityEngine.Vector2(0f, 0.97f);
	}
}
