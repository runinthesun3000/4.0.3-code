using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002FC RID: 764
public class VisualUpgradeUI : MonoBehaviour
{
	// Token: 0x170002C4 RID: 708
	// (get) Token: 0x06001702 RID: 5890 RVA: 0x0009DB3C File Offset: 0x0009BD3C
	public CarDB.Recipe CarRecipe
	{
		get
		{
			return this._carCurrentRecipe;
		}
	}

	// Token: 0x170002C5 RID: 709
	// (get) Token: 0x06001704 RID: 5892 RVA: 0x0009DB98 File Offset: 0x0009BD98
	// (set) Token: 0x06001703 RID: 5891 RVA: 0x0009DB44 File Offset: 0x0009BD44
	private bool TransactionInProgress
	{
		get
		{
			return this._transactionInProgress;
		}
		set
		{
			if (value == this._transactionInProgress)
			{
				return;
			}
			this._transactionInProgress = value;
			if (this._transactionInProgress)
			{
				ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
			}
			else
			{
				ScreenManager.Instance.HideBlockingOperationUI();
			}
		}
	}

	// Token: 0x170002C6 RID: 710
	// (get) Token: 0x06001705 RID: 5893 RVA: 0x0009DBA0 File Offset: 0x0009BDA0
	// (set) Token: 0x06001706 RID: 5894 RVA: 0x0009DBA8 File Offset: 0x0009BDA8
	public bool AllowInput
	{
		get
		{
			return this._allowInput;
		}
		set
		{
			this._allowInput = value;
		}
	}

