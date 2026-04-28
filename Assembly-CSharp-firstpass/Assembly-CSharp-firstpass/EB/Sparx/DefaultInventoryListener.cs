using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000137 RID: 311
	public class DefaultInventoryListener : InventoryListener
	{
		// Token: 0x060008D5 RID: 2261 RVA: 0x0002B1A8 File Offset: 0x000293A8
		public void OnInventorySynced(int requestId)
		{
			Util.BroadcastMessage("OnInventorySynced");
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0002B1B4 File Offset: 0x000293B4
		public void OnInventoryItemsAdded(int requestId, Hashtable items)
		{
			Util.BroadcastMessage("OnInventoryItemsAdded", items);
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x0002B1C4 File Offset: 0x000293C4
		public void OnInventoryPurchaseFailed(int requestId)
		{
			Util.BroadcastMessage("OnInventoryPurchaseFailed");
		}
	}
}
