using System;

public class ScriptOrder : Attribute
{
	public ScriptOrder(int order)
	{
		this.Order = order;
	}

	public readonly int Order;
}
