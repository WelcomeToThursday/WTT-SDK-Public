using System;
using UnityEngine;

// Token: 0x020008F0 RID: 2288
public abstract class BaseLight : MonoBehaviour
{

	[global::MinValueAttribute(0f)]
	[global::UnityEngine.SerializeField]
	[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_Intensity")]
	protected float _intensity = 0.8f;
}