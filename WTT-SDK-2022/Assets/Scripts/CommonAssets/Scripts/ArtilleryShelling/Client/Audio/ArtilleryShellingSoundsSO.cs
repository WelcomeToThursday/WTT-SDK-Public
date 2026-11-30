namespace CommonAssets.Scripts.ArtilleryShelling.Client.Audio
{
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "Scriptable objects/Audio/ArtilleryShellingSounds", fileName = "ArtilleryShellingSounds")]
	public class ArtilleryShellingSoundsSO : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.HeaderAttribute("Shell Whistle")]
		public global::EFT.AudioMultipleClipContainer shellWhistleLoop;
		public global::UnityEngine.Vector2 whistleVolumeRange = new global::UnityEngine.Vector2(0.25f, 0.4f);
		public global::UnityEngine.Vector2 whistlePitchRange = new global::UnityEngine.Vector2(0.8f, 0.85f);
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float shellWhistleDopplerLevel = 0.7f;
		public global::UnityEngine.AnimationCurve whistleRolloffCurve;
		[global::UnityEngine.HeaderAttribute("MortarShot")]
		[global::UnityEngine.SpaceAttribute]
		public global::EFT.AudioMultipleClipContainer mortarShots;
		public global::UnityEngine.Vector2 mortarShotPitchRange = new global::UnityEngine.Vector2(0.85f, 1.15f);
	}
}