	// Token: 0x06001707 RID: 5895 RVA: 0x0009DBB4 File Offset: 0x0009BDB4
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "contents");
		this._nonCustomizableLabel = Util.GetObjectExactMatch(base.gameObject, "NonCustomizableLabel").GetComponent<UILabel>();
		this._nonCustomizableLabel.text = string.Empty;
		this._grid = Util.FindComponent<UIGrid>(objectExactMatch);
		this._info = Util.GetObjectExactMatch(base.gameObject, "VisualUpgradeItemInfo");
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		this._uiCameraController = GameObject.Find("3D_UI_MANAGER(Clone)").GetComponent<UICameraController>();
		this._isElite = Profile.Instance.Recipe.IsEliteCar();
		this._tournamentXp = Util.GetObjectExactMatch(base.gameObject, "TournamentXp");
		NGUITools.SetActive(this._tournamentXp, false);
	}

	// Token: 0x06001708 RID: 5896 RVA: 0x0009DC78 File Offset: 0x0009BE78
	private void Start()
	{
		this.InitializePlayerCar();
		global::EB.Sequence.Component.Activate(base.gameObject, "OnVisualUpgradeUIOpened", typeof(SequenceEvent_GameEvent));
		this._record = CarManager.Instance.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
		this._rimPaintBarGameObj = Util.GetObjectExactMatch(base.gameObject, "RimPaintBar");
		NGUITools.SetActive(this._rimPaintBarGameObj, false);
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "Name_lbl");
		this._labelVUName = Util.FindComponent<UILabel>(gameObject);
		gameObject = Util.GetObjectExactMatch(base.gameObject, "CashAward_lbl");
		this._labelVUCashAward = Util.FindComponent<UILabel>(gameObject);
		this._hardCurrencyBtn = Util.GetObjectExactMatch(base.gameObject, "HardCur_btn");
		this._softCurrencyBtn = Util.GetObjectExactMatch(base.gameObject, "SoftCur_btn");
		this._gachaUpgradeBtn = Util.GetObjectExactMatch(base.gameObject, "GachaCur_btn");
		this._installBtn = Util.GetObjectExactMatch(base.gameObject, "Install_btn");
		this._removeBtn = Util.GetObjectExactMatch(base.gameObject, "Remove_btn");
		this._rightAnchor = Util.GetObjectExactMatch(base.gameObject, "Right").GetComponent<UIAnchor>();
		this._gachaTexture = Util.GetObjectExactMatch(base.gameObject, "gacha_texture").GetComponent<UITexture>();
		this._gachaLabel = Util.GetObjectExactMatch(base.gameObject, "gacha_label").GetComponent<UILabel>();
		this.ToggleButtons(false, false, false, false);
		this._cameraRotation = Camera.mainCamera.GetComponent<CameraRotation>();
		this._uiCamera = GameObject.Find("Camera").camera;
		this._carCurrentRecipe = new CarDB.Recipe(Profile.Instance.Recipe.ToJson());
		this._carCurrentRecipe.savingUpgrades(SafeAction.Wrap<bool>(this, delegate(bool success)
		{
		}));
		NGUITools.SetActive(this._info, false);
		this.DisplayMainVisualUpgradeList();
		if (this._gachaTexture != null)
		{
			TexturePoolManager.Instance.LoadTexture("ui_gacha/Gacha_Icons_Visual", this, new global::EB.Action<Texture2D>(this.OnGachaTexture));
		}
	}

	// Token: 0x06001709 RID: 5897 RVA: 0x0009DE9C File Offset: 0x0009C09C
	private void StopTextAnimations()
	{
		this._doGlowAfterTextAnimationsComplete = false;
		foreach (AnimateText.TextAnimation textAnimation in this._textAnimations)
		{
			textAnimation.End();
		}
		this._doGlowAfterTextAnimationsComplete = true;
		this._textAnimations.Clear();
	}

	// Token: 0x0600170A RID: 5898 RVA: 0x0009DF1C File Offset: 0x0009C11C
	private void OnGachaTexture(Texture2D texture)
	{
		if (texture != null)
		{
			this._gachaTexture.mainTexture = texture;
		}
	}

	// Token: 0x0600170B RID: 5899 RVA: 0x0009DF38 File Offset: 0x0009C138
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture("ui_gacha/Gacha_Icons_Visual");
	}

	// Token: 0x0600170C RID: 5900 RVA: 0x0009DF4C File Offset: 0x0009C14C
	private void ToggleButtons(bool softCur, bool hardCur, bool installVU, bool removeVU)
	{
		int num = Convert.ToInt32(this._softCurrencyLbl.text);
		int num2 = Convert.ToInt32(this._hardCurrencyLbl.text);
		int numFreeVisualUpgrades = Setup.Instance.InventoryListener.NumFreeVisualUpgrades;
		if (numFreeVisualUpgrades > 0 && (softCur || hardCur))
		{
			NGUITools.SetActive(this._gachaUpgradeBtn, true);
			NGUITools.SetActive(this._softCurrencyBtn, false);
			NGUITools.SetActive(this._hardCurrencyBtn, false);
			if (this._gachaLabel != null)
			{
				this._gachaLabel.text = Localizer.Format("ID_VISUAL_UPGRADE_GACHA_COUNT", new object[] { numFreeVisualUpgrades });
			}
		}
		else
		{
			NGUITools.SetActive(this._gachaUpgradeBtn, false);
			NGUITools.SetActive(this._softCurrencyBtn, num > 0 && softCur);
			NGUITools.SetActive(this._hardCurrencyBtn, num2 > 0 && hardCur);
		}
		NGUITools.SetActive(this._installBtn, installVU);
		NGUITools.SetActive(this._removeBtn, removeVU);
	}

	// Token: 0x0600170D RID: 5901 RVA: 0x0009E050 File Offset: 0x0009C250
	private void DisplayMainVisualUpgradeList()
	{
		this.InitializeVisualUpgradeScrollList(this._scrollListItem);
		int length = Enum.GetValues(typeof(CarDB.VISUAL_UPGRADE_CATEGORY)).Length;
		ScrollListItemVisualUpgrade scrollListItemVisualUpgrade = null;
		for (int i = 0; i < length; i++)
		{
			if (i != 8)
			{
				if (i != 10)
				{
					if (i != 9)
					{
						if (i != 6)
						{
							scrollListItemVisualUpgrade = this._scrollBar.AddItemToPanel(base.gameObject, "OnVisualUpgradeListClicked", Localizer.GetString("ID_VISUAL_UPGRADE_" + ((CarDB.VISUAL_UPGRADE_CATEGORY)i).ToString()), "vu_icon_" + ((CarDB.VISUAL_UPGRADE_CATEGORY)i).ToString().ToLower(), (CarDB.VISUAL_UPGRADE_CATEGORY)i, 2f);
							scrollListItemVisualUpgrade.ShowTextureOnClick = true;
						}
					}
				}
			}
		}
		this._cameraRotation._touchYCutoff = this._uiCamera.GetScreenHeight() / 2f + this._uiCamera.WorldToScreenPoint(this._scrollBar.transform.position).y - scrollListItemVisualUpgrade.GetSize().y * 0.5f;
		base.StartCoroutine(this.SetClipping());
	}

	// Token: 0x0600170E RID: 5902 RVA: 0x0009E180 File Offset: 0x0009C380
	private void OnVisualUpgradeListClicked(CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory)
	{
		if (!this._allowInput)
		{
			return;
		}
		this._uiCameraController.MoveCameraToVisualUpgradeLocator(visualUpgradeCategory);
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("RotateCarToVisualUpgradeAngle", visualUpgradeCategory);
		}
		this._inMainMenu = false;
		List<CarDB.VisualUpgradeMetaData> visualUpgradeMetaDataList = CarDB.GetVisualUpgradeMetaDataList(visualUpgradeCategory);
		visualUpgradeMetaDataList.Sort(new Comparison<CarDB.VisualUpgradeMetaData>(this.CompareVUItems));
		ScrollListItemVisualUpgrade scrollListItemVisualUpgrade = null;
		switch (visualUpgradeCategory)
		{
		case CarDB.VISUAL_UPGRADE_CATEGORY.RIM:
		{
			this.InitializeVisualUpgradeScrollList(this._scrollListItem);
			this.ToggleRimPaintBar(false, CarDB.GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL));
			for (int i = 0; i < visualUpgradeMetaDataList.Count; i++)
			{
				if (this._carMetaData.nonCustomizableVUpgradeList.Contains(visualUpgradeCategory) || this._isElite)
				{
					break;
				}
				if (this.MatchDeviceType((CarDB.VISUAL_UPGRADE_DEVICE_TYPE)visualUpgradeMetaDataList[i].visualUpgradeDeviceType))
				{
					bool flag = true;
					if (!this.IsStockPart(visualUpgradeMetaDataList[i], null))
					{
						List<CarDB.VisualUpgradeMetaData> visualUpgradeMetaDataList2 = CarDB.GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL);
						for (int j = 0; j < visualUpgradeMetaDataList2.Count; j++)
						{
							flag = Profile.RimOwned(Profile.Instance.Recipe.Name, visualUpgradeMetaDataList[i], visualUpgradeMetaDataList2[j]);
							if (flag)
							{
								break;
							}
						}
					}
					if (visualUpgradeMetaDataList[i].visualUpgradeOEM)
					{
						if (this.IsStockPart(visualUpgradeMetaDataList[i], null))
						{
							this._visualUpgradeItems.Add(this._scrollBar.AddItemToPanel(base.gameObject, "OnVisualUpgradeClicked", string.Empty, visualUpgradeMetaDataList[i], true, 2f));
						}
					}
					else if ((flag || !visualUpgradeMetaDataList[i].visualUpgradeHidden || DebugMenu.debugUnlock) && !this._carMetaData.nonCustomizableVUpgradeHashList.Contains(visualUpgradeMetaDataList[i].Hash))
					{
						this._visualUpgradeItems.Add(this._scrollBar.AddItemToPanel(base.gameObject, "OnVisualUpgradeClicked", string.Empty, visualUpgradeMetaDataList[i], Profile.ItemOwned(Profile.Instance.Recipe.Name, visualUpgradeMetaDataList[i]), 2f));
					}
					if (this.IsInstalledPart(visualUpgradeMetaDataList[i]) && this._visualUpgradeItems.Count > 0 && !this._carMetaData.nonCustomizableVUpgradeHashList.Contains(visualUpgradeMetaDataList[i].Hash))
					{
						scrollListItemVisualUpgrade = this._visualUpgradeItems[this._visualUpgradeItems.Count - 1];
					}
				}
			}
			this._setInitialRimMat = true;
			if (scrollListItemVisualUpgrade != null && this.IsStockPart(scrollListItemVisualUpgrade.VisualUpgradeMetadata, null) && this.IsInstalledPart(scrollListItemVisualUpgrade.VisualUpgradeMetadata) && this.IsCustomizable(scrollListItemVisualUpgrade.VisualUpgradeMetadata))
			{
				this.ToggleRimPaintBar(false, CarDB.GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL));
				this.ToggleOwnedIcon(scrollListItemVisualUpgrade.VisualUpgradeMetadata, true);
			}
			else
			{
				this.ToggleRimPaintBar(true, CarDB.GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL));
			}
			break;
		}
		case CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL:
		case CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL_REAR:
			break;
		case CarDB.VISUAL_UPGRADE_CATEGORY.RIM_REAR:
			break;
		default:
		{
			this.InitializeVisualUpgradeScrollList(this._scrollListItem);
			this.AddDeleteVisualUpgradeButtonIfNeeded(visualUpgradeCategory);
			for (int k = 0; k < visualUpgradeMetaDataList.Count; k++)
			{
				if (this._carMetaData.nonCustomizableVUpgradeList.Contains(visualUpgradeCategory) || this._isElite)
				{
					break;
				}
				if (this.MatchDeviceType((CarDB.VISUAL_UPGRADE_DEVICE_TYPE)visualUpgradeMetaDataList[k].visualUpgradeDeviceType))
				{
					if (visualUpgradeMetaDataList[k].visualUpgradeOEM)
					{
						if (this.IsStockPart(visualUpgradeMetaDataList[k], null))
						{
							this._visualUpgradeItems.Add(this._scrollBar.AddItemToPanel(base.gameObject, "OnVisualUpgradeClicked", string.Empty, visualUpgradeMetaDataList[k], true, 2f));
						}
					}
					else
					{
						bool flag2 = true;
						if (!this.IsStockPart(visualUpgradeMetaDataList[k], null))
						{
							flag2 = Profile.ItemOwned(Profile.Instance.Recipe.Name, visualUpgradeMetaDataList[k]);
						}
						if ((flag2 || !visualUpgradeMetaDataList[k].visualUpgradeHidden || DebugMenu.debugUnlock) && !this._carMetaData.nonCustomizableVUpgradeHashList.Contains(visualUpgradeMetaDataList[k].Hash))
						{
							this._visualUpgradeItems.Add(this._scrollBar.AddItemToPanel(base.gameObject, "OnVisualUpgradeClicked", string.Empty, visualUpgradeMetaDataList[k], flag2, 2f));
						}
					}
					if (visualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.BODY && this._visualUpgradeItems.Count > 0)
					{
						this._visualUpgradeItems[this._visualUpgradeItems.Count - 1].MoveTextureUpOnSelection = true;
					}
					if (this._visualUpgradeItems.Count > 0)
					{
						this._visualUpgradeItems[this._visualUpgradeItems.Count - 1].ShowTextureOnClick = true;
						this._visualUpgradeItems[this._visualUpgradeItems.Count - 1].ShowShadow = visualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.BODY;
						if (this.IsInstalledPart(visualUpgradeMetaDataList[k]) && !this._carMetaData.nonCustomizableVUpgradeHashList.Contains(visualUpgradeMetaDataList[k].Hash))
						{
							scrollListItemVisualUpgrade = this._visualUpgradeItems[this._visualUpgradeItems.Count - 1];
						}
					}
				}
			}
			break;
		}
		}
		if (scrollListItemVisualUpgrade != null)
		{
			scrollListItemVisualUpgrade.OnScrollItemClicked();
		}
		if (this._carMetaData.nonCustomizableVUpgradeList.Contains(visualUpgradeCategory))
		{
			NGUITools.SetActive(this._scrollBar.gameObject, false);
			this.ToggleRimPaintBar(false, null);
			this._nonCustomizableLabel.text = "ID_VISUAL_UPGRADE_NON_CUSTOMIZABLE_" + visualUpgradeCategory.ToString();
		}
		else if (Profile.Instance.Recipe.IsEliteCar())
		{
			NGUITools.SetActive(this._scrollBar.gameObject, false);
			this.ToggleRimPaintBar(false, null);
			this._nonCustomizableLabel.text = "ID_VISUAL_UPGRADE_NON_CUSTOMIZABLE_" + visualUpgradeCategory.ToString();
		}
		else
		{
			NGUITools.SetActive(this._scrollBar.gameObject, true);
			this._nonCustomizableLabel.text = string.Empty;
		}
		base.StartCoroutine(this.SetClipping());
	}

	// Token: 0x0600170F RID: 5903 RVA: 0x0009E7F0 File Offset: 0x0009C9F0
	private bool MatchDeviceType(CarDB.VISUAL_UPGRADE_DEVICE_TYPE visualUpgradeDeviceType)
	{
		switch (visualUpgradeDeviceType)
		{
		case CarDB.VISUAL_UPGRADE_DEVICE_TYPE.ALL:
			return true;
		case CarDB.VISUAL_UPGRADE_DEVICE_TYPE.SAMSUNG:
			return SystemInfo.deviceModel.ToUpper().Contains(Tuning.Instance.SamsungDeviceKeyName.ToUpper());
		case CarDB.VISUAL_UPGRADE_DEVICE_TYPE.ANDROID:
			return true;
		case CarDB.VISUAL_UPGRADE_DEVICE_TYPE.APPLE:
			return false;
		default:
			return true;
		}
	}

	// Token: 0x06001710 RID: 5904 RVA: 0x0009E840 File Offset: 0x0009CA40
	private void AddDeleteVisualUpgradeButtonIfNeeded(CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory)
	{
		CarDB.VisualUpgradeMetaData visualUpgradeMetaData = new CarDB.VisualUpgradeMetaData();
		visualUpgradeMetaData.visualUpgradeCategory = (int)visualUpgradeCategory;
		visualUpgradeMetaData.visualUpgradeUIIconName = "Vinyl_Nothing";
		visualUpgradeMetaData.visualUpgradePrefabPath = string.Empty;
		switch (visualUpgradeCategory)
		{
		case CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_BODY:
		case CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_HOOD:
		case CarDB.VISUAL_UPGRADE_CATEGORY.VINYL:
		case CarDB.VISUAL_UPGRADE_CATEGORY.UNDERGLOW:
		case CarDB.VISUAL_UPGRADE_CATEGORY.SPOILER:
			this._visualUpgradeItems.Add(this._scrollBar.AddItemToPanel(base.gameObject, "OnVisualUpgradeClicked", string.Empty, visualUpgradeMetaData, false, 2f));
			this._visualUpgradeItems[this._visualUpgradeItems.Count - 1].ShowTextureOnClick = true;
			break;
		}
	}

	// Token: 0x06001711 RID: 5905 RVA: 0x0009E8E4 File Offset: 0x0009CAE4
	public void OnVisualUpgradeClicked(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		if (!this._allowInput)
		{
			return;
		}
		base.StartCoroutine(this.DoVisualUpgradeClicked(visualUpgradeMetadata));
	}

	// Token: 0x06001712 RID: 5906 RVA: 0x0009E900 File Offset: 0x0009CB00
	private IEnumerator DoVisualUpgradeClicked(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		if (this._isElite)
		{
			yield break;
		}
		string bonus = Localizer.Format("ID_UI_HUD_BONUS", new object[0]);
		if (visualUpgradeMetadata.visualUpgradePrefabPath.Equals(string.Empty))
		{
			NGUITools.SetActive(this._info, false);
			this._labelVUName.text = string.Empty;
			this._labelVUCashAward.text = string.Format("{0}", 0);
			this._carCurrentRecipe.RemoveVisualUpgrade(visualUpgradeMetadata.VisualUpgradeCategory);
			ScreenManager.Instance.OpenPopup("LoadingVuUI", true);
			yield return this._carCreator.BuildVisualUpgrade(this._carCurrentRecipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
			ScreenManager.Instance.ClosePopup("LoadingVuUI");
			this.DebugPrintVisualUpgradeList(this._carCurrentRecipe);
			this.ToggleButtons(false, false, false, true);
			yield break;
		}
		if (visualUpgradeMetadata.visualUpgradeCategory == 7 || visualUpgradeMetadata.visualUpgradeCategory == 9 || visualUpgradeMetadata.visualUpgradeCategory == 8 || visualUpgradeMetadata.visualUpgradeCategory == 10)
		{
			base.StartCoroutine(this.OnRimOrRimMaterialSelected(visualUpgradeMetadata));
			this._softCurrencyBtn.transform.localPosition = this._softButtonPositionRim;
			this._hardCurrencyBtn.transform.localPosition = this._hardButtonPositionRim;
			this._installBtn.transform.localPosition = this._installButtonPositionRim;
			this._removeBtn.transform.localPosition = this._installButtonPositionRim;
		}
		else
		{
			NGUITools.SetActive(this._info, true);
			this.StopTextAnimations();
			this._labelVUName.text = Localizer.GetString(visualUpgradeMetadata.visualUpgradeUIName);
			int styleBonus = Mathf.RoundToInt(Tuning.Instance.CashBonusCarClassMultiplier[(int)this._carCurrentRecipe.CarClass] * visualUpgradeMetadata.visualUpgradeSoftCurrencyStyleBonus);
			this._labelVUCashAward.text = Localizer.Format("ID_UI_VIS_UPGRADE_AWARDTEXT", new object[] { styleBonus.ToString() });
			NGUITools.SetActive(this._softCurrencyBtn, visualUpgradeMetadata.visualUpgradeSoftCurrency > 0f);
			NGUITools.SetActive(this._hardCurrencyBtn, visualUpgradeMetadata.visualUpgradeHardCurrency > 0f);
			this._softCurrencyBtn.transform.localPosition = this._softButtonPositionDefault;
			this._hardCurrencyBtn.transform.localPosition = (this._softCurrencyBtn.activeSelf ? this._hardButtonPositionDefault : this._hardButtonPositionDefaultNoSoft);
			this._installBtn.transform.localPosition = this._installButtonPositionDefault;
			this._removeBtn.transform.localPosition = this._installButtonPositionDefault;
			if (visualUpgradeMetadata.visualUpgradeCategory == 0)
			{
				this._softCurrencyBtn.transform.localPosition += new Vector3(0f, 0.08f, 0f);
				this._hardCurrencyBtn.transform.localPosition += new Vector3(0f, 0.08f, 0f);
				this._installBtn.transform.localPosition += new Vector3(0f, 0.08f, 0f);
				this._removeBtn.transform.localPosition += new Vector3(0f, 0.08f, 0f);
			}
			bool softSale = visualUpgradeMetadata.visualUpgradeSoftCurrencySale > 0f;
			float softCostPremiumDiscount = ((!PremiumAccountManager.Instance.IsMember()) ? 0f : (visualUpgradeMetadata.visualUpgradeSoftCurrency * Tuning.Instance.PremiumAccountDiscount));
			int softCost = ((!softSale) ? ((int)visualUpgradeMetadata.visualUpgradeSoftCurrency) : ((int)visualUpgradeMetadata.visualUpgradeSoftCurrencySale));
			softCost -= (int)softCostPremiumDiscount;
			this._softCurrencyLbl.text = string.Format("{0:0}", Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass] * (float)softCost);
			int softCostForXp = Mathf.RoundToInt(Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass] * visualUpgradeMetadata.visualUpgradeSoftCurrency);
			float originalSoftXp = (float)Economy.CalculateXPForSoftSpent(softCostForXp, false);
			this._softXPRewardLbl.text = bonus + " +" + originalSoftXp.ToString();
			if (PremiumAccountManager.Instance.IsMember())
			{
				float premiumSoftXp = (float)Economy.CalculateXPForSoftSpent(softCostForXp, true);
				global::EB.Action<UILabel> cbSoft = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
				{
					if (!this._doGlowAfterTextAnimationsComplete)
					{
						return;
					}
					this.GlowText(l, premiumSoftXp.ToString(), true);
				});
				this._textAnimations.Add(AnimateText.Do(this._softXPRewardLbl, originalSoftXp, premiumSoftXp, bonus + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, cbSoft, null));
			}
			if ((float)softCost != visualUpgradeMetadata.visualUpgradeSoftCurrency)
			{
				UIUtils.SetLabelContents(base.gameObject, "LabelSoftCostSale", Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass] * visualUpgradeMetadata.visualUpgradeSoftCurrency);
			}
			GameObject softSaleBanner = Util.GetObjectExactMatch(base.gameObject, "SaleBannerSoft");
			if (softSaleBanner != null)
			{
				NGUITools.SetActive(softSaleBanner, (float)softCost != visualUpgradeMetadata.visualUpgradeSoftCurrency);
			}
			bool vipIconRequired = false;
			if (!softSale)
			{
				UIUtils.SetLabelContents(softSaleBanner, "LabelSale", string.Empty);
				vipIconRequired = true;
			}
			GameObject vipIcon = Util.GetObjectExactMatch(softSaleBanner, "VipIcon");
			if (vipIcon != null)
			{
				vipIcon.SetActive(vipIconRequired);
			}
			bool hardSale = visualUpgradeMetadata.visualUpgradeHardCurrencySale > 0f;
			float hardCostPremiumDiscount = ((!PremiumAccountManager.Instance.IsMember()) ? 0f : (visualUpgradeMetadata.visualUpgradeHardCurrency * Tuning.Instance.PremiumAccountDiscount));
			int hardCost = ((!hardSale) ? ((int)visualUpgradeMetadata.visualUpgradeHardCurrency) : ((int)visualUpgradeMetadata.visualUpgradeHardCurrencySale));
			hardCost -= (int)hardCostPremiumDiscount;
			this._hardCurrencyLbl.text = string.Format("{0:0}", Tuning.Instance.HardCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass] * (float)hardCost);
			if ((float)hardCost != visualUpgradeMetadata.visualUpgradeHardCurrency)
			{
				UIUtils.SetLabelContents(base.gameObject, "LabelHardCostSale", visualUpgradeMetadata.visualUpgradeHardCurrency);
			}
			GameObject hardSaleBanner = Util.GetObjectExactMatch(base.gameObject, "SaleBannerHard");
			if (hardSaleBanner != null)
			{
				NGUITools.SetActive(hardSaleBanner, (float)hardCost != visualUpgradeMetadata.visualUpgradeHardCurrency);
			}
			vipIconRequired = false;
			if (!hardSale)
			{
				UIUtils.SetLabelContents(hardSaleBanner, "LabelSale", string.Empty);
				vipIconRequired = true;
			}
			vipIcon = Util.GetObjectExactMatch(hardSaleBanner, "VipIcon");
			if (vipIcon != null)
			{
				vipIcon.SetActive(vipIconRequired);
			}
			this._hardXPRewardLbl.text = string.Empty;
			float originalHardXp = (float)Economy.CalculateXPForVisualUpgradeHardSpent(this._carCurrentRecipe.CarClass, visualUpgradeMetadata, false);
			this._hardXPRewardLbl.text = bonus + " +" + originalHardXp.ToString();
			if (PremiumAccountManager.Instance.IsMember())
			{
				float premiumHardXp = (float)Economy.CalculateXPForVisualUpgradeHardSpent(this._carCurrentRecipe.CarClass, visualUpgradeMetadata, true);
				global::EB.Action<UILabel> cbHard = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
				{
					if (!this._doGlowAfterTextAnimationsComplete)
					{
						return;
					}
					this.GlowText(l, premiumHardXp.ToString(), true);
				});
				this._textAnimations.Add(AnimateText.Do(this._hardXPRewardLbl, originalHardXp, premiumHardXp, bonus + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, cbHard, null));
			}
			if (this.IsEquipped(visualUpgradeMetadata) || visualUpgradeMetadata.visualUpgradeName.Contains("_tutorial_"))
			{
				this.ToggleButtons(false, false, false, false);
			}
			else if (Profile.ItemOwned(Profile.Instance.Recipe.Name, visualUpgradeMetadata) || this.IsStockPart(visualUpgradeMetadata, null))
			{
				this.ToggleButtons(false, false, true, false);
			}
			else
			{
				this.ToggleButtons(true, true, false, false);
			}
			this._carCurrentRecipe.SetVisualUpgrade(visualUpgradeMetadata);
			ScreenManager.Instance.OpenPopup("LoadingVuUI", true);
			yield return this._carCreator.BuildVisualUpgrade(this._carCurrentRecipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
			ScreenManager.Instance.ClosePopup("LoadingVuUI");
			this._curVUMetaData = visualUpgradeMetadata;
			this._curRimPaintVUMetaData = null;
		}
		this._carCreator.Cleanup(visualUpgradeMetadata.VisualUpgradeCategory);
		Assets.UnloadUnusedAssets();
		this.DebugPrintVisualUpgradeList(this._carCurrentRecipe);
		yield break;
	}

	// Token: 0x06001713 RID: 5907 RVA: 0x0009E92C File Offset: 0x0009CB2C
	private IEnumerator OnRimOrRimMaterialSelected(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		if (!this._allowInput)
		{
			yield break;
		}
		string bonus = Localizer.Format("ID_UI_HUD_BONUS", new object[0]);
		if (visualUpgradeMetadata.visualUpgradeCategory == 7 || visualUpgradeMetadata.visualUpgradeCategory == 9)
		{
			this.StopTextAnimations();
			this._curVUMetaData = visualUpgradeMetadata;
			if (this.IsStockPart(visualUpgradeMetadata, null))
			{
				global::EB.Debug.Log("StockPart: " + visualUpgradeMetadata.visualUpgradeName, new object[0]);
				this.ToggleRimPaintBar(this._carMetaData.isFurious, CarDB.GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL));
				this._curRimPaintVUMetaData = this.GetStockVisualUpgardeMetadata(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL);
			}
			else if (!this.IsCustomizable(visualUpgradeMetadata))
			{
				global::EB.Debug.Log("Not customizable: " + visualUpgradeMetadata.visualUpgradeName, new object[0]);
				this.ToggleRimPaintBar(false, null);
				this._curRimPaintVUMetaData = CarDB.GetVisualUpgradeMetaData(visualUpgradeMetadata.visualUpgradeDefaultMaterialHash);
			}
			else
			{
				global::EB.Debug.Log("dunno what this is: " + visualUpgradeMetadata.visualUpgradeName, new object[0]);
				this.ToggleRimPaintBar(true, CarDB.GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL));
				this._curRimPaintVUMetaData = this._rimPaintPanelItems[0].VisualUpgradeMetadata;
			}
			this._carCurrentRecipe.SetVisualUpgrade(this._curRimPaintVUMetaData);
			this.ToggleOwnedIcons();
			NGUITools.SetActive(this._info, true);
			this._labelVUName.text = Localizer.GetString(visualUpgradeMetadata.visualUpgradeUIName);
			int styleBonus = Mathf.RoundToInt(Tuning.Instance.CashBonusCarClassMultiplier[(int)this._carCurrentRecipe.CarClass] * visualUpgradeMetadata.visualUpgradeSoftCurrencyStyleBonus);
			this._labelVUCashAward.text = Localizer.Format("ID_UI_VIS_UPGRADE_AWARDTEXT", new object[] { styleBonus.ToString() });
			float softCurrency = 0f;
			softCurrency += ((visualUpgradeMetadata.visualUpgradeSoftCurrencySale <= 0f) ? visualUpgradeMetadata.visualUpgradeSoftCurrency : visualUpgradeMetadata.visualUpgradeSoftCurrencySale);
			softCurrency += ((this._curRimPaintVUMetaData.visualUpgradeSoftCurrencySale <= 0f) ? this._curRimPaintVUMetaData.visualUpgradeSoftCurrency : this._curRimPaintVUMetaData.visualUpgradeSoftCurrencySale);
			softCurrency *= Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass];
			float softCostPremiumDiscount = ((!PremiumAccountManager.Instance.IsMember()) ? 0f : ((visualUpgradeMetadata.visualUpgradeSoftCurrency + this._curRimPaintVUMetaData.visualUpgradeSoftCurrency) * Tuning.Instance.PremiumAccountDiscount));
			softCurrency -= softCostPremiumDiscount;
			float softCurrencyBase = visualUpgradeMetadata.visualUpgradeSoftCurrency + this._curRimPaintVUMetaData.visualUpgradeSoftCurrency;
			softCurrencyBase *= Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass];
			GameObject saleBannerSoft = Util.GetObjectExactMatch(base.gameObject, "SaleBannerSoft");
			if (saleBannerSoft != null)
			{
				bool showBanner = softCurrency != softCurrencyBase;
				NGUITools.SetActive(saleBannerSoft, showBanner);
				if (showBanner)
				{
					UIUtils.SetLabelContents(saleBannerSoft, "LabelSoftCostSale", string.Format("{0:0}", softCurrencyBase));
				}
				if (visualUpgradeMetadata.visualUpgradeSoftCurrencySale == 0f && this._curRimPaintVUMetaData.visualUpgradeSoftCurrencySale == 0f)
				{
					UIUtils.SetLabelContents(saleBannerSoft, "LabelSale", string.Empty);
				}
			}
			float hardCurrency = 0f;
			hardCurrency += ((visualUpgradeMetadata.visualUpgradeHardCurrencySale <= 0f) ? visualUpgradeMetadata.visualUpgradeHardCurrency : visualUpgradeMetadata.visualUpgradeHardCurrencySale);
			hardCurrency += ((this._curRimPaintVUMetaData.visualUpgradeHardCurrencySale <= 0f) ? this._curRimPaintVUMetaData.visualUpgradeHardCurrency : this._curRimPaintVUMetaData.visualUpgradeHardCurrencySale);
			hardCurrency *= Tuning.Instance.HardCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass];
			float hardCostPremiumDiscount = ((!PremiumAccountManager.Instance.IsMember()) ? 0f : ((visualUpgradeMetadata.visualUpgradeHardCurrency + this._curRimPaintVUMetaData.visualUpgradeHardCurrency) * Tuning.Instance.PremiumAccountDiscount));
			hardCurrency -= hardCostPremiumDiscount;
			float hardCurrencyBase = visualUpgradeMetadata.visualUpgradeHardCurrency + this._curRimPaintVUMetaData.visualUpgradeHardCurrency;
			hardCurrencyBase *= Tuning.Instance.HardCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass];
			GameObject saleBannerHard = Util.GetObjectExactMatch(base.gameObject, "SaleBannerHard");
			if (saleBannerHard != null)
			{
				bool showBanner2 = hardCurrency != hardCurrencyBase;
				NGUITools.SetActive(saleBannerHard, showBanner2);
				if (showBanner2)
				{
					UIUtils.SetLabelContents(saleBannerHard, "LabelHardCostSale", string.Format("{0:0}", hardCurrencyBase));
				}
				if (visualUpgradeMetadata.visualUpgradeHardCurrencySale == 0f && this._curRimPaintVUMetaData.visualUpgradeHardCurrencySale == 0f)
				{
					UIUtils.SetLabelContents(saleBannerHard, "LabelSale", string.Empty);
				}
			}
			NGUITools.SetActive(this._softCurrencyBtn, softCurrency > 0f);
			NGUITools.SetActive(this._hardCurrencyBtn, hardCurrency > 0f);
			this._softCurrencyLbl.text = string.Format("{0:0}", softCurrency);
			if (softCurrency >= 0f)
			{
				float originalSoftXp = (float)Economy.CalculateXPForSoftSpent((int)softCurrencyBase, true);
				this._softXPRewardLbl.text = bonus + " +" + originalSoftXp.ToString();
				if (PremiumAccountManager.Instance.IsMember())
				{
					float premiumMultiplier = 1f + Tuning.Instance.PremiumAccountXpBonus;
					float premiumSoftXp = Mathf.Round(premiumMultiplier * originalSoftXp);
					global::EB.Action<UILabel> cbSoft = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
					{
						if (!this._doGlowAfterTextAnimationsComplete)
						{
							return;
						}
						this.GlowText(l, premiumSoftXp.ToString(), true);
					});
					this._textAnimations.Add(AnimateText.Do(this._softXPRewardLbl, originalSoftXp, premiumSoftXp, bonus + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, cbSoft, null));
				}
			}
			int hardXp = Economy.CalculateXPForVisualUpgradeHardSpent(this._carCurrentRecipe.CarClass, visualUpgradeMetadata, true);
			this._hardCurrencyLbl.text = string.Format("{0:0}", hardCurrency);
			this._hardXPRewardLbl.text = string.Empty;
			UILabel hardXPRewardLbl = this._hardXPRewardLbl;
			hardXPRewardLbl.text = hardXPRewardLbl.text + " +" + string.Format("{0:0}", hardXp);
			float originalHardXp = (float)Economy.CalculateXPForVisualUpgradeHardSpent(this._carCurrentRecipe.CarClass, visualUpgradeMetadata, true);
			this._hardXPRewardLbl.text = bonus + " +" + originalHardXp.ToString();
			if (PremiumAccountManager.Instance.IsMember())
			{
				float premiumMultiplier2 = 1f + Tuning.Instance.PremiumAccountXpBonus;
				float premiumHardXp = Mathf.Round(premiumMultiplier2 * originalHardXp);
				global::EB.Action<UILabel> cbHard = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
				{
					if (!this._doGlowAfterTextAnimationsComplete)
					{
						return;
					}
					this.GlowText(l, premiumHardXp.ToString(), true);
				});
				this._textAnimations.Add(AnimateText.Do(this._hardXPRewardLbl, originalHardXp, premiumHardXp, bonus + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, cbHard, null));
			}
			this._carCurrentRecipe.SetVisualUpgrade(visualUpgradeMetadata);
			ScreenManager.Instance.OpenPopup("LoadingVuUI", true);
			yield return this._carCreator.BuildVisualUpgrade(this._carCurrentRecipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
			ScreenManager.Instance.ClosePopup("LoadingVuUI");
			if (this._setInitialRimMat)
			{
				this._setInitialRimMat = false;
				for (int e = 0; e < this._rimPaintPanelItems.Count; e++)
				{
					CarDB.VisualUpgradeMetaData metadata = this._rimPaintPanelItems[e].VisualUpgradeMetadata;
					if (this.IsEquipped(this._curVUMetaData) && this.IsEquipped(metadata))
					{
						this._rimPaintPanelItems[e].SelectItemWithNoCallback();
						this._curRimPaintVUMetaData = metadata;
						this._carCurrentRecipe.SetVisualUpgrade(metadata);
						ScreenManager.Instance.OpenPopup("LoadingVuUI", true);
						yield return this._carCreator.BuildVisualUpgrade(this._carCurrentRecipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
						ScreenManager.Instance.ClosePopup("LoadingVuUI");
					}
				}
			}
			else
			{
				this._rimPaintPanelItems[0].SelectItemWithNoCallback();
			}
		}
		else if (visualUpgradeMetadata.visualUpgradeCategory == 8)
		{
			this._curRimPaintVUMetaData = visualUpgradeMetadata;
			this._carCurrentRecipe.SetVisualUpgrade(this._curRimPaintVUMetaData);
			ScreenManager.Instance.OpenPopup("LoadingVuUI", true);
			yield return this._carCreator.BuildVisualUpgrade(this._carCurrentRecipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
			ScreenManager.Instance.ClosePopup("LoadingVuUI");
		}
		if ((this.IsEquipped(this._curVUMetaData) && this.IsEquipped(this._curRimPaintVUMetaData)) || this._curVUMetaData.visualUpgradeName.Contains("_tutorial_"))
		{
			this.ToggleButtons(false, false, false, false);
		}
		else if (Profile.RimOwned(Profile.Instance.Recipe.Name, this._curVUMetaData, this._curRimPaintVUMetaData) || this.IsStockPart(this._curVUMetaData, this._curRimPaintVUMetaData))
		{
			this.ToggleButtons(false, false, true, false);
		}
		else
		{
			this.ToggleButtons(true, true, false, false);
		}
		yield break;
	}

	// Token: 0x06001714 RID: 5908 RVA: 0x0009E958 File Offset: 0x0009CB58
	private void ToggleOwnedIcons()
	{
		for (int i = 0; i < this._visualUpgradeItems.Count; i++)
		{
			if (this._visualUpgradeItems[i].VisualUpgradeMetadata.VisualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.RIM)
			{
				for (int j = 0; j < this._rimPaintPanelItems.Count; j++)
				{
					if (this.RimOwned(this._visualUpgradeItems[i].VisualUpgradeMetadata, this._rimPaintPanelItems[j].VisualUpgradeMetadata))
					{
						this.ToggleOwnedIcon(this._visualUpgradeItems[i].VisualUpgradeMetadata, true);
						break;
					}
				}
			}
			else
			{
				this._visualUpgradeItems[i].ToggleOwned(this.ItemOwned(this._visualUpgradeItems[i].VisualUpgradeMetadata));
			}
		}
		if (this._curVUMetaData.VisualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.RIM)
		{
			for (int k = 0; k < this._rimPaintPanelItems.Count; k++)
			{
				bool flag = this.RimOwned(this._curVUMetaData, this._rimPaintPanelItems[k].VisualUpgradeMetadata);
				bool flag2 = this.IsStockPart(this._curVUMetaData, this._rimPaintPanelItems[k].VisualUpgradeMetadata);
				this._rimPaintPanelItems[k].ToggleOwned(flag || flag2);
			}
		}
	}

	// Token: 0x06001715 RID: 5909 RVA: 0x0009EAB8 File Offset: 0x0009CCB8
	private void ToggleOwnedIcon(CarDB.VisualUpgradeMetaData visualUpgradeMetadata, bool visible)
	{
		for (int i = 0; i < this._visualUpgradeItems.Count; i++)
		{
			if (this._visualUpgradeItems[i].VisualUpgradeMetadata == visualUpgradeMetadata)
			{
				this._visualUpgradeItems[i].ToggleOwned(visible);
				return;
			}
		}
		for (int j = 0; j < this._rimPaintPanelItems.Count; j++)
		{
			if (this._rimPaintPanelItems[j].VisualUpgradeMetadata == visualUpgradeMetadata)
			{
				this._rimPaintPanelItems[j].ToggleOwned(visible);
				return;
			}
		}
	}

	// Token: 0x06001716 RID: 5910 RVA: 0x0009EB54 File Offset: 0x0009CD54
	private bool ItemOwned(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		return Profile.ItemOwned(Profile.Instance.Recipe.Name, visualUpgradeMetadata);
	}

	// Token: 0x06001717 RID: 5911 RVA: 0x0009EB6C File Offset: 0x0009CD6C
	private bool RimOwned(CarDB.VisualUpgradeMetaData rimVUMetadata, CarDB.VisualUpgradeMetaData rimPaintVUMetadata)
	{
		return Profile.RimOwned(Profile.Instance.Recipe.Name, rimVUMetadata, rimPaintVUMetadata);
	}

	// Token: 0x06001718 RID: 5912 RVA: 0x0009EB90 File Offset: 0x0009CD90
	private void DoTakeScreenShot(string fileName)
	{
		Camera camera = GameObject.Find("UICarScreenShotCam").camera;
		if (!global::TextureUtils.SavePictureToFile(camera, 300, 152, fileName, null))
		{
			global::EB.Debug.LogWarning("Screenshot failed!", new object[0]);
		}
	}

	// Token: 0x06001719 RID: 5913 RVA: 0x0009EBD4 File Offset: 0x0009CDD4
	private void InitializeVisualUpgradeScrollList(GameObject scrollListItem)
	{
		if (this._scrollBar != null)
		{
			global::UnityEngine.Object.Destroy(this._scrollBar.gameObject);
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate(this._ScrollListPanel) as GameObject;
		this._scrollBar = gameObject.GetComponent<ScrollListPanel>();
		this._scrollBar.GridItemPrefab = scrollListItem;
		this._scrollBar.gameObject.transform.parent = base.gameObject.transform;
		this._scrollBar.gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		this._scrollBar.gameObject.transform.localPosition = new Vector3(-380f, -530f, -10f);
		UIAnchor uianchor = this._scrollBar.gameObject.AddComponent<UIAnchor>();
		uianchor.uiCamera = GameObject.Find("Camera").camera;
		uianchor.side = UIAnchor.Side.BottomLeft;
		if (!this._inMainMenu || this._startAnimating)
		{
			uianchor.relativeOffset = new Vector2(0.099f, -0.25f);
		}
		else
		{
			uianchor.relativeOffset = new Vector2(0.099f, -0.41f);
			this._draggablePanelBg.transform.localPosition = new Vector3(0f, -435f, 0f);
		}
		base.StartCoroutine(this.AnimateIn());
	}

	// Token: 0x0600171A RID: 5914 RVA: 0x0009ED40 File Offset: 0x0009CF40
	private IEnumerator AnimateIn()
	{
		if (!this._inMainMenu || this._startAnimating)
		{
			yield return new WaitForSeconds(0.3f);
		}
		else
		{
			this._startAnimating = true;
		}
		yield return null;
		UIAnchor anchor = Util.FindComponent<UIAnchor>(this._scrollBar.gameObject);
		anchor.enabled = false;
		AnimatePosition.Do(this._draggablePanelBg, EZAnimation.ANIM_MODE.FromTo, new Vector3(this._draggablePanelBg.transform.localPosition.x, -307f, this._draggablePanelBg.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, 0f, null, null);
		AnimatePosition.Do(this._scrollBar.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(this._scrollBar.transform.localPosition.x, -575f, this._scrollBar.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, 0f, null, null);
		anchor.relativeOffset = new Vector2(0.099f, -0.25f);
		anchor.enabled = true;
		yield break;
	}

	// Token: 0x0600171B RID: 5915 RVA: 0x0009ED5C File Offset: 0x0009CF5C
	private IEnumerator AnimateOut()
	{
		yield return new WaitForEndOfFrame();
		UIAnchor anchor = Util.FindComponent<UIAnchor>(this._scrollBar.gameObject);
		anchor.enabled = false;
		AnimatePosition.Do(this._draggablePanelBg, EZAnimation.ANIM_MODE.FromTo, new Vector3(this._draggablePanelBg.transform.localPosition.x, -435f, this._draggablePanelBg.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f, 0f, null, null);
		AnimatePosition.Do(this._scrollBar.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(this._scrollBar.transform.localPosition.x, -699f, this._scrollBar.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f, 0f, null, null);
		yield break;
	}

	// Token: 0x0600171C RID: 5916 RVA: 0x0009ED78 File Offset: 0x0009CF78
	private void Update()
	{
		if (this._allowInput)
		{
			if (Input.GetKeyDown(KeyCode.P))
			{
				this._vuBodyPaintIndex++;
				this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.BODY, ref this._vuBodyPaintIndex);
			}
			else if (Input.GetKeyDown(KeyCode.B))
			{
				this._vuDecalBodyIndex++;
				this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_BODY, ref this._vuDecalBodyIndex);
			}
			else if (Input.GetKeyDown(KeyCode.H))
			{
				this._vuDecalHoodIndex++;
				this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_HOOD, ref this._vuDecalHoodIndex);
			}
			else if (Input.GetKeyDown(KeyCode.V))
			{
				this._vuVinylIndex++;
				this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.VINYL, ref this._vuVinylIndex);
			}
			else if (Input.GetKeyDown(KeyCode.S))
			{
				this._vuSpoilerIndex++;
				this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.SPOILER_MATERIAL, ref this._vuSpoilerIndex);
			}
			else if (Input.GetKeyDown(KeyCode.U) || Input.GetKeyDown(KeyCode.G))
			{
				this._vuUnderglowIndex++;
				this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.UNDERGLOW, ref this._vuUnderglowIndex);
			}
			else if (Input.GetKeyDown(KeyCode.W))
			{
				this._vuWheelIndex++;
				this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.RIM, ref this._vuWheelIndex);
			}
			else if (Input.GetKeyDown(KeyCode.R))
			{
				this._vuRimPaintIndex++;
				this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL, ref this._vuRimPaintIndex);
			}
		}
	}

	// Token: 0x0600171D RID: 5917 RVA: 0x0009EEF8 File Offset: 0x0009D0F8
	private IEnumerator SetClipping()
	{
		yield return new WaitForEndOfFrame();
		GameObject contents = this._scrollBar.contents.gameObject;
		UIPanel panel = this._scrollBar.contents;
		while (panel == null)
		{
			panel = contents.GetComponent<UIPanel>();
			yield return null;
		}
		GameObject[] ListItems = Util.GetObjects(contents, "ScrollListItem");
		panel.clipping = UIDrawCall.Clipping.HardClip;
		int MovementCorrection = ListItems.Length - 5;
		panel.clipRange = new Vector4(441.68f, -58.9f, 201.5f * (float)(ListItems.Length + MovementCorrection), 400f);
		yield break;
	}

	// Token: 0x0600171E RID: 5918 RVA: 0x0009EF14 File Offset: 0x0009D114
	private void InitializePlayerCar()
	{
		this._playerCarLocator = GameObject.Find("LOCATOR_PLAYER");
		this._playerCar = this._playerCarLocator.GetComponentInChildren<CarEngine>().gameObject;
		this._carCreator = this._playerCar.GetComponent<CarCreator>();
		this._carModelAttributes = this._playerCar.GetComponent<CarModelAttributes>();
		this._carMetaData = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
	}

	// Token: 0x0600171F RID: 5919 RVA: 0x0009EF84 File Offset: 0x0009D184
	private void OnCarRebuilt()
	{
		this.InitializePlayerCar();
	}

	// Token: 0x06001720 RID: 5920 RVA: 0x0009EF8C File Offset: 0x0009D18C
	private void DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY vuCategory, ref int upgradeIndex)
	{
		List<CarDB.VisualUpgradeMetaData> visualUpgradeMetaDataList = CarDB.GetVisualUpgradeMetaDataList(vuCategory);
		float num = (float)upgradeIndex;
		upgradeIndex %= visualUpgradeMetaDataList.Count;
		CarDB.Recipe recipe = Profile.Instance.Recipe;
		if (num == (float)visualUpgradeMetaDataList.Count)
		{
			upgradeIndex = -1;
			recipe.RemoveVisualUpgrade(vuCategory);
		}
		else
		{
			recipe.SetVisualUpgrade(visualUpgradeMetaDataList[upgradeIndex]);
		}
		ScreenManager.Instance.OpenPopup("LoadingVuUI", true);
		this._carCreator.BuildVisualUpgrade(recipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
		ScreenManager.Instance.ClosePopup("LoadingVuUI");
		string text = string.Concat(new string[]
		{
			"CarThumb_",
			Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
			"_",
			this._record.carId,
			"_",
			this._record.recipe.GetVisualUpgradeString(),
			".jpg"
		});
		base.StartCoroutine(this.TakeScreenShot(text));
	}

	// Token: 0x06001721 RID: 5921 RVA: 0x0009F098 File Offset: 0x0009D298
	private IEnumerator TakeScreenShot(string fileName)
	{
		yield return new WaitForFixedUpdate();
		this.DoTakeScreenShot(fileName);
		yield break;
	}

	// Token: 0x06001722 RID: 5922 RVA: 0x0009F0C4 File Offset: 0x0009D2C4
	private void OnPurchaseForFree(GameObject caller)
	{
		NGUITools.SetActive(caller, false);
		if (this._curRimPaintVUMetaData == null)
		{
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, this._curVUMetaData);
		}
		else
		{
			Profile.AddRimToInventory(Profile.Instance.Recipe.Name, this._curVUMetaData, this._curRimPaintVUMetaData);
		}
		this.UpgradeCarAndStoreNewRecipe();
		this.ToggleOwnedIcon(this._curVUMetaData, true);
	}

	// Token: 0x06001723 RID: 5923 RVA: 0x0009F138 File Offset: 0x0009D338
	private void OnBackClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		if (!this.TransactionInProgress)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnVisualUpgradeBackClicked", typeof(SequenceEvent_GameEvent));
			this.DebugPrintVisualUpgradeList(this._carCurrentRecipe);
			string text = this.tempvisual;
			this.DebugPrintVisualUpgradeList(Profile.Instance.Recipe);
			string text2 = this.tempvisual;
			if (text != text2 && (this._softCurrencyBtn.activeSelf || this._hardCurrencyBtn.activeSelf))
			{
				ScreenManager.Instance.OpenPopup("VisualPurchaseConfirmUI", true);
			}
			else
			{
				this.CloseScreen();
			}
		}
	}

	// Token: 0x06001724 RID: 5924 RVA: 0x0009F1E8 File Offset: 0x0009D3E8
	public void CloseScreen()
	{
		this._nonCustomizableLabel.text = string.Empty;
		this.ResetUnpurchasedVisualUpgradeChanges();
		this.ToggleButtons(false, false, false, false);
		if (this._rimPaintBarGameObj.activeSelf)
		{
			this.ToggleRimPaintBar(false, null);
		}
		this._visualUpgradeItems.Clear();
		NGUITools.SetActive(this._info, false);
		if (this._inMainMenu)
		{
			this._cameraRotation._touchYCutoff = 0f;
			ScreenManager.Instance.CloseScreen();
			UICameraController.Instance.SendMessage("BackSelected");
		}
		else
		{
			this._inMainMenu = true;
			this.DisplayMainVisualUpgradeList();
			UICameraController.Instance.SendMessage("MoveCameraToVisualUpgradeLocator", CarDB.VISUAL_UPGRADE_CATEGORY.UNDERGLOW);
		}
	}

	// Token: 0x06001725 RID: 5925 RVA: 0x0009F2A0 File Offset: 0x0009D4A0
	private void ResetUnpurchasedVisualUpgradeChanges()
	{
		this._carCreator.BuildVisualUpgrade(Profile.Instance.Recipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
		this._carCurrentRecipe = new CarDB.Recipe(Profile.Instance.Recipe.ToJson());
		this._carCurrentRecipe.savingUpgrades(SafeAction.Wrap<bool>(this, delegate(bool success)
		{
		}));
	}

	// Token: 0x06001726 RID: 5926 RVA: 0x0009F314 File Offset: 0x0009D514
	private void DebugPrintVisualUpgradeList(CarDB.Recipe playerRecipe)
	{
		string text = string.Empty;
		int length = Enum.GetValues(typeof(CarDB.VISUAL_UPGRADE_CATEGORY)).Length;
		for (int i = 0; i < length; i++)
		{
			text = text + playerRecipe.GetVisualUpgradeHash((CarDB.VISUAL_UPGRADE_CATEGORY)i).ToString() + "&";
		}
		text = text.TrimEnd(new char[] { '&' });
		global::EB.Debug.Log("Current Visual Upgrade String: " + text, new object[0]);
		this.tempvisual = text;
	}

	// Token: 0x06001727 RID: 5927 RVA: 0x0009F398 File Offset: 0x0009D598
	public void OnPurchaseWithSoftCurrency()
	{
		if (!this._allowInput)
		{
			return;
		}
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_UPGRADE_CONFIRM_TITLE", "ID_UI_UPGRADE_CONFIRM_DESC", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.Purchase(Profile.CURRENCY_TYPE.SOFT);
			}
		});
	}

	// Token: 0x06001728 RID: 5928 RVA: 0x0009F3C8 File Offset: 0x0009D5C8
	public void OnPurchaseWithHardCurrency()
	{
		if (!this._allowInput)
		{
			return;
		}
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_UPGRADE_CONFIRM_TITLE", "ID_UI_UPGRADE_CONFIRM_DESC", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.Purchase(Profile.CURRENCY_TYPE.HARD);
			}
		});
	}

	// Token: 0x06001729 RID: 5929 RVA: 0x0009F3F8 File Offset: 0x0009D5F8
	public void OnPurchaseWithToken()
	{
		if (!this._allowInput)
		{
			return;
		}
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_UPGRADE_CONFIRM_TITLE", "ID_UI_UPGRADE_CONFIRM_DESC", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this._audioEmitter.Play(this._purchaseHard);
				Hub.Instance.InventoryManager.UseItem("vu", 1);
				this.DoPurchase(0, 0, 1, 0);
			}
		});
	}

	// Token: 0x0600172A RID: 5930 RVA: 0x0009F428 File Offset: 0x0009D628
	private void Purchase(Profile.CURRENCY_TYPE currencyType)
	{
		if (Profile.ItemOwned(Profile.Instance.Recipe.Name, this._curVUMetaData))
		{
			return;
		}
		if (this._curRimPaintVUMetaData != null && Profile.RimOwned(Profile.Instance.Recipe.Name, this._curVUMetaData, this._curRimPaintVUMetaData))
		{
			return;
		}
		int actualCurrencyAmount = 0;
		int num;
		if (currencyType == Profile.CURRENCY_TYPE.HARD)
		{
			num = (int)this._curVUMetaData.visualUpgradeHardCurrency;
			actualCurrencyAmount = ((this._curVUMetaData.visualUpgradeHardCurrencySale <= 0f) ? ((int)this._curVUMetaData.visualUpgradeHardCurrency) : ((int)this._curVUMetaData.visualUpgradeHardCurrencySale));
		}
		else
		{
			num = (int)this._curVUMetaData.visualUpgradeSoftCurrency;
			actualCurrencyAmount = ((this._curVUMetaData.visualUpgradeSoftCurrencySale <= 0f) ? ((int)this._curVUMetaData.visualUpgradeSoftCurrency) : ((int)this._curVUMetaData.visualUpgradeSoftCurrencySale));
		}
		if (this._curRimPaintVUMetaData != null)
		{
			if (currencyType == Profile.CURRENCY_TYPE.HARD)
			{
				num += (int)this._curRimPaintVUMetaData.visualUpgradeHardCurrency;
				actualCurrencyAmount += ((this._curRimPaintVUMetaData.visualUpgradeHardCurrencySale <= 0f) ? ((int)this._curRimPaintVUMetaData.visualUpgradeHardCurrency) : ((int)this._curRimPaintVUMetaData.visualUpgradeHardCurrencySale));
			}
			else
			{
				num += (int)this._curRimPaintVUMetaData.visualUpgradeSoftCurrency;
				actualCurrencyAmount += ((this._curRimPaintVUMetaData.visualUpgradeSoftCurrencySale <= 0f) ? ((int)this._curRimPaintVUMetaData.visualUpgradeSoftCurrency) : ((int)this._curRimPaintVUMetaData.visualUpgradeSoftCurrencySale));
			}
		}
		if (PremiumAccountManager.Instance.IsMember())
		{
			float num2 = Mathf.Max(0.05f, 1f - Tuning.Instance.PremiumAccountDiscount);
			global::EB.Debug.LogWarning("discount is " + num2, new object[0]);
			actualCurrencyAmount = Mathf.RoundToInt((float)actualCurrencyAmount * num2);
		}
		num *= (int)((currencyType != Profile.CURRENCY_TYPE.HARD) ? Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)Profile.Instance.Recipe.CarClass] : Tuning.Instance.HardCurrencyCarClassMultiplier[(int)Profile.Instance.Recipe.CarClass]);
		actualCurrencyAmount *= (int)((currencyType != Profile.CURRENCY_TYPE.HARD) ? Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)Profile.Instance.Recipe.CarClass] : Tuning.Instance.HardCurrencyCarClassMultiplier[(int)Profile.Instance.Recipe.CarClass]);
		if (currencyType == Profile.CURRENCY_TYPE.HARD)
		{
			this.TransactionInProgress = true;
			ScreenManager.Instance.EnableQueue = false;
			int xpAward2 = Economy.CalculateXPForVisualUpgradeHardSpent(this._carCurrentRecipe.CarClass, this._curVUMetaData, true);
			if (PremiumAccountManager.Instance.IsMember())
			{
				xpAward2 = Mathf.RoundToInt((float)xpAward2 * Mathf.Max(1f, 1f + Tuning.Instance.PremiumAccountXpBonus));
			}
			string text = string.Empty;
			if (this._curRimPaintVUMetaData == null)
			{
				text = CarDB.TrimCarNamePrefix(Profile.Instance.Recipe.Name) + "_" + this._curVUMetaData.Hash.ToString();
			}
			else
			{
				text = string.Concat(new string[]
				{
					CarDB.TrimCarNamePrefix(Profile.Instance.Recipe.Name),
					"_",
					this._curVUMetaData.Hash.ToString(),
					"_",
					this._curRimPaintVUMetaData.Hash.ToString()
				});
			}
			CarManager.Instance.VisualUpgrade(text, actualCurrencyAmount, this._curVUMetaData.visualUpgradeName, xpAward2, SafeAction.Wrap<bool>(this, delegate(bool success)
			{
				if (!success)
				{
					this.TransactionInProgress = false;
					ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
				}
				else
				{
					this.ReportTelemetry(0, actualCurrencyAmount, 0, xpAward2);
				}
			}));
		}
		else
		{
			int xpAward = Economy.CalculateXPForSoftSpent(num, true);
			if (PremiumAccountManager.Instance.IsMember())
			{
				xpAward = Mathf.RoundToInt((float)xpAward * Mathf.Max(1f, 1f + Tuning.Instance.PremiumAccountXpBonus));
			}
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
			base.StartCoroutine(Profile.Instance.DebitSoftCurrency(actualCurrencyAmount, this._curVUMetaData.visualUpgradeName, xpAward, SafeAction.Wrap<bool>(this, delegate(bool result)
			{
				if (result)
				{
					this._audioEmitter.Play(this._purchaseSoft);
					this.DoPurchase(actualCurrencyAmount, 0, 0, xpAward);
				}
				else
				{
					ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
				}
				ScreenManager.Instance.HideBlockingOperationUI();
			})));
		}
	}

	// Token: 0x0600172B RID: 5931 RVA: 0x0009F8F8 File Offset: 0x0009DAF8
	private void OnInventoryUpdated()
	{
		if (this.TransactionInProgress)
		{
			this.TransactionInProgress = false;
			this.OnPurchase();
		}
	}

	// Token: 0x0600172C RID: 5932 RVA: 0x0009F914 File Offset: 0x0009DB14
	private void DoPurchase(int softPaid, int hardPaid, int tokensPaid, int xpAward)
	{
		if (this._curRimPaintVUMetaData == null)
		{
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, this._curVUMetaData);
		}
		else
		{
			Profile.AddRimToInventory(Profile.Instance.Recipe.Name, this._curVUMetaData, this._curRimPaintVUMetaData);
		}
		this.OnPurchase();
		this.ReportTelemetry(softPaid, hardPaid, tokensPaid, xpAward);
	}

	// Token: 0x0600172D RID: 5933 RVA: 0x0009F97C File Offset: 0x0009DB7C
	private void ReportTelemetry(int softPaid, int hardPaid, int tokensPaid, int xpAward)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
		hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
		hashtable["part"] = this._curVUMetaData.hashName;
		hashtable["soft"] = softPaid;
		hashtable["hard"] = hardPaid;
		hashtable["gacha"] = tokensPaid;
		hashtable["type"] = this._curVUMetaData.VisualUpgradeCategory;
		hashtable["xp"] = xpAward;
		hashtable["totalXp"] = Profile.Instance.XP;
		hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
		Telemetry.Event("custom/vu_purchased", 1, hashtable);
	}

	// Token: 0x0600172E RID: 5934 RVA: 0x0009FA88 File Offset: 0x0009DC88
	private void OnPurchase()
	{
		AchievementManager.AddPurchasedVisualUpgrade(this._curVUMetaData);
		this.UpgradeCarAndStoreNewRecipe();
		this.ToggleOwnedIcon(this._curVUMetaData, true);
		if (this._curRimPaintVUMetaData != null)
		{
			this.ToggleOwnedIcon(this._curRimPaintVUMetaData, true);
		}
		this.ToggleButtons(false, false, false, false);
		global::ObjectivesManager.Instance.LogObjectiveAction(global::ObjectivesManager.ObjectiveRequirementType.VISUAL_UPGRADE, true, null);
		global::ObjectivesManager.Instance.Report();
	}

	// Token: 0x0600172F RID: 5935 RVA: 0x0009FAEC File Offset: 0x0009DCEC
	private void OnInstallClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.UpgradeCarAndStoreNewRecipe();
		this.ToggleButtons(false, false, false, false);
	}

	// Token: 0x06001730 RID: 5936 RVA: 0x0009FB0C File Offset: 0x0009DD0C
	private void UpgradeCarAndStoreNewRecipe()
	{
		if (this._curVUMetaData == null)
		{
			return;
		}
		switch (this._curVUMetaData.visualUpgradeCategory)
		{
		case 0:
			this._audioEmitter.Play(this._equipSprayPaint);
			break;
		case 1:
		case 2:
		case 3:
			this._audioEmitter.Play(this._equipDecal);
			break;
		case 4:
			this._audioEmitter.Play(this._equipUnderglow);
			break;
		case 5:
			this._audioEmitter.Play(this._equipDecal);
			break;
		case 7:
			this._audioEmitter.Play(this._equipRims);
			break;
		}
		FileInfo fileInfo = new FileInfo(string.Concat(new string[]
		{
			Application.persistentDataPath,
			"/CarThumb_",
			Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
			"_",
			this._record.carId,
			"_",
			this._record.recipe.GetVisualUpgradeString(),
			".jpg"
		}));
		if (fileInfo.Exists)
		{
			fileInfo.Delete();
		}
		this.TransactionInProgress = true;
		Profile.Instance.SaveActiveRecipe(this._carCurrentRecipe, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			this._carCurrentRecipe = new CarDB.Recipe(Profile.Instance.Recipe.ToJson());
			this.TransactionInProgress = false;
			global::EB.Sequence.Component.Activate(base.gameObject, "OnFreeVisualUpgrade", typeof(SequenceEvent_GameEvent));
		}));
		this._playerCarLocator.transform.localEulerAngles = this.CarRotationForScreenshot;
		string text = string.Concat(new string[]
		{
			"CarThumb_",
			Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
			"_",
			this._record.carId,
			"_",
			this._record.recipe.GetVisualUpgradeString(),
			".jpg"
		});
		base.StartCoroutine(this.TakeScreenShot(text));
		if (ScreenManager.Instance.IsPopupOpen("VisualPurchaseConfirmUI"))
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.transform.parent.gameObject, "VisualPurchaseConfirmUI");
			VisualPurchaseConfirmUI visualPurchaseConfirmUI = Util.FindComponent<VisualPurchaseConfirmUI>(objectExactMatch);
			visualPurchaseConfirmUI.ClosePopup();
			this.CloseScreen();
		}
	}

	// Token: 0x06001731 RID: 5937 RVA: 0x0009FD58 File Offset: 0x0009DF58
	private void ToggleRimPaintBar(bool visible, List<CarDB.VisualUpgradeMetaData> visualUpgradeList)
	{
		this.CreateRimPaintGrid(visualUpgradeList);
		NGUITools.SetActive(this._rimPaintBarGameObj, visible);
	}

	// Token: 0x06001732 RID: 5938 RVA: 0x0009FD70 File Offset: 0x0009DF70
	private void CreateRimPaintGrid(List<CarDB.VisualUpgradeMetaData> visualUpgradeList)
	{
		if (this._rimPaintPanelItems.Count > 0)
		{
			return;
		}
		if (visualUpgradeList == null)
		{
			return;
		}
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < visualUpgradeList.Count; i++)
		{
			if (!visualUpgradeList[i].visualUpgradeOEM)
			{
				GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._visualUpgradeRimPaintItem);
				gameObject.name = "visualUpgradeRimPaintItem";
				VisualUpgradeRimPaintItem visualUpgradeRimPaintItem = Util.FindComponent<VisualUpgradeRimPaintItem>(gameObject);
				this._grid.cellWidth = visualUpgradeRimPaintItem.GetSize().x;
				num += this._grid.cellWidth;
				num2 = this._grid.cellWidth;
				visualUpgradeRimPaintItem.SetParameters(base.gameObject, "OnVisualUpgradeClicked", visualUpgradeList[i]);
				this._rimPaintPanelItems.Add(visualUpgradeRimPaintItem);
			}
		}
		this._grid.repositionNow = true;
		this._grid.gameObject.transform.localPosition = new Vector3(this._grid.gameObject.transform.localPosition.x - num * 0.5f + num2, this._grid.gameObject.transform.localPosition.y, this._grid.gameObject.transform.localPosition.z);
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._rimPaintBarGameObj.gameObject, "BG");
		objectExactMatch.gameObject.transform.localScale = new Vector3(num + 100f, objectExactMatch.gameObject.transform.localScale.y, objectExactMatch.gameObject.transform.localScale.z);
	}

	// Token: 0x06001733 RID: 5939 RVA: 0x0009FF48 File Offset: 0x0009E148
	private bool IsStockPart(CarDB.VisualUpgradeMetaData visualUpgradeMetadata, CarDB.VisualUpgradeMetaData rimPaintVUMetaData = null)
	{
		if (visualUpgradeMetadata.visualUpgradeCategory == 7 && rimPaintVUMetaData != null)
		{
			return CarDB.GetVisualUpgradeHashFromString(this._carModelAttributes._defaultVisualUpgrade, CarDB.VISUAL_UPGRADE_CATEGORY.RIM) == visualUpgradeMetadata.Hash && CarDB.GetVisualUpgradeHashFromString(this._carModelAttributes._defaultVisualUpgrade, CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL) == rimPaintVUMetaData.Hash;
		}
		return CarDB.GetVisualUpgradeHashFromString(this._carModelAttributes._defaultVisualUpgrade, visualUpgradeMetadata.VisualUpgradeCategory) == visualUpgradeMetadata.Hash;
	}

	// Token: 0x06001734 RID: 5940 RVA: 0x0009FFC0 File Offset: 0x0009E1C0
	private bool IsCustomizable(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		return visualUpgradeMetadata.visualUpgradeCustomizable;
	}

	// Token: 0x06001735 RID: 5941 RVA: 0x0009FFC8 File Offset: 0x0009E1C8
	private CarDB.VisualUpgradeMetaData GetStockVisualUpgardeMetadata(CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory)
	{
		int visualUpgradeHashFromString = CarDB.GetVisualUpgradeHashFromString(this._carModelAttributes._defaultVisualUpgrade, visualUpgradeCategory);
		return CarDB.GetVisualUpgradeMetaData(visualUpgradeHashFromString);
	}

	// Token: 0x06001736 RID: 5942 RVA: 0x0009FFF0 File Offset: 0x0009E1F0
	private bool IsInstalledPart(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		return this._carCurrentRecipe.GetVisualUpgradeHash(visualUpgradeMetadata.VisualUpgradeCategory) == visualUpgradeMetadata.Hash;
	}

	// Token: 0x06001737 RID: 5943 RVA: 0x000A0018 File Offset: 0x0009E218
	private bool IsEquipped(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		CarDB.Recipe recipe = Profile.Instance.Recipe;
		return recipe.GetVisualUpgradeHash(visualUpgradeMetadata.VisualUpgradeCategory) == visualUpgradeMetadata.Hash;
	}

	// Token: 0x06001738 RID: 5944 RVA: 0x000A0044 File Offset: 0x0009E244
	private int CompareVUItems(CarDB.VisualUpgradeMetaData x, CarDB.VisualUpgradeMetaData y)
	{
		if (x.visualUpgradeUIScreenOrder > y.visualUpgradeUIScreenOrder)
		{
			return 1;
		}
		if (x.visualUpgradeUIScreenOrder < y.visualUpgradeUIScreenOrder)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x06001739 RID: 5945 RVA: 0x000A0070 File Offset: 0x0009E270
	private void OnTournamentXPScore(int score)
	{
		base.StartCoroutine(this.AnimateTournamentXp(score));
	}

	// Token: 0x0600173A RID: 5946 RVA: 0x000A0080 File Offset: 0x0009E280
	private IEnumerator AnimateTournamentXp(int score)
	{
		NGUITools.SetActive(this._tournamentXp, true);
		UIUtils.SetLabelContents(this._tournamentXp, "Label_TournamentXp", Localizer.Format("ID_UI_TOURNAMENT_XP", new object[] { score }));
		StampAnimation anim = this._tournamentXp.GetComponent<StampAnimation>();
		anim.Begin(1f, false);
		float waitTime = anim._downScaleDuration + anim._bounceDuration + this.tournamentXpHoldTime;
		yield return new WaitForSeconds(waitTime);
		NGUITools.SetActive(this._tournamentXp, false);
		yield break;
	}

	// Token: 0x0600173B RID: 5947 RVA: 0x000A00AC File Offset: 0x0009E2AC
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

	// Token: 0x04001772 RID: 6002
	public GameObject _scrollListItem;

	// Token: 0x04001773 RID: 6003
	public GameObject _visualUpgradeRimPaintItem;

	// Token: 0x04001774 RID: 6004
	public GameObject _hardCurrencyBtn;

	// Token: 0x04001775 RID: 6005
	public GameObject _softCurrencyBtn;

	// Token: 0x04001776 RID: 6006
	public GameObject _gachaUpgradeBtn;

	// Token: 0x04001777 RID: 6007
	public GameObject _installBtn;

	// Token: 0x04001778 RID: 6008
	public GameObject _removeBtn;

	// Token: 0x04001779 RID: 6009
	public GameObject _draggablePanelBg;

	// Token: 0x0400177A RID: 6010
	public GameObject _ScrollListPanel;

	// Token: 0x0400177B RID: 6011
	public UIAnchor _rightAnchor;

	// Token: 0x0400177C RID: 6012
	private UITexture _gachaTexture;

	// Token: 0x0400177D RID: 6013
	private UILabel _gachaLabel;

	// Token: 0x0400177E RID: 6014
	public AudioEvent _equipSprayPaint;

	// Token: 0x0400177F RID: 6015
	public AudioEvent _equipDecal;

	// Token: 0x04001780 RID: 6016
	public AudioEvent _equipUnderglow;

	// Token: 0x04001781 RID: 6017
	public AudioEvent _equipSpoiler;

	// Token: 0x04001782 RID: 6018
	public AudioEvent _equipRims;

	// Token: 0x04001783 RID: 6019
	public AudioEvent _purchaseSoft;

	// Token: 0x04001784 RID: 6020
	public AudioEvent _purchaseHard;

	// Token: 0x04001785 RID: 6021
	public Vector3 _softButtonPositionDefault;

	// Token: 0x04001786 RID: 6022
	public Vector3 _hardButtonPositionDefault;

	// Token: 0x04001787 RID: 6023
	public Vector3 _hardButtonPositionDefaultNoSoft;

	// Token: 0x04001788 RID: 6024
	public Vector3 _installButtonPositionDefault;

	// Token: 0x04001789 RID: 6025
	public Vector3 _softButtonPositionRim;

	// Token: 0x0400178A RID: 6026
	public Vector3 _hardButtonPositionRim;

	// Token: 0x0400178B RID: 6027
	public Vector3 _installButtonPositionRim;

	// Token: 0x0400178C RID: 6028
	public float tournamentXpHoldTime = 1f;

	// Token: 0x0400178D RID: 6029
	private GameObject _info;

	// Token: 0x0400178E RID: 6030
	public UILabel _softCurrencyLbl;

	// Token: 0x0400178F RID: 6031
	public UILabel _hardCurrencyLbl;

	// Token: 0x04001790 RID: 6032
	public UILabel _softXPRewardLbl;

	// Token: 0x04001791 RID: 6033
	public UILabel _hardXPRewardLbl;

	// Token: 0x04001792 RID: 6034
	private UILabel _labelVUName;

	// Token: 0x04001793 RID: 6035
	private UILabel _labelVUCashAward;

	// Token: 0x04001794 RID: 6036
	public Vector3 CarRotationForScreenshot = new Vector3(0f, 135f, 0f);

	// Token: 0x04001795 RID: 6037
	private GameObject _playerCarLocator;

	// Token: 0x04001796 RID: 6038
	private GameObject _playerCar;

	// Token: 0x04001797 RID: 6039
	private CarCreator _carCreator;

	// Token: 0x04001798 RID: 6040
	private CarModelAttributes _carModelAttributes;

	// Token: 0x04001799 RID: 6041
	private CarDB.CarMetaData _carMetaData;

	// Token: 0x0400179A RID: 6042
	private GameObject _rimPaintBarGameObj;

	// Token: 0x0400179B RID: 6043
	private UIGrid _grid;

	// Token: 0x0400179C RID: 6044
	private bool _doGlowAfterTextAnimationsComplete = true;

	// Token: 0x0400179D RID: 6045
	private bool _isElite;

	// Token: 0x0400179E RID: 6046
	private List<VisualUpgradeRimPaintItem> _rimPaintPanelItems = new List<VisualUpgradeRimPaintItem>();

	// Token: 0x0400179F RID: 6047
	private List<ScrollListItemVisualUpgrade> _visualUpgradeItems = new List<ScrollListItemVisualUpgrade>();

	// Token: 0x040017A0 RID: 6048
	private int _vuBodyPaintIndex = -1;

	// Token: 0x040017A1 RID: 6049
	private int _vuDecalBodyIndex = -1;

	// Token: 0x040017A2 RID: 6050
	private int _vuDecalHoodIndex = -1;

	// Token: 0x040017A3 RID: 6051
	private int _vuVinylIndex = -1;

	// Token: 0x040017A4 RID: 6052
	private int _vuUnderglowIndex = -1;

	// Token: 0x040017A5 RID: 6053
	private int _vuSpoilerIndex = -1;

	// Token: 0x040017A6 RID: 6054
	private int _vuWheelIndex = -1;

	// Token: 0x040017A7 RID: 6055
	private int _vuRimPaintIndex = -1;

	// Token: 0x040017A8 RID: 6056
	private ScrollListPanel _scrollBar;

	// Token: 0x040017A9 RID: 6057
	private bool _startAnimating;

	// Token: 0x040017AA RID: 6058
	private bool _setInitialRimMat;

	// Token: 0x040017AB RID: 6059
	private bool _inMainMenu = true;

	// Token: 0x040017AC RID: 6060
	private CameraRotation _cameraRotation;

	// Token: 0x040017AD RID: 6061
	private Camera _uiCamera;

	// Token: 0x040017AE RID: 6062
	private CarDB.VisualUpgradeMetaData _curVUMetaData;

	// Token: 0x040017AF RID: 6063
	private CarDB.VisualUpgradeMetaData _curRimPaintVUMetaData;

	// Token: 0x040017B0 RID: 6064
	private CarDB.Recipe _carCurrentRecipe;

	// Token: 0x040017B1 RID: 6065
	private CarManager.CarRecord _record;

	// Token: 0x040017B2 RID: 6066
	private AudioEmitter _audioEmitter;

	// Token: 0x040017B3 RID: 6067
	private Vector3 DraggablePanelSize;

	// Token: 0x040017B4 RID: 6068
	private ScrollListPanel listpanelscript;

	// Token: 0x040017B5 RID: 6069
	private UICameraController _uiCameraController;

	// Token: 0x040017B6 RID: 6070
	private UILabel _nonCustomizableLabel;

	// Token: 0x040017B7 RID: 6071
	private GameObject _tournamentXp;

	// Token: 0x040017B8 RID: 6072
	private List<AnimateText.TextAnimation> _textAnimations = new List<AnimateText.TextAnimation>();

	// Token: 0x040017B9 RID: 6073
	private bool _transactionInProgress;

	// Token: 0x040017BA RID: 6074
	private bool _allowInput = true;

	// Token: 0x040017BB RID: 6075
	private string tempvisual;
}
