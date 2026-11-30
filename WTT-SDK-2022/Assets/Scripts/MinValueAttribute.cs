using UnityEngine;

public class MinValueAttribute : PropertyAttribute
{
	public MinValueAttribute(float min)
	{
		this.min = min;
	}

	public float min;
}
