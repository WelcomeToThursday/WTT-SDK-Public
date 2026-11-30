using System;
using UnityEngine;

public class PhysicsTriggerHandler : MonoBehaviour, IPhysicsTrigger
{
	public Collider trigger;

	public string Description => "PhysicsTriggerHandler";

	bool IPhysicsTrigger.enabled
	{
		get
		{
			return base.enabled;
		}
		set
		{
			base.enabled = value;
		}
	}

	public event Action<Collider> OnTriggerEnter;

	public event Action<Collider> OnTriggerExit;

	private void Awake()
	{
		if (trigger == null)
		{
			trigger = GetComponent<Collider>();
		}
	}

	void IPhysicsTrigger.OnTriggerEnter(Collider col)
	{
		if (base.enabled)
		{
			OnTriggerEnter?.Invoke(col);
		}
	}

	void IPhysicsTrigger.OnTriggerExit(Collider col)
	{
		if (base.enabled)
		{
			OnTriggerExit?.Invoke(col);
		}
	}

	private void OnDestroy()
	{
		OnTriggerEnter = null;
		OnTriggerExit = null;
	}
}
