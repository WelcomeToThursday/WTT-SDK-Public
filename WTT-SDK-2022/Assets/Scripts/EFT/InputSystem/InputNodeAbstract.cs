namespace EFT.InputSystem
{
	public abstract class InputNodeAbstract : global::Sirenix.OdinInspector.SerializedMonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::System.Collections.Generic.List<global::EFT.InputSystem.InputNode> _children = new global::System.Collections.Generic.List<global::EFT.InputSystem.InputNode>();
	}
}
