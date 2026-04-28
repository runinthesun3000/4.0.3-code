using System;
using EB.Sparx;

namespace EB.IAP
{
	// Token: 0x020000BE RID: 190
	public class Config
	{
		// Token: 0x04000383 RID: 899
		public string PublicKey = string.Empty;

		// Token: 0x04000384 RID: 900
		public Action<Transaction> Verify;

		// Token: 0x04000385 RID: 901
		public Action OnEnumerate;

		// Token: 0x04000386 RID: 902
		public Action<string> OnPurchaseFailed;

		// Token: 0x04000387 RID: 903
		public Action OnPurchaseCanceled;

		// Token: 0x04000388 RID: 904
		public WalletConfig.ReceiptPersistanceInterface ReceiptPersistance;
	}
}
