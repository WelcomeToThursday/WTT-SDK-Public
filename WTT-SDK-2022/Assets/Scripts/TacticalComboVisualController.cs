using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

public class TacticalComboVisualController : MonoBehaviour
{

	public const string DISABLED_TRANSFORM_NAME = "mode_000";

	public const string LIGHT_BEAM_TRANSFORM_NAME = "mode_";

	public LightComponent LightMod;

	[SerializeField]
	private float _shadowNearPlaneShift = 0.05f;

	private void Awake()
	{
		Init();
	}

	public void Init()
	{

	}

	public void SetPointOfView(EPointOfView pointOfView)
	{
	}
}
