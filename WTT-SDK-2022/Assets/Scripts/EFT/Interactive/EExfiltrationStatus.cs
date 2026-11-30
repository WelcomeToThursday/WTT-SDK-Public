using System;

namespace EFT.Interactive
{
    // Token: 0x020021CE RID: 8654
    public enum EExfiltrationStatus : byte
    {
    	NotPresent = 1,
    	UncompleteRequirements = 2,
    	Countdown = 3,
    	RegularMode = 4,
    	Pending = 5,
    	AwaitsManualActivation = 6,
    	Hidden = 7,
    }
}