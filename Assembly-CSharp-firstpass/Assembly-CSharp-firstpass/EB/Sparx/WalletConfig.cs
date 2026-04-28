using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200018E RID: 398
	public class WalletConfig
	{
		// Token: 0x040006AF RID: 1711
		public WalletConfig.ReceiptPersistanceInterface ReceiptPersistance;

		// Token: 0x040006B0 RID: 1712
		public WalletListener Listener = new DefaultWalletListener();

		// Token: 0x040006B1 RID: 1713
		public string IAPPublicKey = string.Empty;

		// Token: 0x0200018F RID: 399
		public interface ReceiptPersistanceInterface
		{
			// Token: 0x06000BB9 RID: 3001
			void AddPendingPurchaseReceipt(string receipt, string api);

			// Token: 0x06000BBA RID: 3002
			bool RemovePendingPurchaseReceipt(string receipt);

			// Token: 0x06000BBB RID: 3003
			Hashtable GetPendingPurchaseReceipts();
		}
	}
}
