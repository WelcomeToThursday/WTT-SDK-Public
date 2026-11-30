using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class TracerSystem : MonoBehaviour
{

	public int Count = 128;

	public float Size = 0.3f;

	private int int_0;

	private int int_1;

	private Vector3[] vector3_0;

	private Vector3[] vector3_1;

	private Vector4[] vector4_0;

	private Vector2[] vector2_0;

	private Vector2[] vector2_1;

	private Color32[] color32_0;

	private int[] int_2;

	private Mesh mesh_0;

	private Vector3 vector3_2 = Vector3.zero;

	private Vector3 vector3_3 = Vector3.zero;

	private void method_0(Vector3 position)
	{
		if (!(position.x > vector3_2.x) || !(position.y > vector3_2.y) || !(position.z > vector3_2.z) || !(position.x < vector3_3.x) || !(position.y < vector3_3.y) || !(position.z < vector3_3.z))
		{
			if (position.x < vector3_2.x)
			{
				vector3_2.x = position.x - 50f;
			}
			if (position.y < vector3_2.y)
			{
				vector3_2.y = position.y - 50f;
			}
			if (position.z < vector3_2.z)
			{
				vector3_2.z = position.z - 50f;
			}
			if (position.x > vector3_3.x)
			{
				vector3_3.x = position.x + 50f;
			}
			if (position.y > vector3_3.y)
			{
				vector3_3.y = position.y + 50f;
			}
			if (position.z > vector3_3.z)
			{
				vector3_3.z = position.z + 50f;
			}
			mesh_0.bounds = new Bounds
			{
				min = vector3_2,
				max = vector3_3
			};
		}
	}
}
