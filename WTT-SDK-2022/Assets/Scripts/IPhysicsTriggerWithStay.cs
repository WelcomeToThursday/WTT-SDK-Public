using UnityEngine;

public interface IPhysicsTriggerWithStay : IPhysicsTrigger
{
	void OnTriggerStayCustom(Collider enteredCollider, Collider triggerCollider);
}
