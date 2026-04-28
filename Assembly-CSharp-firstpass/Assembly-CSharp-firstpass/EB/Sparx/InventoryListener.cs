using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200013D RID: 317
	public interface InventoryListener
	{
		// Token: 0x060008FB RID: 2299
		void OnInventorySynced(int requestId);

		// Token: 0x060008FC RID: 2300
		void OnInventoryItemsAdded(int requestId, Hashtable items);

		// Token: 0x060008FD RID: 2301
		void OnInventoryPurchaseFailed(int requestId);
	}
}
