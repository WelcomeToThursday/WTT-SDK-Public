using System;

namespace EFT.Interactive
{
    // Token: 0x02001E28 RID: 7720
    [global::System.Flags]
    public enum EDoorState : byte
    {
    	None = 0,
    	Locked = 1,
    	Shut = 2,
    	Open = 4,
    	Interacting = 8,
    	Breaching = 16,
    	Sealed = 32,
    	SealingInteraction = 64,
    	UnsealingInteraction = 128,
    }
}