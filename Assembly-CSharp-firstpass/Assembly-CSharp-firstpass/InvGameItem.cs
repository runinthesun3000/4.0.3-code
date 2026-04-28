using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001E6 RID: 486
[Serializable]
public class InvGameItem
{
	// Token: 0x06000EBD RID: 3773 RVA: 0x0003DC4C File Offset: 0x0003BE4C
	public InvGameItem(int id)
	{
		this.mBaseItemID = id;
	}

	// Token: 0x06000EBE RID: 3774 RVA: 0x0003DC6C File Offset: 0x0003BE6C
	public InvGameItem(int id, InvBaseItem bi)
	{
		this.mBaseItemID = id;
		this.mBaseItem = bi;
	}

	// Token: 0x17000225 RID: 549
	// (get) Token: 0x06000EBF RID: 3775 RVA: 0x0003DC9C File Offset: 0x0003BE9C
	public int baseItemID
	{
		get
		{
			return this.mBaseItemID;
		}
	}

	// Token: 0x17000226 RID: 550
	// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x0003DCA4 File Offset: 0x0003BEA4
	public InvBaseItem baseItem
	{
		get
		{
			if (this.mBaseItem == null)
			{
				this.mBaseItem = InvDatabase.FindByID(this.baseItemID);
			}
			return this.mBaseItem;
		}
	}

	// Token: 0x17000227 RID: 551
	// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x0003DCD4 File Offset: 0x0003BED4
	public string name
	{
		get
		{
			if (this.baseItem == null)
			{
				return null;
			}
			return this.quality.ToString() + " " + this.baseItem.name;
		}
	}

	// Token: 0x17000228 RID: 552
	// (get) Token: 0x06000EC2 RID: 3778 RVA: 0x0003DD14 File Offset: 0x0003BF14
	public float statMultiplier
	{
		get
		{
			float num = 0f;
			switch (this.quality)
			{
			case InvGameItem.Quality.Broken:
				num = 0f;
				break;
			case InvGameItem.Quality.Cursed:
				num = -1f;
				break;
			case InvGameItem.Quality.Damaged:
				num = 0.25f;
				break;
			case InvGameItem.Quality.Worn:
				num = 0.9f;
				break;
			case InvGameItem.Quality.Sturdy:
				num = 1f;
				break;
			case InvGameItem.Quality.Polished:
				num = 1.1f;
				break;
			case InvGameItem.Quality.Improved:
				num = 1.25f;
				break;
			case InvGameItem.Quality.Crafted:
				num = 1.5f;
				break;
			case InvGameItem.Quality.Superior:
				num = 1.75f;
				break;
			case InvGameItem.Quality.Enchanted:
				num = 2f;
				break;
			case InvGameItem.Quality.Epic:
				num = 2.5f;
				break;
			case InvGameItem.Quality.Legendary:
				num = 3f;
				break;
			}
			float num2 = (float)this.itemLevel / 50f;
			return num * Mathf.Lerp(num2, num2 * num2, 0.5f);
		}
	}

	// Token: 0x17000229 RID: 553
	// (get) Token: 0x06000EC3 RID: 3779 RVA: 0x0003DE10 File Offset: 0x0003C010
	public Color color
	{
		get
		{
			Color color = Color.white;
			switch (this.quality)
			{
			case InvGameItem.Quality.Broken:
				color = new Color(0.4f, 0.2f, 0.2f);
				break;
			case InvGameItem.Quality.Cursed:
				color = Color.red;
				break;
			case InvGameItem.Quality.Damaged:
				color = new Color(0.4f, 0.4f, 0.4f);
				break;
			case InvGameItem.Quality.Worn:
				color = new Color(0.7f, 0.7f, 0.7f);
				break;
			case InvGameItem.Quality.Sturdy:
				color = new Color(1f, 1f, 1f);
				break;
			case InvGameItem.Quality.Polished:
				color = NGUIMath.HexToColor(3774856959U);
				break;
			case InvGameItem.Quality.Improved:
				color = NGUIMath.HexToColor(2480359935U);
				break;
			case InvGameItem.Quality.Crafted:
				color = NGUIMath.HexToColor(1325334783U);
				break;
			case InvGameItem.Quality.Superior:
				color = NGUIMath.HexToColor(12255231U);
				break;
			case InvGameItem.Quality.Enchanted:
				color = NGUIMath.HexToColor(1937178111U);
				break;
			case InvGameItem.Quality.Epic:
				color = NGUIMath.HexToColor(2516647935U);
				break;
			case InvGameItem.Quality.Legendary:
				color = NGUIMath.HexToColor(4287627519U);
				break;
			}
			return color;
		}
	}

	// Token: 0x06000EC4 RID: 3780 RVA: 0x0003DF50 File Offset: 0x0003C150
	public List<InvStat> CalculateStats()
	{
		List<InvStat> list = new List<InvStat>();
		if (this.baseItem != null)
		{
			float statMultiplier = this.statMultiplier;
			List<InvStat> stats = this.baseItem.stats;
			int i = 0;
			int count = stats.Count;
			while (i < count)
			{
				InvStat invStat = stats[i];
				int num = Mathf.RoundToInt(statMultiplier * (float)invStat.amount);
				if (num != 0)
				{
					bool flag = false;
					int j = 0;
					int count2 = list.Count;
					while (j < count2)
					{
						InvStat invStat2 = list[j];
						if (invStat2.id == invStat.id && invStat2.modifier == invStat.modifier)
						{
							invStat2.amount += num;
							flag = true;
							break;
						}
						j++;
					}
					if (!flag)
					{
						list.Add(new InvStat
						{
							id = invStat.id,
							amount = num,
							modifier = invStat.modifier
						});
					}
				}
				i++;
			}
			list.Sort(new Comparison<InvStat>(InvStat.CompareArmor));
		}
		return list;
	}

	// Token: 0x0400082B RID: 2091
	[SerializeField]
	private int mBaseItemID;

	// Token: 0x0400082C RID: 2092
	public InvGameItem.Quality quality = InvGameItem.Quality.Sturdy;

	// Token: 0x0400082D RID: 2093
	public int itemLevel = 1;

	// Token: 0x0400082E RID: 2094
	private InvBaseItem mBaseItem;

	// Token: 0x020001E7 RID: 487
	public enum Quality
	{
		// Token: 0x04000830 RID: 2096
		Broken,
		// Token: 0x04000831 RID: 2097
		Cursed,
		// Token: 0x04000832 RID: 2098
		Damaged,
		// Token: 0x04000833 RID: 2099
		Worn,
		// Token: 0x04000834 RID: 2100
		Sturdy,
		// Token: 0x04000835 RID: 2101
		Polished,
		// Token: 0x04000836 RID: 2102
		Improved,
		// Token: 0x04000837 RID: 2103
		Crafted,
		// Token: 0x04000838 RID: 2104
		Superior,
		// Token: 0x04000839 RID: 2105
		Enchanted,
		// Token: 0x0400083A RID: 2106
		Epic,
		// Token: 0x0400083B RID: 2107
		Legendary,
		// Token: 0x0400083C RID: 2108
		_LastDoNotUse
	}
}
