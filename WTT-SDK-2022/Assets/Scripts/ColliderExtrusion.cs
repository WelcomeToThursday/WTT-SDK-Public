using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColliderExtrusion : MonoBehaviour
{
	[SerializeField]
	private Collider _collider;

	[SerializeField]
	private float _castHalo;

	[SerializeField]
	private LayerMask _castMask;

	private Collider[] _neighboursColliders = new Collider[16];

	private int _neighboursCount;

	private float _castRadius;

	private Vector3 _depenetration;

	private WaitForEndOfFrame _waitForEndOfFrame = new WaitForEndOfFrame();

	private HashSet<int> _ignoredColliders = new HashSet<int>();

	public Collider Collider => _collider;

	public void Init(LayerMask castMask)
	{
		_castMask = castMask;
	}

	public void SetCollider(Collider newCollider)
	{
		if (newCollider != null)
		{
			_collider = newCollider;
		}
	}

	private void CalculateCastRadius()
	{
		Bounds bounds = _collider.bounds;
		_castRadius = Mathf.Max(Mathf.Max(bounds.extents.x, bounds.extents.y), bounds.extents.z) + _castHalo;
	}

	public void AddIgnoredCollider(Collider collider)
	{
		_ignoredColliders.Add(collider.GetHashCode());
	}

	public void RemoveIgnoredCollider(Collider collider)
	{
		_ignoredColliders.Remove(collider.GetHashCode());
	}

	private bool IsColliderIgnored(Collider collider)
	{
		if (!(collider == _collider))
		{
			return _ignoredColliders.Contains(collider.GetHashCode());
		}
		return true;
	}

	public void Calculate()
	{
		Transform transform = _collider.transform;
		Calculate(transform.position, transform.rotation);
	}

	public void CalculateThroughMotion(Vector3 motion)
	{
		Transform transform = _collider.transform;
		Calculate(transform.position + motion, transform.rotation);
	}

	public IEnumerator CalculateCoroutine(Vector3 position)
	{
		Vector3 vector = position;
		RefreshNeighbours(vector, Vector3.zero);
		int num = 0;
		for (int i = 0; i < _neighboursCount; i++)
		{
			Collider collider = _neighboursColliders[i];
			if (!IsColliderIgnored(collider))
			{
				if (Physics.ComputePenetration(_collider, vector, _collider.transform.rotation, collider, collider.transform.position, collider.transform.rotation, out var direction, out var distance))
				{
					vector += direction * (distance + 0.001f);
					num++;
				}
				yield return _waitForEndOfFrame;
			}
		}
		if (num > 0)
		{
			_depenetration = vector - position;
		}
		else
		{
			_depenetration = Vector3.zero;
		}
	}

	public void Calculate(Vector3 position, Quaternion rotation, float depenetrationModification = 0.001f)
	{
		RefreshNeighbours(position, Vector3.zero);
		_depenetration = CalculateDepenetration(position, rotation, depenetrationModification);
	}

	public void RefreshNeighbours(Vector3 position, Vector3 motion)
	{
		CalculateCastRadius();
		Vector3 position2 = position + (_collider.bounds.center - _collider.transform.position) + motion / 2f;
		_neighboursCount = Physics.OverlapSphereNonAlloc(position2, _castRadius + motion.magnitude / 2f, _neighboursColliders, _castMask, QueryTriggerInteraction.Ignore);
	}

	public Vector3 CalculateDepenetration(Vector3 position, Quaternion rotation, float depenetrationModification = 0.001f)
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < _neighboursCount; i++)
		{
			Collider collider = _neighboursColliders[i];
			if (!IsColliderIgnored(collider) && Physics.ComputePenetration(_collider, position, rotation, collider, collider.transform.position, collider.transform.rotation, out var direction, out var distance))
			{
				zero += direction * (distance + depenetrationModification);
			}
		}
		return zero;
	}

	public Vector3 GetDepenetration()
	{
		return _depenetration;
	}
}
