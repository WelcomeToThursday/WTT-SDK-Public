using System;
using UnityEngine;

// Token: 0x0200042A RID: 1066
[Serializable]
public class BotLocationModifier
{
    // Token: 0x06001E21 RID: 7713 RVA: 0x00090E04 File Offset: 0x0008F004
    public void Validate()
    {
        this.ValidateVal(ref this.AccuracySpeed);
        this.ValidateVal(ref this.Scattering);
        this.ValidateVal(ref this.GainSight);
        this.ValidateVal(ref this.MarksmanAccuratyCoef);
        this.ValidateVal(ref this.VisibleDistance);
        this.ValidateVal(ref this.DistToSleep);
        this.ValidateVal(ref this.DistToActivate);
    }

    // Token: 0x06001E22 RID: 7714 RVA: 0x00090E87 File Offset: 0x0008F087
    private void ValidateVal(ref float val)
    {
        if (val <= 0.001f)
        {
            Debug.LogError("Wrong location map modification parameter in taxonomy. fix it manually!");
            val = 1f;
        }
    }

    // Token: 0x040017CD RID: 6093
    public float AccuracySpeed = 1f;

    // Token: 0x040017CE RID: 6094
    public float Scattering = 1f;

    // Token: 0x040017CF RID: 6095
    public float GainSight = 1f;

    // Token: 0x040017D0 RID: 6096
    public float MarksmanAccuratyCoef = 1f;

    // Token: 0x040017D1 RID: 6097
    public float VisibleDistance = 1f;

    // Token: 0x040017D3 RID: 6099
    public float DistToSleep = 240f;

    // Token: 0x040017D4 RID: 6100
    public float DistToActivate = 220f;

	public float LeaveDist = 300f;

    // Token: 0x040017D5 RID: 6101
    public float DistToPersueAxemanCoef = 1f;


	public float MinExfiltrationTime;
	public float MaxExfiltrationTime;
	public global::AdditionalHostilitySettings[] AdditionalHostilitySettings;
	public float LockSpawnStartTime = 10f;
	public float LockSpawnStartTimePvE = 10f;
	public float LockSpawnStepTime = 50f;
	public float LockSpawnStepTimePvE = 50f;
	public float LockSpawnCheckRadius = 150f;
	public float LockSpawnCheckRadiusPvE = 150f;
	public int NonWaveSpawnBotsLimitPerPlayer = 10;
	public int NonWaveSpawnBotsLimitPerPlayerPvE = 15;
	public float FogVisibilitySpeedCoef;
	public float FogVisibilityDistanceCoef;
	public float RainVisibilitySpeedCoef;
	public float RainVisibilityDistanceCoef;
	public bool IgnoreGreenAcidFollowPlayerEvent;
}