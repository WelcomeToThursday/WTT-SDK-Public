using System;

using UnityEngine;
using UnityEngine.Profiling;

public class DepthPhotograper : MonoBehaviour, global::IPrecipitation
{
	[SerializeField]
	private PowOfTwoDimensions _depthTextureDimension = PowOfTwoDimensions._4096;

	[SerializeField]
	private float _yBias;

	[SerializeField]
	private RenderTexture _depthRT;

	

	
}
