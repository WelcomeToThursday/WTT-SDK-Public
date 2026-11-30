namespace FastAnimatorSystem
{
	public abstract class AbstractFastStateConverter<TUnityStateMachineBehaviour, TFastStateBehavior> : global::FastAnimatorSystem.IFastStateConverter
		where TUnityStateMachineBehaviour : global::UnityEngine.StateMachineBehaviour
		where TFastStateBehavior : global::FastAnimatorSystem.FastStateBehavior, new()
	{
		protected AbstractFastStateConverter()
		{
		}
	}
}
