using System;
using System.Collections.Generic;
using EB;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200024E RID: 590
public abstract class SaleBannerBase : MonoBehaviour, FastWalletListener
{
	// Token: 0x17000284 RID: 644
	// (get) Token: 0x06000FA8 RID: 4008 RVA: 0x0005E4D8 File Offset: 0x0005C6D8
	protected SaleBannerBase.BannerWidgets Widgets
	{
		get
		{
			return this._widgets;
		}
	}

	// Token: 0x06000FA9 RID: 4009
	protected abstract void InitializeWidgets();

	// Token: 0x06000FAA RID: 4010 RVA: 0x0005E4E0 File Offset: 0x0005C6E0
	protected void LoadTexture(string textureName, global::EB.Action<Texture2D> cb)
	{
		TexturePoolManager.Instance.LoadTexture(textureName, this, cb);
		this._texturesLoaded.Add(textureName);
	}

	// Token: 0x06000FAB RID: 4011 RVA: 0x0005E4FC File Offset: 0x0005C6FC
	protected virtual void OnAwake()
	{
		this._texturesLoaded = new List<string>();
		this._widgets = new SaleBannerBase.BannerWidgets();
		this.InitializeWidgets();
		this.Enable(false);
		this.RefreshSaleInfo();
	}

	// Token: 0x06000FAC RID: 4012 RVA: 0x0005E528 File Offset: 0x0005C728
	protected virtual void OnStart()
	{
	}

	// Token: 0x06000FAD RID: 4013 RVA: 0x0005E52C File Offset: 0x0005C72C
	protected virtual void OnUpdate()
	{
		if (this.Widgets.LabelTimer != null)
		{
			if (this._wm.Sale != null)
			{
				PayoutSale.PayoutBanner banner = this._wm.Sale.Banner;
				if (banner != null)
				{
					string text = Localizer.FormatTime(this._wm.Sale.SecondsRemaining, true);
					if (this.Widgets.LabelDescription != null)
					{
						this.Widgets.LabelDescription.text = string.Format(banner.SubTitle, text);
					}
					if (this.Widgets.LabelTimer != null)
					{
						this.Widgets.LabelTimer.text = string.Format(banner.Title, text);
					}
					return;
				}
			}
			this.Enable(false);
		}
	}

	// Token: 0x06000FAE RID: 4014 RVA: 0x0005E5FC File Offset: 0x0005C7FC
	private void Awake()
	{
		this._wm = Hub.Instance.WalletManager;
		Setup.Instance.WalletListener.RegisterListener(this);
		this.OnAwake();
	}

	// Token: 0x06000FAF RID: 4015 RVA: 0x0005E630 File Offset: 0x0005C830
	private void Start()
	{
		this.OnStart();
	}

	// Token: 0x06000FB0 RID: 4016 RVA: 0x0005E638 File Offset: 0x0005C838
	private void Update()
	{
		this.OnUpdate();
	}

	// Token: 0x06000FB1 RID: 4017 RVA: 0x0005E640 File Offset: 0x0005C840
	private void OnDestroy()
	{
		foreach (string text in this._texturesLoaded)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
		Setup.Instance.WalletListener.UnregisterListener(this);
	}

	// Token: 0x06000FB2 RID: 4018 RVA: 0x0005E6BC File Offset: 0x0005C8BC
	protected virtual void RefreshSaleInfo()
	{
		bool flag = false;
		if (this._wm.Sale != null)
		{
			PayoutSale.PayoutBanner banner = this._wm.Sale.Banner;
			if (banner != null)
			{
				this.Enable(true);
				string text = Localizer.FormatTime(this._wm.Sale.SecondsRemaining, true);
				if (this.Widgets.LabelDescription != null)
				{
					this.Widgets.LabelDescription.text = string.Format(banner.SubTitle, text);
				}
				if (this.Widgets.LabelTimer != null)
				{
					this.Widgets.LabelTimer.text = string.Format(banner.Title, text);
				}
				if (!string.IsNullOrEmpty(banner.Image))
				{
					this.LoadTexture(banner.Image, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
				}
				this.Widgets.Backing.color = this._wm.Sale.Colour;
				UIEventListener.Get(base.gameObject).onClick = new UIEventListener.VoidDelegate(this.OnClickBanner);
				flag = true;
			}
		}
		this.Enable(flag);
	}

	// Token: 0x06000FB3 RID: 4019 RVA: 0x0005E7E4 File Offset: 0x0005C9E4
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			if (this.Widgets.Texture != null)
			{
				this.Widgets.Texture.mainTexture = texture;
				this.Widgets.Texture.MakePixelPerfect();
			}
			if (this.Widgets.BeforeLoading != null)
			{
				NGUITools.SetActive(this.Widgets.BeforeLoading, false);
			}
		}
	}

	// Token: 0x06000FB4 RID: 4020 RVA: 0x0005E85C File Offset: 0x0005CA5C
	public void Enable(bool enabled)
	{
		global::EB.Debug.LogWarning("BannerEnable: " + enabled, new object[0]);
		NGUITools.SetActive(base.gameObject, enabled);
	}

	// Token: 0x06000FB5 RID: 4021 RVA: 0x0005E888 File Offset: 0x0005CA88
	private void OnClickBanner(GameObject button)
	{
		ScreenManager.Instance.OpenPopup("SaleUI", true);
	}

	// Token: 0x06000FB6 RID: 4022 RVA: 0x0005E89C File Offset: 0x0005CA9C
	public void OnOffersFetched()
	{
		this.RefreshSaleInfo();
	}

	// Token: 0x06000FB7 RID: 4023 RVA: 0x0005E8A4 File Offset: 0x0005CAA4
	public void OnOfferPurchaseSucceeded(Item item)
	{
	}

	// Token: 0x06000FB8 RID: 4024 RVA: 0x0005E8A8 File Offset: 0x0005CAA8
	public void OnOfferPurchaseFailed(string error)
	{
	}

	// Token: 0x06000FB9 RID: 4025 RVA: 0x0005E8AC File Offset: 0x0005CAAC
	public void OnOfferPurchaseCanceled()
	{
	}

	// Token: 0x04000FBA RID: 4026
	protected SaleBannerBase.BannerWidgets _widgets;

	// Token: 0x04000FBB RID: 4027
	private string _bannerTimerText = string.Empty;

	// Token: 0x04000FBC RID: 4028
	protected List<string> _texturesLoaded = new List<string>();

	// Token: 0x04000FBD RID: 4029
	protected WalletManager _wm;

	// Token: 0x0200024F RID: 591
	protected class BannerWidgets
	{
		// Token: 0x04000FBE RID: 4030
		public GameObject BeforeLoading;

		// Token: 0x04000FBF RID: 4031
		public UITexture Texture;

		// Token: 0x04000FC0 RID: 4032
		public UILabel LabelDescription;

		// Token: 0x04000FC1 RID: 4033
		public UILabel LabelTimer;

		// Token: 0x04000FC2 RID: 4034
		public UISprite Backing;
	}
}
