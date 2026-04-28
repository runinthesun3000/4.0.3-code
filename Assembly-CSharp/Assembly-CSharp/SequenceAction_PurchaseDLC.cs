using System;
using EB;
using EB.IAP;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000159 RID: 345
[MenuItem(Path = "Actions/Purchase DLC")]
public class SequenceAction_PurchaseDLC : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000742 RID: 1858 RVA: 0x0002B8C4 File Offset: 0x00029AC4
	[Entry]
	public void Purchase()
	{
		if (Profile.DlcItemOwned((Profile.DLC_TYPE)this.DlcItem))
		{
			this.AlreadyOwned.Invoke();
			return;
		}
		this._purchaseRequested = true;
		this.Fetch();
	}

	// Token: 0x06000743 RID: 1859 RVA: 0x0002B8F0 File Offset: 0x00029AF0
	private void Fetch()
	{
		global::EB.Debug.Log(string.Format("[{0}] Requesting offers from server ...", global::UnityEngine.Time.frameCount), new object[0]);
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		Hub.Instance.WalletManager.FetchOffers();
	}

	// Token: 0x06000744 RID: 1860 RVA: 0x0002B944 File Offset: 0x00029B44
	[Entry]
	public void OnOffersFetched()
	{
		if (!this._purchaseRequested)
		{
			return;
		}
		WalletManager walletManager = Hub.Instance.WalletManager;
		Item[] payouts = walletManager.Payouts;
		global::EB.Debug.Log(string.Format("[{0}] Got callback with {1} offers.", global::UnityEngine.Time.frameCount, payouts.Length), new object[0]);
		ScreenManager.Instance.HideBlockingOperationUI();
		if (payouts == null || payouts.Length < 1)
		{
			global::EB.Debug.Log("Fetch failed ...", new object[0]);
			this.Failed.Invoke();
			return;
		}
		foreach (Item item in payouts)
		{
			if (item.productId == this.ProductId)
			{
				Hub.Instance.WalletManager.PurchaseOffer(item);
				return;
			}
		}
		this.Failed.Invoke();
	}

	// Token: 0x06000745 RID: 1861 RVA: 0x0002BA1C File Offset: 0x00029C1C
	[Entry]
	public void OnOfferPurchaseFailed()
	{
		if (!this._purchaseRequested)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		this.Failed.Invoke();
		this._purchaseRequested = false;
	}

	// Token: 0x06000746 RID: 1862 RVA: 0x0002BA54 File Offset: 0x00029C54
	[Entry]
	public void OnOfferPurchaseSucceeded()
	{
		if (!this._purchaseRequested)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		this.Succeeded.Invoke();
		this._purchaseRequested = false;
	}

	// Token: 0x06000747 RID: 1863 RVA: 0x0002BA8C File Offset: 0x00029C8C
	[Entry]
	public void OnOfferPurchaseCanceled()
	{
		if (!this._purchaseRequested)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		this.Canceled.Invoke();
		this._purchaseRequested = false;
	}

	// Token: 0x04000732 RID: 1842
	[Property]
	public string ProductId = string.Empty;

	// Token: 0x04000733 RID: 1843
	[Property(MapTo = typeof(Profile.DLC_TYPE))]
	public int DlcItem;

	// Token: 0x04000734 RID: 1844
	[Trigger]
	public Trigger Failed = new Trigger();

	// Token: 0x04000735 RID: 1845
	[Trigger]
	public Trigger Succeeded = new Trigger();

	// Token: 0x04000736 RID: 1846
	[Trigger]
	public Trigger Canceled = new Trigger();

	// Token: 0x04000737 RID: 1847
	[Trigger]
	public Trigger AlreadyOwned = new Trigger();

	// Token: 0x04000738 RID: 1848
	private bool _purchaseRequested;
}
