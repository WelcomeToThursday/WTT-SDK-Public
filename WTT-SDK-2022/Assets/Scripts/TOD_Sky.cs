using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Xml;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020000BC RID: 188
[RequireComponent(typeof(TOD_Resources))]
[ExecuteInEditMode]
[RequireComponent(typeof(TOD_Components))]
public class TOD_Sky : global::MonoBehaviourSingleton<global::TOD_Sky>, global::ITODSky
{

	// Token: 0x0400041F RID: 1055
	public TOD_ColorSpaceType ColorSpace;

	// Token: 0x04000420 RID: 1056
	public TOD_ColorRangeType ColorRange;

	// Token: 0x04000421 RID: 1057
	public TOD_SkyQualityType SkyQuality;

	// Token: 0x04000422 RID: 1058
	public TOD_CloudQualityType CloudQuality = TOD_CloudQualityType.Bumped;

	// Token: 0x04000423 RID: 1059
	public TOD_MeshQualityType MeshQuality = TOD_MeshQualityType.High;


	[field: global::UnityEngine.SerializeField]
	public global::TOD_CycleParameters Cycle { get; set; }

	// Token: 0x04000425 RID: 1061
	public TOD_WorldParameters World;


	[field: global::UnityEngine.SerializeField]
	public global::TOD_AtmosphereParameters Atmosphere { get; set; }

	// Token: 0x04000427 RID: 1063
	public TOD_DayParameters Day;

	// Token: 0x04000428 RID: 1064
	public TOD_NightParameters Night;

	// Token: 0x04000429 RID: 1065
	public TOD_SunParameters Sun;

	// Token: 0x0400042A RID: 1066
	public TOD_MoonParameters Moon;

	// Token: 0x0400042B RID: 1067
	public TOD_StarParameters Stars;

	// Token: 0x0400042D RID: 1069
	public TOD_LightParameters Light;

	// Token: 0x0400042E RID: 1070
	public TOD_FogParameters Fog;

	// Token: 0x0400042F RID: 1071
	public TOD_AmbientParameters Ambient;

	// Token: 0x04000430 RID: 1072
	public TOD_ReflectionParameters Reflection;

	// Token: 0x04000458 RID: 1112
	[Tooltip("sLerp debug rotation speed")]
	public float rotationSpeed = 1f;
}
