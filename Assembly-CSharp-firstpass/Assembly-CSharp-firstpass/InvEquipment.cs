using System;
using EB;
using UnityEngine;

// Token: 0x020001E5 RID: 485
[AddComponentMenu("NGUI/Examples/Equipment")]
public class InvEquipment : MonoBehaviour
{
	// Token: 0x17000224 RID: 548
	// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x0003D9AC File Offset: 0x0003BBAC
	public InvGameItem[] equippedItems
	{
		get
		{
			return this.mItems;
		}
	}

	// Token: 0x06000EB6 RID: 3766 RVA: 0x0003D9B4 File Offset: 0x0003BBB4
	public InvGameItem Replace(InvBaseItem.Slot slot, InvGameItem item)
	{
		InvBaseItem invBaseItem = ((item == null) ? null : item.baseItem);
		if (slot == InvBaseItem.Slot.None)
		{
			if (item != null)
			{
				global::EB.Debug.LogWarning("Can't equip \"" + item.name + "\" because it doesn't specify an item slot", new object[0]);
			}
			return item;
		}
		if (invBaseItem != null && invBaseItem.slot != slot)
		{
			return item;
		}
		if (this.mItems == null)
		{
			int num = 8;
			this.mItems = new InvGameItem[num];
		}
		InvGameItem invGameItem = this.mItems[slot - InvBaseItem.Slot.Weapon];
		this.mItems[slot - InvBaseItem.Slot.Weapon] = item;
		if (this.mAttachments == null)
		{
			this.mAttachments = base.GetComponentsInChildren<InvAttachmentPoint>();
		}
		int i = 0;
		int num2 = this.mAttachments.Length;
		while (i < num2)
		{
			InvAttachmentPoint invAttachmentPoint = this.mAttachments[i];
			if (invAttachmentPoint.slot == slot)
			{
				GameObject gameObject = invAttachmentPoint.Attach((invBaseItem == null) ? null : invBaseItem.attachment);
				if (invBaseItem != null && gameObject != null)
				{
					Renderer renderer = gameObject.renderer;
					if (renderer != null)
					{
						renderer.material.color = invBaseItem.color;
					}
				}
			}
			i++;
		}
		return invGameItem;
	}

	// Token: 0x06000EB7 RID: 3767 RVA: 0x0003DAE8 File Offset: 0x0003BCE8
	public InvGameItem Equip(InvGameItem item)
	{
		if (item != null)
		{
			InvBaseItem baseItem = item.baseItem;
			if (baseItem != null)
			{
				return this.Replace(baseItem.slot, item);
			}
			global::EB.Debug.LogWarning("Can't resolve the item ID of " + item.baseItemID, new object[0]);
		}
		return item;
	}

	// Token: 0x06000EB8 RID: 3768 RVA: 0x0003DB38 File Offset: 0x0003BD38
	public InvGameItem Unequip(InvGameItem item)
	{
		if (item != null)
		{
			InvBaseItem baseItem = item.baseItem;
			if (baseItem != null)
			{
				return this.Replace(baseItem.slot, null);
			}
		}
		return item;
	}

	// Token: 0x06000EB9 RID: 3769 RVA: 0x0003DB68 File Offset: 0x0003BD68
	public InvGameItem Unequip(InvBaseItem.Slot slot)
	{
		return this.Replace(slot, null);
	}

	// Token: 0x06000EBA RID: 3770 RVA: 0x0003DB74 File Offset: 0x0003BD74
	public bool HasEquipped(InvGameItem item)
	{
		if (this.mItems != null)
		{
			int i = 0;
			int num = this.mItems.Length;
			while (i < num)
			{
				if (this.mItems[i] == item)
				{
					return true;
				}
				i++;
			}
		}
		return false;
	}

	// Token: 0x06000EBB RID: 3771 RVA: 0x0003DBB8 File Offset: 0x0003BDB8
	public bool HasEquipped(InvBaseItem.Slot slot)
	{
		if (this.mItems != null)
		{
			int i = 0;
			int num = this.mItems.Length;
			while (i < num)
			{
				InvBaseItem baseItem = this.mItems[i].baseItem;
				if (baseItem != null && baseItem.slot == slot)
				{
					return true;
				}
				i++;
			}
		}
		return false;
	}

	// Token: 0x06000EBC RID: 3772 RVA: 0x0003DC10 File Offset: 0x0003BE10
	public InvGameItem GetItem(InvBaseItem.Slot slot)
	{
		if (slot != InvBaseItem.Slot.None)
		{
			int num = slot - InvBaseItem.Slot.Weapon;
			if (this.mItems != null && num < this.mItems.Length)
			{
				return this.mItems[num];
			}
		}
		return null;
	}

	// Token: 0x04000829 RID: 2089
	private InvGameItem[] mItems;

	// Token: 0x0400082A RID: 2090
	private InvAttachmentPoint[] mAttachments;
}
