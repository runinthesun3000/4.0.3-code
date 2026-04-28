using System;
using EB.IAP;

namespace EB.Sparx
{
	// Token: 0x02000139 RID: 313
	public class DefaultWalletListener : WalletListener
	{
		// Token: 0x060008E3 RID: 2275 RVA: 0x0002B2A4 File Offset: 0x000294A4
		public void OnBalanceUpdated(int balance)
		{
			Util.BroadcastMessage("OnBalanceUpdated", balance);
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x0002B2B8 File Offset: 0x000294B8
		public void OnCreditSuceeded(int id)
		{
			Util.BroadcastMessage("OnCreditSuceeded", id);
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x0002B2CC File Offset: 0x000294CC
		public void OnDebitFailed(int id)
		{
			Util.BroadcastMessage("OnDebitFailed", id);
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x0002B2E0 File Offset: 0x000294E0
		public void OnDebitSuceeded(int id)
		{
			Util.BroadcastMessage("OnDebitSuceeded", id);
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x0002B2F4 File Offset: 0x000294F4
		public void OnOffersFetched()
		{
			Util.BroadcastMessage("OnOffersFetched");
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x0002B300 File Offset: 0x00029500
		public void OnOfferPurchaseFailed(string error)
		{
			Util.BroadcastMessage("OnOfferPurchaseFailed", error);
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x0002B310 File Offset: 0x00029510
		public void OnOfferPurchaseSuceeded(Item item)
		{
			Util.BroadcastMessage("OnOfferPurchaseSuceeded", item);
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0002B320 File Offset: 0x00029520
		public void OnOfferPurchaseCanceled()
		{
			Util.BroadcastMessage("OnOfferPurchaseCanceled");
		}
	}
}
