using System;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A87 RID: 6791
	public enum EItemAttributeId
	{
		[global::EFT.JsonEnumNameAttribute("Undefined")]
		Undefined = 0,
		[global::EFT.JsonEnumNameAttribute("ArmorZone")]
		ArmorZone = 1,
		[global::EFT.JsonEnumNameAttribute("Ricochet")]
		Ricochet = 2,
		[global::EFT.JsonEnumNameAttribute("ArmorClass")]
		ArmorClass = 3,
		[global::EFT.JsonEnumNameAttribute("ArmorMaterial")]
		ArmorMaterial = 4,
		[global::EFT.JsonEnumNameAttribute("ChangeMovementSpeed")]
		ChangeMovementSpeed = 5,
		[global::EFT.JsonEnumNameAttribute("ChangeTurningSpeed")]
		ChangeTurningSpeed = 6,
		[global::EFT.JsonEnumNameAttribute("Ergonomics")]
		Ergonomics = 7,
		[global::EFT.JsonEnumNameAttribute("Mastering")]
		Mastering = 8,
		[global::EFT.JsonEnumNameAttribute("ArmorPoints")]
		ArmorPoints = 9,
		[global::EFT.JsonEnumNameAttribute("CompatibleWith")]
		CompatibleWith = 10,
		[global::EFT.JsonEnumNameAttribute("Weight")]
		Weight = 11,
		[global::EFT.JsonEnumNameAttribute("ContainerSize")]
		ContainerSize = 12,
		[global::EFT.JsonEnumNameAttribute("Size")]
		Size = 13,
		[global::EFT.JsonEnumNameAttribute("MoneySum")]
		MoneySum = 14,
		[global::EFT.JsonEnumNameAttribute("KeyUses")]
		KeyUses = 15,
		[global::EFT.JsonEnumNameAttribute("Keys")]
		Keys = 16,
		[global::EFT.JsonEnumNameAttribute("UseTime")]
		UseTime = 17,
		[global::EFT.JsonEnumNameAttribute("Nickname")]
		Nickname = 18,
		[global::EFT.JsonEnumNameAttribute("Side")]
		Side = 19,
		[global::EFT.JsonEnumNameAttribute("Level")]
		Level = 20,
		[global::EFT.JsonEnumNameAttribute("DeathTime")]
		DeathTime = 21,
		[global::EFT.JsonEnumNameAttribute("Status")]
		Status = 22,
		[global::EFT.JsonEnumNameAttribute("Weapon")]
		Weapon = 23,
		[global::EFT.JsonEnumNameAttribute("KnifeHitRadius")]
		KnifeHitRadius = 24,
		[global::EFT.JsonEnumNameAttribute("KnifeHitSlashDam")]
		KnifeHitSlashDam = 25,
		[global::EFT.JsonEnumNameAttribute("KnifeHitStabDam")]
		KnifeHitStabDam = 26,
		[global::EFT.JsonEnumNameAttribute("HpResource")]
		HpResource = 27,
		[global::EFT.JsonEnumNameAttribute("MaxDurability")]
		MaxDurability = 28,
		[global::EFT.JsonEnumNameAttribute("Durability")]
		Durability = 29,
		[global::EFT.JsonEnumNameAttribute("BulletSpeed")]
		BulletSpeed = 30,
		[global::EFT.JsonEnumNameAttribute("Caliber")]
		Caliber = 31,
		[global::EFT.JsonEnumNameAttribute("CenterOfImpact")]
		CenterOfImpact = 32,
		[global::EFT.JsonEnumNameAttribute("Recoil")]
		Recoil = 33,
		[global::EFT.JsonEnumNameAttribute("HeavyBleedingDelta")]
		HeavyBleedingDelta = 71,
		[global::EFT.JsonEnumNameAttribute("LightBleedingDelta")]
		LightBleedingDelta = 72,
		[global::EFT.JsonEnumNameAttribute("MaxAmmoDamage")]
		MaxAmmoDamage = 90,
		[global::EFT.JsonEnumNameAttribute("AmmoProjectileCount")]
		AmmoProjectileCount = 91,
		[global::EFT.JsonEnumNameAttribute("AmmoPenetrationPower")]
		AmmoPenetrationPower = 92,
		[global::EFT.JsonEnumNameAttribute("MaxCount")]
		MaxCount = 34,
		[global::EFT.JsonEnumNameAttribute("LoadUnloadSpeed")]
		LoadUnloadSpeed = 35,
		[global::EFT.JsonEnumNameAttribute("CheckTimeSpeed")]
		CheckTimeSpeed = 36,
		[global::EFT.JsonEnumNameAttribute("MinCheckLevel")]
		MinCheckLevel = 37,
		[global::EFT.JsonEnumNameAttribute("RaidModdable")]
		RaidModdable = 38,
		[global::EFT.JsonEnumNameAttribute("EffectiveDistance")]
		EffectiveDistance = 39,
		[global::EFT.JsonEnumNameAttribute("Loudness")]
		Loudness = 40,
		[global::EFT.JsonEnumNameAttribute("Accuracy")]
		Accuracy = 41,
		[global::EFT.JsonEnumNameAttribute("Velocity")]
		Velocity = 42,
		[global::EFT.JsonEnumNameAttribute("SightingRange")]
		SightingRange = 43,
		[global::EFT.JsonEnumNameAttribute("OpticCrate")]
		OpticCrate = 57,
		[global::EFT.JsonEnumNameAttribute("BipodRecoilMultiplier")]
		BipodRecoilMultiplier = 93,
		[global::EFT.JsonEnumNameAttribute("Resource")]
		Resource = 44,
		[global::EFT.JsonEnumNameAttribute("FoodResource")]
		FoodResource = 55,
		[global::EFT.JsonEnumNameAttribute("FuelResource")]
		FuelResource = 56,
		[global::EFT.JsonEnumNameAttribute("PoisonedWeapon")]
		PoisonedWeapon = 58,
		[global::EFT.JsonEnumNameAttribute("ExplosionDelay")]
		ExplosionDelay = 45,
		[global::EFT.JsonEnumNameAttribute("MaximumThrowDamag")]
		MaximumThrowDamage = 46,
		[global::EFT.JsonEnumNameAttribute("ExplosionDistance")]
		ExplosionDistance = 47,
		[global::EFT.JsonEnumNameAttribute("FragmentsCount")]
		FragmentsCount = 48,
		[global::EFT.JsonEnumNameAttribute("RecoilUp")]
		RecoilUp = 49,
		[global::EFT.JsonEnumNameAttribute("RecoilBack")]
		RecoilBack = 50,
		[global::EFT.JsonEnumNameAttribute("WeaponFireType")]
		WeaponFireType = 51,
		[global::EFT.JsonEnumNameAttribute("AmmoCaliber")]
		AmmoCaliber = 52,
		[global::EFT.JsonEnumNameAttribute("FireRate")]
		FireRate = 53,
		[global::EFT.JsonEnumNameAttribute("EffectiveDist")]
		EffectiveDist = 54,
		[global::EFT.JsonEnumNameAttribute("SingleFireRate")]
		SingleFireRate = 61,
		[global::EFT.JsonEnumNameAttribute("BlindnessProtection")]
		BlindnessProtection = 60,
		[global::EFT.JsonEnumNameAttribute("DurabilityBurn")]
		DurabilityBurn = 65,
		[global::EFT.JsonEnumNameAttribute("MalfMisfireChance")]
		MalfMisfireChance = 66,
		[global::EFT.JsonEnumNameAttribute("MalfFeedChance")]
		MalfFeedChance = 67,
		[global::EFT.JsonEnumNameAttribute("HeatFactor")]
		HeatFactor = 73,
		[global::EFT.JsonEnumNameAttribute("CoolFactor")]
		CoolFactor = 74,
		[global::EFT.JsonEnumNameAttribute("PyrotechnicDelay")]
		PyrotechnicDelay = 68,
		[global::EFT.JsonEnumNameAttribute("LimitedDiscard")]
		LimitedDiscard = 69,
		[global::EFT.JsonEnumNameAttribute("CanBeUsedInRaid")]
		CanBeUsedInRaid = 75,
		[global::EFT.JsonEnumNameAttribute("RepairKitResource")]
		RepairResource = 76,
		[global::EFT.JsonEnumNameAttribute("MalfunctionProtectionsCommonBuff")]
		MalfunctionProtectionCommonBuff = 77,
		[global::EFT.JsonEnumNameAttribute("WeaponSpreadCommonBuff")]
		WeaponSpreadCommonBuff = 78,
		[global::EFT.JsonEnumNameAttribute("DamageReductionCommonBuff")]
		DamageReductionCommonBuff = 79,
		[global::EFT.JsonEnumNameAttribute("MalfunctionProtectionsRareBuff")]
		MalfunctionProtectionRareBuff = 80,
		[global::EFT.JsonEnumNameAttribute("WeaponSpreadRareBuff")]
		WeaponSpreadRareBuff = 81,
		[global::EFT.JsonEnumNameAttribute("DamageReductionRareBuff")]
		DamageReductionRareBuff = 82,
		[global::EFT.JsonEnumNameAttribute("ArmorType")]
		ArmorType = 83,
		[global::EFT.JsonEnumNameAttribute("DestroyedAfterUnpacking")]
		DestroyedAfterUnpacking = 84,
		[global::EFT.JsonEnumNameAttribute("EncodeState")]
		EncodeState = 85,
		[global::EFT.JsonEnumNameAttribute("UsedInRaid")]
		UsedInRaid = 86,
		[global::EFT.JsonEnumNameAttribute("CannotDroppedInRaid")]
		CannotDroppedInRaid = 87,
		[global::EFT.JsonEnumNameAttribute("ArmorPlate")]
		ArmorPlate = 88,
		[global::EFT.JsonEnumNameAttribute("CompatibleWithArmor")]
		CompatibleWithArmor = 89,
		[global::EFT.JsonEnumNameAttribute("AvailableOnlyInRaid")]
		SecretExitRequirementComponent = 94,
		[global::EFT.JsonEnumNameAttribute("UnlockAtRagfair")]
		UnlockAtRagfair = 95,
	}
}
