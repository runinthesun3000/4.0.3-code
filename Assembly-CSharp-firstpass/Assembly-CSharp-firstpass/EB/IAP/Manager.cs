using System;
using System.Collections.Generic;
using EB.IAP.Internal;

namespace EB.IAP
{
	// Token: 0x020000C2 RID: 194
	public class Manager
	{
		// Token: 0x06000606 RID: 1542 RVA: 0x0001E6EC File Offset: 0x0001C8EC
		public Manager(Config config)
		{
			this._provider = ProviderFactory.Create(config);
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x0001E700 File Offset: 0x0001C900
		public string ProviderName
		{
			get
			{
				return this._provider.Name;
			}
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0001E710 File Offset: 0x0001C910
		public void PurchaseItem(Item item)
		{
			this._provider.PurchaseItem(item);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0001E720 File Offset: 0x0001C920
		public void Enumerate(List<Item> items)
		{
			this._provider.Enumerate(items);
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0001E730 File Offset: 0x0001C930
		public void Complete(Transaction t)
		{
			this._provider.Complete(t);
		}

		// Token: 0x040003A4 RID: 932
		private Provider _provider;
	}
}
