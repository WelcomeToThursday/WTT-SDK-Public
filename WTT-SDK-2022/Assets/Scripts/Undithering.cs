using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000A06 RID: 2566
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Undithering")]
public class Undithering : MonoBehaviour
{	
	// Token: 0x04003ED1 RID: 16081
	public Shader shader;

	// Token: 0x04003ED2 RID: 16082
	public bool useTriangleBlit = true;

	// Token: 0x04003ED3 RID: 16083
	[SerializeField]
	private bool _distortion;
}
