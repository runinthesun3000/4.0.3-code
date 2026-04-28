using System;
using System.Collections.Generic;
using EB;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002E2 RID: 738
public class StoreCurrencyUI : MonoBehaviour, FastWalletListener
{
	// Token: 0x060015F6 RID: 5622 RVA: 0x00095634 File Offset: 0x00093834
	private void Awake()
	{
		this._grid = Util.FindComponent<UIGrid>(base.gameObject);
		Setup.Instance.WalletListener.RegisterListener(this);
	}

	// Token: 0x060015F7 RID: 5623 RVA: 0x00095664 File Offset: 0x00093864
	private void Start()
	{
		this._labelNoOffers = Util.GetObjectExactMatch(base.gameObject, "LabelNoOffers").GetComponent<UILabel>();
		this.Fetch();
		this._labelCoinsHard = Util.GetObjectExactMatch(base.gameObject, "LabelCoinsHard").GetComponent<UILabel>();
		this._labelCoinsHard.text = Localizer.FormatNumber(Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.HARD), true);
		this._labelCoinsSoft = Util.GetObjectExactMatch(base.gameObject, "LabelCoinsSoft").GetComponent<UILabel>();
		this._labelCoinsSoft.text = Localizer.FormatNumber(Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.SOFT), true);
		if (Profile.Instance.Language == Language.Italian || Profile.Instance.Language == Language.Russian || Profile.Instance.Language == Language.Spanish || Profile.Instance.Language == Language.Turkish)
		{
			this._resizeForLoc = true;
		}
	}

	// Token: 0x060015F8 RID: 5624 RVA: 0x00095748 File Offset: 0x00093948
	private void Update()
	{
		if (this.reprocessResults)
		{
			this.reprocessResults = false;
			this.OnOffersFetched();
		}
	}

	// Token: 0x060015F9 RID: 5625 RVA: 0x00095764 File Offset: 0x00093964
	private void Fetch()
	{
		global::EB.Debug.Log(string.Format("[{0}] Requesting offers from server ...", global::UnityEngine.Time.frameCount), new object[0]);
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		this._labelNoOffers.text = string.Empty;
		Hub.Instance.WalletManager.FetchOffers();
	}

	// Token: 0x060015FA RID: 5626 RVA: 0x000957C8 File Offset: 0x000939C8
	private void OnClose(GameObject obj)
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x060015FB RID: 5627 RVA: 0x000957D4 File Offset: 0x000939D4
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._thumbnailName);
		TexturePoolManager.Instance.ReleaseTexture("ui_store/sale_flag_white");
		Setup.Instance.WalletListener.UnregisterListener(this);
	}

	// Token: 0x060015FC RID: 5628 RVA: 0x00095810 File Offset: 0x00093A10
	public void OnItemSelected(GameObject selectedItem)
	{
		if (!this._ignoreInput)
		{
			global::EB.Debug.Log("OnItemSelected", new object[0]);
			StoreCurrencyItem storeCurrencyItem = Util.FindComponent<StoreCurrencyItem>(selectedItem);
			if (storeCurrencyItem != null)
			{
				this._ignoreInput = true;
				ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
				StoreCurrencyUI.PurchaseOption purchaseOption = storeCurrencyItem.purchaseOption;
				Item offer = purchaseOption.offer;
				this._chosenPurchaseOption = purchaseOption;
				global::EB.Debug.Log(purchaseOption.name, new object[0]);
				Hub.Instance.WalletManager.PurchaseOffer(offer);
			}
		}
	}

	// Token: 0x060015FD RID: 5629 RVA: 0x000958A0 File Offset: 0x00093AA0
	public void OnOffersFetched()
	{
		if (this._grid == null)
		{
			this.reprocessResults = true;
			return;
		}
		bool flag = false;
		for (int i = 0; i < this._grid.transform.GetChildCount(); i++)
		{
			global::UnityEngine.Object.Destroy(this._grid.transform.GetChild(i).gameObject);
			flag = true;
		}
		if (flag)
		{
			this.reprocessResults = true;
			return;
		}
		WalletManager walletManager = Hub.Instance.WalletManager;
		Item[] payouts = walletManager.Payouts;
		global::EB.Debug.Log(string.Format("[{0}] Got callback with {1} offers.", global::UnityEngine.Time.frameCount, payouts.Length), new object[0]);
		ScreenManager.Instance.HideBlockingOperationUI();
		if (payouts == null || payouts.Length < 1)
		{
			global::EB.Debug.Log("Fetch failed ...", new object[0]);
			this._labelNoOffers.text = "ID_SPARX_ERROR_MUST_BE_LOGGED_IN";
			return;
		}
		List<StoreCurrencyUI.PurchaseOption> list = new List<StoreCurrencyUI.PurchaseOption>();
		foreach (Item item in payouts)
		{
			if (!item.show)
			{
				global::EB.Debug.Log("offer.show is false, skipping " + item.ToString(), new object[0]);
			}
			else if (Dot.Integer("visible", item.metadata, 0) == 1)
			{
				StoreCurrencyUI.PurchaseOption purchaseOption = new StoreCurrencyUI.PurchaseOption();
				purchaseOption.price = item.localizedCost;
				purchaseOption.quantity = item.value;
				purchaseOption.name = item.longName;
				purchaseOption.name = "ID_UI_STORE_" + purchaseOption.name.Replace(" ", "_").ToUpper();
				purchaseOption.offer = item;
				purchaseOption.iconName = "ui_store/store_icon_00" + Dot.Integer("art", item.metadata, 1).ToString();
				int num = Dot.Integer("salebonus", item.metadata, 0);
				if (num != 0)
				{
					purchaseOption.saleBonus = Localizer.Format("ID_UI_CURRENCY_STORE_SALE_BONUS", new object[] { num });
				}
				int num2 = Dot.Integer("saleoff", item.metadata, 0);
				if (num2 != 0)
				{
					purchaseOption.saleOff = Localizer.Format("ID_UI_CURRENCY_STORE_SALE_OFF", new object[] { num2 });
					string text = Dot.String("saleoffref", item.metadata, string.Empty);
					foreach (Item item2 in payouts)
					{
						if (item2.productId.Equals(text))
						{
							purchaseOption.offerSaleRef = item2;
						}
					}
				}
				purchaseOption.saleBase = Dot.Integer("salebase", item.metadata, 0);
				bool flag2 = Dot.Integer("value", item.metadata, 0) == 1;
				purchaseOption.isBestOffer = flag2;
				bool flag3 = Dot.Integer("popular", item.metadata, 0) == 1;
				purchaseOption.isPopular = flag3;
				list.Add(purchaseOption);
				GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._itemPrefab);
				gameObject.name = string.Format("[{0}] {1} - {2} for '{3}'", new object[]
				{
					list.Count - 1,
					"CurrencyOffer",
					purchaseOption.quantity,
					purchaseOption.price
				});
				StoreCurrencyItem storeCurrencyItem = Util.FindComponent<StoreCurrencyItem>(gameObject);
				storeCurrencyItem.purchaseOption = purchaseOption;
				GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "GetMoreButton");
				UICallback uicallback = Util.FindComponent<UICallback>(gameObject);
				uicallback.Target = this;
				uicallback.Method = "OnItemSelected";
			}
		}
		this._grid.Reposition();
	}

	// Token: 0x060015FE RID: 5630 RVA: 0x00095C74 File Offset: 0x00093E74
	public void OnOfferPurchaseFailed(string error)
	{
		this._ignoreInput = false;
		if (this._chosenPurchaseOption == null)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		string text = error ?? "ID_UI_TRANSACTION_FAILED_UNKOWN";
		global::EB.Debug.LogWarning(text, new object[0]);
		ScreenManager.Instance.ShowError(text, null);
		this._chosenPurchaseOption = null;
	}

	// Token: 0x060015FF RID: 5631 RVA: 0x00095CD0 File Offset: 0x00093ED0
	public void OnOfferPurchaseSucceeded(Item item)
	{
		this._ignoreInput = false;
		if (this._chosenPurchaseOption == null)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		Item offer = this._chosenPurchaseOption.offer;
		GameObject gameObject = ScreenManager.Instance.OpenPopup("PurchaseConfirmUI", true);
		if (gameObject != null)
		{
			PurchaseConfirmUI component = gameObject.GetComponent<PurchaseConfirmUI>();
			if (component != null)
			{
				component.SetParam("ID_UI_PURCHASE_CONFIRM_TITLE", "ID_UI_PURCHASE_CONFIRM_SUB", Localizer.Format("ID_UI_PURCHASE_CONFIRM_DESC", new object[] { this._chosenPurchaseOption.name }), this._chosenPurchaseOption.iconName, 0, 0, null);
				this._labelCoinsHard = Util.GetObjectExactMatch(base.gameObject, "LabelCoinsHard").GetComponent<UILabel>();
				this._labelCoinsHard.text = Localizer.FormatNumber(Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.HARD), true);
			}
		}
		this._chosenPurchaseOption = null;
	}

	// Token: 0x06001600 RID: 5632 RVA: 0x00095DB0 File Offset: 0x00093FB0
	public void OnOfferPurchaseCanceled()
	{
		this._ignoreInput = false;
		if (this._chosenPurchaseOption == null)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		this._chosenPurchaseOption = null;
	}

	// Token: 0x0400161E RID: 5662
	private const string TitlePrefix = "ID_UI_CURRENCY_STORE_TITLE_";

	// Token: 0x0400161F RID: 5663
	public GameObject _itemPrefab;

	// Token: 0x04001620 RID: 5664
	private StoreCurrencyUI.PurchaseOption _chosenPurchaseOption;

	// Token: 0x04001621 RID: 5665
	private UIGrid _grid;

	// Token: 0x04001622 RID: 5666
	private UILabel _labelCoinsHard;

	// Token: 0x04001623 RID: 5667
	private UILabel _labelCoinsSoft;

	// Token: 0x04001624 RID: 5668
	private UILabel _labelNoOffers;

	// Token: 0x04001625 RID: 5669
	private bool _resizeForLoc;

	// Token: 0x04001626 RID: 5670
	private UILabel _timerLabel;

	// Token: 0x04001627 RID: 5671
	private bool _ignoreInput;

	// Token: 0x04001628 RID: 5672
	private string _thumbnailName = string.Empty;

	// Token: 0x04001629 RID: 5673
	private bool reprocessResults;

	// Token: 0x020002E3 RID: 739
	[global::System.Serializable]
	public class PurchaseOption
	{
		// Token: 0x0400162A RID: 5674
		public int quantity;

		// Token: 0x0400162B RID: 5675
		public string price;

		// Token: 0x0400162C RID: 5676
		public bool isBestOffer;

		// Token: 0x0400162D RID: 5677
		public bool isPopular;

		// Token: 0x0400162E RID: 5678
		public string saleOff;

		// Token: 0x0400162F RID: 5679
		public string saleBonus;

		// Token: 0x04001630 RID: 5680
		public int saleBase;

		// Token: 0x04001631 RID: 5681
		public string name;

		// Token: 0x04001632 RID: 5682
		public string iconName;

		// Token: 0x04001633 RID: 5683
		public Item offer;

		// Token: 0x04001634 RID: 5684
		public Item offerSaleRef;
	}
}
