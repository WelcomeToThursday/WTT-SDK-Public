using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class DecalSystem : MonoBehaviour
{
	public int Count = 2048;

	public float SizeMin = 1f;

	public float SizeRandomRange;

	public int TileSheetRows = 1;

	public int TileSheetColumns = 1;
}
