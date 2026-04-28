using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200029F RID: 671
public class CarDetailsUI : MonoBehaviour
{
	// Token: 0x170002A9 RID: 681
	// (get) Token: 0x060012F8 RID: 4856 RVA: 0x000785AC File Offset: 0x000767AC
	public CarDB.Recipe CarRecipe
	{
		get
		{
			return this._carInfo.record.recipe;
		}
	}

	// Token: 0x060012F9 RID: 4857 RVA: 0x000785C0 File Offset: 0x000767C0
	private void Awake()
	{
		this._banner = Util.GetObjectExactMatch(base.gameObject, "Banner").GetComponent<CarDetailsBanner>();
		this._tokenSaleTimer = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "LabelTokenSaleTimer"));
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "XPBar");
		if (objectExactMatch != null)
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "FirstBar");
			this._progressBarMaxLength = objectExactMatch2.transform.localScale.x;
		}
		this._lockPanel = Util.GetObjectExactMatch(base.gameObject, "Locked");
		this._eliteIcon = Util.GetObjectExactMatch(base.gameObject, "EliteIcon");
		NGUITools.SetActive(this._eliteIcon, false);
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("EnableRender");
			Camera.mainCamera.SendMessage("EnableInput");
		}
		string text = "ui_gacha/car_keys";
		this.texturesLoaded.Add(text);
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnKeyTextureLoaded));
		this._flareAnimationHolder = Util.GetObjectExactMatch(base.gameObject, "FlareAnimation");
		if (this._flareAnimationHolder != null)
		{
			NGUITools.SetActive(this._flareAnimationHolder, false);
		}
	}

	// Token: 0x060012FA RID: 4858 RVA: 0x00078714 File Offset: 0x00076914
	private void OnDestroy()
	{
		foreach (string text in this.texturesLoaded)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x060012FB RID: 4859 RVA: 0x00078780 File Offset: 0x00076980
	public void Init(MyCarsCarItem.MyCarInfo info)
	{
		base.StartCoroutine(this.DoInit(info));
	}

	// Token: 0x060012FC RID: 4860 RVA: 0x00078790 File Offset: 0x00076990
	public string GetCarViewed()
	{
		return this._carInfo.carMetaData.name;
	}

	// Token: 0x060012FD RID: 4861 RVA: 0x000787A4 File Offset: 0x000769A4
	public void CarTokensUpdated()
	{
		base.StartCoroutine(this.DoInit(this._carInfo));
	}

	// Token: 0x060012FE RID: 4862 RVA: 0x000787BC File Offset: 0x000769BC
	private IEnumerator DoInit(MyCarsCarItem.MyCarInfo info)
	{
		global::EB.Debug.Log("Car JSON:\n" + info.record.recipe.ToJson(), new object[0]);
		string bonus = Localizer.GetString("ID_UI_HUD_BONUS");
		bool isMember = PremiumAccountManager.Instance.IsMember();
		this._carInfo = info;
		this._isHeroOrLegend = this._carInfo.carMetaData.isLegendary || this._carInfo.carMetaData.isHero;
		bool tokenSale = this._carInfo.carMetaData.carTokenOnSalePrice > 0 && this._carInfo.carMetaData.carTokenSaleExpiryTime > 0;
		if (info.state == MyCarsCarItem.MyCarInfo.CarState.Locked && !this._carInfo.carMetaData.isHero)
		{
			string unlockPrereq = ((!string.IsNullOrEmpty(info.carMetaData.unlockPrereq)) ? info.carMetaData.unlockPrereq : "ID_UI_CAR_UNLOCK_DEFAULT");
			NGUITools.SetActive(this._lockPanel, true);
			UIUtils.SetLabelContents(this._lockPanel, unlockPrereq);
			base.StartCoroutine(this.DisplayLockedMessage());
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLockedCarSelected", typeof(SequenceEvent_GameEvent));
		}
		else
		{
			NGUITools.SetActive(this._lockPanel, false);
		}
		GameObject purchaseBtn = Util.GetObjectExactMatch(base.gameObject, "Purchase");
		GameObject selectBtn = Util.GetObjectExactMatch(base.gameObject, "Select_btn");
		GameObject sellBtn = Util.GetObjectExactMatch(base.gameObject, "Sell_btn");
		bool isOwned = Profile.Instance.IsRecipeOwned(info.record.carId, info.carMetaData.hash);
		if (isOwned)
		{
			NGUITools.SetActive(purchaseBtn, false);
		}
		else
		{
			NGUITools.SetActive(selectBtn, false);
			NGUITools.SetActive(sellBtn, false);
		}
		GameObject labelCarNameObj = Util.GetObjectExactMatch(base.gameObject, "LabelCarName");
		if (labelCarNameObj != null)
		{
			UILabel labelCarName = labelCarNameObj.GetComponent<UILabel>();
			if (labelCarName != null)
			{
				labelCarName.text = this._carInfo.carMetaData.friendlyName;
				if (SaleManager.Instance.IsSaleAvailable)
				{
					labelCarName.lineWidth = this._carNameMaxLineWidth;
				}
			}
		}
		GameObject iconLogoObj = Util.GetObjectExactMatch(base.gameObject, "iconLogo");
		if (iconLogoObj != null)
		{
			UISprite iconLogo = iconLogoObj.GetComponent<UISprite>();
			if (iconLogo != null)
			{
				iconLogo.spriteName = this._carInfo.carMetaData.logoSpriteName;
				iconLogo.MakePixelPerfect();
				iconLogo.transform.localScale *= 0.8f;
			}
		}
		bool hardSale = this._carInfo.carMetaData.hardCostSale > 0;
		GameObject hardObj = Util.GetObjectExactMatch(base.gameObject, "LabelHardCost");
		if (hardObj != null)
		{
			UILabel hardLabel = hardObj.GetComponent<UILabel>();
			if (hardLabel != null)
			{
				hardLabel.text = ((!hardSale) ? this._carInfo.carMetaData.hardCost.ToString() : this._carInfo.carMetaData.hardCostSale.ToString());
			}
		}
		GameObject hardSaleObj = Util.GetObjectExactMatch(base.gameObject, "LabelHardCostSale");
		if (hardSaleObj != null)
		{
			if (hardSale)
			{
				UILabel saleLabel = hardSaleObj.GetComponent<UILabel>();
				if (saleLabel != null)
				{
					saleLabel.text = this._carInfo.carMetaData.hardCost.ToString();
				}
			}
			else
			{
				NGUITools.SetActive(hardSaleObj, false);
			}
		}
		GameObject hardBannerObj = Util.GetObjectExactMatch(base.gameObject, "SaleBannerHard");
		if (hardBannerObj != null && !hardSale)
		{
			NGUITools.SetActive(hardBannerObj, false);
		}
		GameObject tokenObj = Util.GetObjectExactMatch(base.gameObject, "LabelTokenCost");
		if (tokenObj != null)
		{
			UILabel tokenLabel = tokenObj.GetComponent<UILabel>();
			int cost = ((!tokenSale) ? this._carInfo.carMetaData.carTokenBuyPrice : this._carInfo.carMetaData.carTokenOnSalePrice);
			if (tokenLabel != null)
			{
				tokenLabel.text = cost.ToString();
			}
			if (Setup.Instance.InventoryListener.NumCarTokens >= cost)
			{
				GameObject getTokensPanel = Util.GetObjectExactMatch(base.gameObject, "GetTokensPanel");
				if (getTokensPanel != null)
				{
					NGUITools.SetActive(getTokensPanel, false);
				}
			}
		}
		GameObject tokensBannerObj = Util.GetObjectExactMatch(base.gameObject, "SaleBannerTokens");
		if (tokensBannerObj != null && !tokenSale)
		{
			NGUITools.SetActive(tokensBannerObj, false);
		}
		GameObject tokenSaleObj = Util.GetObjectExactMatch(base.gameObject, "LabelTokenCostSale");
		if (tokenSaleObj != null)
		{
			if (tokenSale)
			{
				UILabel saleLabel2 = tokenSaleObj.GetComponent<UILabel>();
				if (saleLabel2 != null)
				{
					NGUITools.SetActive(saleLabel2.gameObject, !this._carInfo.carMetaData.isHero);
					saleLabel2.text = this._carInfo.carMetaData.carTokenBuyPrice.ToString();
				}
				GameObject heroException = Util.GetObjectExactMatch(base.gameObject, "HeroCarException");
				if (heroException != null && this._carInfo.carMetaData.isHero)
				{
					NGUITools.SetActive(heroException, false);
				}
			}
			else
			{
				NGUITools.SetActive(tokenSaleObj, false);
			}
		}
		UILabel sellValueLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(sellBtn, "TokenValueLabel"));
		int value = this._carInfo.carMetaData.carTokenSellValue;
		if (!string.IsNullOrEmpty(this._carInfo.record.recipe.PrestigeCar))
		{
			value = CarTokenManager.Instance.GetCarTokenInfo(this._carInfo.record.recipe.PrestigeCar).sellValue;
		}
		if (value > 0)
		{
			if (this.CanSell())
			{
				sellValueLabel.text = value.ToString();
				GameObject sellNotAllowed = Util.GetObjectExactMatch(base.gameObject, "SellNotAllowed");
				NGUITools.SetActive(sellNotAllowed, false);
			}
			else
			{
				GameObject sellAllowed = Util.GetObjectExactMatch(base.gameObject, "SellAllowed");
				NGUITools.SetActive(sellAllowed, false);
			}
		}
		else
		{
			NGUITools.SetActive(sellBtn, false);
		}
		GameObject hardXPRewardObj = Util.GetObjectExactMatch(base.gameObject, "LabelHardXP");
		if (hardXPRewardObj != null)
		{
			UILabel hardLabel2 = hardXPRewardObj.GetComponent<UILabel>();
			int xpRewardBase = Economy.CalculateXPForHardSpent(this._carInfo.carMetaData.hardCost, false);
			if (hardLabel2 != null)
			{
				hardLabel2.text = bonus + " +" + xpRewardBase.ToString();
				if (isMember)
				{
					int xpRewardPremium = Economy.CalculateXPForHardSpent(this._carInfo.carMetaData.hardCost, true);
					global::EB.Action<UILabel> cbGlow = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
					{
						if (!this._doGlowAfterTextAnimationsComplete)
						{
							return;
						}
						this.GlowText(l, xpRewardPremium.ToString(), true);
					});
					AnimateText.Do(hardLabel2, (float)xpRewardBase, (float)xpRewardPremium, bonus + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, cbGlow, null);
				}
			}
		}
		if (info.state == MyCarsCarItem.MyCarInfo.CarState.Locked && !tokenSale)
		{
			GameObject btn = Util.GetObjectExactMatch(base.gameObject, "Soft");
			if (btn != null)
			{
				UIPanel panel = btn.GetComponent<UIPanel>();
				if (panel != null)
				{
					panel.alpha = 0f;
				}
			}
			btn = Util.GetObjectExactMatch(base.gameObject, "Hard");
			if (btn != null)
			{
				UIPanel panel2 = btn.GetComponent<UIPanel>();
				if (panel2 != null)
				{
					panel2.alpha = 0f;
				}
				panel2 = Util.GetObjectExactMatch(btn, "Bonus").GetComponent<UIPanel>();
				if (panel2 != null)
				{
					panel2.alpha = 0f;
				}
			}
			btn = Util.GetObjectExactMatch(base.gameObject, "CarTokens");
			if (btn != null)
			{
				UIPanel panel3 = btn.GetComponent<UIPanel>();
				if (panel3 != null)
				{
					panel3.alpha = 0f;
					GameObject tokensPanel = Util.GetObjectExactMatch(btn, "GetTokensPanel");
					if (tokensPanel != null)
					{
						NGUITools.SetActive(tokensPanel, false);
					}
				}
			}
		}
		GameObject softButton = Util.GetObjectExactMatch(base.gameObject, "Soft");
		this.SetSoftPrice(softButton);
		GameObject softBeginner = Util.GetObjectExactMatch(base.gameObject, "SoftBeginnerSale");
		this.SetSoftPrice(softBeginner);
		NGUITools.SetActive(softBeginner, false);
		GameObject hardBeginner = Util.GetObjectExactMatch(base.gameObject, "HardBeginnerSale");
		NGUITools.SetActive(hardBeginner, false);
		GameObject soft = Util.GetObjectExactMatch(base.gameObject, "Soft");
		NGUITools.SetActive(soft, false);
		if (this._carInfo.carMetaData.hardCost <= 0)
		{
			GameObject hard = Util.GetObjectExactMatch(base.gameObject, "Hard");
			NGUITools.SetActive(hard, false);
		}
		GameObject carTokens = Util.GetObjectExactMatch(base.gameObject, "CarTokens");
		if (this._carInfo.carMetaData.carTokenBuyPrice <= 0 && this._carInfo.carMetaData.carTokenOnSalePrice <= 0)
		{
			NGUITools.SetActive(carTokens, false);
		}
		else if (!tokenSale && this._carInfo.carMetaData.isHero)
		{
			NGUITools.SetActive(carTokens, false);
		}
		GameObject legendary = Util.GetObjectExactMatch(base.gameObject, "Legendary");
		NGUITools.SetActive(legendary, true);
		if ((!this._carInfo.carMetaData.isHero || tokenSale) && !this._carInfo.carMetaData.IsGachaOnly())
		{
			NGUITools.SetActive(legendary, false);
		}
		else if (this._carInfo.carMetaData.IsGachaOnly())
		{
			if (info.state != MyCarsCarItem.MyCarInfo.CarState.Locked)
			{
				UILabel winCarLabel = Util.GetObjectExactMatch(legendary, "LabelWinThisCar").GetComponent<UILabel>();
				winCarLabel.text = "ID_INVENTORY_ONLY_IN_GACHA";
			}
			else
			{
				NGUITools.SetActive(legendary, false);
			}
		}
		else
		{
			NGUITools.SetActive(this._lockPanel, false);
			List<string> rewardCars = FastGachaManager.Instance.GetRewardCars("base");
			if (!rewardCars.Contains(this._carInfo.record.recipe.Name))
			{
				UIUtils.SetLabelContents(base.gameObject, "LabelWinThisCar", "ID_INVENTORY_WIN_IN_GACHA");
			}
		}
		int tierIndex = this._carInfo.carMetaData.carClass;
		tierIndex = Mathf.Clamp(tierIndex, 0, Tuning.Instance.TierColors.Length - 1);
		int pi = CarStatsDisplayHelper.Instance.GetPI(info.carMetaData.name, info.record.carId, info.carMetaData.hash);
		int maxPI = ((!string.IsNullOrEmpty(info.record.recipe.PrestigeCar)) ? CarStatsDisplayHelper.Instance.GetMaxPIForPrestigeCar(info.record) : CarStatsDisplayHelper.Instance.GetMaxPiForDefaultClass(info.carMetaData));
		GameObject iconObj = Util.GetObjectExactMatch(base.gameObject, "IconPI");
		if (iconObj != null)
		{
			UISprite icon = iconObj.GetComponent<UISprite>();
			if (icon != null)
			{
				icon.color = Tuning.Instance.TierColors[tierIndex];
			}
		}
		GameObject labelObj = Util.GetObjectExactMatch(base.gameObject, "LabelPI");
		if (labelObj != null)
		{
			UILabel label = labelObj.GetComponent<UILabel>();
			if (label != null && this._colorPILabel)
			{
				label.color = Tuning.Instance.TierColors[tierIndex];
			}
			label.text = pi.ToString();
		}
		labelObj = Util.GetObjectExactMatch(base.gameObject, "LabelMaxPI");
		if (labelObj != null)
		{
			UILabel label2 = labelObj.GetComponent<UILabel>();
			if (label2 != null)
			{
				label2.text = "/" + maxPI.ToString() + " " + Localizer.Format("ID_UI_GACHAINFO_MAX", new object[0]);
			}
		}
		if (this._carInfo.record.recipe.IsCurrentlyElite())
		{
			NGUITools.SetActive(this._eliteIcon, true);
			iconObj.transform.localPosition = new Vector3(iconObj.transform.localPosition.x + 32f, iconObj.transform.localPosition.y, iconObj.transform.localPosition.z);
			labelObj.transform.localPosition = new Vector3(labelObj.transform.localPosition.x + 32f, labelObj.transform.localPosition.y, labelObj.transform.localPosition.z);
			GameObject piBG = Util.GetObjectExactMatch(base.gameObject, "PI_bg");
			piBG.transform.localPosition = new Vector3(piBG.transform.localPosition.x + 32f, piBG.transform.localPosition.y, piBG.transform.localPosition.z);
		}
		yield return new WaitForFixedUpdate();
		CarStatsDisplayHelper.Instance.Init();
		GameObject gripObj = Util.GetObjectExactMatch(base.gameObject, "SpecItem_grip");
		if (gripObj != null)
		{
			int grip = CarStatsDisplayHelper.Instance.GetGrip();
			UIUtils.SetLabelContents(gripObj, "Value_lbl", grip.ToString());
			GameObject Bar = Util.GetObjectExactMatch(gripObj, "XPBar");
			if (Bar != null)
			{
				ProgressBar progBar = Bar.GetComponent<ProgressBar>();
				if (progBar != null)
				{
					float fillAmt = CarStatsDisplayHelper.Instance.GetFillAmount(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GRIP, grip);
					progBar.SetFirstBarValue(this._progressBarMaxLength * fillAmt, 0f, 0f, false);
				}
			}
		}
		GameObject hpObj = Util.GetObjectExactMatch(base.gameObject, "SpecItem_power");
		if (hpObj != null)
		{
			int hp = CarStatsDisplayHelper.Instance.GetHP(Profile.Instance.Recipe.quartermile);
			UIUtils.SetLabelContents(hpObj, "Value_lbl", hp.ToString());
			GameObject Bar2 = Util.GetObjectExactMatch(hpObj, "XPBar");
			if (Bar2 != null)
			{
				ProgressBar progBar2 = Bar2.GetComponent<ProgressBar>();
				if (progBar2 != null)
				{
					float fillAmt2 = CarStatsDisplayHelper.Instance.GetFillAmount(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.POWER, hp);
					progBar2.SetFirstBarValue(this._progressBarMaxLength * fillAmt2, 0f, 0f, false);
				}
			}
		}
		GameObject weightObj = Util.GetObjectExactMatch(base.gameObject, "SpecItem_weight");
		if (weightObj != null)
		{
			int weight = CarStatsDisplayHelper.Instance.GetWeight();
			UIUtils.SetLabelContents(weightObj, "Value_lbl", weight.ToString());
			GameObject Bar3 = Util.GetObjectExactMatch(weightObj, "XPBar");
			if (Bar3 != null)
			{
				ProgressBar progBar3 = Bar3.GetComponent<ProgressBar>();
				if (progBar3 != null)
				{
					float fillAmt3 = CarStatsDisplayHelper.Instance.GetFillAmount(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.WEIGHT, weight);
					progBar3.SetFirstBarValue(this._progressBarMaxLength * fillAmt3, 0f, 0f, false);
				}
			}
		}
		GameObject gearObj = Util.GetObjectExactMatch(base.gameObject, "SpecItem_gearbox");
		if (gearObj != null)
		{
			int gb = CarStatsDisplayHelper.Instance.GetGearBox();
			UIUtils.SetLabelContents(gearObj, "Value_lbl", gb.ToString());
			GameObject Bar4 = Util.GetObjectExactMatch(gearObj, "XPBar");
			if (Bar4 != null)
			{
				ProgressBar progBar4 = Bar4.GetComponent<ProgressBar>();
				if (progBar4 != null)
				{
					float fillAmt4 = CarStatsDisplayHelper.Instance.GetFillAmount(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GEARBOX, gb);
					progBar4.SetFirstBarValue(-1f, 0f, 0f, false);
					progBar4.SetFirstBarValue(this._progressBarMaxLength * fillAmt4, 0f, 0f, false);
				}
			}
		}
		GameObject suspObj = Util.GetObjectExactMatch(base.gameObject, "SpecItem_suspension");
		if (suspObj != null)
		{
			int susp = CarStatsDisplayHelper.Instance.GetSuspension(pi);
			UIUtils.SetLabelContents(suspObj, "Value_lbl", susp.ToString());
			GameObject Bar5 = Util.GetObjectExactMatch(suspObj, "XPBar");
			if (Bar5 != null)
			{
				ProgressBar progBar5 = Bar5.GetComponent<ProgressBar>();
				if (progBar5 != null)
				{
					float fillAmt5 = CarStatsDisplayHelper.Instance.GetFillAmount(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.SUSPENSION, susp);
					progBar5.SetFirstBarValue(this._progressBarMaxLength * fillAmt5, 0f, 0f, false);
				}
			}
		}
		GameObject.Find("TopBarUI").GetComponent<TopBarUI>().ToggleEnableBackButton(true);
		yield break;
	}

	// Token: 0x060012FF RID: 4863 RVA: 0x000787E8 File Offset: 0x000769E8
	private void SetSoftPrice(GameObject go)
	{
		bool flag = this._carInfo.carMetaData.softCostSale > 0;
		GameObject objectExactMatch = Util.GetObjectExactMatch(go, "LabelSoftCost");
		if (objectExactMatch != null)
		{
			UILabel component = objectExactMatch.GetComponent<UILabel>();
			if (component != null)
			{
				component.text = ((!flag) ? this._carInfo.carMetaData.softCost.ToString() : this._carInfo.carMetaData.softCostSale.ToString());
			}
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(go, "LabelSoftCostSale");
		if (objectExactMatch2 != null)
		{
			if (flag)
			{
				UILabel component2 = objectExactMatch2.GetComponent<UILabel>();
				if (component2 != null)
				{
					component2.text = this._carInfo.carMetaData.softCost.ToString();
				}
			}
			else
			{
				NGUITools.SetActive(objectExactMatch2, false);
			}
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(go, "SaleBannerSoft");
		if (objectExactMatch3 != null && !flag)
		{
			NGUITools.SetActive(objectExactMatch3, false);
		}
		string @string = Localizer.GetString("ID_UI_HUD_BONUS");
		bool flag2 = PremiumAccountManager.Instance.IsMember();
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(go, "LabelSoftXP");
		if (objectExactMatch4 != null)
		{
			UILabel component3 = objectExactMatch4.GetComponent<UILabel>();
			int num = Economy.CalculateXPForSoftSpent(this._carInfo.carMetaData.softCost, false);
			if (component3 != null)
			{
				component3.text = Localizer.GetString("ID_UI_HUD_BONUS");
				UILabel uilabel = component3;
				uilabel.text = uilabel.text + " +" + num.ToString();
				if (flag2)
				{
					int xpRewardPremium = Economy.CalculateXPForSoftSpent(this._carInfo.carMetaData.softCost, true);
					global::EB.Action<UILabel> action = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
					{
						if (!this._doGlowAfterTextAnimationsComplete)
						{
							return;
						}
						this.GlowText(l, xpRewardPremium.ToString(), true);
					});
					AnimateText.Do(component3, (float)num, (float)xpRewardPremium, @string + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, action, null);
				}
			}
		}
	}

	// Token: 0x06001300 RID: 4864 RVA: 0x000789F8 File Offset: 0x00076BF8
	private void OnKeyTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			Util.GetObjectExactMatch(base.gameObject, "keyTexture").GetComponent<UITexture>().mainTexture = texture;
		}
	}

	// Token: 0x06001301 RID: 4865 RVA: 0x00078A2C File Offset: 0x00076C2C
	private IEnumerator DisplayLockedMessage()
	{
		yield break;
	}

	// Token: 0x06001302 RID: 4866 RVA: 0x00078A40 File Offset: 0x00076C40
	private void Update()
	{
		if (this._carInfo.carMetaData.carTokenSaleExpiryTime > 0 && this._carInfo.carMetaData.carTokenOnSalePrice > 0 && this._tokenSaleTimer != null)
		{
			this._tokenSaleTimer.text = Localizer.FormatTime(this._carInfo.carMetaData.carTokenSaleExpiryTime, true);
			int num = this._carInfo.carMetaData.carTokenSaleExpiryTime;
			int num2 = num / 86400;
			if (num <= 0)
			{
				num = 0;
				num2 = 0;
			}
			string text = Localizer.FormatTime(num % 86400, true);
			this._tokenSaleTimer.text = Localizer.Format("ID_UI_RACEWARS_INFO_TIME_LEFT", new object[] { num2, text });
		}
	}

	// Token: 0x06001303 RID: 4867 RVA: 0x00078B08 File Offset: 0x00076D08
	private void OnPurchaseWithTokens()
	{
		if (this._carInfo.state == MyCarsCarItem.MyCarInfo.CarState.Locked && (this._carInfo.carMetaData.carTokenOnSalePrice <= 0 || this._carInfo.carMetaData.carTokenSaleExpiryTime <= 0))
		{
			return;
		}
		int numCarTokens = Setup.Instance.InventoryListener.NumCarTokens;
		int num = ((this._carInfo.carMetaData.carTokenOnSalePrice <= 0 || this._carInfo.carMetaData.carTokenSaleExpiryTime <= 0) ? this._carInfo.carMetaData.carTokenBuyPrice : this._carInfo.carMetaData.carTokenOnSalePrice);
		if (numCarTokens >= num)
		{
			ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_DETAILS_CONFIRM_PURCHASE_TITLE", Localizer.Format("ID_UI_DETAILS_CONFIRM_PURCHASE_DESC", new object[] { this._carInfo.carMetaData.friendlyName }), true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
				{
					ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
					Coroutines.NextFrame(SafeAction.Wrap(this, delegate
					{
						ScreenManager.Instance.HideBlockingOperationUI();
						this.DoPurchaseWithTokens();
					}));
				}
			});
		}
		else
		{
			ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_INSUFFICIENT_TOKENS_TITLE", "ID_UI_INSUFFICIENT_TOKENS_BODY", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
				{
					ScreenManager.Instance.OpenScreen("GachaUI", false);
				}
			});
		}
	}

	// Token: 0x06001304 RID: 4868 RVA: 0x00078C34 File Offset: 0x00076E34
	private void DoPurchaseWithTokens()
	{
		int num = ((this._carInfo.carMetaData.carTokenOnSalePrice <= 0 || this._carInfo.carMetaData.carTokenSaleExpiryTime <= 0) ? this._carInfo.carMetaData.carTokenBuyPrice : this._carInfo.carMetaData.carTokenOnSalePrice);
		if (Setup.Instance.InventoryListener.NumCarTokens >= num)
		{
			this._allowInput = false;
			if (Profile.Instance.LastCompletedTutorialId <= 7 && this._banner != null)
			{
				this._banner.Enable(false);
			}
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
			CarTokenManager.Instance.BuyCar(this._carInfo.carMetaData.name, SafeAction.Wrap<string, string>(this, delegate(string error, string givenCarId)
			{
				ScreenManager.Instance.HideBlockingOperationUI();
				if (string.IsNullOrEmpty(error))
				{
					base.StartCoroutine(this.ProcessCarBuy(this._carInfo.carMetaData.hash, givenCarId));
				}
				else
				{
					this._allowInput = true;
					if (Profile.Instance.LastCompletedTutorialId <= 7 && this._banner != null && SaleManager.Instance.IsSaleAvailable)
					{
						this._banner.Enable(true);
					}
					ScreenManager.Instance.ShowError(error, null);
				}
			}));
			this._audioEmitter.Play(this._purchaseHard);
		}
		else
		{
			ScreenManager.Instance.ShowConfirmation("ID_UI_INSUFFICIENT_TOKENS_TITLE", "ID_UI_INSUFFICIENT_TOKENS_BODY", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
			});
		}
	}

	// Token: 0x06001305 RID: 4869 RVA: 0x00078D68 File Offset: 0x00076F68
	private IEnumerator ProcessCarBuy(int carHash, string carId)
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		Profile.Instance.SetActiveRecipe(carHash, carId);
		Profile.Instance.Recipe.SanitizeRecipe();
		yield return CarManager.Instance.RefreshCars();
		ScreenManager.Instance.HideBlockingOperationUI();
		ScreenManager.Instance.CloseScreen("MyCarsUI");
		if (ScreenManager.Instance.IsScreenOpen("MapUI"))
		{
			ScreenManager.Instance.CloseScreen("MapUI");
		}
		UICameraController.Instance.SelectionMade("HOME");
		global::EB.Sequence.Component.Activate(base.gameObject, "OnCarPurchased", typeof(SequenceEvent_GameEvent));
		GameObject confirmObj = ScreenManager.Instance.OpenPopup("CarPurchasedUI", true);
		if (confirmObj != null)
		{
			CarPurchasedUI confirm = confirmObj.GetComponent<CarPurchasedUI>();
			if (confirm != null)
			{
				confirm.SetParams(this._carInfo.carMetaData);
			}
		}
		this._allowInput = true;
		yield break;
	}

	// Token: 0x06001306 RID: 4870 RVA: 0x00078DA0 File Offset: 0x00076FA0
	private void OnPurchaseSoft()
	{
		if (this._carInfo.state == MyCarsCarItem.MyCarInfo.CarState.Locked)
		{
			return;
		}
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_DETAILS_CONFIRM_PURCHASE_TITLE", Localizer.Format("ID_UI_DETAILS_CONFIRM_PURCHASE_DESC", new object[] { this._carInfo.carMetaData.friendlyName }), true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.DoPurchaseSoft();
			}
		});
	}

	// Token: 0x06001307 RID: 4871 RVA: 0x00078E00 File Offset: 0x00077000
	private void DoPurchaseSoft()
	{
		this._allowInput = false;
		if (this._carInfo.state == MyCarsCarItem.MyCarInfo.CarState.Locked)
		{
			base.StopAllCoroutines();
			base.StartCoroutine(this.DisplayLockedMessage());
			return;
		}
		int cost = ((this._carInfo.carMetaData.softCostSale <= 0) ? this._carInfo.carMetaData.softCost : this._carInfo.carMetaData.softCostSale);
		int num = Economy.CalculateXPForSoftSpent(this._carInfo.carMetaData.softCost, true);
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
		string text = CarDB.TrimCarNamePrefix(this._carInfo.carMetaData.name);
		base.StartCoroutine(Profile.Instance.DebitSoftCurrency(cost, text, num, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			this._allowInput = true;
			ScreenManager.Instance.HideBlockingOperationUI();
			if (result)
			{
				this._audioEmitter.Play(this._purchaseSoft);
				this.DoPurchase(cost, 0);
			}
			else
			{
				global::EB.Debug.LogWarning("Insufficient funds. Bring up the buy more screen", new object[0]);
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
		})));
	}

	// Token: 0x06001308 RID: 4872 RVA: 0x00078EF8 File Offset: 0x000770F8
	private void DoPurchase(int softPaid, int hardPaid)
	{
		this._carInfo.record.recipe.quartermile = EngineUpgradeDB.GetEngineUpgradeMetaData(this._carInfo.record.recipe.Name, CarEngineUpgrade.StockEngineUpgradeIndexString).quarterMile;
		this._carInfo.record.quartermile = this._carInfo.record.recipe.quartermile;
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		CarManager.Instance.SaveCar(this._carInfo.record, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (success)
			{
				Profile.Instance.SetActiveRecipe(this._carInfo.carMetaData.hash, this._carInfo.record.carId);
				ScreenManager.Instance.CloseScreen("MyCarsUI");
				if (ScreenManager.Instance.IsScreenOpen("MapUI"))
				{
					ScreenManager.Instance.CloseScreen("MapUI");
				}
				UICameraController.Instance.SelectionMade("HOME");
				global::EB.Sequence.Component.Activate(this.gameObject, "OnCarPurchased", typeof(SequenceEvent_GameEvent));
				GameObject gameObject = ScreenManager.Instance.OpenPopup("CarPurchasedUI", true);
				if (gameObject != null)
				{
					CarPurchasedUI component = gameObject.GetComponent<CarPurchasedUI>();
					if (component != null)
					{
						component.SetParams(this._carInfo.carMetaData);
					}
				}
				Hashtable hashtable = new Hashtable();
				hashtable["car"] = this._carInfo.record.recipe.Name.Replace("car_attribute_", string.Empty);
				hashtable["soft"] = softPaid;
				hashtable["hard"] = hardPaid;
				hashtable["xp"] = Economy.CalculateXPForHardSpent(hardPaid, true) + Economy.CalculateXPForSoftSpent(softPaid, true);
				hashtable["totalXp"] = Profile.Instance.XP;
				hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
				Telemetry.Event("custom/car_purchased", 1, hashtable);
			}
		}));
		this._audioEmitter.Play(this._purchaseCar);
	}

	// Token: 0x06001309 RID: 4873 RVA: 0x00078FD0 File Offset: 0x000771D0
	private void OnOpenScreen()
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "CarDetailsUIOpened", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x0600130A RID: 4874 RVA: 0x00078FEC File Offset: 0x000771EC
	private void OnPurchaseHard()
	{
		if (this._carInfo.state == MyCarsCarItem.MyCarInfo.CarState.Locked)
		{
			return;
		}
		int num = ((this._carInfo.carMetaData.hardCostSale <= 0) ? this._carInfo.carMetaData.hardCost : this._carInfo.carMetaData.hardCostSale);
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_DETAILS_CONFIRM_PURCHASE_TITLE", Localizer.Format("ID_UI_DETAILS_CONFIRM_PURCHASE_DESC", new object[] { this._carInfo.carMetaData.friendlyName }), true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.DoPurchaseHard();
			}
		});
	}

	// Token: 0x0600130B RID: 4875 RVA: 0x00079088 File Offset: 0x00077288
	private void DoPurchaseHard()
	{
		if (this._carInfo.state == MyCarsCarItem.MyCarInfo.CarState.Locked)
		{
			base.StopAllCoroutines();
			base.StartCoroutine(this.DisplayLockedMessage());
			return;
		}
		int cost = ((this._carInfo.carMetaData.hardCostSale <= 0) ? this._carInfo.carMetaData.hardCost : this._carInfo.carMetaData.hardCostSale);
		int num = Economy.CalculateXPForHardSpent(this._carInfo.carMetaData.hardCost, true);
		ScreenManager.Instance.EnableQueue = false;
		if (Profile.Instance.HardCurrency >= cost)
		{
			this._allowInput = false;
			ScreenManager.Instance.EnableQueue = false;
			Hub instance = Hub.Instance;
			Request request = instance.ApiEndPoint.Post("/cars/buyCarWithCurrency");
			string text = CarDB.TrimCarNamePrefix(this._carInfo.carMetaData.name);
			request.AddData("carName", text);
			request.AddData("nonce", Nonce.Generate());
			request.AddData("price", cost);
			request.AddData("payment", "hc");
			request.AddData("xp", num);
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
			instance.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
			{
				global::EB.Debug.Log("Got a server response - successful? " + response.sucessful, new object[0]);
				ScreenManager.Instance.HideBlockingOperationUI();
				this._allowInput = true;
				int num2 = 0;
				if (response.sucessful)
				{
					Hashtable hashtable = Dot.Object("xp", response.hashtable, null);
					if (hashtable != null)
					{
						int num3 = Dot.Integer("oldXp", hashtable, 0);
						int num4 = Dot.Integer("newXp", hashtable, 0);
						global::EB.Debug.Log("original xp is " + num3, new object[0]);
						global::EB.Debug.Log("new xp is " + num4, new object[0]);
						num2 = num4 - num3;
						Profile.Instance.UpdateXP(num3, num4);
					}
					Hashtable hashtable2 = new Hashtable();
					hashtable2["car"] = this._carInfo.record.recipe.Name.Replace("car_attribute_", string.Empty);
					hashtable2["soft"] = 0;
					hashtable2["hard"] = cost;
					hashtable2["carTokens"] = 0;
					hashtable2["xp"] = num2;
					Telemetry.Event("custom/car_purchased", 1, hashtable2);
					Hashtable hashtable3 = Dot.Object("car", response.hashtable, new Hashtable());
					if (hashtable3 != null)
					{
						string text2 = Dot.String("_id", hashtable3, string.Empty);
						global::EB.Debug.Log("> buyCarWithCurrency granted car with _id: '" + text2 + "'", new object[0]);
						this.StartCoroutine(this.ProcessCarBuy(this._carInfo.carMetaData.hash, text2));
					}
				}
				ScreenManager.Instance.EnableQueue = true;
			}));
			this._audioEmitter.Play(this._purchaseHard);
		}
		else
		{
			ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
		}
	}

	// Token: 0x0600130C RID: 4876 RVA: 0x00079234 File Offset: 0x00077434
	private void OnBonusBoxClicked()
	{
		ScreenManager.Instance.OpenScreen("GachaUI", false);
	}

	// Token: 0x0600130D RID: 4877 RVA: 0x00079248 File Offset: 0x00077448
	private void OnSelect()
	{
		Profile.Instance.SetActiveRecipe(this._carInfo.carMetaData.hash, this._carInfo.record.carId);
		ScreenManager.Instance.CloseScreen("MyCarsUI");
		if (ScreenManager.Instance.IsScreenOpen("MapUI"))
		{
			ScreenManager.Instance.CloseScreen("MapUI");
		}
		UICameraController.Instance.SelectionMade("HOME");
	}

	// Token: 0x0600130E RID: 4878 RVA: 0x000792C0 File Offset: 0x000774C0
	private void OnSell()
	{
		if (!this.CanSell())
		{
			return;
		}
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_MYCAR_SELL", "ID_UI_MYCAR_SELL_CONFIRM", true, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON btn)
		{
			if (btn == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.DoSellForTokens();
			}
			else
			{
				ScreenManager.Instance.ClosePopup();
			}
		}));
	}

	// Token: 0x0600130F RID: 4879 RVA: 0x00079300 File Offset: 0x00077500
	private void DoSellForTokens()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		CarTokenManager.Instance.SellCar(this._carInfo.record, SafeAction.Wrap<string>(this, delegate(string error)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (string.IsNullOrEmpty(error))
			{
				base.StartCoroutine(this.ProcessCarSale());
			}
			else
			{
				ScreenManager.Instance.ShowError(error, null);
			}
		}));
	}

	// Token: 0x06001310 RID: 4880 RVA: 0x0007934C File Offset: 0x0007754C
	private bool CanSell()
	{
		int num = 0;
		foreach (CarManager.CarRecord carRecord in CarManager.Instance.OwnedCars)
		{
			if (carRecord.recipe.CarClass == this._carInfo.record.recipe.CarClass)
			{
				num++;
			}
			if (num > 1)
			{
				break;
			}
		}
		return num > 1;
	}

	// Token: 0x06001311 RID: 4881 RVA: 0x000793EC File Offset: 0x000775EC
	private IEnumerator ProcessCarSale()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", false, false);
		float timer = 1.5f;
		Coroutines.Run(Camera.main.GetComponentInChildren<CameraRotation>().RotateCarToSell(timer));
		yield return new WaitForSeconds(0.75f);
		if (this._flareAnimationHolder != null)
		{
			NGUITools.SetActive(this._flareAnimationHolder, true);
		}
		Animation anim = Util.FindComponent<Animation>(this._flareAnimationHolder);
		anim.Play();
		yield return new WaitForSeconds(0.75f);
		CarManager.CarRecord carToSwap = CarManager.Instance.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
		if (this._carInfo.record.carId == Profile.Instance.ActiveCarId)
		{
			foreach (CarManager.CarRecord carRecord in CarManager.Instance.OwnedCars)
			{
				if (carRecord.recipe.CarClass == this._carInfo.record.recipe.CarClass && carRecord.carId != Profile.Instance.ActiveCarId)
				{
					carToSwap = carRecord;
					break;
				}
			}
		}
		Profile.Instance.SetActiveRecipe(carToSwap.recipe.hash, carToSwap.carId);
		Profile.Instance.Recipe.SanitizeRecipe();
		ScreenManager.Instance.GetScreen("MyCarsUI").gameObject.GetComponent<MyCarsUI>().SwapCar(Profile.Instance.Recipe, false);
		NGUITools.SetActive(anim.gameObject, false);
		Hub.Instance.InventoryManager.Async("sync", null);
		yield return CarManager.Instance.RefreshCars();
		ScreenManager.Instance.HideBlockingOperationUI();
		ScreenManager.Instance.CloseScreen("MyCarsUI");
		if (ScreenManager.Instance.IsScreenOpen("MapUI"))
		{
			ScreenManager.Instance.CloseScreen("MapUI");
		}
		UICameraController.Instance.SelectionMade("HOME");
		if (this._flareAnimationHolder != null)
		{
			NGUITools.SetActive(this._flareAnimationHolder, false);
		}
		yield break;
	}

	// Token: 0x06001312 RID: 4882 RVA: 0x00079408 File Offset: 0x00077608
	private void OnBackClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		ScreenManager.Instance.CloseScreen();
		UICameraController.Instance.SelectionMade("MY_CARS");
	}

	// Token: 0x06001313 RID: 4883 RVA: 0x00079430 File Offset: 0x00077630
	private void OnCloseScreen()
	{
		CarStatsDisplayHelper.Instance.Deinit();
	}

	// Token: 0x06001314 RID: 4884 RVA: 0x0007943C File Offset: 0x0007763C
	private void OnClickBanner(GameObject button)
	{
		ScreenManager.Instance.OpenPopup("SaleUI", true);
	}

	// Token: 0x06001315 RID: 4885 RVA: 0x00079450 File Offset: 0x00077650
	private void GlowText(UILabel label, string labelText = null, bool scaleGlow = false)
	{
		if (label == null)
		{
			return;
		}
		GameObject gameObject = label.gameObject;
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate(gameObject) as GameObject;
		gameObject2.name = gameObject.name + "GlowClone";
		gameObject2.transform.parent = gameObject.transform.parent;
		gameObject2.transform.localPosition = gameObject.transform.localPosition;
		gameObject2.transform.localScale = gameObject.transform.localScale;
		gameObject2.transform.localRotation = gameObject.transform.localRotation;
		if (labelText != null)
		{
			gameObject2.GetComponent<UILabel>().text = labelText;
		}
		UITweener[] components = gameObject2.GetComponents<UITweener>();
		foreach (UITweener uitweener in components)
		{
			global::UnityEngine.Object.Destroy(uitweener);
		}
		if (scaleGlow)
		{
			TweenScale tweenScale = gameObject2.AddComponent<TweenScale>();
			tweenScale.from = gameObject2.transform.localScale * 1f;
			tweenScale.to = gameObject2.transform.localScale * 2.5f;
			tweenScale.duration = 0.4f;
			tweenScale.enabled = true;
		}
		TweenAlpha tweenAlpha = gameObject2.AddComponent<TweenAlpha>();
		tweenAlpha.from = 1f;
		tweenAlpha.to = 0f;
		tweenAlpha.duration = 0.4f;
		tweenAlpha.enabled = true;
		tweenAlpha.onFinished = SafeAction.Wrap<UITweener>(tweenAlpha, delegate(UITweener tween)
		{
			global::UnityEngine.Object.Destroy(tween.gameObject);
		});
	}

	// Token: 0x04001308 RID: 4872
	private const int secondsInDay = 86400;

	// Token: 0x04001309 RID: 4873
	public AudioEvent _purchaseSoft;

	// Token: 0x0400130A RID: 4874
	public AudioEvent _purchaseHard;

	// Token: 0x0400130B RID: 4875
	public AudioEvent _purchaseCar;

	// Token: 0x0400130C RID: 4876
	public bool _colorPILabel;

	// Token: 0x0400130D RID: 4877
	public UIFontBase _smallerFont;

	// Token: 0x0400130E RID: 4878
	public int _carNameMaxLineWidth = 260;

	// Token: 0x0400130F RID: 4879
	private MyCarsCarItem.MyCarInfo _carInfo;

	// Token: 0x04001310 RID: 4880
	private float _progressBarMaxLength;

	// Token: 0x04001311 RID: 4881
	private GameObject _lockPanel;

	// Token: 0x04001312 RID: 4882
	private AudioEmitter _audioEmitter;

	// Token: 0x04001313 RID: 4883
	private GameObject _eliteIcon;

	// Token: 0x04001314 RID: 4884
	private UILabel _tokenSaleTimer;

	// Token: 0x04001315 RID: 4885
	private GameObject _flareAnimationHolder;

	// Token: 0x04001316 RID: 4886
	private UILabel softXPReward;

	// Token: 0x04001317 RID: 4887
	private UILabel hardXPReward;

	// Token: 0x04001318 RID: 4888
	private bool _doGlowAfterTextAnimationsComplete = true;

	// Token: 0x04001319 RID: 4889
	private bool _isHeroOrLegend;

	// Token: 0x0400131A RID: 4890
	private List<string> texturesLoaded = new List<string>();

	// Token: 0x0400131B RID: 4891
	private bool _allowInput = true;

	// Token: 0x0400131C RID: 4892
	private CarDetailsBanner _banner;
}
