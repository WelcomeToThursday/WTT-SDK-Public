namespace Cutscene
{
	public class ULipSyncCurvesPlayer : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::uLipSync.uLipSyncBakedDataPlayer _player;
		[global::UnityEngine.SerializeField]
		private global::uLipSync.uLipSyncBlendShape _blendShape;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;
		[global::UnityEngine.SerializeField]
		private float _minCurvesDuration = 0.01f;
	}
}
