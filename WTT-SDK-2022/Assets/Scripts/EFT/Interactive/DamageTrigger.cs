namespace EFT.Interactive
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Collider))]
	public abstract class DamageTrigger : global::UnityEngine.MonoBehaviour, global::IPhysicsTriggerWithStay, global::IPhysicsTrigger
	{

		void IPhysicsTriggerWithStay.OnTriggerStayCustom(global::UnityEngine.Collider enteredCollider, global::UnityEngine.Collider triggerCollider)
		{
		}

		public virtual string Description
		{
			get
			{
				return default;
			}
		}

		public void OnTriggerEnter(global::UnityEngine.Collider col)
		{
		}

		public void OnTriggerExit(global::UnityEngine.Collider col)
		{
		}
	}
}
