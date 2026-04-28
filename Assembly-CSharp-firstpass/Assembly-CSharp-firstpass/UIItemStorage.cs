using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001DF RID: 479
[AddComponentMenu("NGUI/Examples/UI Item Storage")]
public class UIItemStorage : MonoBehaviour
{
	// Token: 0x17000221 RID: 545
	// (get) Token: 0x06000EA0 RID: 3744 RVA: 0x0003D434 File Offset: 0x0003B634
	public List<InvGameItem> items
	{
		get
		{
			while (this.mItems.Count < this.maxItemCount)
			{
				this.mItems.Add(null);
			}
			return this.mItems;
		}
	}

	// Token: 0x06000EA1 RID: 3745 RVA: 0x0003D464 File Offset: 0x0003B664
	public InvGameItem GetItem(int slot)
	{
		return (slot >= this.items.Count) ? null : this.mItems[slot];
	}

	// Token: 0x06000EA2 RID: 3746 RVA: 0x0003D48C File Offset: 0x0003B68C
	public InvGameItem Replace(int slot, InvGameItem item)
	{
		if (slot < this.maxItemCount)
		{
			InvGameItem invGameItem = this.items[slot];
			this.mItems[slot] = item;
			return invGameItem;
		}
		return item;
	}

	// Token: 0x06000EA3 RID: 3747 RVA: 0x0003D4C4 File Offset: 0x0003B6C4
	private void Start()
	{
		if (this.template != null)
		{
			int num = 0;
			Bounds bounds = default(Bounds);
			for (int i = 0; i < this.maxRows; i++)
			{
				for (int j = 0; j < this.maxColumns; j++)
				{
					GameObject gameObject = NGUITools.AddChild(base.gameObject, this.template);
					Transform transform = gameObject.transform;
					transform.localPosition = new Vector3((float)this.padding + ((float)j + 0.5f) * (float)this.spacing, (float)(-(float)this.padding) - ((float)i + 0.5f) * (float)this.spacing, 0f);
					UIStorageSlot component = gameObject.GetComponent<UIStorageSlot>();
					if (component != null)
					{
						component.storage = this;
						component.slot = num;
					}
					bounds.Encapsulate(new Vector3((float)this.padding * 2f + (float)((j + 1) * this.spacing), (float)(-(float)this.padding) * 2f - (float)((i + 1) * this.spacing), 0f));
					if (++num >= this.maxItemCount)
					{
						if (this.background != null)
						{
							this.background.transform.localScale = bounds.size;
						}
						return;
					}
				}
			}
			if (this.background != null)
			{
				this.background.transform.localScale = bounds.size;
			}
		}
	}

	// Token: 0x04000802 RID: 2050
	public int maxItemCount = 8;

	// Token: 0x04000803 RID: 2051
	public int maxRows = 4;

	// Token: 0x04000804 RID: 2052
	public int maxColumns = 4;

	// Token: 0x04000805 RID: 2053
	public GameObject template;

	// Token: 0x04000806 RID: 2054
	public UIWidget background;

	// Token: 0x04000807 RID: 2055
	public int spacing = 128;

	// Token: 0x04000808 RID: 2056
	public int padding = 10;

	// Token: 0x04000809 RID: 2057
	private List<InvGameItem> mItems = new List<InvGameItem>();
}
