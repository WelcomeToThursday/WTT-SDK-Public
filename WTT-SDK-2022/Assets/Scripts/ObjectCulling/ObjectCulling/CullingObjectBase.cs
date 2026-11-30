namespace ObjectCulling
{
	public abstract class CullingObjectBase : global::UnityEngine.MonoBehaviour, global::ObjectCulling.ICullable
	{
		public abstract global::UnityEngine.Vector3 Position { get; }

		public abstract void SetVisibility(bool isVisible);

		public abstract void CustomUpdate();
	}
}
