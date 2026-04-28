using System;
using UnityEngine;

// Token: 0x020001DD RID: 477
[AddComponentMenu("NGUI/Examples/UI Equipment Slot")]
public class UIEquipmentSlot : UIItemSlot
{
	// Token: 0x1700021F RID: 543
	// (get) Token: 0x06000E94 RID: 3732 RVA: 0x0003CF44 File Offset: 0x0003B144
	protected override InvGameItem observedItem
	{
		get
		{
			return (!(this.equipment != null)) ? null : this.equipment.GetItem(this.slot);
		}
	}

	// Token: 0x06000E95 RID: 3733 RVA: 0x0003CF7C File Offset: 0x0003B17C
	protected override InvGameItem Replace(InvGameItem item)
	{
		return (!(this.equipment != null)) ? item : this.equipment.Replace(this.slot, item);
	}

	// Token: 0x040007F7 RID: 2039
	public InvEquipment equipment;

	// Token: 0x040007F8 RID: 2040
	public InvBaseItem.Slot slot;
}
