using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001B3 RID: 435
public class LoadingTipDB
{
	// Token: 0x06000A79 RID: 2681 RVA: 0x000412EC File Offset: 0x0003F4EC
	public static void Initialize()
	{
		if (LoadingTipDB._initialized)
		{
			return;
		}
		LoadingTipDB._tipIdList.Clear();
		LoadingTipDB.LoadTips();
		LoadingTipDB._initialized = true;
	}

	// Token: 0x06000A7A RID: 2682 RVA: 0x0004131C File Offset: 0x0003F51C
	private static void LoadTips()
	{
		for (int i = 0; i < LoadingTipDB.MAX_TIPS; i++)
		{
			string text = LoadingTipDB.GENERIC_TIP_PREFIX + string.Format("{0:00}", i);
			if (Localizer.HasString(text))
			{
				LoadingTipDB._tipIdList.Add(text);
			}
		}
	}

	// Token: 0x06000A7B RID: 2683 RVA: 0x00041370 File Offset: 0x0003F570
	public static string GetRandomTipStringID()
	{
		return LoadingTipDB._tipIdList[global::UnityEngine.Random.Range(0, LoadingTipDB._tipIdList.Count)];
	}

	// Token: 0x06000A7C RID: 2684 RVA: 0x0004138C File Offset: 0x0003F58C
	public static string GetRandomLocalizedTip()
	{
		return (LoadingTipDB._tipIdList.Count <= 0) ? string.Empty : Localizer.GetString(LoadingTipDB._tipIdList[global::UnityEngine.Random.Range(0, LoadingTipDB._tipIdList.Count)]);
	}

	// Token: 0x04000A6E RID: 2670
	private static readonly string GENERIC_TIP_PREFIX = "ID_UI_TIP_";

	// Token: 0x04000A6F RID: 2671
	private static readonly int MAX_TIPS = 25;

	// Token: 0x04000A70 RID: 2672
	private static List<string> _tipIdList = new List<string>();

	// Token: 0x04000A71 RID: 2673
	private static bool _initialized;
}
