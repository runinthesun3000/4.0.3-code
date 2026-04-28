using System;
using System.Collections;
using EB;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002A3 RID: 675
public class MyCarsCarItem : MonoBehaviour, FastWalletListener
{
	// Token: 0x0600134E RID: 4942 RVA: 0x0007A4F4 File Offset: 0x000786F4
	private void Awake()
	{
		Setup.Instance.WalletListener.RegisterListener(this);
		this.labelName = Util.GetObjectExactMatch(base.gameObject, "Label").GetComponent<UILabel>();
		this.unknownObj = Util.GetObjectExactMatch(base.gameObject, "Unknown");
		this.knownObj = Util.GetObjectExactMatch(base.gameObject, "Known");
		this.bannerObj = Util.GetObjectExactMatch(base.gameObject, "MiniBanner");
		this.saleBannerObj = Util.GetObjectExactMatch(base.gameObject, "SaleBanner");
		this.lockedObj = Util.GetObjectExactMatch(this.knownObj, "Locked");
		this.lockedLabelName = Util.GetObjectExactMatch(this.lockedObj, "LabelName").GetComponent<UILabel>();
		this.selectedObj = Util.GetObjectExactMatch(this.knownObj, "Selected");
		this.unselectedObj = Util.GetObjectExactMatch(this.knownObj, "Unselected");
		this.hardcurrencyobj = Util.GetObjectExactMatch(this.unselectedObj, "HardCurrency");
		this.softcurrencyobj = Util.GetObjectExactMatch(this.unselectedObj, "SoftCurrency");
		this.tokencurrencyobj = Util.GetObjectExactMatch(this.unselectedObj, "CarTokenCurrency");
		this._prestigeObj = Util.GetObjectExactMatch(base.gameObject, "PrestigeIcon");
		this._testTrackBox = Util.GetObjectExactMatch(base.gameObject, "bgTestTrack_scale");
		this._testTrackCheckmark = Util.GetObjectExactMatch(Util.GetObjectExactMatch(base.gameObject, "bgTestTrack_scale"), "CompletedCheckmark");
		this._testTrackCheckmarkBorder = Util.GetObjectExactMatch(Util.GetObjectExactMatch(base.gameObject, "bgTestTrack_scale"), "CheckBoxBorder");
		this.legendaryCarHint = Util.GetObjectExactMatch(base.gameObject, "LegendaryCarHint");
		this._eliteIcon = Util.GetObjectExactMatch(base.gameObject, "EliteIcon");
		this._timerObj = Util.GetObjectExactMatch(base.gameObject, "Timer");
		this._trialProgressLabel = Util.GetObjectExactMatch(base.gameObject, "ProgressLabel").GetComponent<UILabel>();
		this._thumbnailTexture = Util.GetObjectExactMatch(this.knownObj, "Texture").GetComponent<UITexture>();
		this._timerLabel = Util.FindComponent<UILabel>(this._timerObj);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "frameRegular");
		if (objectExactMatch != null)
		{
			this._bgSprite = objectExactMatch.GetComponent<UISprite>();
			if (this._bgSprite != null)
			{
				this._originalColor = this._bgSprite.color;
			}
		}
		this.parent = null;
	}

	// Token: 0x0600134F RID: 4943 RVA: 0x0007A76C File Offset: 0x0007896C
	private void Start()
	{
		Coroutines.NextFrame(SafeAction.Wrap(this, delegate
		{
			UILabel component = Util.GetObjectExactMatch(this.bannerObj, "LabelName").GetComponent<UILabel>();
			UIUtils.ResizeLabelForText(component);
		}));
	}

	// Token: 0x06001350 RID: 4944 RVA: 0x0007A788 File Offset: 0x00078988
	public void CarTokensUpdated()
	{
		this.Init(this.parent, this.carInfo);
	}

	// Token: 0x06001351 RID: 4945 RVA: 0x0007A79C File Offset: 0x0007899C
	public void Init(MyCarsUI parentScreen, MyCarsCarItem.MyCarInfo info)
	{
		this.parent = parentScreen;
		global::EB.Debug.Log("Creating tutorial hook for " + info.carMetaData.name, new object[0]);
		TutorialHook component = base.GetComponent<TutorialHook>();
		if (component != null)
		{
			component._tutorialId = info.carMetaData.name;
		}
		this.carInfo = info;
		this._isHeroOrLegend = this.carInfo.carMetaData.isLegendary || this.carInfo.carMetaData.isHero;
		this.labelName.text = this.carInfo.carMetaData.friendlyName;
		if ((double)this.labelName.relativeSize.y > 1.1)
		{
			this.labelName.font = this.fontSelector;
			this.labelName.MakePixelPerfect();
		}
		this.lockedLabelName.text = this.carInfo.carMetaData.friendlyName;
		if ((double)this.lockedLabelName.relativeSize.y > 1.1)
		{
			this.lockedLabelName.font = this.fontSelector;
			this.lockedLabelName.MakePixelPerfect();
		}
		UIUtils.CenterSpriteAndLabel(this.lockedObj, "IconLock", "LabelName");
		UIUtils.CenterSpriteAndLabel(this.hardcurrencyobj, "spriteHardCurrency", "LabelHardCurrency");
		UIUtils.CenterSpriteAndLabel(this.softcurrencyobj, "spriteSoftCurrency", "LabelSoftCurrency");
		UIUtils.CenterSpriteAndLabel(this.unselectedObj, "HardCurrency", "SoftCurrency");
		int num = (int)this.carInfo.record.recipe.CarClass;
		num = Mathf.Clamp(num, 0, Tuning.Instance.TierColors.Length - 1);
		GameObject objectExactMatch = Util.GetObjectExactMatch(this.knownObj, "PI");
		if (objectExactMatch != null)
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "iconPI");
			if (objectExactMatch2 != null)
			{
				UISprite component2 = objectExactMatch2.GetComponent<UISprite>();
				if (component2 != null)
				{
					component2.color = Tuning.Instance.TierColors[num];
				}
			}
			GameObject gameObject = Util.GetObjectExactMatch(objectExactMatch, "LabelPI");
			if (gameObject != null)
			{
				UILabel component3 = gameObject.GetComponent<UILabel>();
				if (component3 != null && info.state != MyCarsCarItem.MyCarInfo.CarState.Unknown)
				{
					component3.text = CarStatsDisplayHelper.Instance.GetPI(info.carMetaData.name, info.record.carId, info.carMetaData.hash).ToString();
				}
			}
			gameObject = Util.GetObjectExactMatch(objectExactMatch, "LabelMaxPI");
			if (gameObject != null)
			{
				UILabel component4 = gameObject.GetComponent<UILabel>();
				if (component4 != null && info.state != MyCarsCarItem.MyCarInfo.CarState.Unknown)
				{
					component4.text = "/" + ((!string.IsNullOrEmpty(info.record.recipe.PrestigeCar)) ? CarStatsDisplayHelper.Instance.GetMaxPIForPrestigeCar(info.record) : CarStatsDisplayHelper.Instance.GetMaxPiForDefaultClass(info.carMetaData)).ToString();
				}
			}
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "iconLogo");
		if (objectExactMatch3 != null)
		{
			UISprite component5 = objectExactMatch3.GetComponent<UISprite>();
			if (component5 != null)
			{
				component5.spriteName = this.carInfo.carMetaData.logoSpriteName;
				component5.MakePixelPerfect();
				component5.transform.localScale *= 0.63f;
			}
		}
		bool flag = this.carInfo.carMetaData.softCostSale > 0 || this.carInfo.carMetaData.hardCostSale > 0;
		bool flag2 = this.carInfo.carMetaData.carTokenSaleExpiryTime > 0 && this.carInfo.carMetaData.carTokenOnSalePrice > 0;
		bool flag3 = this.carInfo.state == MyCarsCarItem.MyCarInfo.CarState.Unselected || this.carInfo.state == MyCarsCarItem.MyCarInfo.CarState.Locked;
		this.UpdateState();
		if ((flag2 || flag) && flag3)
		{
			GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "bgBottom");
			if (objectExactMatch4 != null)
			{
				NGUITools.SetActive(objectExactMatch4, false);
			}
			GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "Timer");
			if (objectExactMatch5 != null && !flag2)
			{
				NGUITools.SetActive(objectExactMatch5, false);
			}
			GameObject objectExactMatch6 = Util.GetObjectExactMatch(base.gameObject, "NewBanner");
			if (!info.carMetaData.IsGachaOnly())
			{
				NGUITools.SetActive(objectExactMatch6, false);
			}
		}
		else
		{
			if (this.saleBannerObj != null)
			{
				NGUITools.SetActive(this.saleBannerObj, false);
			}
			GameObject objectExactMatch7 = Util.GetObjectExactMatch(base.gameObject, "bgBottomSale");
			if (objectExactMatch7 != null)
			{
				NGUITools.SetActive(objectExactMatch7, false);
			}
			GameObject objectExactMatch8 = Util.GetObjectExactMatch(base.gameObject, "Timer");
			if (objectExactMatch8 != null)
			{
				NGUITools.SetActive(objectExactMatch8, false);
			}
			GameObject objectExactMatch9 = Util.GetObjectExactMatch(base.gameObject, "NewBanner");
			if (!info.carMetaData.IsGachaOnly())
			{
				NGUITools.SetActive(objectExactMatch9, false);
			}
		}
		bool flag4 = TutorialManager.Instance.IsTutorialCompleted();
		if (TournamentManager.Instance.Latest != null && TournamentManager.Instance.Latest.isTestTrackEvent && TournamentManager.Instance.Latest.IsActive() && flag4)
		{
			NGUITools.SetActive(this._testTrackBox, true);
			if (TournamentManager.Instance.Latest.IsActive())
			{
				bool flag5 = TournamentCarUseTracker.Instance.IsCarComplete(this.carInfo.record.carId);
				NGUITools.SetActive(this._testTrackCheckmark, flag5);
				NGUITools.SetActive(this._testTrackCheckmarkBorder, flag5);
				NGUITools.SetActive(this._trialProgressLabel.gameObject, !flag5);
				if (!flag5)
				{
					this._trialProgressLabel.text = TournamentCarUseTracker.Instance.GetCarProgress(this.carInfo.record.carId).ToString() + "/" + 6.ToString();
				}
			}
		}
		else
		{
			NGUITools.SetActive(this._testTrackBox, false);
		}
		if (info.record.recipe.IsCurrentlyElite())
		{
			NGUITools.SetActive(this._eliteIcon, true);
			TexturePoolManager.Instance.LoadTexture("ui_misc/Elite_badge", this, new global::EB.Action<Texture2D>(this.OnEliteIconLoaded));
		}
		bool flag6 = Profile.Instance.IsRecipeOwned(this.carInfo.record.carId, this.carInfo.record.recipe.hash) && this.carInfo.record.recipe.CarClass > (CarClass.CAR_CLASS)CarDB.GetCarMetaData(this.carInfo.record.recipe.hash).carClass;
		NGUITools.SetActive(this._prestigeObj, flag6);
		GameObject objectExactMatch10 = Util.GetObjectExactMatch(base.gameObject, "LabelSoftCurrency");
		if (objectExactMatch10 != null)
		{
			UILabel component6 = objectExactMatch10.GetComponent<UILabel>();
			if (component6 != null)
			{
				bool flag7 = this.carInfo.carMetaData.softCostSale > 0;
				int num2 = ((!flag7) ? this.carInfo.carMetaData.softCost : this.carInfo.carMetaData.softCostSale);
				component6.text = Localizer.FormatNumber((float)num2, true);
			}
		}
		GameObject objectExactMatch11 = Util.GetObjectExactMatch(base.gameObject, "LabelHardCurrency");
		if (objectExactMatch11 != null)
		{
			UILabel component7 = objectExactMatch11.GetComponent<UILabel>();
			if (component7 != null)
			{
				bool flag8 = this.carInfo.carMetaData.hardCostSale > 0;
				int num3 = ((!flag8) ? this.carInfo.carMetaData.hardCost : this.carInfo.carMetaData.hardCostSale);
				component7.text = Localizer.FormatNumber((float)num3, true);
			}
		}
		GameObject objectExactMatch12 = Util.GetObjectExactMatch(base.gameObject, "CarTokenCurrency");
		GameObject objectExactMatch13 = Util.GetObjectExactMatch(objectExactMatch12, "CarTokenProgress");
		if (objectExactMatch12 != null)
		{
			int num4 = ((!flag2) ? this.carInfo.carMetaData.carTokenBuyPrice : this.carInfo.carMetaData.carTokenOnSalePrice);
			UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch12);
			string text = Localizer.FormatNumber((float)num4, true);
			string text2 = text;
			uilabel.text = text2;
			UIUtils.CenterSpriteAndLabel(objectExactMatch12, "spriteCarTokenCurrency", "CarTokenLabel");
		}
		NGUITools.SetActive(this.softcurrencyobj, false);
		if ((float)this.carInfo.carMetaData.hardCost <= 0f)
		{
			NGUITools.SetActive(this.hardcurrencyobj, false);
		}
		if ((this.carInfo.carMetaData.isHero && !flag2) || (this.carInfo.carMetaData.carTokenBuyPrice <= 0 && !flag2))
		{
			NGUITools.SetActive(this.tokencurrencyobj, false);
		}
		if ((!this.carInfo.carMetaData.isHero || flag2) && !this.carInfo.carMetaData.IsGachaOnly())
		{
			NGUITools.SetActive(this.legendaryCarHint, false);
		}
		GameObject objectExactMatch14 = Util.GetObjectExactMatch(base.gameObject, "HeroTag");
		NGUITools.SetActive(objectExactMatch14, this.carInfo.carMetaData.name.Contains("ff6") || this.carInfo.carMetaData.ShowHeroFlag);
	}

	// Token: 0x06001352 RID: 4946 RVA: 0x0007B15C File Offset: 0x0007935C
	private void UpdateCarThumbnail()
	{
		if (this.carInfo.record.recipe.IsEliteCar())
		{
			TexturePoolManager.Instance.LoadTexture(this.EliteThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnEliteTextureLoaded));
		}
		else if (Profile.Instance.IsRecipeOwned(this.carInfo.record.carId, this.carInfo.record.recipe.hash))
		{
			TexturePoolManager.Instance.LoadTexture(this.UserThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnUserTextureLoaded));
		}
		else
		{
			TexturePoolManager.Instance.LoadTexture(this.StockThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
		}
	}

	// Token: 0x06001353 RID: 4947 RVA: 0x0007B218 File Offset: 0x00079418
	private void Update()
	{
		if (this.carInfo.carMetaData.carTokenSaleExpiryTime > 0 && this.carInfo.carMetaData.carTokenOnSalePrice > 0 && this._timerLabel != null)
		{
			this._timerLabel.text = Localizer.FormatTime(this.carInfo.carMetaData.carTokenSaleExpiryTime, true);
		}
	}

	// Token: 0x170002AD RID: 685
	// (get) Token: 0x06001354 RID: 4948 RVA: 0x0007B284 File Offset: 0x00079484
	private string StockThumbnailTexturePath
	{
		get
		{
			return "ui_thumbnails/" + this.carInfo.carMetaData.name;
		}
	}

	// Token: 0x170002AE RID: 686
	// (get) Token: 0x06001355 RID: 4949 RVA: 0x0007B2A0 File Offset: 0x000794A0
	private string EliteThumbnailTexturePath
	{
		get
		{
			return "ui_elite_thumbnails/" + this.carInfo.carMetaData.name;
		}
	}

	// Token: 0x170002AF RID: 687
	// (get) Token: 0x06001356 RID: 4950 RVA: 0x0007B2BC File Offset: 0x000794BC
	private string UserThumbnailTexturePath
	{
		get
		{
			return string.Concat(new string[]
			{
				"file://",
				Application.persistentDataPath,
				"/CarThumb_",
				Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
				"_",
				this.carInfo.record.carId,
				"_",
				this.carInfo.record.recipe.GetVisualUpgradeString(),
				".jpg"
			});
		}
	}

	// Token: 0x170002B0 RID: 688
	// (get) Token: 0x06001357 RID: 4951 RVA: 0x0007B350 File Offset: 0x00079550
	private string UserOldThumbnailTexturePath
	{
		get
		{
			return string.Concat(new object[]
			{
				"file://",
				Application.persistentDataPath,
				"/CarThumb_",
				Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
				"_",
				this.carInfo.record.recipe.hash,
				".jpg"
			});
		}
	}

	// Token: 0x06001358 RID: 4952 RVA: 0x0007B3CC File Offset: 0x000795CC
	private void UpdateState()
	{
		bool flag = false;
		WalletManager walletManager = Hub.Instance.WalletManager;
		if (walletManager.Sale != null)
		{
			RedeemerItem redeemerItem = new RedeemerItem("car", this.carInfo.carMetaData.name.Replace("car_attribute_", string.Empty), 1);
			flag = walletManager.PayoutsContainRedeemer(redeemerItem);
			UIUtils.SetLabelContents(this.bannerObj, "LabelName", walletManager.Sale.Banner.Title);
		}
		this._bgSprite.color = this._originalColor;
		NGUITools.SetActive(this.labelName.gameObject, true);
		if (this.carInfo.carMetaData.isLegendary || this.carInfo.carMetaData.ShowHeroFlag)
		{
			this._bgSprite.color = this.legendaryCarColor;
		}
		else if (this.carInfo.carMetaData.isHero)
		{
			this._bgSprite.color = this.heroCarColor;
		}
		else
		{
			this._bgSprite.color = this._originalColor;
		}
		bool flag2 = this.carInfo.carMetaData.carTokenSaleExpiryTime > 0 && this.carInfo.carMetaData.carTokenOnSalePrice > 0;
		switch (this.carInfo.state)
		{
		case MyCarsCarItem.MyCarInfo.CarState.Unselected:
			NGUITools.SetActive(this.bannerObj, SaleManager.Instance.IsSaleAvailable && flag);
			NGUITools.SetActive(this.unknownObj, false);
			NGUITools.SetActive(this.knownObj, true);
			NGUITools.SetActive(this.lockedObj, false);
			NGUITools.SetActive(this._timerObj, flag2);
			NGUITools.SetActive(this.saleBannerObj, flag2);
			NGUITools.SetActive(this.selectedObj, false);
			NGUITools.SetActive(this.unselectedObj, true);
			this.UpdateCarThumbnail();
			break;
		case MyCarsCarItem.MyCarInfo.CarState.Selected:
			this._bgSprite.color = this.selectedColor;
			NGUITools.SetActive(this.unknownObj, false);
			NGUITools.SetActive(this.knownObj, true);
			NGUITools.SetActive(this.lockedObj, false);
			NGUITools.SetActive(this.selectedObj, true);
			NGUITools.SetActive(this.unselectedObj, false);
			NGUITools.SetActive(this.bannerObj, false);
			this.UpdateCarThumbnail();
			break;
		case MyCarsCarItem.MyCarInfo.CarState.Locked:
		{
			NGUITools.SetActive(this.unknownObj, false);
			NGUITools.SetActive(this.knownObj, true);
			NGUITools.SetActive(this._timerObj, flag2);
			NGUITools.SetActive(this.lockedObj, !this.carInfo.carMetaData.isHero);
			NGUITools.SetActive(this.labelName.gameObject, this.carInfo.carMetaData.isHero);
			NGUITools.SetActive(this.selectedObj, false);
			NGUITools.SetActive(this.unselectedObj, this.carInfo.carMetaData.isHero);
			NGUITools.SetActive(this.bannerObj, SaleManager.Instance.IsSaleAvailable && flag);
			NGUITools.SetActive(this.legendaryCarHint, this.carInfo.carMetaData.isHero && !flag2);
			NGUITools.SetActive(this.tokencurrencyobj, flag2);
			GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "bgBottom");
			if (gameObject != null)
			{
				NGUITools.SetActive(gameObject, true);
			}
			gameObject = Util.GetObjectExactMatch(base.gameObject, "bgBottomSale");
			if (gameObject != null && flag2)
			{
				NGUITools.SetActive(gameObject, true);
			}
			else
			{
				NGUITools.SetActive(gameObject, false);
			}
			this.UpdateCarThumbnail();
			break;
		}
		case MyCarsCarItem.MyCarInfo.CarState.Owned:
		{
			NGUITools.SetActive(this.unknownObj, false);
			NGUITools.SetActive(this.knownObj, true);
			NGUITools.SetActive(this._timerObj, false);
			NGUITools.SetActive(this.lockedObj, false);
			NGUITools.SetActive(this.selectedObj, true);
			NGUITools.SetActive(this.unselectedObj, false);
			NGUITools.SetActive(this.bannerObj, false);
			this._bgSprite.color = this.ownedColor;
			GameObject objectExactMatch = Util.GetObjectExactMatch(this.selectedObj, "LabelSelected");
			if (objectExactMatch != null)
			{
				UILabel component = objectExactMatch.GetComponent<UILabel>();
				if (component != null)
				{
					component.text = "ID_UI_MYCAR_OWNED";
					component.color = this.ownedLabelColor;
				}
			}
			this.UpdateCarThumbnail();
			break;
		}
		case MyCarsCarItem.MyCarInfo.CarState.Unknown:
			NGUITools.SetActive(this.unknownObj, true);
			NGUITools.SetActive(this.knownObj, false);
			break;
		}
	}

	// Token: 0x06001359 RID: 4953 RVA: 0x0007B844 File Offset: 0x00079A44
	private void OnClick()
	{
		if (!string.IsNullOrEmpty(this.carInfo.carMetaData.name))
		{
			CarDB.Recipe recipe = this.carInfo.record.recipe;
			if (recipe == null)
			{
				global::EB.Debug.LogWarning("Getting default recipe!", new object[0]);
				this.carInfo.record.recipe = CarDB.GetRecipe(this.carInfo.carMetaData);
				recipe = this.carInfo.record.recipe;
				recipe.quartermile = this.carInfo.record.quartermile;
			}
			if (this.parent != null)
			{
				this.parent.SwapCar(recipe, false);
			}
			else
			{
				global::EB.Debug.LogError("No parent screen! Sending message instead, but this will break the details screen!", new object[0]);
				base.SendMessageUpwards("SwapCar", recipe);
			}
			Hashtable hashtable = new Hashtable();
			hashtable.Add("CarSelected", true);
			UICameraController.Instance.SendMessage("BackSelectedParam", hashtable);
			GameObject gameObject = ScreenManager.Instance.OpenScreen("CarDetailsUI", false);
			if (gameObject != null)
			{
				CarDetailsUI component = gameObject.GetComponent<CarDetailsUI>();
				if (component != null)
				{
					component.Init(this.carInfo);
				}
			}
		}
	}

	// Token: 0x0600135A RID: 4954 RVA: 0x0007B97C File Offset: 0x00079B7C
	public void OnUserTextureLoaded(Texture2D texture)
	{
		if (texture == null)
		{
			TexturePoolManager.Instance.LoadTexture(this.UserOldThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnUserOldTextureLoaded));
			return;
		}
		this._thumbnailTexture.mainTexture = texture;
		this._thumbnailTexture.MakePixelPerfect();
		this._curTexturePath = this.UserThumbnailTexturePath;
	}

	// Token: 0x0600135B RID: 4955 RVA: 0x0007B9D8 File Offset: 0x00079BD8
	public void OnUserOldTextureLoaded(Texture2D texture)
	{
		if (texture == null)
		{
			TexturePoolManager.Instance.LoadTexture(this.StockThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
			return;
		}
		this._thumbnailTexture.mainTexture = texture;
		this._thumbnailTexture.MakePixelPerfect();
		this._curTexturePath = this.UserOldThumbnailTexturePath;
	}

	// Token: 0x0600135C RID: 4956 RVA: 0x0007BA34 File Offset: 0x00079C34
	public void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._thumbnailTexture.mainTexture = texture;
			this._curTexturePath = this.StockThumbnailTexturePath;
		}
		else
		{
			global::EB.Debug.LogWarning("failed to load thumbnail for " + this.carInfo.carMetaData.name, new object[0]);
		}
	}

	// Token: 0x0600135D RID: 4957 RVA: 0x0007BA90 File Offset: 0x00079C90
	public void OnEliteTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._thumbnailTexture.mainTexture = texture;
			this._curTexturePath = this.EliteThumbnailTexturePath;
		}
		else
		{
			global::EB.Debug.LogWarning("failed to load thumbnail for " + this.carInfo.carMetaData.name, new object[0]);
		}
	}

	// Token: 0x0600135E RID: 4958 RVA: 0x0007BAEC File Offset: 0x00079CEC
	private void OnEliteIconLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._eliteIcon.GetComponent<UITexture>().mainTexture = texture;
		}
		else
		{
			global::EB.Debug.LogWarning("Could not load elite car Icon texture", new object[0]);
		}
	}

	// Token: 0x0600135F RID: 4959 RVA: 0x0007BB2C File Offset: 0x00079D2C
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._curTexturePath);
	}

	// Token: 0x06001360 RID: 4960 RVA: 0x0007BB40 File Offset: 0x00079D40
	private void OnDestroy()
	{
		this.ReleaseTexture();
		Setup.Instance.WalletListener.UnregisterListener(this);
	}

	// Token: 0x06001361 RID: 4961 RVA: 0x0007BB58 File Offset: 0x00079D58
	public void OnOffersFetched()
	{
		this.UpdateState();
	}

	// Token: 0x06001362 RID: 4962 RVA: 0x0007BB60 File Offset: 0x00079D60
	public void OnOfferPurchaseFailed(string error)
	{
	}

	// Token: 0x06001363 RID: 4963 RVA: 0x0007BB64 File Offset: 0x00079D64
	public void OnOfferPurchaseSucceeded(Item item)
	{
	}

	// Token: 0x06001364 RID: 4964 RVA: 0x0007BB68 File Offset: 0x00079D68
	public void OnOfferPurchaseCanceled()
	{
	}

	// Token: 0x04001331 RID: 4913
	private UILabel labelName;

	// Token: 0x04001332 RID: 4914
	private UILabel lockedLabelName;

	// Token: 0x04001333 RID: 4915
	private UILabel _timerLabel;

	// Token: 0x04001334 RID: 4916
	private MyCarsCarItem.MyCarInfo carInfo;

	// Token: 0x04001335 RID: 4917
	private GameObject bannerObj;

	// Token: 0x04001336 RID: 4918
	private GameObject unknownObj;

	// Token: 0x04001337 RID: 4919
	private GameObject knownObj;

	// Token: 0x04001338 RID: 4920
	private GameObject lockedObj;

	// Token: 0x04001339 RID: 4921
	private GameObject selectedObj;

	// Token: 0x0400133A RID: 4922
	private GameObject unselectedObj;

	// Token: 0x0400133B RID: 4923
	private GameObject hardcurrencyobj;

	// Token: 0x0400133C RID: 4924
	private GameObject softcurrencyobj;

	// Token: 0x0400133D RID: 4925
	private GameObject tokencurrencyobj;

	// Token: 0x0400133E RID: 4926
	private GameObject saleBannerObj;

	// Token: 0x0400133F RID: 4927
	private GameObject _prestigeObj;

	// Token: 0x04001340 RID: 4928
	private GameObject _testTrackCheckmark;

	// Token: 0x04001341 RID: 4929
	private GameObject _testTrackCheckmarkBorder;

	// Token: 0x04001342 RID: 4930
	private GameObject _testTrackBox;

	// Token: 0x04001343 RID: 4931
	private GameObject _eliteIcon;

	// Token: 0x04001344 RID: 4932
	private GameObject legendaryCarHint;

	// Token: 0x04001345 RID: 4933
	private GameObject _timerObj;

	// Token: 0x04001346 RID: 4934
	public Color ownedColor = Color.cyan;

	// Token: 0x04001347 RID: 4935
	public Color selectedColor = Color.green;

	// Token: 0x04001348 RID: 4936
	public Color heroCarColor = new Color(1f, 0.6509804f, 0f);

	// Token: 0x04001349 RID: 4937
	public Color legendaryCarColor = new Color(0.623529434f, 1f, 1f);

	// Token: 0x0400134A RID: 4938
	public Color ownedLabelColor = Color.green;

	// Token: 0x0400134B RID: 4939
	public Color saleColor = Color.red;

	// Token: 0x0400134C RID: 4940
	public UIFontBase fontSelector;

	// Token: 0x0400134D RID: 4941
	private MyCarsUI parent;

	// Token: 0x0400134E RID: 4942
	private UILabel _trialProgressLabel;

	// Token: 0x0400134F RID: 4943
	private UITexture _thumbnailTexture;

	// Token: 0x04001350 RID: 4944
	private string _curTexturePath;

	// Token: 0x04001351 RID: 4945
	private UISprite _bgSprite;

	// Token: 0x04001352 RID: 4946
	private Color _originalColor;

	// Token: 0x04001353 RID: 4947
	private bool _isHeroOrLegend;

	// Token: 0x020002A4 RID: 676
	public class MyCarInfo
	{
		// Token: 0x04001354 RID: 4948
		public CarDB.CarMetaData carMetaData;

		// Token: 0x04001355 RID: 4949
		public MyCarsCarItem.MyCarInfo.CarState state;

		// Token: 0x04001356 RID: 4950
		public CarManager.CarRecord record;

		// Token: 0x020002A5 RID: 677
		public enum CarState
		{
			// Token: 0x04001358 RID: 4952
			Unselected,
			// Token: 0x04001359 RID: 4953
			Selected,
			// Token: 0x0400135A RID: 4954
			Locked,
			// Token: 0x0400135B RID: 4955
			Owned,
			// Token: 0x0400135C RID: 4956
			Unknown
		}
	}
}
