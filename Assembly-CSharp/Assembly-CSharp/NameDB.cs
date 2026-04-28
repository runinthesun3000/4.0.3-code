using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001CB RID: 459
public class NameDB
{
	// Token: 0x06000B3E RID: 2878 RVA: 0x000450B8 File Offset: 0x000432B8
	public static void Initialize()
	{
		if (NameDB._initialized)
		{
			return;
		}
		NameDB._nameIdList.Clear();
		NameDB.LoadNames();
		NameDB._initialized = true;
	}

	// Token: 0x06000B3F RID: 2879 RVA: 0x000450E8 File Offset: 0x000432E8
	private static void LoadNames()
	{
		for (int i = 0; i < NameDB.MAX_TOTAL_NAMES; i++)
		{
			string text = NameDB.GENERIC_NAME_PREFIX + string.Format("{0:000}", i);
			if (Localizer.HasString(text))
			{
				NameDB._nameIdList.Add(text);
			}
		}
	}

	// Token: 0x06000B40 RID: 2880 RVA: 0x0004513C File Offset: 0x0004333C
	public static string GetRandomNameStringID()
	{
		return NameDB._nameIdList[global::UnityEngine.Random.Range(0, NameDB._nameIdList.Count)];
	}

	// Token: 0x06000B41 RID: 2881 RVA: 0x00045158 File Offset: 0x00043358
	public static string GetRandomLocalizedName()
	{
		return Localizer.GetString(NameDB._nameIdList[global::UnityEngine.Random.Range(0, NameDB._nameIdList.Count)]);
	}

	// Token: 0x04000AE0 RID: 2784
	private static readonly string GENERIC_NAME_PREFIX = "ID_UI_NAME_GENERIC_";

	// Token: 0x04000AE1 RID: 2785
	private static readonly int MAX_TOTAL_NAMES = 1000;

	// Token: 0x04000AE2 RID: 2786
	private static List<string> _nameIdList = new List<string>();

	// Token: 0x04000AE3 RID: 2787
	private static bool _initialized;
}
