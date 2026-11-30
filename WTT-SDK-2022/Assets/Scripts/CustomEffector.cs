[global::System.Serializable]
public class CustomEffector
{
	public global::WalkPreset AimPose;
	public float RestTransitionSpeed = 2f;
	public float RestDelay = 10f;
	public global::EFT.Animations.AnimVal RestValues;
	public global::EFT.Player.ValueBlender PoseBlender;
}
