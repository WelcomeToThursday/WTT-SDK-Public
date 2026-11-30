using System;
using UnityEngine;

public class EnumBitMaskAttribute : PropertyAttribute
{
	public EnumBitMaskAttribute(Type aType)
	{
		this.propType = aType;
	}

	public Type propType;
}
