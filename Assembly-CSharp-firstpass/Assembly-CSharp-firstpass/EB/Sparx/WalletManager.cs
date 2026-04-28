using System;
using System.Collections;
using System.Collections.Generic;
using EB.IAP;

namespace EB.Sparx
{
	// Token: 0x02000192 RID: 402
	public class WalletManager : SubSystem, Updatable
	{
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000BDC RID: 3036 RVA: 0x00033EC8 File Offset: 0x000320C8
		public int Balance
		{
			get
			{
				return this._balance;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x00033ED8 File Offset: 0x000320D8
		public PayoutSale Sale
		{
			get
			{
				return this._sale;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000BDE RID: 3038 RVA: 0x00033EE0 File Offset: 0x000320E0
		public RedeemerItem[] BonusItems
		{
			get
			{
				return this._bonusItems.ToArray();
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000BDF RID: 3039 RVA: 0x00033EF0 File Offset: 0x000320F0
		public Item[] Payouts
		{
			get
			{
				return this._payouts.ToArray();
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000BE0 RID: 3040 RVA: 0x00033F00 File Offset: 0x00032100
		public int LastFetchTime
		{
			get
			{
				return this._lastFetchTime;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x00033F08 File Offset: 0x00032108
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x00033F0C File Offset: 0x0003210C
		public bool PayoutsContainRedeemer(RedeemerItem candidate)
		{
			foreach (Item item in this._payouts)
			{
				if (item.ContainsRedeemer(candidate))
				{
					return true;
				}
			}
			foreach (RedeemerItem redeemerItem in this._bonusItems)
			{
				if (redeemerItem.IsSameItem(candidate))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x00033FE8 File Offset: 0x000321E8
		public override void Initialize(Config config)
		{
			this._balance = 0;
			this._api = new WalletAPI(base.Hub.ApiEndPoint);
			this._config = config.WalletConfig;
			this._bonusItems = new List<RedeemerItem>();
			this._payouts = new List<Item>();
			this._verify = new List<Transaction>();
			this._lastFetchTime = 0;
			if (this._config.Listener == null)
			{
				throw new ArgumentNullException("Missing wallet listener");
			}
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x00034068 File Offset: 0x00032268
		public override void Connect()
		{
			base.State = SubSystemState.Connecting;
			this._lastFetchTime = 0;
			this._sale = null;
			this._bonusItems.Clear();
			this._payouts.Clear();
			this._verify.Clear();
			if (this._iapManager == null)
			{
				Config config = new Config();
				Config config2 = config;
				config2.OnEnumerate = (Action)Delegate.Combine(config2.OnEnumerate, new Action(this.OnEnumerate));
				Config config3 = config;
				config3.Verify = (Action<Transaction>)Delegate.Combine(config3.Verify, new Action<Transaction>(this.OnVerify));
				Config config4 = config;
				config4.OnPurchaseFailed = (Action<string>)Delegate.Combine(config4.OnPurchaseFailed, new Action<string>(this.OnPurchaseFailed));
				Config config5 = config;
				config5.OnPurchaseCanceled = (Action)Delegate.Combine(config5.OnPurchaseCanceled, new Action(this.OnPurchaseCanceled));
				config.PublicKey = this._config.IAPPublicKey;
				config.ReceiptPersistance = this._config.ReceiptPersistance;
				this._iapManager = new Manager(config);
			}
			Hashtable hashtable = Dot.Object("wallet", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnFetch(null, hashtable);
			}
			else
			{
				this.Fetch();
			}
			this._fetchWait = Dot.Integer("offer_delay", base.Hub.LoginManager.LoginData, this._fetchWait);
			this.FetchOffersDelayed();
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x000341D4 File Offset: 0x000323D4
		public override void OnEnteredForeground()
		{
			base.OnEnteredForeground();
			if (this._fetchBalance)
			{
				this._fetchBalance = false;
				this.Fetch();
			}
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x000341F4 File Offset: 0x000323F4
		private void FetchOffersDelayed()
		{
			this._enumerated = false;
			Coroutines.ClearTimeout(this._fetchTimeout);
			this._fetchTimeout = Coroutines.SetTimeout(new Action(this.FetchOffers), this._fetchWait * 1000);
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x0003422C File Offset: 0x0003242C
		public void GetOfferUrl(string offerName, Action<string, string> callback)
		{
			this._fetchBalance = true;
			this._api.FetchOfferUrl(this._iapManager.ProviderName, offerName, callback);
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x00034250 File Offset: 0x00032450
		public void Update()
		{
			if (this._verify.Count > 0 && !string.IsNullOrEmpty(this._externalId) && this._enumerated)
			{
				Transaction transaction = this._verify[0];
				this._verify.RemoveAt(0);
				this.VerifyPayout(transaction);
			}
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x000342AC File Offset: 0x000324AC
		private void VerifyPayout(Transaction transaction)
		{
			Item payout = this._payouts.Find((Item obj) => obj.productId == transaction.productId);
			if (payout == null)
			{
				Debug.LogError("Failed to verify receipt! Cant find payout", new object[0]);
				this._verify.Add(transaction);
				return;
			}
			Hashtable hashtable = new Hashtable();
			hashtable["cents"] = payout.cents;
			hashtable["currency"] = payout.currencyCode;
			hashtable["externalTrkid"] = this._externalId;
			hashtable["payoutid"] = payout.payoutId;
			hashtable["platform"] = transaction.platform;
			hashtable["response-data"] = transaction.payload;
			hashtable["response-signature"] = transaction.signature;
			this._api.VerifyPayout(this._iapManager.ProviderName, hashtable, delegate(string err, Hashtable res)
			{
				this.OnVerifyPayout(payout, transaction, err, res);
			});
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x000343E0 File Offset: 0x000325E0
		private void OnVerifyPayout(Item item, Transaction t, string err, Hashtable data)
		{
			if (!string.IsNullOrEmpty(err))
			{
				Debug.LogError("Fatal: failed to verify payout", new object[0]);
				this._config.Listener.OnOfferPurchaseFailed(err);
				this._verify.Add(t);
				this.FetchOffersDelayed();
				return;
			}
			this._lastFetchTime = 0;
			this.Fetch();
			this.FetchOffers();
			this._iapManager.Complete(t);
			Coroutines.Run(this.HandlePurchsedSuceeded(item));
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x00034458 File Offset: 0x00032658
		private IEnumerator HandlePurchsedSuceeded(Item item)
		{
			if (base.Hub.InventoryManager != null)
			{
				int id = base.Hub.InventoryManager.Sync();
				yield return base.Hub.InventoryManager.Wait(id);
			}
			this._config.Listener.OnOfferPurchaseSuceeded(item);
			yield break;
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00034484 File Offset: 0x00032684
		public override void Disconnect(bool isLogout)
		{
			this._balance = 0;
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x00034494 File Offset: 0x00032694
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			switch (text)
			{
			case "sync":
				this.Fetch();
				break;
			case "offers":
				this.FetchOffers();
				break;
			case "payouts":
				this.FetchPayouts();
				break;
			}
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x00034534 File Offset: 0x00032734
		public void FetchOffers()
		{
			if (this._iapManager == null)
			{
				this._config.Listener.OnOffersFetched();
				return;
			}
			this._lastFetchTime = Time.Now;
			this.FetchPayouts();
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x00034564 File Offset: 0x00032764
		private void FetchPayouts()
		{
			if (this._iapManager == null)
			{
				this._config.Listener.OnOffersFetched();
				return;
			}
			this._api.FetchPayouts(this._iapManager.ProviderName, new Action<string, Hashtable>(this.OnLoadPayouts));
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x000345B0 File Offset: 0x000327B0
		private void OnLoadPayouts(string err, Hashtable data)
		{
			if (!string.IsNullOrEmpty(err))
			{
				Debug.LogError("Failed to get payout: " + err, new object[0]);
				this._config.Listener.OnOffersFetched();
				return;
			}
			this._externalId = Dot.String("externalTrkid", data, this._externalId);
			this._sale = null;
			this._bonusItems.Clear();
			this._payouts.Clear();
			this._enumerated = false;
			object obj = Dot.Find("data.payoutSets.0", data);
			if (obj != null)
			{
				Hashtable hashtable = Dot.Object("sale", obj, null);
				if (hashtable != null)
				{
					this._sale = new PayoutSale(hashtable);
				}
				ArrayList arrayList = Dot.Array("redeemers", obj, new ArrayList());
				foreach (object obj2 in arrayList)
				{
					Hashtable hashtable2 = obj2 as Hashtable;
					if (hashtable2 != null)
					{
						RedeemerItem redeemerItem = new RedeemerItem(hashtable2);
						if (redeemerItem.IsValid)
						{
							this._bonusItems.Add(redeemerItem);
						}
					}
				}
				ArrayList arrayList2 = Dot.Array("payouts", obj, new ArrayList());
				foreach (object obj3 in arrayList2)
				{
					Hashtable hashtable3 = (Hashtable)obj3;
					Item item = new Item(this._externalId, hashtable3);
					this._payouts.Add(item);
				}
			}
			this._iapManager.Enumerate(this._payouts);
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00034790 File Offset: 0x00032990
		public void PurchaseOffer(Item item)
		{
			if (this._iapManager != null)
			{
				this._iapManager.PurchaseItem(item);
			}
			else
			{
				this._config.Listener.OnOfferPurchaseFailed("ID_SPARX_ERROR_MUST_BE_LOGGED_IN");
			}
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x000347C4 File Offset: 0x000329C4
		public void Fetch()
		{
			this._api.Fetch(new Action<string, Hashtable>(this.OnFetch));
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x000347E0 File Offset: 0x000329E0
		public int Credit(int value, string reason)
		{
			return this._api.Credit(value, reason, new Action<int, string, Hashtable>(this.OnCredit));
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x000347FC File Offset: 0x000329FC
		public int Debit(int value, string reason)
		{
			return this._api.Debit(value, reason, new Action<int, string, Hashtable>(this.OnDebit));
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x00034818 File Offset: 0x00032A18
		private void OnCredit(int id, string error, Hashtable data)
		{
			if (!string.IsNullOrEmpty(error))
			{
				base.FatalError(error);
				return;
			}
			this.StoreBalance(data);
			this._config.Listener.OnCreditSuceeded(id);
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x00034848 File Offset: 0x00032A48
		private void OnDebit(int id, string error, Hashtable data)
		{
			if (!string.IsNullOrEmpty(error))
			{
				this._config.Listener.OnDebitFailed(id);
				return;
			}
			this.StoreBalance(data);
			this._config.Listener.OnDebitSuceeded(id);
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x00034880 File Offset: 0x00032A80
		public void StoreBalance(Hashtable data)
		{
			this._balance = Dot.Integer("balance", data, this.Balance);
			this._config.Listener.OnBalanceUpdated(this.Balance);
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x000348C0 File Offset: 0x00032AC0
		private void OnFetch(string error, Hashtable data)
		{
			if (!string.IsNullOrEmpty(error))
			{
				base.FatalError(error);
				return;
			}
			this.StoreBalance(data);
			if (base.State == SubSystemState.Connecting)
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x000348FC File Offset: 0x00032AFC
		private void OnEnumerate()
		{
			Debug.Log("IAP OnEnumerate", new object[0]);
			this._payouts.RemoveAll((Item obj) => !obj.valid);
			this._enumerated = true;
			this._config.Listener.OnOffersFetched();
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x0003495C File Offset: 0x00032B5C
		private void OnVerify(Transaction transaction)
		{
			Debug.Log("IAP Verify", new object[0]);
			this._verify.Add(transaction);
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x0003497C File Offset: 0x00032B7C
		private void OnPurchaseFailed(string error)
		{
			Debug.Log("Purchase failed! " + error, new object[0]);
			this._config.Listener.OnOfferPurchaseFailed(error);
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x000349A8 File Offset: 0x00032BA8
		private void OnPurchaseCanceled()
		{
			Debug.Log("OnPurchaseCancled", new object[0]);
			this._config.Listener.OnOfferPurchaseCanceled();
		}

		// Token: 0x040006BF RID: 1727
		private WalletConfig _config;

		// Token: 0x040006C0 RID: 1728
		private WalletAPI _api;

		// Token: 0x040006C1 RID: 1729
		private SafeInt _balance;

		// Token: 0x040006C2 RID: 1730
		private Manager _iapManager;

		// Token: 0x040006C3 RID: 1731
		private PayoutSale _sale;

		// Token: 0x040006C4 RID: 1732
		private List<RedeemerItem> _bonusItems;

		// Token: 0x040006C5 RID: 1733
		private List<Item> _payouts;

		// Token: 0x040006C6 RID: 1734
		private List<Transaction> _verify;

		// Token: 0x040006C7 RID: 1735
		private int _lastFetchTime;

		// Token: 0x040006C8 RID: 1736
		private object _fetchTimeout;

		// Token: 0x040006C9 RID: 1737
		private int _fetchWait = 1;

		// Token: 0x040006CA RID: 1738
		private string _externalId = string.Empty;

		// Token: 0x040006CB RID: 1739
		private bool _enumerated;

		// Token: 0x040006CC RID: 1740
		private bool _fetchBalance;
	}
}
