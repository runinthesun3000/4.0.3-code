using System;
using System.Collections.Generic;

namespace EB.IAP.Internal
{
	// Token: 0x020000C5 RID: 197
	internal class DefaultProvider : Provider
	{
		// Token: 0x06000620 RID: 1568 RVA: 0x0001F028 File Offset: 0x0001D228
		private DefaultProvider(Config config)
		{
			this._config = config;
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0001F038 File Offset: 0x0001D238
		public static DefaultProvider Create(Config config)
		{
			return new DefaultProvider(config);
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x0001F040 File Offset: 0x0001D240
		public void PurchaseItem(Item item)
		{
			if (this._config.OnPurchaseFailed != null)
			{
				this._config.OnPurchaseFailed("Not supported");
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x0001F068 File Offset: 0x0001D268
		public void Enumerate(List<Item> items)
		{
			foreach (Item item in items)
			{
				item.valid = true;
			}
			if (this._config.OnEnumerate != null)
			{
				this._config.OnEnumerate();
			}
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0001F0EC File Offset: 0x0001D2EC
		public void Complete(Transaction transaction)
		{
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x0001F0F0 File Offset: 0x0001D2F0
		public string Name
		{
			get
			{
				return "default";
			}
		}

		// Token: 0x040003AB RID: 939
		private Config _config;
	}
}
