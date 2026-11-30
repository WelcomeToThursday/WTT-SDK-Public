using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000983 RID: 2435
[ExecuteInEditMode]
public class AdvancedLight : MonoBehaviour, global::IRenderer
{
	// Token: 0x06003C80 RID: 15488 RVA: 0x00120117 File Offset: 0x0011E317
	private void OnDrawGizmos()
	{
		Gizmos.DrawIcon(base.transform.position, "AreaLight Gizmo", true);
	}

	// Token: 0x06003C81 RID: 15489 RVA: 0x00120140 File Offset: 0x0011E340
	private void OnDrawGizmosSelected()
	{
		if (!this.ShowDebugShapes)
		{
			return;
		}
		Gizmos.DrawWireMesh(this.Mesh, this.SubMesh, this._transform.position, this._transform.rotation, this._transform.lossyScale);
		Gizmos.DrawWireSphere(this._targetTransform.position, this.Radius);
		Gizmos.color = new Color(0f, 1f, 0f, 0.1f);
		Gizmos.DrawMesh(this.Mesh, this.SubMesh, this._transform.position, this._transform.rotation, this._transform.lossyScale);
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireCube(this.CubeShift, this.CubeScale);
	}

	// Token: 0x06003C82 RID: 15490 RVA: 0x0012021C File Offset: 0x0011E41C
	public void Draw(CommandBuffer buffer, Plane[] frustrumPlanes, Camera cam)
	{
		Bounds bounds = this.Mesh.bounds;
		bounds.extents = Vector3.Scale(bounds.extents, base.transform.localScale);
		bounds.center += base.transform.position;
		if (!GeometryUtility.TestPlanesAABB(frustrumPlanes, bounds) && !this.FullScreen)
		{
			return;
		}
		BlendMode blendMode = cam.allowHDR ? BlendMode.One : BlendMode.DstColor;
		BlendMode blendMode2 = cam.allowHDR ? BlendMode.One : BlendMode.Zero;
		buffer.SetGlobalFloat(this._srcBlendID, (float)blendMode);
		buffer.SetGlobalFloat(this._dstBlendID, (float)blendMode2);
		this._material.SetVector(this._lightPositionPropertyID, this._targetTransform.position);
		this._material.SetVector(this._lightDirectionPropertyID, this._targetTransform.forward);
		buffer.DrawMesh(this.Mesh, base.transform.localToWorldMatrix, this._material, this.SubMesh, 0);
	}

	// Token: 0x04003B00 RID: 15104
	public Shader Shader;

	// Token: 0x04003B01 RID: 15105
	public AdvancedLight.LightTypeEnum LightType;

	// Token: 0x04003B02 RID: 15106
	public Mesh Mesh;

	// Token: 0x04003B03 RID: 15107
	public int SubMesh;

	// Token: 0x04003B04 RID: 15108
	public Transform LightPosition;

	// Token: 0x04003B05 RID: 15109
	[ColorUsage(false, true)]
	public Color Color;

	// Token: 0x04003B06 RID: 15110
	public float Radius;

	// Token: 0x04003B07 RID: 15111
	public AdvancedLight.ShadingTypeEnum ShadingType;

	// Token: 0x04003B08 RID: 15112
	public bool ShowDebugShapes;

	// Token: 0x04003B09 RID: 15113
	public Transform CubeControlHelper;

	// Token: 0x04003B0A RID: 15114
	public bool FullScreen;

	// Token: 0x04003B0B RID: 15115
	[HideInInspector]
	public Vector3 CubeScale = AdvancedLight.VectorOne;

	// Token: 0x04003B0C RID: 15116
	[HideInInspector]
	public Vector3 CubeShift = AdvancedLight.VectorZero;

	// Token: 0x04003B0D RID: 15117
	private Material _material;

	// Token: 0x04003B0E RID: 15118
	private Transform _transform;

	// Token: 0x04003B0F RID: 15119
	private Transform _targetTransform;

	// Token: 0x04003B10 RID: 15120
	private int _lightPositionPropertyID;

	// Token: 0x04003B11 RID: 15121
	private int _lightDirectionPropertyID;

	// Token: 0x04003B12 RID: 15122
	private int _srcBlendID;

	// Token: 0x04003B13 RID: 15123
	private int _dstBlendID;

	// Token: 0x04003B17 RID: 15127
	private static readonly Vector3 VectorOne = Vector3.one;

	// Token: 0x04003B18 RID: 15128
	private static readonly Vector3 VectorZero = Vector3.zero;

	// Token: 0x02000984 RID: 2436
	public enum LightTypeEnum
	{
		// Token: 0x04003B1F RID: 15135
		Point,
		// Token: 0x04003B20 RID: 15136
		Directional
	}

	// Token: 0x02000985 RID: 2437
	public enum ShadingTypeEnum
	{
		// Token: 0x04003B22 RID: 15138
		Diffuse,
		// Token: 0x04003B23 RID: 15139
		Specular,
		// Token: 0x04003B24 RID: 15140
		DiffuseAndSpecular
	}
}