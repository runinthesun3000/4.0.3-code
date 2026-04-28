using System;
using System.Collections.Generic;

namespace EB.IAP.Internal
{
	// Token: 0x020000C8 RID: 200
	public interface Provider
	{
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000636 RID: 1590
		string Name { get; }

		// Token: 0x06000637 RID: 1591
		void PurchaseItem(Item item);

		// Token: 0x06000638 RID: 1592
		void Enumerate(List<Item> items);

		// Token: 0x06000639 RID: 1593
		void Complete(Transaction transaction);
	}
}
