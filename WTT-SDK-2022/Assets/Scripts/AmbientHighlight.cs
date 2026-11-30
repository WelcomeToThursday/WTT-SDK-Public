using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;


[global::ScriptOrder(19100)]
public class AmbientHighlight: global::OnRenderObjectConnector
{
	[Serializable]
	private struct AmbientDirectionalLight
	{
		public Transform LightTransform;

		public Color Color;

		public float Intensity;
	}

	public enum StencilType
	{
		Static = 0,
		Characters = 1,
		Hands = 2
	}

	[Serializable]
	private class HighlightSettings
	{
		public float HighlightMinMultiplier = 0.2f;

		public float HighlightMaxMultiplier = 1.7f;

		public AnimationCurve HighlightIntensityCurve = new AnimationCurve(new Keyframe(-1f, 0f), new Keyframe(0f, 0f), new Keyframe(0.3f, 1f));

		public global::AmbientHighlight.StencilType StencilTypeToUse = global::AmbientHighlight.StencilType.Hands;

	}

	[global::UnityEngine.SerializeField]
	private float AmbientBlur = 1f;

	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Material AmbientMaterial;

	[SerializeField]
	private global::AmbientHighlight.HighlightSettings[] _highlightSettings = new HighlightSettings[0];

	[SerializeField]
	private global::AmbientHighlight.AmbientDirectionalLight[] _additionalLights;




}
