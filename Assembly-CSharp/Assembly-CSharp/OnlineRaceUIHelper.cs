using System;
using UnityEngine;

// Token: 0x020002AE RID: 686
public static class OnlineRaceUIHelper
{
	// Token: 0x06001396 RID: 5014 RVA: 0x0007CDE4 File Offset: 0x0007AFE4
	public static int GetCurrentDisplayBonus()
	{
		return OnlineRaceUIHelper.GetDisplayBonusForStreak(OnlineRaceManager.Instance.GetOnlineRaceTotalStreak());
	}

	// Token: 0x06001397 RID: 5015 RVA: 0x0007CDF8 File Offset: 0x0007AFF8
	public static int GetPreviousDisplayBonus()
	{
		int num = OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() - 1;
		if (num < 0)
		{
			num = 0;
		}
		return OnlineRaceUIHelper.GetDisplayBonusForStreak(num);
	}

	// Token: 0x06001398 RID: 5016 RVA: 0x0007CE24 File Offset: 0x0007B024
	public static int GetDisplayBonusForStreak(int streak)
	{
		float multiplierForStreak = OnlineRaceManager.Instance.GetMultiplierForStreak(streak);
		return Mathf.RoundToInt(multiplierForStreak * 100f);
	}

	// Token: 0x06001399 RID: 5017 RVA: 0x0007CE4C File Offset: 0x0007B04C
	public static float GetCurrentMultiplier()
	{
		float multiplier = OnlineRaceManager.Instance.Multiplier;
		return 1f + multiplier;
	}

	// Token: 0x0600139A RID: 5018 RVA: 0x0007CE70 File Offset: 0x0007B070
	public static float GetMultiplierForStreak(int streak)
	{
		float multiplierForStreak = OnlineRaceManager.Instance.GetMultiplierForStreak(streak);
		return 1f + multiplierForStreak;
	}

	// Token: 0x0600139B RID: 5019 RVA: 0x0007CE94 File Offset: 0x0007B094
	public static int GetDisplayBonusPerStreakIncrease()
	{
		return Mathf.RoundToInt(Tuning.Instance.OnlineRaceMultiplierIncPerWin * 100f);
	}
}
