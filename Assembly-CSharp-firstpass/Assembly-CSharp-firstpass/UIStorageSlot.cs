using System;
using UnityEngine;

// Token: 0x020001E0 RID: 480
[AddComponentMenu("NGUI/Examples/UI Storage Slot")]
public class UIStorageSlot : UIItemSlot
{
	// Token: 0x17000222 RID: 546
	// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x0003D64C File Offset: 0x0003B84C
	protected override InvGameItem observedItem
	{
		get
		{
			return (!(this.storage != null)) ? null : this.storage.GetItem(this.slot);
		}
	}

	// Token: 0x06000EA6 RID: 3750 RVA: 0x0003D684 File Offset: 0x0003B884
	protected override InvGameItem Replace(InvGameItem item)
	{
		return (!(this.storage != null)) ? item : this.storage.Replace(this.slot, item);
	}

	// Token: 0x0400080A RID: 2058
	public UIItemStorage storage;

	// Token: 0x0400080B RID: 2059
	public int slot;
}
