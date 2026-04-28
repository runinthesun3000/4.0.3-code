using System;
using UnityEngine;

// Token: 0x0200006C RID: 108
public class CarData : MonoBehaviour
{
	// Token: 0x040002BB RID: 699
	public int SoftCost;

	// Token: 0x040002BC RID: 700
	public int SoftCostSale;

	// Token: 0x040002BD RID: 701
	public int HardCost;

	// Token: 0x040002BE RID: 702
	public int HardCostSale;

	// Token: 0x040002BF RID: 703
	public string FriendlyName;

	// Token: 0x040002C0 RID: 704
	public CarData.EngineSoundType EngineType;

	// Token: 0x040002C1 RID: 705
	public string logoSpriteName;

	// Token: 0x040002C2 RID: 706
	public bool IsDefault;

	// Token: 0x040002C3 RID: 707
	public bool IsUnlockedByDefault;

	// Token: 0x040002C4 RID: 708
	public bool IsHidden;

	// Token: 0x040002C5 RID: 709
	public bool ShowHeroFlag;

	// Token: 0x040002C6 RID: 710
	public bool IsHero;

	// Token: 0x040002C7 RID: 711
	public bool IsLegendary;

	// Token: 0x040002C8 RID: 712
	public CarData.Tier ClassTier = CarData.Tier.Standard;

	// Token: 0x040002C9 RID: 713
	public string UnlockName;

	// Token: 0x040002CA RID: 714
	public string UnlockPrereq;

	// Token: 0x040002CB RID: 715
	public int SortPriority;

	// Token: 0x040002CC RID: 716
	public CarDB.VISUAL_UPGRADE_CATEGORY[] NonCustomizableVUpgrades;

	// Token: 0x040002CD RID: 717
	public string NonCustomizableVUpgradeHashes = string.Empty;

	// Token: 0x040002CE RID: 718
	public bool IsPrestige;

	// Token: 0x040002CF RID: 719
	public string[] PrestigeUpgradeCarNames = new string[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];

	// Token: 0x0200006D RID: 109
	public enum EngineSoundType
	{
		// Token: 0x040002D1 RID: 721
		Import,
		// Token: 0x040002D2 RID: 722
		Muscle
	}

	// Token: 0x0200006E RID: 110
	public enum Tier
	{
		// Token: 0x040002D4 RID: 724
		Used,
		// Token: 0x040002D5 RID: 725
		Standard,
		// Token: 0x040002D6 RID: 726
		Furious
	}
}
