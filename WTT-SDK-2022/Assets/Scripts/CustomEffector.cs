[global::System.Serializable]
public class CustomEffector : global::EFT.Animations.IEffector
{
	public global::WalkPreset AimPose;
	public float RestTransitionSpeed = 2f;
	public float RestDelay = 10f;
	public global::EFT.Animations.AnimVal RestValues;
	public global::EFT.Player.ValueBlender PoseBlender;
}
