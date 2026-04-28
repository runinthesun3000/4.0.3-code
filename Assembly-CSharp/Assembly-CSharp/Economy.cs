using System;
using UnityEngine;

// Token: 0x020001C1 RID: 449
public class Economy : MonoBehaviour
{
	// Token: 0x06000AEB RID: 2795 RVA: 0x00043C78 File Offset: 0x00041E78
	public static int GetStartBonusCashPerfect()
	{
		return (int)((float)Tuning.Instance.StartBonusPerfect * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]);
	}

	// Token: 0x06000AEC RID: 2796 RVA: 0x00043CAC File Offset: 0x00041EAC
	public static int GetStartBonusCashGreat()
	{
		return (int)((float)Tuning.Instance.StartBonusGreat * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]);
	}

	// Token: 0x06000AED RID: 2797 RVA: 0x00043CE0 File Offset: 0x00041EE0
	public static int GetShiftBonusCashPerfect()
	{
		return (int)((float)Tuning.Instance.ShiftBonusPerfect * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]);
	}

	// Token: 0x06000AEE RID: 2798 RVA: 0x00043D14 File Offset: 0x00041F14
	public static int GetShiftBonusCashGreat()
	{
		return (int)((float)Tuning.Instance.ShiftBonusGreat * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]);
	}

	// Token: 0x06000AEF RID: 2799 RVA: 0x00043D48 File Offset: 0x00041F48
	public static int GetDriftBonusCashPerfect()
	{
		return Tuning.Instance.DriftBonusPerfect;
	}

	// Token: 0x06000AF0 RID: 2800 RVA: 0x00043D54 File Offset: 0x00041F54
	public static int GetDriftBonusCashGreat()
	{
		return Tuning.Instance.DriftBonusGreat;
	}

	// Token: 0x06000AF1 RID: 2801 RVA: 0x00043D60 File Offset: 0x00041F60
	public static float GetXPForSoftCurrencySpentMultiplier()
	{
		return Tuning.Instance.XpForSoftCurrencyMultiplier;
	}

	// Token: 0x06000AF2 RID: 2802 RVA: 0x00043D6C File Offset: 0x00041F6C
	public static float GetXPForHardCurrencySpentMultiplier()
	{
		return Tuning.Instance.XpForHardCurrencyMultiplier;
	}

	// Token: 0x06000AF3 RID: 2803 RVA: 0x00043D78 File Offset: 0x00041F78
	public static int ConvertHardToSoft(int hardAmount)
	{
		float num = Mathf.Pow((float)hardAmount, 2f);
		num /= Tuning.Instance.SoftToHardCurrencyConversion;
		return Mathf.RoundToInt(num);
	}

	// Token: 0x06000AF4 RID: 2804 RVA: 0x00043DA8 File Offset: 0x00041FA8
	public static int ConvertSoftToHard(int softAmount)
	{
		float num = (float)softAmount * Tuning.Instance.SoftToHardCurrencyConversion;
		num = Mathf.Sqrt(num);
		return Mathf.RoundToInt(num);
	}

	// Token: 0x06000AF5 RID: 2805 RVA: 0x00043DD0 File Offset: 0x00041FD0
	public static int CalculateXPForSoftSpent(int value, bool applyMemberDiscount = true)
	{
		if (value > 0)
		{
			float num = (float)value * Economy.GetXPForSoftCurrencySpentMultiplier();
			if (applyMemberDiscount && PremiumAccountManager.Instance.IsMember())
			{
				float num2 = 1f + Tuning.Instance.PremiumAccountXpBonus;
				num *= num2;
			}
			return Mathf.RoundToInt(num);
		}
		return 0;
	}

	// Token: 0x06000AF6 RID: 2806 RVA: 0x00043E20 File Offset: 0x00042020
	public static int CalculateXPForHardSpent(int value, bool applyMemberDiscount = true)
	{
		if (value > 0)
		{
			int num = Economy.ConvertHardToSoft(value);
			float num2 = (float)num * Economy.GetXPForHardCurrencySpentMultiplier();
			if (applyMemberDiscount && PremiumAccountManager.Instance.IsMember())
			{
				float num3 = 1f + Tuning.Instance.PremiumAccountXpBonus;
				num2 *= num3;
			}
			return Mathf.RoundToInt(num2);
		}
		return 0;
	}

	// Token: 0x06000AF7 RID: 2807 RVA: 0x00043E78 File Offset: 0x00042078
	public static int CalculateXPForVisualUpgradeHardSpent(CarClass.CAR_CLASS carClass, CarDB.VisualUpgradeMetaData vumd, bool applyMemberDiscount = true)
	{
		if (vumd != null)
		{
			float num = Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)carClass];
			return Mathf.RoundToInt((float)Economy.CalculateXPForSoftSpent(Mathf.RoundToInt(Mathf.Abs(vumd.visualUpgradeSoftCurrency) * num), applyMemberDiscount) * Tuning.Instance.HardBonusXPMultiplier);
		}
		return 0;
	}

	// Token: 0x06000AF8 RID: 2808 RVA: 0x00043EC4 File Offset: 0x000420C4
	public static int CalculateXPForEngineUpgradeHardSpent(CarEngineUpgrade.UpgradeAttributes upgradeData, int upgradeIndex, bool applyMemberDiscount = true)
	{
		if (upgradeData != null)
		{
			return Mathf.RoundToInt((float)Economy.CalculateXPForSoftSpent(upgradeData.GetSoftCurrency(Profile.Instance.Recipe.CarClass, upgradeIndex, 0f), applyMemberDiscount) * Tuning.Instance.HardBonusXPMultiplier);
		}
		return 0;
	}

	// Token: 0x04000AC0 RID: 2752
	private static int _baseStartBonusCash_Perfect = 25;

	// Token: 0x04000AC1 RID: 2753
	private static int _baseStartBonusCash_Great = 10;

	// Token: 0x04000AC2 RID: 2754
	private static int _baseShiftBonusCash_Perfect = 10;

	// Token: 0x04000AC3 RID: 2755
	private static int _baseShiftBonusCash_Great = 5;

	// Token: 0x04000AC4 RID: 2756
	private static int _baseDriftBonusCash_Perfect = 10;

	// Token: 0x04000AC5 RID: 2757
	private static int _baseDriftBonusCash_Great = 5;

	// Token: 0x04000AC6 RID: 2758
	private static float _xpForSoftCurrencySpentMultiplier = 0.02f;

	// Token: 0x04000AC7 RID: 2759
	private static float _xpForHardCurrencySpentMultiplier = 0.02f;

	// Token: 0x04000AC8 RID: 2760
	private static float _softToHardConversionMultiplier = 0.02f;
}
