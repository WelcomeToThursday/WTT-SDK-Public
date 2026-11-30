using System;

namespace EFT.Game.Spawning
{
	// Token: 0x02001BAB RID: 7083
	public enum ActionIfNotEnoughPoints
	{
		ReturnFoundPoints = 0,
		ReturnNothing = 1,
		DuplicateIfAtLeastOne = 2,
		FillWithDiscardedPointsAndDuplicates = 3,
	}
}
