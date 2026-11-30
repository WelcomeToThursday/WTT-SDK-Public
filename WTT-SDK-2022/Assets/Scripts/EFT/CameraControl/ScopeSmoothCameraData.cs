using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.CameraControl
{
	// Token: 0x02002BCB RID: 11211
	[RequireComponent(typeof(ScopeZoomHandler))]
	public class ScopeSmoothCameraData : MonoBehaviour, global::EFT.CameraControl.IScopeCameraData, global::EFT.InventoryLogic.IAdjustableOpticData
	{
		public ScopeZoomHandler ScopeZoomHandler { get; set; }
		[Space]
		public Vector3 MinMaxFieldOfView;
		public AnimationCurve FieldOfViewCurve;
		public AnimationCurve ReticleBlendCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
		public float ZoomSensitivity;
		public float AdjustableOpticSensitivity;
		[Space]
		public float NearClipPlane;
		public float FarClipPlane;
		[Space]
		public bool OpticCullingMask;
		public float OpticCullingMaskScale;
		public bool CameraLodBiasController;
		public float LodBiasFactor;

		bool EFT.InventoryLogic.IAdjustableOpticData.IsAdjustableOptic
		{
			get
			{
				return default;
			}
		}

		global::UnityEngine.Vector3 EFT.InventoryLogic.IAdjustableOpticData.MinMaxFov
		{
			get
			{
				return default;
			}
		}

		float EFT.InventoryLogic.IAdjustableOpticData.ZoomSensitivity
		{
			get
			{
				return default;
			}
		}

		float EFT.InventoryLogic.IAdjustableOpticData.AdjustableOpticSensitivity
		{
			get
			{
				return default;
			}
		}

		float EFT.InventoryLogic.IAdjustableOpticData.AdjustableOpticSensitivityMax
		{
			get
			{
				return default;
			}
		}
	}
}
