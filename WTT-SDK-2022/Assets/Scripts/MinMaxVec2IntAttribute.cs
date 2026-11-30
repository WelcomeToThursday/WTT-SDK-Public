using UnityEngine;

public class MinMaxVec2IntAttribute : PropertyAttribute
{
	public MinMaxVec2IntAttribute(int min, int max)
	{
		this.Min = min;
		this.Max = max;
	}

	public readonly float Min;

	public readonly float Max;
}
