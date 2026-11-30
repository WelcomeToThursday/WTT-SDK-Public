namespace EFT
{
	public interface IEftSession : global::EFT.Repairing.IRepairController, global::EFT.IMatchmakerSession<global::EFT.RaidSettings>, global::EFT.IProfileSession, global::IBackendSession, global::EFT.IClientSession, global::EFT.Trading.ITradingSession, global::EFT.IImageLoader, global::EFT.ISocial, global::EFT.IQuestSession, global::EFT.ILocalizationLoader
	{
	}
}
