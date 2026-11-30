namespace EFT
{
	public interface IClientSession : global::IBackendSession, global::EFT.Trading.ITradingSession, global::EFT.IImageLoader, global::EFT.ISocial, global::EFT.IProfileSession, global::EFT.IQuestSession
	{
	}
}
