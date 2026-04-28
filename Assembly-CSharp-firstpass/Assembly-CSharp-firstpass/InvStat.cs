using System;

// Token: 0x020001E8 RID: 488
[Serializable]
public class InvStat
{
	// Token: 0x06000EC6 RID: 3782 RVA: 0x0003E084 File Offset: 0x0003C284
	public static string GetName(InvStat.Identifier i)
	{
		return i.ToString();
	}

	// Token: 0x06000EC7 RID: 3783 RVA: 0x0003E094 File Offset: 0x0003C294
	public static string GetDescription(InvStat.Identifier i)
	{
		switch (i)
		{
		case InvStat.Identifier.Strength:
			return "Strength increases melee damage";
		case InvStat.Identifier.Constitution:
			return "Constitution increases health";
		case InvStat.Identifier.Agility:
			return "Agility increases armor";
		case InvStat.Identifier.Intelligence:
			return "Intelligence increases mana";
		case InvStat.Identifier.Damage:
			return "Damage adds to the amount of damage done in combat";
		case InvStat.Identifier.Crit:
			return "Crit increases the chance of landing a critical strike";
		case InvStat.Identifier.Armor:
			return "Armor protects from damage";
		case InvStat.Identifier.Health:
			return "Health prolongs life";
		case InvStat.Identifier.Mana:
			return "Mana increases the number of spells that can be cast";
		default:
			return null;
		}
	}

	// Token: 0x06000EC8 RID: 3784 RVA: 0x0003E10C File Offset: 0x0003C30C
	public static int CompareArmor(InvStat a, InvStat b)
	{
		int num = (int)a.id;
		int num2 = (int)b.id;
		if (a.id == InvStat.Identifier.Armor)
		{
			num -= 10000;
		}
		else if (a.id == InvStat.Identifier.Damage)
		{
			num -= 5000;
		}
		if (b.id == InvStat.Identifier.Armor)
		{
			num2 -= 10000;
		}
		else if (b.id == InvStat.Identifier.Damage)
		{
			num2 -= 5000;
		}
		if (a.amount < 0)
		{
			num += 1000;
		}
		if (b.amount < 0)
		{
			num2 += 1000;
		}
		if (a.modifier == InvStat.Modifier.Percent)
		{
			num += 100;
		}
		if (b.modifier == InvStat.Modifier.Percent)
		{
			num2 += 100;
		}
		if (num < num2)
		{
			return -1;
		}
		if (num > num2)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x06000EC9 RID: 3785 RVA: 0x0003E1E0 File Offset: 0x0003C3E0
	public static int CompareWeapon(InvStat a, InvStat b)
	{
		int num = (int)a.id;
		int num2 = (int)b.id;
		if (a.id == InvStat.Identifier.Damage)
		{
			num -= 10000;
		}
		else if (a.id == InvStat.Identifier.Armor)
		{
			num -= 5000;
		}
		if (b.id == InvStat.Identifier.Damage)
		{
			num2 -= 10000;
		}
		else if (b.id == InvStat.Identifier.Armor)
		{
			num2 -= 5000;
		}
		if (a.amount < 0)
		{
			num += 1000;
		}
		if (b.amount < 0)
		{
			num2 += 1000;
		}
		if (a.modifier == InvStat.Modifier.Percent)
		{
			num += 100;
		}
		if (b.modifier == InvStat.Modifier.Percent)
		{
			num2 += 100;
		}
		if (num < num2)
		{
			return -1;
		}
		if (num > num2)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x0400083D RID: 2109
	public InvStat.Identifier id;

	// Token: 0x0400083E RID: 2110
	public InvStat.Modifier modifier;

	// Token: 0x0400083F RID: 2111
	public int amount;

	// Token: 0x020001E9 RID: 489
	public enum Identifier
	{
		// Token: 0x04000841 RID: 2113
		Strength,
		// Token: 0x04000842 RID: 2114
		Constitution,
		// Token: 0x04000843 RID: 2115
		Agility,
		// Token: 0x04000844 RID: 2116
		Intelligence,
		// Token: 0x04000845 RID: 2117
		Damage,
		// Token: 0x04000846 RID: 2118
		Crit,
		// Token: 0x04000847 RID: 2119
		Armor,
		// Token: 0x04000848 RID: 2120
		Health,
		// Token: 0x04000849 RID: 2121
		Mana,
		// Token: 0x0400084A RID: 2122
		Other
	}

	// Token: 0x020001EA RID: 490
	public enum Modifier
	{
		// Token: 0x0400084C RID: 2124
		Added,
		// Token: 0x0400084D RID: 2125
		Percent
	}
}
