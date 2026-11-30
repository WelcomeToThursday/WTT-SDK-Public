[global::System.Serializable]
public class ShotEffector : global::EFT.Animations.IEffector
{
	public global::FitstPersonAnimations.WeaponAnimation.Effectors.Recoil.RecoilPipelineType RecoilPipeline = global::FitstPersonAnimations.WeaponAnimation.Effectors.Recoil.RecoilPipelineType.New;
	public global::EFT.Animations.OldRecoilShotEffect OldShotRecoil;
	public global::EFT.Animations.NewRecoil.NewRecoilShotEffect NewShotRecoil;

	[global::System.Serializable]
	public class RecoilShotVal
	{
		public global::ComponentType FromAxis;
		public global::Target ProcessType;
		public global::ComponentType ToAxis;
		public float IntensityMultiplicator;
	}
}
