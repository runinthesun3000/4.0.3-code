using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000250 RID: 592
public class StoreBanner : SaleBannerBase
{
	// Token: 0x06000FBC RID: 4028 RVA: 0x0005E8C0 File Offset: 0x0005CAC0
	protected override void InitializeWidgets()
	{
		this._widgets.BeforeLoading = Util.GetObjectExactMatch(base.gameObject, "BeforeLoading");
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "Backing");
		if (gameObject != null)
		{
			this._widgets.Backing = gameObject.GetComponent<UISprite>();
		}
		gameObject = Util.GetObjectExactMatch(base.gameObject, "LabelDescription");
		if (gameObject != null)
		{
			this._widgets.LabelDescription = gameObject.GetComponent<UILabel>();
		}
		gameObject = Util.GetObjectExactMatch(base.gameObject, "LabelTimer");
		if (gameObject != null)
		{
			this._widgets.LabelTimer = gameObject.GetComponent<UILabel>();
		}
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Texture");
		if (gameObject != null)
		{
			this._widgets.Texture = gameObject.GetComponent<UITexture>();
		}
	}

	// Token: 0x06000FBD RID: 4029 RVA: 0x0005E9A0 File Offset: 0x0005CBA0
	protected override void OnStart()
	{
		if (this._wm.Sale != null)
		{
			PayoutSale.PayoutBanner banner = this._wm.Sale.Banner;
			if (banner != null)
			{
				string chevron = banner.Chevron;
				base.LoadTexture(chevron, new global::EB.Action<Texture2D>(this.OnSaleTextureLoaded));
			}
		}
	}

	// Token: 0x06000FBE RID: 4030 RVA: 0x0005E9F0 File Offset: 0x0005CBF0
	private void OnSaleTextureLoaded(Texture2D tex)
	{
		if (tex != null)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TextureSaleFlag");
			if (objectExactMatch != null)
			{
				UITexture component = objectExactMatch.GetComponent<UITexture>();
				if (component != null)
				{
					component.mainTexture = tex;
					component.MakePixelPerfect();
				}
			}
		}
	}
}
