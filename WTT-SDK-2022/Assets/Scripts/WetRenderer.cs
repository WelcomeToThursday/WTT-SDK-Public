using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public sealed class WetRenderer: global::OnRenderObjectConnector
{
	public Shader WetShader;

	[Range(0f, 1f)]
	public float Intensity;

	public Color DiffuseColor;

	public Color SpecColor;

	public float WetBias = 0.0016f;



	
}
