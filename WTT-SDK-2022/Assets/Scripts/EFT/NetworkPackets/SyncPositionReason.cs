using System;

namespace EFT.NetworkPackets
{
	// Token: 0x02001747 RID: 5959
	public enum SyncPositionReason
	{
		Speed = 0,
		Stuck = 1,
		Lift = 2,
		PacketsQueue = 3,
		NanInfinity = 4,
	}
}
