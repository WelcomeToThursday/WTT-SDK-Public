namespace EFT.Interactive
{
	[global::UnityEngine.DisallowMultipleComponent]
	public sealed class TransitPoint : global::UnityEngine.MonoBehaviour, global::IPhysicsTrigger, global::EFT.IInteractive
	{

		public string Description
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
