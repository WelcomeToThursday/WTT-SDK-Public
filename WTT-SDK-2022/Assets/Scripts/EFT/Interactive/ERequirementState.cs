using System;

namespace EFT.Interactive
{
    // Token: 0x020021D7 RID: 8663
    public enum ERequirementState
    {
    	None = 0,
    	Empty = 1,
    	TransferItem = 2,
    	WorldEvent = 3,
    	NotEmpty = 4,
    	HasItem = 5,
    	WearsItem = 6,
    	EmptyOrSize = 7,
    	SkillLevel = 8,
    	Reference = 9,
    	ScavCooperation = 10,
    	Train = 11,
    	Timer = 12,
    	SecretTransferItem = 13,
    }
}