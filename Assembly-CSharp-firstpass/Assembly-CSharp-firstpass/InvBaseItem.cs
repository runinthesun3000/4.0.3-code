using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001E2 RID: 482
[Serializable]
public class InvBaseItem
{
	// Token: 0x0400080F RID: 2063
	public int id16;

	// Token: 0x04000810 RID: 2064
	public string name;

	// Token: 0x04000811 RID: 2065
	public string description;

	// Token: 0x04000812 RID: 2066
	public InvBaseItem.Slot slot;

	// Token: 0x04000813 RID: 2067
	public int minItemLevel = 1;

	// Token: 0x04000814 RID: 2068
	public int maxItemLevel = 50;

	// Token: 0x04000815 RID: 2069
	public List<InvStat> stats = new List<InvStat>();

	// Token: 0x04000816 RID: 2070
	public GameObject attachment;

	// Token: 0x04000817 RID: 2071
	public Color color = Color.white;

	// Token: 0x04000818 RID: 2072
	public UIAtlas iconAtlas;

	// Token: 0x04000819 RID: 2073
	public string iconName = string.Empty;

	// Token: 0x020001E3 RID: 483
	public enum Slot
	{
		// Token: 0x0400081B RID: 2075
		None,
		// Token: 0x0400081C RID: 2076
		Weapon,
		// Token: 0x0400081D RID: 2077
		Shield,
		// Token: 0x0400081E RID: 2078
		Body,
		// Token: 0x0400081F RID: 2079
		Shoulders,
		// Token: 0x04000820 RID: 2080
		Bracers,
		// Token: 0x04000821 RID: 2081
		Boots,
		// Token: 0x04000822 RID: 2082
		Trinket,
		// Token: 0x04000823 RID: 2083
		_LastDoNotUse
	}
}
