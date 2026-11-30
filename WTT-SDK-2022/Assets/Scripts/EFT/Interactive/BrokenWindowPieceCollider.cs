using System;
using UnityEngine;

namespace EFT.Interactive
{
	public sealed class BrokenWindowPieceCollider : MonoBehaviour, global::IPhysicsTriggerWithStay, global::IPhysicsTrigger
	{
		public BoxCollider Collider;

		public string Description => "BrokenWindowPieceCollider";

		public event Action<Vector3, Vector3> OnPlayerCollision;

		void IPhysicsTriggerWithStay.OnTriggerStayCustom(global::UnityEngine.Collider enteredCollider, global::UnityEngine.Collider triggerCollider)
		{
		}

		public void OnTriggerEnter(global::UnityEngine.Collider col)
		{
		}

		public void OnTriggerExit(global::UnityEngine.Collider col)
		{
		}
	}
}
