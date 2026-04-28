using System;
using EB.IAP;

namespace EB.Sparx
{
	// Token: 0x02000140 RID: 320
	public interface WalletListener
	{
		// Token: 0x06000906 RID: 2310
		void OnBalanceUpdated(int balance);

		// Token: 0x06000907 RID: 2311
		void OnCreditSuceeded(int id);

		// Token: 0x06000908 RID: 2312
		void OnDebitFailed(int id);

		// Token: 0x06000909 RID: 2313
		void OnDebitSuceeded(int id);

		// Token: 0x0600090A RID: 2314
		void OnOffersFetched();

		// Token: 0x0600090B RID: 2315
		void OnOfferPurchaseFailed(string error);

		// Token: 0x0600090C RID: 2316
		void OnOfferPurchaseSuceeded(Item item);

		// Token: 0x0600090D RID: 2317
		void OnOfferPurchaseCanceled();
	}
}
