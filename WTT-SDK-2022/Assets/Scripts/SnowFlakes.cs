using UnityEngine;
using UnityEngine.Rendering;

public sealed class SnowFlakes : MonoBehaviour
{

	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Color DefaultColor = new global::UnityEngine.Color(0.1f, 0.1f, 0.1f, 1f);
	[global::UnityEngine.SerializeField]
	public global::UnityEngine.Vector2 FlakesSizeMin = new global::UnityEngine.Vector2(0.021f, 0.0251f);
	[global::UnityEngine.SerializeField]
	public global::UnityEngine.Vector2 FlakesSizeMax = new global::UnityEngine.Vector2(0.041f, 0.0451f);
	[global::UnityEngine.RangeAttribute(0f, 1f)]
	public float FlakesFarSizeFactor = 1f;
	[global::UnityEngine.RangeAttribute(0f, 1f)]
	public float StormSideSpeed = 0.03f;
	[global::MinMaxVec2Attribute(0f, 1f, -1f)]
	public global::UnityEngine.Vector2 MinMaxSideSpeed = global::UnityEngine.Vector2.up;
	[global::UnityEngine.RangeAttribute(0f, 1f)]
	public float DropsAlphaClose = 0.116f;
	[global::UnityEngine.RangeAttribute(0f, 1f)]
	public float MinAmbient = 0.2f;
	[global::UnityEngine.RangeAttribute(0f, 1f)]
	public float MinAmbientAddition = 0.4f;
	[global::UnityEngine.RangeAttribute(0f, 1f)]
	public float MinAmbientAdditionCoef;

	public Material Close;

	public Material Far;

	public float Intensity;
	[global::UnityEngine.RangeAttribute(0f, 1f)]
	public float MinIntensity;
	[global::UnityEngine.RangeAttribute(1f, 2f)]
	public int Layers = 1;

	
}
