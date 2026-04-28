using System;
using EB.IAP;

// Token: 0x02000232 RID: 562
public interface FastWalletListener
{
	// Token: 0x06000EE9 RID: 3817
	void OnOffersFetched();

	// Token: 0x06000EEA RID: 3818
	void OnOfferPurchaseFailed(string error);

	// Token: 0x06000EEB RID: 3819
	void OnOfferPurchaseSucceeded(Item item);

	// Token: 0x06000EEC RID: 3820
	void OnOfferPurchaseCanceled();
}
