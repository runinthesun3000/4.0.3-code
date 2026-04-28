using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002E1 RID: 737
public class StoreCurrencyItem : MonoBehaviour
{
	// Token: 0x170002BB RID: 699
	// (get) Token: 0x060015F0 RID: 5616 RVA: 0x00094F24 File Offset: 0x00093124
	// (set) Token: 0x060015EF RID: 5615 RVA: 0x00094F14 File Offset: 0x00093114
	public StoreCurrencyUI.PurchaseOption purchaseOption
	{
		get
		{
			return this._purchaseOption;
		}
		set
		{
			this._purchaseOption = value;
			this.Refresh();
		}
	}

	// Token: 0x060015F1 RID: 5617 RVA: 0x00094F2C File Offset: 0x0009312C
	public void Refresh()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Quantity");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "ScratchPanel");
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "bonus_price_bg"), false);
		UIUtils.SetLabelContents(base.gameObject, "LabelItemTotalQuantity", string.Empty);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "CostSale"), false);
		if (objectExactMatch2 != null)
		{
			NGUITools.SetActive(objectExactMatch2, false);
		}
		bool flag = !string.IsNullOrEmpty(this.purchaseOption.saleBonus);
		if (flag)
		{
			UIUtils.SetLabelContents(base.gameObject, "LabelItemQuantity", Localizer.FormatNumber((float)this.purchaseOption.saleBase, true));
			if (objectExactMatch2 != null)
			{
				int length = this.purchaseOption.saleBase.ToString().Length;
				float num = 1.25f * (float)length / 3f;
				objectExactMatch2.transform.localScale = new Vector3(num, 1f, 1f);
				NGUITools.SetActive(objectExactMatch2, true);
			}
			string text = this.purchaseOption.quantity.ToString();
			UIUtils.SetLabelContents(base.gameObject, "LabelItemTotalQuantity", text);
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Bonus"), true);
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "ExtraBonus");
			UIWidget component = Util.GetObjectExactMatch(objectExactMatch3, "bg").GetComponent<UIWidget>();
			Color color = component.color;
			global::EB.Debug.LogWarning("saleColor is " + color.ToString(), new object[0]);
			GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "Bonus");
			UIWidget component2 = Util.GetObjectExactMatch(objectExactMatch4, "bg").GetComponent<UIWidget>();
			component2.color = color;
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "bonus_price_bg"), true);
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Bonus"), true);
			NGUITools.SetActive(Util.GetObjectExactMatch(objectExactMatch4, "LabelItemBonusDesc"), false);
			NGUITools.SetActive(Util.GetObjectExactMatch(objectExactMatch4, "LabelItemBonusQuantity"), false);
		}
		else
		{
			bool flag2 = !string.IsNullOrEmpty(this.purchaseOption.saleOff);
			if (flag2 && this.purchaseOption.offerSaleRef != null)
			{
				NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "LabelItemCostCurrency"), false);
				NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "CostSale"), true);
				UIUtils.SetLabelContents(base.gameObject, "LabelItemSaleCostCurrency", this.purchaseOption.price);
				UIUtils.SetLabelContents(base.gameObject, "LabelItemOriginalCostCurrency", this.purchaseOption.offerSaleRef.localizedCost);
			}
			UIUtils.SetLabelContents(base.gameObject, "LabelItemQuantity", Localizer.FormatNumber((float)this.purchaseOption.quantity, true));
			string text2 = string.Empty;
			int bonusCurrency = this._purchaseOption.offer.bonusCurrency;
			if (bonusCurrency > 0)
			{
				if (Tuning.Instance.StoreCurrencyBonusInPercentage)
				{
					float num2 = (float)bonusCurrency / (float)(this.purchaseOption.quantity - bonusCurrency);
					int num3 = Mathf.RoundToInt(num2 * 100f);
					text2 = Localizer.Format("ID_UI_CURRENCY_STORE_BONUS_PERCENT", new object[] { num3 });
				}
				else
				{
					text2 = Localizer.Format("ID_UI_CURRENCY_STORE_BONUS_NUMBER", new object[] { bonusCurrency });
				}
			}
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Bonus"), bonusCurrency > 0);
			UIUtils.SetLabelContents(base.gameObject, "LabelItemBonusQuantity", text2);
		}
		UIUtils.SetLabelContents(base.gameObject, "LabelItemCostCurrency", this.purchaseOption.price);
		UIUtils.SetLabelContents(base.gameObject, "LabelName", this._purchaseOption.name);
		bool flag3 = !string.IsNullOrEmpty(this.purchaseOption.saleOff) || !string.IsNullOrEmpty(this.purchaseOption.saleBonus);
		bool flag4 = false;
		UIUtils.SetLabelContents(base.gameObject, "LabelItemGeneralNote", string.Empty);
		Util.GetObjectExactMatch(base.gameObject, "GeneralNote").SetActive(flag4);
		bool flag5 = !string.IsNullOrEmpty(this.purchaseOption.saleOff);
		bool flag6 = !flag4 && this.purchaseOption.isBestOffer && !flag5;
		bool flag7 = !flag4 && this.purchaseOption.isPopular && !this.purchaseOption.isBestOffer && !flag5;
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "BestValue"), flag6);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Popular"), flag7);
		bool flag8 = !string.IsNullOrEmpty(this.purchaseOption.saleBonus);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "ExtraBonus"), flag8);
		if (flag8)
		{
			UIUtils.SetLabelContents(base.gameObject, "LabelItemBonusPercent", this.purchaseOption.saleBonus);
		}
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Sale"), flag5);
		if (flag5)
		{
			UIUtils.SetLabelContents(base.gameObject, "LabelItemSale", this.purchaseOption.saleOff);
		}
		else if (flag6)
		{
			UIUtils.SetLabelContents(base.gameObject, "LabelItemBestValue", "ID_UI_CURRENCY_STORE_BEST_VALUE");
		}
		else if (flag7)
		{
			UIUtils.SetLabelContents(base.gameObject, "LabelItemPopular", "ID_UI_CURRENCY_STORE_POPULAR");
		}
		if (this._purchaseOption.offer.includesBonus)
		{
			WalletManager walletManager = Hub.Instance.WalletManager;
			if (walletManager != null && walletManager.Sale != null)
			{
				this._chevronName = walletManager.Sale.Chevron;
				if (!string.IsNullOrEmpty(this._chevronName))
				{
					TexturePoolManager.Instance.LoadTexture(this._chevronName, this, new global::EB.Action<Texture2D>(this.OnSaleTextureLoaded));
				}
			}
		}
		TexturePoolManager.Instance.LoadTexture(this._purchaseOption.iconName, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
	}

	// Token: 0x060015F2 RID: 5618 RVA: 0x0009553C File Offset: 0x0009373C
	private void OnTextureLoaded(Texture2D tex)
	{
		if (tex != null)
		{
			global::EB.Debug.Log("OnTextureLoaded: " + tex.name, new object[0]);
			UITexture component = Util.GetObjectExactMatch(base.gameObject, "Texture").GetComponent<UITexture>();
			component.mainTexture = tex;
			TextureFade textureFade = Util.FindComponent<TextureFade>(Util.GetObjectExactMatch(base.gameObject, "Texture"));
			textureFade.SetTexture(component);
		}
	}

	// Token: 0x060015F3 RID: 5619 RVA: 0x000955AC File Offset: 0x000937AC
	private void OnSaleTextureLoaded(Texture2D tex)
	{
		if (tex != null)
		{
			UITexture component = Util.GetObjectExactMatch(base.gameObject, "TextureSaleFlag").GetComponent<UITexture>();
			component.mainTexture = tex;
			component.MakePixelPerfect();
		}
	}

	// Token: 0x060015F4 RID: 5620 RVA: 0x000955E8 File Offset: 0x000937E8
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._purchaseOption.iconName);
		if (!string.IsNullOrEmpty(this._chevronName))
		{
			TexturePoolManager.Instance.ReleaseTexture(this._chevronName);
		}
	}

	// Token: 0x0400161C RID: 5660
	private StoreCurrencyUI.PurchaseOption _purchaseOption;

	// Token: 0x0400161D RID: 5661
	private string _chevronName = string.Empty;
}
