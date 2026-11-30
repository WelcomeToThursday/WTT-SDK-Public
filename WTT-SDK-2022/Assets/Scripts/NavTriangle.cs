using System;
using System.Collections.Generic;

[Serializable]
public class NavTriangle
{
	public NavTriangle(Func<int> getId, NavPoint p1, NavPoint p2, NavPoint p3)
	{
		this.Id = getId();
		this.Position = (p1.Pos + p2.Pos + p3.Pos) / 3f;
	}

	public global::UnityEngine.Vector3 Position;
	public global::System.Collections.Generic.List<int> PosIndexes;
	public int Id;
	public global::System.Collections.Generic.List<int> EdgesIds;
	public float Size;
}
