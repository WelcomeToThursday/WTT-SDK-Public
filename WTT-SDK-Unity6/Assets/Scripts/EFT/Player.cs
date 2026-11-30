namespace EFT
{
	public class Player : global::UnityEngine.MonoBehaviour
	{
		[global::System.Serializable]
		public class ValueBlender
		{
			public float Speed;
		}

		[global::System.Serializable]
		public class BetterValueBlender : global::EFT.Player.ValueBlender
		{
		}
	}
}
