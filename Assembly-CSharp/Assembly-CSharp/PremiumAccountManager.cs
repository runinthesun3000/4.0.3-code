using System;
using System.Collections;
using EB;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001F6 RID: 502
public class PremiumAccountManager : MonoBehaviour, FastWalletListener
{
	// Token: 0x1700020F RID: 527
	// (get) Token: 0x06000C8C RID: 3212 RVA: 0x0004B5A4 File Offset: 0x000497A4
	// (set) Token: 0x06000C8D RID: 3213 RVA: 0x0004B5AC File Offset: 0x000497AC
	public static PremiumAccountManager Instance { get; private set; }

	// Token: 0x06000C8E RID: 3214 RVA: 0x0004B5B4 File Offset: 0x000497B4
	private void Awake()
	{
		PremiumAccountManager.Instance = this;
		TelemetryManager.getPremiumAccountType = () => this.GetAccountStatus().ToString();
		Setup.Instance.WalletListener.RegisterListener(this);
		this._callback = null;
	}

	// Token: 0x06000C8F RID: 3215 RVA: 0x0004B5F0 File Offset: 0x000497F0
	public PremiumAccountManager.AccountStatus GetAccountStatus()
	{
		int count = Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken);
		int num = count + Tuning.Instance.PremimumAccountOfferDuration;
		if (count == 0)
		{
			return PremiumAccountManager.AccountStatus.Virgin;
		}
		if (count - global::EB.Time.Now > 0)
		{
			return PremiumAccountManager.AccountStatus.Member;
		}
		if (num - global::EB.Time.Now > 0 && !Tuning.Instance.PremiumAccountUseOffer)
		{
			return PremiumAccountManager.AccountStatus.Offer;
		}
		return PremiumAccountManager.AccountStatus.Lapsed;
	}

	// Token: 0x06000C90 RID: 3216 RVA: 0x0004B658 File Offset: 0x00049858
	public int GetTimeRemaining()
	{
		int count = Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken);
		int num = count - global::EB.Time.Now;
		return (num <= 0) ? 0 : num;
	}

	// Token: 0x06000C91 RID: 3217 RVA: 0x0004B694 File Offset: 0x00049894
	public int GetOfferTimeRemaining()
	{
		int count = Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken);
		int premimumAccountOfferDuration = Tuning.Instance.PremimumAccountOfferDuration;
		int num = count + premimumAccountOfferDuration - global::EB.Time.Now;
		return (num <= 0) ? 0 : num;
	}

	// Token: 0x06000C92 RID: 3218 RVA: 0x0004B6DC File Offset: 0x000498DC
	public bool IsMember()
	{
		return Tuning.Instance.PremiumAccountOn && this.GetAccountStatus() == PremiumAccountManager.AccountStatus.Member;
	}

	// Token: 0x06000C93 RID: 3219 RVA: 0x0004B6F8 File Offset: 0x000498F8
	public bool IsOffer()
	{
		return Tuning.Instance.PremiumAccountOn && this.GetAccountStatus() == PremiumAccountManager.AccountStatus.Offer;
	}

	// Token: 0x06000C94 RID: 3220 RVA: 0x0004B714 File Offset: 0x00049914
	public bool UseRealMoney()
	{
		Item premiumAccountOffer = this.PremiumAccountOffer;
		return premiumAccountOffer != null && Tuning.Instance.PremiumAccountUseOffer;
	}

	// Token: 0x06000C95 RID: 3221 RVA: 0x0004B73C File Offset: 0x0004993C
	public string GetLocalizedCost()
	{
		if (string.IsNullOrEmpty(this._localizedCost))
		{
			Item premiumAccountOffer = this.PremiumAccountOffer;
			if (premiumAccountOffer != null)
			{
				this._localizedCost = premiumAccountOffer.localizedCost;
				return this._localizedCost;
			}
		}
		return this._localizedCost;
	}

	// Token: 0x17000210 RID: 528
	// (get) Token: 0x06000C96 RID: 3222 RVA: 0x0004B780 File Offset: 0x00049980
	public Item PremiumAccountOffer
	{
		get
		{
			WalletManager walletManager = Hub.Instance.WalletManager;
			Item[] payouts = walletManager.Payouts;
			if (payouts != null)
			{
				foreach (Item item in payouts)
				{
					if (item.productId == this.premiumAccountProductId)
					{
						return item;
					}
				}
			}
			return null;
		}
	}

	// Token: 0x06000C97 RID: 3223 RVA: 0x0004B7E0 File Offset: 0x000499E0
	public void BuyMembership(global::EB.Action<global::InventoryListener.PurchaseResult> cb)
	{
		if (!this.IsMember())
		{
			Hashtable hashtable = new Hashtable();
			int num = Mathf.Min(global::EB.Time.Now + Tuning.Instance.PremiumAccountDuration - Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken), int.MaxValue);
			hashtable[this.premiumAccountToken] = num;
			if (Tuning.Instance.PremiumAccountUseOffer)
			{
				Item premiumAccountOffer = this.PremiumAccountOffer;
				if (premiumAccountOffer != null)
				{
					this._callback = cb;
					this.state = PremiumAccountManager.TRANSACTION_STATE.PURCHASE_TOKEN;
					Hub.Instance.WalletManager.PurchaseOffer(premiumAccountOffer);
					return;
				}
			}
			int cost = ((!this.IsOffer()) ? Tuning.Instance.PremiumAccountCost : Tuning.Instance.PremiumAccountOfferCost);
			global::InventoryListener.PurchaseHard(hashtable, this.premiumAccountToken, cost, SafeAction.Wrap<global::InventoryListener.PurchaseResult>(this, delegate(global::InventoryListener.PurchaseResult result)
			{
				if (result == global::InventoryListener.PurchaseResult.Ok)
				{
					this.OnMembershipPurchased(cost);
				}
				else
				{
					ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
				}
				if (cb != null)
				{
					cb(result);
				}
			}));
		}
	}

	// Token: 0x06000C98 RID: 3224 RVA: 0x0004B900 File Offset: 0x00049B00
	private void OnMembershipPurchased(int cost)
	{
		int num = Mathf.Min(global::EB.Time.Now + Tuning.Instance.PremiumAccountDuration - Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken), int.MaxValue);
		int now = global::EB.Time.Now;
		int num2 = num;
		StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.PREMIUM_ACCOUNT_PURCHASE);
		if (this.IsOffer())
		{
			StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.PREMIUM_ACCOUNT_OFFER_PURCHASE);
		}
		if (Tuning.Instance.PremiumAccountIgnoresFuel)
		{
			Profile.Instance.RefillEnergy();
		}
		this.SendTelemetryForMembershipPurchase(now, num2, cost);
		ScreenManager.Instance.BroadcastMessage("OnBannerStateChange", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x06000C99 RID: 3225 RVA: 0x0004B99C File Offset: 0x00049B9C
	public void ResetMembership()
	{
		int num = Mathf.Min(Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken), int.MaxValue);
		Hub.Instance.InventoryManager.UseItem(this.premiumAccountToken, num);
		StatManager.Instance.ResetStat(StatManager.STAT_TYPE.PREMIUM_ACCOUNT_PURCHASE, true);
		ScreenManager.Instance.BroadcastMessage("OnBannerStateChange", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x06000C9A RID: 3226 RVA: 0x0004BA00 File Offset: 0x00049C00
	public int GetPurchaseCount()
	{
		return (int)StatManager.Instance.GetStat(StatManager.STAT_TYPE.PREMIUM_ACCOUNT_PURCHASE);
	}

	// Token: 0x06000C9B RID: 3227 RVA: 0x0004BA10 File Offset: 0x00049C10
	private void SendTelemetryForMembershipPurchase(int startTimestamp, int endTimestamp, int hardPaid)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["start"] = startTimestamp;
		hashtable["end"] = endTimestamp;
		hashtable["hardPaid"] = hardPaid;
		Telemetry.Event("custom/membership_purchase", 1, hashtable);
	}

	// Token: 0x06000C9C RID: 3228 RVA: 0x0004BA64 File Offset: 0x00049C64
	private void OnTransactionFailed()
	{
		this.state = PremiumAccountManager.TRANSACTION_STATE.NONE;
		if (this._callback != null)
		{
			this._callback(global::InventoryListener.PurchaseResult.Failed);
			this._callback = null;
		}
	}

	// Token: 0x06000C9D RID: 3229 RVA: 0x0004BA8C File Offset: 0x00049C8C
	public void OnInventoryUpdated()
	{
		switch (this.state)
		{
		case PremiumAccountManager.TRANSACTION_STATE.NONE:
		case PremiumAccountManager.TRANSACTION_STATE.PURCHASE_TOKEN:
		{
			int count = Hub.Instance.InventoryManager.GetCount(this.premiumAccountCatalogItem);
			if (count > 0)
			{
				this.state = PremiumAccountManager.TRANSACTION_STATE.CONSUME_TOKEN;
				Hub.Instance.InventoryManager.UseItem(this.premiumAccountCatalogItem, 1);
				int num = Mathf.Min(global::EB.Time.Now + Tuning.Instance.PremiumAccountDuration - Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken), int.MaxValue);
				Hub.Instance.InventoryManager.AddItem(this.premiumAccountToken, num);
			}
			else if (this.state == PremiumAccountManager.TRANSACTION_STATE.PURCHASE_TOKEN)
			{
				this.OnTransactionFailed();
			}
			break;
		}
		case PremiumAccountManager.TRANSACTION_STATE.CONSUME_TOKEN:
			this.state = PremiumAccountManager.TRANSACTION_STATE.NONE;
			this.OnMembershipPurchased(-1);
			if (this._callback != null)
			{
				this._callback(global::InventoryListener.PurchaseResult.Ok);
				this._callback = null;
			}
			break;
		}
	}

	// Token: 0x06000C9E RID: 3230 RVA: 0x0004BB88 File Offset: 0x00049D88
	public void OnOffersFetched()
	{
	}

	// Token: 0x06000C9F RID: 3231 RVA: 0x0004BB8C File Offset: 0x00049D8C
	public void OnOfferPurchaseFailed(string error)
	{
		if (this.state != PremiumAccountManager.TRANSACTION_STATE.NONE)
		{
			this.OnTransactionFailed();
		}
	}

	// Token: 0x06000CA0 RID: 3232 RVA: 0x0004BBA0 File Offset: 0x00049DA0
	public void OnOfferPurchaseSucceeded(Item item)
	{
	}

	// Token: 0x06000CA1 RID: 3233 RVA: 0x0004BBA4 File Offset: 0x00049DA4
	public void OnOfferPurchaseCanceled()
	{
		if (this.state != PremiumAccountManager.TRANSACTION_STATE.NONE)
		{
			this.OnTransactionFailed();
		}
	}

	// Token: 0x04000BAA RID: 2986
	private string premiumAccountToken = "premium_account";

	// Token: 0x04000BAB RID: 2987
	private string premiumAccountProductId = "com.kabam.fast.vip.199";

	// Token: 0x04000BAC RID: 2988
	private string premiumAccountCatalogItem = "vipclub";

	// Token: 0x04000BAD RID: 2989
	private global::EB.Action<global::InventoryListener.PurchaseResult> _callback;

	// Token: 0x04000BAE RID: 2990
	private string _localizedCost = string.Empty;

	// Token: 0x04000BAF RID: 2991
	private PremiumAccountManager.TRANSACTION_STATE state;

	// Token: 0x020001F7 RID: 503
	private enum TRANSACTION_STATE
	{
		// Token: 0x04000BB2 RID: 2994
		NONE,
		// Token: 0x04000BB3 RID: 2995
		PURCHASE_TOKEN,
		// Token: 0x04000BB4 RID: 2996
		CONSUME_TOKEN
	}

	// Token: 0x020001F8 RID: 504
	public enum AccountStatus
	{
		// Token: 0x04000BB6 RID: 2998
		Virgin,
		// Token: 0x04000BB7 RID: 2999
		Member,
		// Token: 0x04000BB8 RID: 3000
		Offer,
		// Token: 0x04000BB9 RID: 3001
		Lapsed
	}
}
