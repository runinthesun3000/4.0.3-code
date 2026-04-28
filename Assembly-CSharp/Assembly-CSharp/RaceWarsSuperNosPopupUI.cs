using System;
using EB;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002CF RID: 719
public class RaceWarsSuperNosPopupUI : ConfirmationWithTexutreUI, FastWalletListener
{
	// Token: 0x06001531 RID: 5425 RVA: 0x0008BAA8 File Offset: 0x00089CA8
	protected override void OnAwake()
	{
		Setup.Instance.WalletListener.RegisterListener(this);
		base.OnAwake();
		base.SetParameters("ID_UI_DLC_SUPER_NOS_TITLE", "ID_UI_DLC_SUPER_NOS_SUB_TITLE", "Super Nitrous gives you the edge you need to assure victory.", "ui_performanceupgrade/special_nos", 0, false, PopupScript.POPUP_TYPE.OK_CANCEL, "ID_UI_COMMON_BUY", "ID_UI_COMMON_CANCEL", null);
	}

	// Token: 0x06001532 RID: 5426 RVA: 0x0008BAF4 File Offset: 0x00089CF4
	protected override void OnStart()
	{
		base.OnStart();
		if (Profile.DlcItemOwned((Profile.DLC_TYPE)this.DlcItem))
		{
			ScreenManager.Instance.BroadcastMessage("OnSuperNosPurchaseSucceeded", SendMessageOptions.DontRequireReceiver);
			base.ClosePopup();
			return;
		}
		this._purchaseRequested = true;
		this.Fetch();
	}

	// Token: 0x06001533 RID: 5427 RVA: 0x0008BB3C File Offset: 0x00089D3C
	private void PurchaseSuperNos()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		if (this.myOffer != null)
		{
			Hub.Instance.WalletManager.PurchaseOffer(this.myOffer);
		}
		else
		{
			this.OnOfferPurchaseFailed(string.Empty);
		}
	}

	// Token: 0x06001534 RID: 5428 RVA: 0x0008BB90 File Offset: 0x00089D90
	private void Fetch()
	{
		global::EB.Debug.Log(string.Format("[{0}] Requesting offers from server ...", global::UnityEngine.Time.frameCount), new object[0]);
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		Hub.Instance.WalletManager.FetchOffers();
	}

	// Token: 0x06001535 RID: 5429 RVA: 0x0008BBE4 File Offset: 0x00089DE4
	protected override void OnBackClicked()
	{
		ScreenManager.Instance.BroadcastMessage("OnSuperNosPurchaseFailed", SendMessageOptions.DontRequireReceiver);
		base.ClosePopup();
	}

	// Token: 0x06001536 RID: 5430 RVA: 0x0008BBFC File Offset: 0x00089DFC
	private new void OnDestroy()
	{
		Setup.Instance.WalletListener.UnregisterListener(this);
	}

	// Token: 0x06001537 RID: 5431 RVA: 0x0008BC10 File Offset: 0x00089E10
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
			this.OnOfferPurchaseFailed(string.Empty);
			return;
		}
		foreach (Item item in payouts)
		{
			if (item.productId == this.superNosProductId)
			{
				global::EB.Debug.Log("Offer Found", new object[0]);
				this.myOffer = item;
				return;
			}
		}
		this.OnOfferPurchaseFailed(string.Empty);
	}

	// Token: 0x06001538 RID: 5432 RVA: 0x0008BCF0 File Offset: 0x00089EF0
	public void OnOfferPurchaseFailed(string error)
	{
		ScreenManager.Instance.BroadcastMessage("OnSuperNosPurchaseFailed", SendMessageOptions.DontRequireReceiver);
		if (!this._purchaseRequested)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		base.ClosePopup();
		this._purchaseRequested = false;
	}

	// Token: 0x06001539 RID: 5433 RVA: 0x0008BD30 File Offset: 0x00089F30
	public void OnOfferPurchaseSucceeded(Item item)
	{
		if (!this._purchaseRequested)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		base.ClosePopup();
		ScreenManager.Instance.BroadcastMessage("OnSuperNosPurchaseSucceeded", SendMessageOptions.DontRequireReceiver);
		this._purchaseRequested = false;
	}

	// Token: 0x0600153A RID: 5434 RVA: 0x0008BD70 File Offset: 0x00089F70
	public void OnOfferPurchaseCanceled()
	{
		ScreenManager.Instance.BroadcastMessage("OnSuperNosPurchaseFailed", SendMessageOptions.DontRequireReceiver);
		global::EB.Debug.Log("Purchase Canceled!", new object[0]);
		if (!this._purchaseRequested)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		base.ClosePopup();
		this._purchaseRequested = false;
	}

	// Token: 0x0400152D RID: 5421
	public int DlcItem;

	// Token: 0x0400152E RID: 5422
	public int itemID = 1370;

	// Token: 0x0400152F RID: 5423
	private bool _purchaseRequested;

	// Token: 0x04001530 RID: 5424
	private Item myOffer;

	// Token: 0x04001531 RID: 5425
	private string superNosProductId = "com.kabam.fast.supernos";
}
