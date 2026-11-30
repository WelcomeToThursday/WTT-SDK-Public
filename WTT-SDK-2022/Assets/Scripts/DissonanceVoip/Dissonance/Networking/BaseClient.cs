namespace Dissonance.Networking
{
	public abstract class BaseClient<TServer, TClient, TPeer> : global::Dissonance.Networking.Client.IClient<TPeer>
	{
		protected BaseClient(global::Dissonance.Networking.ICommsNetworkState network)
		{
		}

	}
}
