using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000990 RID: 2448
public class TextureDecalsPainter : MonoBehaviour
{
	// Token: 0x040039A4 RID: 14756
	[SerializeField]
	[Header("Render textures settings")]
	private PowOfTwoDimensions _renderTexDimension;

	// Token: 0x040039A5 RID: 14757
	[SerializeField]
	private DepthSize _renderTexDepthSize;

	// Token: 0x040039A6 RID: 14758
	[SerializeField]
	[Header("Shaders")]
	private Shader _drawInterceptionShader;

	// Token: 0x040039A7 RID: 14759
	[SerializeField]
	private Shader _blitShader;

	// Token: 0x040039A8 RID: 14760
	[SerializeField]
	[Header("Textures")]
	private Texture2D _bloodDecalTexture;

	// Token: 0x040039A9 RID: 14761
	[SerializeField]
	private Texture2D _vestDecalTexture;

	// Token: 0x040039AA RID: 14762
	[SerializeField]
	private Texture2D _backDecalTexture;

	// Token: 0x040039AB RID: 14763
	[Header("Decal settings")]
	[SerializeField]
	private float _projectorHeight;

	// Token: 0x040039AC RID: 14764
	[SerializeField]
	[MinMaxVec2Attribute(0f, 0.5f, -1f)]
	private Vector2 _decalSize;

}
