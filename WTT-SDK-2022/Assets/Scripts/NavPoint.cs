using System;
using UnityEngine;

[Serializable]
public class NavPoint
{
	public NavPoint(int id, Vector3 pos)
	{
		this.Id = id;
		this.Pos = pos;
	}

	public int Id;
	public int AreaId;

	public bool IsValid = true;

	public Vector3 Pos;
}
