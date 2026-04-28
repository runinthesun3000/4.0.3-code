using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001E4 RID: 484
[AddComponentMenu("NGUI/Examples/Item Database")]
[ExecuteInEditMode]
public class InvDatabase : MonoBehaviour
{
	// Token: 0x17000223 RID: 547
	// (get) Token: 0x06000EAC RID: 3756 RVA: 0x0003D7D0 File Offset: 0x0003B9D0
	public static InvDatabase[] list
	{
		get
		{
			if (InvDatabase.mIsDirty)
			{
				InvDatabase.mIsDirty = false;
				InvDatabase.mList = global::UnityEngine.Object.FindSceneObjectsOfType(typeof(InvDatabase)) as InvDatabase[];
			}
			return InvDatabase.mList;
		}
	}

	// Token: 0x06000EAD RID: 3757 RVA: 0x0003D80C File Offset: 0x0003BA0C
	private void OnEnable()
	{
		InvDatabase.mIsDirty = true;
	}

	// Token: 0x06000EAE RID: 3758 RVA: 0x0003D814 File Offset: 0x0003BA14
	private void OnDisable()
	{
		InvDatabase.mIsDirty = true;
	}

	// Token: 0x06000EAF RID: 3759 RVA: 0x0003D81C File Offset: 0x0003BA1C
	private InvBaseItem GetItem(int id16)
	{
		int i = 0;
		int count = this.items.Count;
		while (i < count)
		{
			InvBaseItem invBaseItem = this.items[i];
			if (invBaseItem.id16 == id16)
			{
				return invBaseItem;
			}
			i++;
		}
		return null;
	}

	// Token: 0x06000EB0 RID: 3760 RVA: 0x0003D864 File Offset: 0x0003BA64
	private static InvDatabase GetDatabase(int dbID)
	{
		int i = 0;
		int num = InvDatabase.list.Length;
		while (i < num)
		{
			InvDatabase invDatabase = InvDatabase.list[i];
			if (invDatabase.databaseID == dbID)
			{
				return invDatabase;
			}
			i++;
		}
		return null;
	}

	// Token: 0x06000EB1 RID: 3761 RVA: 0x0003D8A4 File Offset: 0x0003BAA4
	public static InvBaseItem FindByID(int id32)
	{
		InvDatabase database = InvDatabase.GetDatabase(id32 >> 16);
		return (!(database != null)) ? null : database.GetItem(id32 & 65535);
	}

	// Token: 0x06000EB2 RID: 3762 RVA: 0x0003D8DC File Offset: 0x0003BADC
	public static InvBaseItem FindByName(string exact)
	{
		int i = 0;
		int num = InvDatabase.list.Length;
		while (i < num)
		{
			InvDatabase invDatabase = InvDatabase.list[i];
			int j = 0;
			int count = invDatabase.items.Count;
			while (j < count)
			{
				InvBaseItem invBaseItem = invDatabase.items[j];
				if (invBaseItem.name == exact)
				{
					return invBaseItem;
				}
				j++;
			}
			i++;
		}
		return null;
	}

	// Token: 0x06000EB3 RID: 3763 RVA: 0x0003D950 File Offset: 0x0003BB50
	public static int FindItemID(InvBaseItem item)
	{
		int i = 0;
		int num = InvDatabase.list.Length;
		while (i < num)
		{
			InvDatabase invDatabase = InvDatabase.list[i];
			if (invDatabase.items.Contains(item))
			{
				return (invDatabase.databaseID << 16) | item.id16;
			}
			i++;
		}
		return -1;
	}

	// Token: 0x04000824 RID: 2084
	private static InvDatabase[] mList;

	// Token: 0x04000825 RID: 2085
	private static bool mIsDirty = true;

	// Token: 0x04000826 RID: 2086
	public int databaseID;

	// Token: 0x04000827 RID: 2087
	public List<InvBaseItem> items = new List<InvBaseItem>();

	// Token: 0x04000828 RID: 2088
	public UIAtlas iconAtlas;
}
