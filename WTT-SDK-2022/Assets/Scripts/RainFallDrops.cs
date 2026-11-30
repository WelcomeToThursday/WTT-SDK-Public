using UnityEngine;
using UnityEngine.Rendering;

public sealed class RainFallDrops : MonoBehaviour
{
	[SerializeField]
	[Range(0f, 1f)]
	private float _intensity = 1f;

	[SerializeField]
	[Range(0f, 1f)]
	private float _intensityThreshold = 0.001f;

	[Range(128f, 16383f)]
	public int Count = 8191;

	public Vector2 MinSize = new Vector2(0.04f, 0.15f);

	public Vector2 MaxSize = new Vector2(0.04f, 0.15f);

	[MinMaxVec2Attribute(0f, 1f, -1f)]
	public Vector2 MinMaxSideSpeed = new Vector2(0f, 1f);

	[MinMaxVec2Attribute(0f, 2f, -1f)]
	public Vector2 MinMaxDensity = new Vector2(0f, 1f);

	[SerializeField]
	private Material _close;

	[SerializeField]
	[Range(0f, 1f)]
	public float DropsAlphaClose = 0.116f;

	[SerializeField]
	[Range(0f, 1f)]
	public float MinAmbient = 0.2f;

	[SerializeField]
	[Range(0f, 1f)]
	public float MinAmbientAddition = 0.4f;

	[SerializeField]
	[Range(0f, 1f)]
	public float MinAmbientAdditionCoef;

	public float SideSpeed;

	
}
