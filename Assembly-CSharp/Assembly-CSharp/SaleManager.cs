using System;
using EB;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001CA RID: 458
public class SaleManager : MonoBehaviour, FastWalletListener
{
	// Token: 0x170001C3 RID: 451
	// (get) Token: 0x06000B2F RID: 2863 RVA: 0x00044F00 File Offset: 0x00043100
	public static SaleManager Instance
	{
		get
		{
			return SaleManager._this;
		}
	}

	// Token: 0x170001C4 RID: 452
	// (get) Token: 0x06000B30 RID: 2864 RVA: 0x00044F08 File Offset: 0x00043108
	// (set) Token: 0x06000B31 RID: 2865 RVA: 0x00044F10 File Offset: 0x00043110
	public bool IsSaleAvailable { get; private set; }

	// Token: 0x170001C5 RID: 453
	// (get) Token: 0x06000B32 RID: 2866 RVA: 0x00044F1C File Offset: 0x0004311C
	public PayoutSale SaleData
	{
		get
		{
			return this._wm.Sale;
		}
	}

	// Token: 0x06000B33 RID: 2867 RVA: 0x00044F2C File Offset: 0x0004312C
	private void Awake()
	{
		SaleManager._this = this;
		this._hub = Hub.Instance;
		this._wm = Hub.Instance.WalletManager;
		Setup.Instance.WalletListener.RegisterListener(this);
		this.Reset();
	}

	// Token: 0x06000B34 RID: 2868 RVA: 0x00044F70 File Offset: 0x00043170
	private void Reset()
	{
		this.IsSaleAvailable = false;
	}

	// Token: 0x06000B35 RID: 2869 RVA: 0x00044F7C File Offset: 0x0004317C
	private void EndSale()
	{
		this.RemoveSaleLocalNotification();
	}

	// Token: 0x06000B36 RID: 2870 RVA: 0x00044F84 File Offset: 0x00043184
	private void UpdateSaleLocalNotification(PayoutSale sale)
	{
		string notification = sale.Notification;
		if (!string.IsNullOrEmpty(notification))
		{
			DateTime dateTime = DateTime.Now.AddSeconds((double)sale.SecondsRemaining);
			LocalNotificationManager.Instance.AddUniqueNotification(notification, dateTime, LocalNotificationManager.NotificationType.SaleExpiryWarning);
		}
	}

	// Token: 0x06000B37 RID: 2871 RVA: 0x00044FC8 File Offset: 0x000431C8
	private void RemoveSaleLocalNotification()
	{
		LocalNotificationManager.Instance.RemoveNotifications(LocalNotificationManager.NotificationType.SaleExpiryWarning);
	}

	// Token: 0x06000B38 RID: 2872 RVA: 0x00044FD8 File Offset: 0x000431D8
	public void OnOffersFetched()
	{
		global::EB.Debug.LogWarning("OnOffersFetched", new object[0]);
		bool isSaleAvailable = this.IsSaleAvailable;
		this.Reset();
		WalletManager walletManager = Hub.Instance.WalletManager;
		this.IsSaleAvailable = walletManager.Sale != null;
		global::EB.Debug.LogWarning("IsSaleAvailable? " + this.IsSaleAvailable, new object[0]);
		if (this.IsSaleAvailable)
		{
			global::EB.Debug.LogWarning("Sale: " + walletManager.Sale.ToString(), new object[0]);
		}
		if (isSaleAvailable && !this.IsSaleAvailable)
		{
			this.EndSale();
		}
	}

	// Token: 0x06000B39 RID: 2873 RVA: 0x00045084 File Offset: 0x00043284
	public void OnOfferPurchaseFailed(string error)
	{
	}

	// Token: 0x06000B3A RID: 2874 RVA: 0x00045088 File Offset: 0x00043288
	public void OnOfferPurchaseSucceeded(Item item)
	{
	}

	// Token: 0x06000B3B RID: 2875 RVA: 0x0004508C File Offset: 0x0004328C
	public void OnOfferPurchaseCanceled()
	{
	}

	// Token: 0x04000ADC RID: 2780
	private static SaleManager _this;

	// Token: 0x04000ADD RID: 2781
	private Hub _hub;

	// Token: 0x04000ADE RID: 2782
	private WalletManager _wm;
}
