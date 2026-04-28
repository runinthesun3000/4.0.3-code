using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002BB RID: 699
public class PerformanceUpgradeUI : MonoBehaviour
{
	// Token: 0x170002B2 RID: 690
	// (get) Token: 0x0600141E RID: 5150 RVA: 0x000816D0 File Offset: 0x0007F8D0
	private bool canUpgradeSelectedCategory
	{
		get
		{
			return this.CanUpgradeCategory(this._currentSelectedCategory);
		}
	}

	// Token: 0x170002B3 RID: 691
	// (get) Token: 0x0600141F RID: 5151 RVA: 0x000816E0 File Offset: 0x0007F8E0
	// (set) Token: 0x06001420 RID: 5152 RVA: 0x000816E8 File Offset: 0x0007F8E8
	public global::EB.Action OnNextCallback
	{
		get
		{
			return this._onNext;
		}
		set
		{
			this._onNext = value;
		}
	}

	// Token: 0x170002B4 RID: 692
	// (get) Token: 0x06001422 RID: 5154 RVA: 0x00081748 File Offset: 0x0007F948
	// (set) Token: 0x06001421 RID: 5153 RVA: 0x000816F4 File Offset: 0x0007F8F4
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

	// Token: 0x06001423 RID: 5155 RVA: 0x00081750 File Offset: 0x0007F950
	private void Awake()
	{
		this._thumbnail = Util.GetObjectExactMatch(base.gameObject, "ThumbnailTexture").GetComponent<UITexture>();
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		this.InitializePerformanceUpgradeScrollList(this._scrollListItem);
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			this._upgradedPIs.Add(0);
		}
		this._staticBG = Util.GetObjectExactMatch(base.gameObject, "StaticBG");
		this._topInfo = Util.GetObjectExactMatch(base.gameObject, "TopInfo");
		this._iconBox = Util.GetObjectExactMatch(base.gameObject, "IconBox");
		this._upgradeLevel = Util.GetObjectExactMatch(base.gameObject, "Level");
		this._specBox = Util.GetObjectExactMatch(base.gameObject, "SpecBox");
		this._softCurrencyButton = Util.GetObjectExactMatch(base.gameObject, "SoftCur_btn");
		this._hardCurrencyButton = Util.GetObjectExactMatch(base.gameObject, "HardCur_btn");
		this._hardSaleBanner = Util.GetObjectExactMatch(base.gameObject, "SaleBannerHard");
		this._softSaleBanner = Util.GetObjectExactMatch(base.gameObject, "SaleBannerSoft");
		this._prestigeButton = Util.GetObjectExactMatch(base.gameObject, "Prestige_btn");
		this._freeButton = Util.GetObjectExactMatch(base.gameObject, "Free_btn");
		this._nextButton = Util.GetObjectExactMatch(base.gameObject, "NextButtonAnchor");
		this._gachaButton = Util.GetObjectExactMatch(base.gameObject, "Gacha_panel");
		this._scrollBarBG = Util.GetObjectExactMatch(base.gameObject, "ScrollBarBG");
		this._missionPI = Util.GetObjectExactMatch(base.gameObject, "MissionPI");
		this._noMissionPI = Util.GetObjectExactMatch(base.gameObject, "NoMissionPI");
		this._upgradePI = Util.GetObjectExactMatch(base.gameObject, "UpgradePI");
		this._noUpgradePI = Util.GetObjectExactMatch(base.gameObject, "NoUpgradePI");
		this._currentPI = Util.GetObjectExactMatch(base.gameObject, "CurrentPI");
		this._originalPositions.Add(this._topInfo, this._topInfo.transform.localPosition);
		this._originalPositions.Add(this._iconBox, this._iconBox.transform.localPosition);
		this._originalPositions.Add(this._upgradeLevel, this._upgradeLevel.transform.localPosition);
		this._originalPositions.Add(this._specBox, this._specBox.transform.localPosition);
		this._originalPositions.Add(this._softCurrencyButton, this._softCurrencyButton.transform.localPosition);
		this._originalPositions.Add(this._hardCurrencyButton, this._hardCurrencyButton.transform.localPosition);
		this._originalPositions.Add(this._prestigeButton, this._prestigeButton.transform.localPosition);
		this._originalPositions.Add(this._freeButton, this._freeButton.transform.localPosition);
		this._originalPositions.Add(this._gachaButton, this._gachaButton.transform.localPosition);
		this._originalPositions.Add(this._deliveryTime, this._deliveryTime.transform.localPosition);
		this._originalPositions.Add(this._scrollBarBG, this._scrollBarBG.transform.localPosition);
		this._originalPositions.Add(this._nextButton, this._nextButton.transform.localPosition);
		this._topInfo.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._iconBox.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._upgradeLevel.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._specBox.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._softCurrencyButton.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._hardCurrencyButton.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._prestigeButton.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._freeButton.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._gachaButton.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._deliveryTime.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._scrollBarBG.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._nextButton.transform.localPosition = new Vector3(0f, 5000f, 0f);
		if (!PerformanceUpgradeUI.IsFromRaceComplete)
		{
			this._animBG = global::UnityEngine.Object.Instantiate(this._animBGPrefab) as GameObject;
			this._animBG.transform.parent = base.gameObject.transform;
			this._animBG.transform.localScale = Vector3.one;
			this._animBG.transform.localPosition = Vector3.zero;
		}
		else
		{
			NGUITools.SetActive(this._staticBG, true);
		}
		this._deliveryTimeLabel = Util.GetObjectExactMatch(this._deliveryTime, "LabelTime").GetComponent<UILabel>();
		this._lockPanel = Util.GetObjectExactMatch(base.gameObject, "Locked");
		this._purchasePanel = Util.GetObjectExactMatch(base.gameObject, "Purchase").GetComponent<UIPanel>();
		this._fadePanel = Util.GetObjectExactMatch(base.gameObject, "FadePanels");
		this._currentlyLockedCategory = -1;
		int num = Profile.Instance.TimeToDelivery(Profile.Instance.Recipe._upgradeTimesList[0]);
		int deliveryCost = Tuning.Instance.GetDeliveryCost(Profile.Instance.Recipe.CarClass, num);
		UIUtils.SetLabelContents(this._deliveryTime, "Amount", deliveryCost);
		this._greenColor = this._hardDeliveryLbl.color;
		this._redColor = this._softDeliveryLbl.color;
		this._gachaTexture = Util.GetObjectExactMatch(this._gachaButton, "gacha_texture").GetComponent<UITexture>();
		if (this._gachaTexture != null)
		{
			TexturePoolManager.Instance.LoadTexture("ui_gacha/Gacha_Icons_Perf", this, new global::EB.Action<Texture2D>(this.OnGachaTexture));
		}
		this._tournamentXp = Util.GetObjectExactMatch(base.gameObject, "TournamentXp");
		NGUITools.SetActive(this._tournamentXp, false);
	}

	// Token: 0x06001424 RID: 5156 RVA: 0x00081E9C File Offset: 0x0008009C
	private void OnCarRebuilt()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		this._carEngineUpgrade = gameObject.GetComponentInChildren<CarEngineUpgrade>();
	}

	// Token: 0x06001425 RID: 5157 RVA: 0x00081EC0 File Offset: 0x000800C0
	private void Start()
	{
		if (TutorialManager.Instance.IsTutorialCompleted() && !PerformanceUpgradeUI.IsFromRaceComplete)
		{
			ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
		}
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		this._carEngineUpgrade = gameObject.GetComponentInChildren<CarEngineUpgrade>();
		if (this._carEngineUpgrade)
		{
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
			int carClass = (int)Profile.Instance.Recipe.CarClass;
			string text = ((carClass <= 0 || carClass >= carMetaData.prestigeUpgradeList.Count) ? string.Empty : carMetaData.prestigeUpgradeList[carClass]);
			this._carEngineUpgrade.LoadTuningData(text);
		}
		CarStatsDisplayHelper.Instance.Init();
		this.TogglePurchaseButtons(false);
		this.DisplayPerformanceUpgradeList();
		global::EB.Sequence.Component.Activate(base.gameObject, "OnUpgradeScreenOpened", typeof(SequenceEvent_GameEvent));
		base.StartCoroutine(this.SetClipping());
		if (ScreenManager.Instance.IsPopupOpen("StoryPopupUI"))
		{
			ScreenManager.Instance.ClosePopup("StoryPopupUI");
		}
		base.StartCoroutine(this.AnimateIn());
		if (PerformanceUpgradeUI.IsFromRaceComplete)
		{
			base.StartCoroutine(this.CheckUpgrades());
		}
	}

	// Token: 0x06001426 RID: 5158 RVA: 0x00082008 File Offset: 0x00080208
	private void OnGachaTexture(Texture2D texture)
	{
		if (texture != null)
		{
			this._gachaTexture.mainTexture = texture;
		}
	}

	// Token: 0x06001427 RID: 5159 RVA: 0x00082024 File Offset: 0x00080224
	private IEnumerator AnimateIn()
	{
		yield return null;
		this._originalPositions.Add(this._scrollBar.gameObject, this._scrollBar.transform.localPosition);
		this._scrollBar.gameObject.transform.localPosition = new Vector3(0f, 10000f, 0f);
		UIAnchor anchor = Util.FindComponent<UIAnchor>(this._scrollBar.gameObject);
		anchor.enabled = false;
		UIAnchor nextBtnAnchor = Util.FindComponent<UIAnchor>(this._nextButton);
		nextBtnAnchor.enabled = false;
		this._scrollBar.gameObject.transform.localPosition = new Vector3(0f, 10000f, 0f);
		if (!PerformanceUpgradeUI.IsFromRaceComplete)
		{
			while (!this._animBG.GetComponent<ClosingBG>().AnimationFinished)
			{
				yield return new WaitForFixedUpdate();
			}
		}
		this._positionAnimations.Add(AnimatePosition.Do(this._topInfo, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._topInfo] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._topInfo], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
		})));
		this._positionAnimations.Add(AnimatePosition.Do(this._iconBox, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._iconBox] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._iconBox], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.2f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._upgradeLevel, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._upgradeLevel] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._upgradeLevel], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.2f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._specBox, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._specBox] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._specBox], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.4f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._softCurrencyButton, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._softCurrencyButton] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._softCurrencyButton], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.6f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._deliveryTime, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._deliveryTime] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._deliveryTime], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.6f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._freeButton, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._freeButton] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._freeButton], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.6f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._gachaButton, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._gachaButton] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._gachaButton], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.6f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._hardCurrencyButton, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._hardCurrencyButton] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._hardCurrencyButton], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.8f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._prestigeButton, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._prestigeButton] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._prestigeButton], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.8f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._scrollBarBG, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._scrollBarBG] + new Vector3(0f, -307f, 0f), this._originalPositions[this._scrollBarBG], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 1f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._scrollBar.gameObject, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._scrollBar.gameObject] + new Vector3(0f, -575f, 0f), this._originalPositions[this._scrollBar.gameObject], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 1f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			anchor.enabled = true;
			this._isAnimatingInComplete = true;
			this.RefreshScreen(this._currentSelectedCategory, false, true);
		})));
		this._positionAnimations.Add(AnimatePosition.Do(this._nextButton, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._nextButton] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._nextButton], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.6f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			nextBtnAnchor.enabled = true;
		})));
		yield break;
	}

	// Token: 0x06001428 RID: 5160 RVA: 0x00082040 File Offset: 0x00080240
	private IEnumerator SetClipping()
	{
		yield return new WaitForEndOfFrame();
		GameObject contents = Util.GetObjectExactMatch(base.gameObject, "contents");
		GameObject[] ListItems = Util.GetObjects(contents, "ScrollListItem");
		UIPanel panel = Util.FindComponent<UIPanel>(contents);
		panel.clipping = UIDrawCall.Clipping.HardClip;
		int MovementCorrection = ListItems.Length - 6;
		float clipCenter;
		float clipSize;
		if (!PerformanceUpgradeUI.IsFromRaceComplete)
		{
			clipCenter = 441.68f;
			clipSize = (float)(186 * (ListItems.Length + MovementCorrection));
		}
		else
		{
			clipCenter = 498.5f;
			clipSize = (float)(186 * (ListItems.Length + 2 + (MovementCorrection + 1)));
		}
		panel.clipRange = new Vector4(clipCenter, -58.9f, clipSize, 400f);
		yield break;
	}

	// Token: 0x06001429 RID: 5161 RVA: 0x0008205C File Offset: 0x0008025C
	private void OnCloseScreen()
	{
		CarStatsDisplayHelper.Instance.Deinit();
	}

	// Token: 0x0600142A RID: 5162 RVA: 0x00082068 File Offset: 0x00080268
	private void DisplayPerformanceUpgradeList()
	{
		int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
		if (TutorialManager.Instance.IsTutorialCompleted() && UserGuideManager.Instance.MustLoadPerformanceUpgrade())
		{
			this._currentSelectedCategory = UserGuideManager.Instance.GetRecommendedEngineUpgrade();
			UserGuideManager.Instance.SetPerformanceUpgradeScreenLoaded();
		}
		else
		{
			this._currentSelectedCategory = CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE;
		}
		for (int i = 0; i < length; i++)
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)i;
			ScrollListItemPerformanceUpgrade scrollListItemPerformanceUpgrade = this._scrollBar.AddItemToPanel(base.gameObject, "OnEngineUpgradeListClicked", "ID_UI_PERF_UPGRADE_" + engine_UPGRADE_CATEGORY.ToString(), engine_UPGRADE_CATEGORY, this.GetSmallIconName(engine_UPGRADE_CATEGORY), 2f);
			scrollListItemPerformanceUpgrade.ShowTextureOnClick = true;
			scrollListItemPerformanceUpgrade.ToggleFullyUpgradeIcon(Profile.Instance.Recipe._engineUpgradeList[i] >= this._carEngineUpgrade.TotalUpgrades((CarDB.ENGINE_UPGRADE_CATEGORY)i) - 1);
			this._scrollItemList.Add(scrollListItemPerformanceUpgrade);
			if (engine_UPGRADE_CATEGORY == this._currentSelectedCategory)
			{
				scrollListItemPerformanceUpgrade.OnScrollItemClicked();
			}
		}
		if (PerformanceUpgradeUI.IsFromRaceComplete)
		{
			this._scrollBar.PadEnd(2);
		}
		this.RefreshScreen(this._currentSelectedCategory, false, false);
	}

	// Token: 0x0600142B RID: 5163 RVA: 0x00082190 File Offset: 0x00080390
	public IEnumerator OnPartDelivered()
	{
		while (!this._isAnimatingInComplete)
		{
			yield return new WaitForEndOfFrame();
		}
		this.SelectPerformanceUpgradeItem(this.PartDelivered);
		yield return null;
		yield break;
	}

	// Token: 0x0600142C RID: 5164 RVA: 0x000821AC File Offset: 0x000803AC
	private void InitializePerformanceUpgradeScrollList(GameObject scrollListItem)
	{
		if (this._scrollBar != null)
		{
			global::UnityEngine.Object.Destroy(this._scrollBar.gameObject);
		}
		this._scrollBar = (global::UnityEngine.Object.Instantiate(Resources.Load("UI/Widgets/ScrollList/ScrollListPanel")) as GameObject).GetComponent<ScrollListPanel>();
		this._scrollBar.GridItemPrefab = scrollListItem;
		this._scrollBar.gameObject.transform.parent = base.gameObject.transform;
		this._scrollBar.gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		this._scrollBar.gameObject.transform.localPosition = new Vector3(-380f, -530f, -10f);
		UIAnchor uianchor = this._scrollBar.gameObject.AddComponent<UIAnchor>();
		uianchor.uiCamera = GameObject.Find("Camera").camera;
		uianchor.side = UIAnchor.Side.BottomLeft;
		uianchor.relativeOffset = new Vector2(0.099f, -0.25f);
	}

	// Token: 0x0600142D RID: 5165 RVA: 0x000822BC File Offset: 0x000804BC
	public ScrollListItemPerformanceUpgrade GetPerformanceUpgradeListItem(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		foreach (ScrollListItemPerformanceUpgrade scrollListItemPerformanceUpgrade in this._scrollItemList)
		{
			if (scrollListItemPerformanceUpgrade.EngineUpgradeCategory == engineUpgradeCategory)
			{
				return scrollListItemPerformanceUpgrade;
			}
		}
		return null;
	}

	// Token: 0x0600142E RID: 5166 RVA: 0x00082334 File Offset: 0x00080534
	public void SelectPerformanceUpgradeItem(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		foreach (ScrollListItemPerformanceUpgrade scrollListItemPerformanceUpgrade in this._scrollItemList)
		{
			if (scrollListItemPerformanceUpgrade.EngineUpgradeCategory == engineUpgradeCategory)
			{
				scrollListItemPerformanceUpgrade.OnScrollItemClicked();
				break;
			}
		}
	}

	// Token: 0x0600142F RID: 5167 RVA: 0x000823AC File Offset: 0x000805AC
	public void OnEngineUpgradeListClicked(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		this.deliveryTimeLabel.text = Localizer.Format("ID_UI_PURCHASE_CONFIRM_DELIVER_TEXT", new object[] { engineUpgradeCategory.ToString().ToLower() });
		this.RefreshScreen(engineUpgradeCategory, false, true);
		if (!PerformanceUpgradeUI.IsFromRaceComplete && !this._animBG.GetComponent<ClosingBG>().AnimationFinished)
		{
			this._animBG.GetComponent<ClosingBG>().FinishAnimations();
		}
	}

	// Token: 0x06001430 RID: 5168 RVA: 0x00082420 File Offset: 0x00080620
	private void UpdateLockedStatus(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory, int nextUpgradeIndex)
	{
		if (nextUpgradeIndex >= Tuning.Instance.LockedUpgradeIndex)
		{
			int num = nextUpgradeIndex + 1;
			string text = "ID_UI_REWARD_" + engineUpgradeCategory.ToString() + "_UPGRADE_" + num.ToString();
			if (!UnlocksManager.Instance.IsUnlocked(text))
			{
				if (!this._lockPanel.activeSelf || this._lockPanel.transform.localScale == Vector3.zero || this._currentlyLockedCategory != (int)engineUpgradeCategory)
				{
					this._currentlyLockedCategory = (int)engineUpgradeCategory;
					NGUITools.SetActive(this._lockPanel, true);
					string text2 = string.Concat(new string[]
					{
						"ID_UI_",
						engineUpgradeCategory.ToString(),
						"_UPGRADE_",
						num.ToString(),
						"_LOCKED"
					});
					UIUtils.SetLabelContents(this._lockPanel, text2);
					this._purchasePanel.alpha = Tuning.Instance.LockedPriceAlpha;
					base.StopCoroutine("DoLockedAnim");
					base.StartCoroutine("DoLockedAnim", true);
				}
			}
			else
			{
				this.HideLockedPanel();
			}
		}
		else
		{
			this.HideLockedPanel();
		}
	}

	// Token: 0x06001431 RID: 5169 RVA: 0x00082554 File Offset: 0x00080754
	private IEnumerator DoLockedAnim(bool fadeOut)
	{
		while (!this._isAnimatingInComplete)
		{
			yield return new WaitForFixedUpdate();
		}
		if (fadeOut)
		{
			UIPanel lockpanel = this._lockPanel.GetComponent<UIPanel>();
			if (lockpanel != null)
			{
				lockpanel.alpha = 0.99f;
			}
			StampAnimation stampAnim = this._lockPanel.GetComponent<StampAnimation>();
			if (stampAnim != null)
			{
				stampAnim.Begin(1f, false);
			}
		}
		float alphaTarget = ((!fadeOut) ? 1f : 0.6f);
		UIPanel panel = this._fadePanel.GetComponent<UIPanel>();
		float alphaStart = panel.alpha;
		float timeElapsed = 0f;
		while (panel.alpha != alphaTarget)
		{
			if (ScreenManager.Instance.GetActiveScreen() == base.gameObject && !ScreenManager.Instance.PopupOpen)
			{
				timeElapsed += global::UnityEngine.Time.deltaTime;
				panel.alpha = Mathf.Lerp(alphaStart, alphaTarget, timeElapsed / this._fadeTimeWhenLocked);
			}
			yield return new WaitForFixedUpdate();
		}
		yield break;
	}

	// Token: 0x06001432 RID: 5170 RVA: 0x00082580 File Offset: 0x00080780
	private void HideLockedPanel()
	{
		NGUITools.SetActive(this._lockPanel, false);
		this._purchasePanel.alpha = 1f;
		base.StopCoroutine("DoLockedAnim");
		base.StartCoroutine("DoLockedAnim", false);
	}

	// Token: 0x06001433 RID: 5171 RVA: 0x000825C8 File Offset: 0x000807C8
	public void RefreshScreen(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory, bool bWasFromUpgrade = false, bool animateXp = true)
	{
		TexturePoolManager.Instance.ReleaseTexture(this.GetThumbnailPath(this._currentSelectedCategory));
		this._ignoreAnimCallbacks = true;
		foreach (AnimateText.TextAnimation textAnimation in this._textAnimations)
		{
			textAnimation.End();
		}
		this._ignoreAnimCallbacks = false;
		this._textAnimations.Clear();
		this._currentCarClass = Profile.Instance.Recipe.CarClass;
		this._currentSelectedCategory = engineUpgradeCategory;
		int num = Profile.Instance.Recipe._engineUpgradeList[(int)engineUpgradeCategory];
		int num2 = this._carEngineUpgrade.TotalUpgrades(engineUpgradeCategory);
		int num3 = num + 1;
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			ScrollListItemPerformanceUpgrade performanceUpgradeListItem = this.GetPerformanceUpgradeListItem(engine_UPGRADE_CATEGORY);
			if (performanceUpgradeListItem != null)
			{
				performanceUpgradeListItem.ToggleFullyUpgradeIcon(Profile.Instance.Recipe._engineUpgradeList[(int)engine_UPGRADE_CATEGORY] >= this._carEngineUpgrade.TotalUpgrades(engine_UPGRADE_CATEGORY) - 1);
				int num4 = Profile.Instance.Recipe._engineUpgradeList[(int)engine_UPGRADE_CATEGORY] + 1;
				int num5 = this._carEngineUpgrade.TotalUpgrades(engine_UPGRADE_CATEGORY);
				if (num4 >= num2)
				{
					performanceUpgradeListItem.ToggleCanUpgradeIconAndGlow(false);
					performanceUpgradeListItem.ToggleClockIcon(false);
				}
				else
				{
					CarEngineUpgrade.UpgradeAttributes upgradeAttributes = this._carEngineUpgrade.GetUpgradeDetails(engine_UPGRADE_CATEGORY, num4) as CarEngineUpgrade.UpgradeAttributes;
					float num6 = 0f;
					if (Profile.Instance.Recipe.IsCurrentlyElite())
					{
						num6 = Tuning.Instance.EliteCarUpgradeDiscount;
					}
					int softCurrency = upgradeAttributes.GetSoftCurrency(Profile.Instance.Recipe.CarClass, num4, num6);
					int hardCurrency = upgradeAttributes.GetHardCurrency(Profile.Instance.Recipe.CarClass, num4, num6);
					int num7 = Profile.Instance.TimeToDelivery(Profile.Instance.Recipe._upgradeTimesList[(int)engine_UPGRADE_CATEGORY]);
					bool flag = num7 > 0;
					performanceUpgradeListItem.ToggleClockIcon(flag);
					bool flag2 = Profile.Instance.SoftCurrency >= softCurrency || Profile.Instance.HardCurrency >= hardCurrency;
					performanceUpgradeListItem.ToggleCanUpgradeIconAndGlow(flag2 && !flag);
				}
			}
		}
		if (num3 >= num2)
		{
			this.ToggleUpgradeIsWaitingDelivery(false);
			this.TogglePurchaseButtons(false);
			this._currentUpgradeIndex = num3 - 1;
			this._upgradeLevelLbl.text = "-";
			this._upgradeLevelLblCurrent.text = Mathf.Min(num3 + 1, num2).ToString();
			this._titleLbl.text = "ID_UI_PERF_UPGRADE_" + engineUpgradeCategory.ToString();
			this._descriptionLbl.text = string.Empty;
			if (bWasFromUpgrade)
			{
				this.GlowText(this._upgradeLevelLbl, null, false);
			}
			this.HideLockedPanel();
		}
		else
		{
			this._currentUpgradeIndex = num3;
			CarEngineUpgrade.UpgradeAttributes upgradeAttributes2 = this._carEngineUpgrade.GetUpgradeDetails(engineUpgradeCategory, this._currentUpgradeIndex) as CarEngineUpgrade.UpgradeAttributes;
			int currentSelectedCategory = (int)this._currentSelectedCategory;
			if (Profile.Instance.Recipe._upgradeTimesList[currentSelectedCategory] == 0 || upgradeAttributes2._HasBeenDelivered)
			{
				this.ToggleUpgradeIsWaitingDelivery(false);
				float num8 = 0f;
				if (Profile.Instance.Recipe.IsCurrentlyElite())
				{
					num8 = Tuning.Instance.EliteCarUpgradeDiscount;
				}
				int softCurrency2 = upgradeAttributes2.GetSoftCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num8);
				int hardCurrency2 = upgradeAttributes2.GetHardCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num8);
				this.SetupSaleBanner(upgradeAttributes2.OnSoftCurrencySale(Profile.Instance.Recipe.CarClass), upgradeAttributes2.GetOrigSoftCurrency(Profile.Instance.Recipe.CarClass), this._softSaleBanner);
				this.SetupSaleBanner(upgradeAttributes2.OnHardCurrencySale(Profile.Instance.Recipe.CarClass), upgradeAttributes2.GetOrigHardCurrency(Profile.Instance.Recipe.CarClass), this._hardSaleBanner);
				string text = Localizer.Format("ID_UI_HUD_BONUS", new object[0]);
				this._softCurrencyLbl.text = string.Format("{0:0}", softCurrency2);
				this._softXPRewardLbl.text = string.Empty;
				float num9 = (float)Economy.CalculateXPForSoftSpent(softCurrency2, false);
				if (PremiumAccountManager.Instance.IsMember())
				{
					float premiumSoftXp = (float)Economy.CalculateXPForSoftSpent(softCurrency2, true);
					global::EB.Action<UILabel> action = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
					{
						if (this._ignoreAnimCallbacks)
						{
							return;
						}
						this.GlowText(l, premiumSoftXp.ToString(), true);
					});
					this._textAnimations.Add(AnimateText.Do(this._softXPRewardLbl, num9, premiumSoftXp, text + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, action, null));
				}
				else
				{
					this._softXPRewardLbl.text = text + " +" + num9;
				}
				this._softDeliveryLbl.text = ((Tuning.Instance.GetDeliveryTime(this._currentCarClass, this._currentUpgradeIndex) != 0) ? Localizer.FormatTime(Tuning.Instance.GetDeliveryTime(this._currentCarClass, this._currentUpgradeIndex), true) : "ID_UI_PERF_UPGRADES_DELIVERY_INSTANT");
				this._softDeliveryLbl.color = ((Tuning.Instance.GetDeliveryTime(this._currentCarClass, this._currentUpgradeIndex) != 0) ? new Color(this._redColor.r, this._redColor.g, this._redColor.b, this._softDeliveryLbl.color.a) : new Color(this._greenColor.r, this._greenColor.g, this._greenColor.b, this._softDeliveryLbl.color.a));
				this._hardCurrencyLbl.text = string.Format("{0:0}", hardCurrency2);
				this._hardXPRewardLbl.text = string.Empty;
				float num10 = (float)Economy.CalculateXPForEngineUpgradeHardSpent(upgradeAttributes2, this._currentUpgradeIndex, false);
				if (PremiumAccountManager.Instance.IsMember())
				{
					float premiumHardXp = (float)Economy.CalculateXPForEngineUpgradeHardSpent(upgradeAttributes2, this._currentUpgradeIndex, true);
					global::EB.Action<UILabel> action2 = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
					{
						if (this._ignoreAnimCallbacks)
						{
							return;
						}
						this.GlowText(l, premiumHardXp.ToString(), true);
					});
					this._textAnimations.Add(AnimateText.Do(this._hardXPRewardLbl, num10, premiumHardXp, text + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, action2, null));
				}
				else
				{
					this._hardXPRewardLbl.text = text + " +" + num10;
				}
				this._hardDeliveryLbl.text = "ID_UI_PERF_UPGRADES_DELIVERY_INSTANT";
				this._hardDeliveryLbl.color = new Color(this._greenColor.r, this._greenColor.g, this._greenColor.b, this._softDeliveryLbl.color.a);
				NGUITools.SetActive(this._softCurrencyButton, softCurrency2 >= 0);
				NGUITools.SetActive(this._hardCurrencyButton, hardCurrency2 >= 0);
				this._descriptionLbl.text = Localizer.GetString(upgradeAttributes2._description);
				this._titleLbl.text = "ID_UI_PERF_UPGRADE_" + engineUpgradeCategory.ToString();
				this.TogglePurchaseButtons(true);
				this._upgradeLevelLbl.text = (this._currentUpgradeIndex + 1).ToString();
				this._upgradeLevelLblCurrent.text = this._currentUpgradeIndex.ToString();
				if (bWasFromUpgrade)
				{
					this.GlowText(this._upgradeLevelLbl, null, false);
				}
			}
			else if (!upgradeAttributes2._HasBeenDelivered)
			{
				this.ToggleUpgradeIsWaitingDelivery(true);
				this._descriptionLbl.text = Localizer.GetString(upgradeAttributes2._description);
				this._titleLbl.text = "ID_UI_PERF_UPGRADE_" + engineUpgradeCategory.ToString();
				this._upgradeLevelLbl.text = (this._currentUpgradeIndex + 1).ToString();
				this._upgradeLevelLblCurrent.text = this._currentUpgradeIndex.ToString();
				if (bWasFromUpgrade)
				{
					this.GlowText(this._upgradeLevelLbl, null, false);
				}
				int num11 = Profile.Instance.TimeToDelivery(Profile.Instance.Recipe._upgradeTimesList[currentSelectedCategory]);
				int deliveryCost = Tuning.Instance.GetDeliveryCost(Profile.Instance.Recipe.CarClass, num11);
				UIUtils.SetLabelContents(this._deliveryTime, "Amount", deliveryCost);
				this._deliverNowXPRewardLbl.text = "ID_UI_HUD_BONUS";
				UILabel deliverNowXPRewardLbl = this._deliverNowXPRewardLbl;
				deliverNowXPRewardLbl.text = deliverNowXPRewardLbl.text + " +" + Economy.CalculateXPForHardSpent(deliveryCost, false).ToString();
			}
			this.UpdateLockedStatus(engineUpgradeCategory, num3);
		}
		this.UpdatePI();
		TexturePoolManager.Instance.LoadTexture(this.GetThumbnailPath(engineUpgradeCategory), this, new global::EB.Action<Texture2D>(this.OnThumbnailLoaded));
	}

	// Token: 0x06001434 RID: 5172 RVA: 0x00082F38 File Offset: 0x00081138
	private void SetupSaleBanner(bool onSale, int cost, GameObject saleBannerGameObj)
	{
		string text = string.Format("{0:0}", cost);
		GameObject objectExactMatch = Util.GetObjectExactMatch(saleBannerGameObj, "LabelCostSale");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(saleBannerGameObj, "VipIcon");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(saleBannerGameObj, "LabelSale");
		bool flag = false;
		bool flag2 = true;
		if (objectExactMatch != null)
		{
			UIUtils.SetLabelContents(objectExactMatch, text);
		}
		bool flag3 = false;
		if (PremiumAccountManager.Instance.IsMember())
		{
			if (onSale)
			{
				flag3 = true;
			}
			else
			{
				flag2 = false;
				flag = true;
				int num = Mathf.RoundToInt((float)cost * (1f - Tuning.Instance.PremiumAccountDiscount));
				if (num != cost)
				{
					flag3 = true;
				}
			}
		}
		else
		{
			flag3 = onSale;
		}
		if (Profile.Instance.Recipe.IsCurrentlyElite())
		{
			objectExactMatch3.GetComponent<UILabel>().text = "ID_INVENTORY_ELITE";
		}
		if (objectExactMatch3 != null)
		{
			NGUITools.SetActive(objectExactMatch3, flag2);
		}
		if (saleBannerGameObj != null)
		{
			NGUITools.SetActive(saleBannerGameObj, flag3);
		}
		if (objectExactMatch2 != null)
		{
			objectExactMatch2.SetActive(flag);
		}
	}

	// Token: 0x06001435 RID: 5173 RVA: 0x00083048 File Offset: 0x00081248
	private void UpdateDeliverNowCost(int remainingTime)
	{
		int deliveryCost = Tuning.Instance.GetDeliveryCost(Profile.Instance.Recipe.CarClass, remainingTime);
		UIUtils.SetLabelContents(this._deliveryTime, "Amount", deliveryCost);
	}

	// Token: 0x06001436 RID: 5174 RVA: 0x00083088 File Offset: 0x00081288
	private IEnumerator CheckUpgrades()
	{
		if (!ScreenManager.Instance.IsScreenOpen("GarageUI"))
		{
			for (;;)
			{
				bool noPopupOpen = ScreenManager.Instance.GetActivePopup() == null;
				if (noPopupOpen)
				{
					Profile.Instance.Recipe.savingUpgrades(SafeAction.Wrap<bool>(this, delegate(bool success)
					{
					}));
				}
				if (!PerformanceUpgradeUI.IsFromRaceComplete)
				{
					break;
				}
				yield return new WaitForSeconds(1f);
			}
			yield break;
		}
		yield break;
	}

	// Token: 0x06001437 RID: 5175 RVA: 0x000830A4 File Offset: 0x000812A4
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
		tweenAlpha.onFinished = delegate(UITweener tween)
		{
			global::UnityEngine.Object.Destroy(tween.gameObject);
		};
	}

	// Token: 0x06001438 RID: 5176 RVA: 0x00083234 File Offset: 0x00081434
	public void OnThumbnailLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._thumbnail.mainTexture = texture;
		}
	}

	// Token: 0x06001439 RID: 5177 RVA: 0x00083250 File Offset: 0x00081450
	private void OnDestroy()
	{
		PerformanceUpgradeUI.IsFromRaceComplete = false;
		TexturePoolManager.Instance.ReleaseTexture("ui_gacha/Gacha_Icons_Perf");
		TexturePoolManager.Instance.ReleaseTexture(this.GetThumbnailPath(this._currentSelectedCategory));
	}

	// Token: 0x0600143A RID: 5178 RVA: 0x00083288 File Offset: 0x00081488
	private string GetThumbnailPath(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		int num = (int)(engineUpgradeCategory + 1);
		string text = "ui_performanceupgrade/part_thumbnail_";
		if (num < 10)
		{
			text += "0";
		}
		return text + num.ToString();
	}

	// Token: 0x0600143B RID: 5179 RVA: 0x000832C4 File Offset: 0x000814C4
	private void TogglePurchaseButtons(bool visible)
	{
		bool flag = this.CanShowPrestigeButton();
		NGUITools.SetActive(this._prestigeButton, flag);
		NGUITools.SetActive(this._softCurrencyButton, !flag);
		NGUITools.SetActive(this._hardCurrencyButton, !flag);
		NGUITools.SetActive(this._freeButton, !flag);
		NGUITools.SetActive(this._gachaButton, !flag);
		NGUITools.SetActive(this._nextButton, PerformanceUpgradeUI.IsFromRaceComplete);
		if (flag)
		{
			return;
		}
		if (visible)
		{
			int num = Convert.ToInt32(this._softCurrencyLbl.text);
			if (num >= 0)
			{
				NGUITools.SetActive(this._softCurrencyLbl.transform.parent.transform.parent.gameObject, true);
			}
			if (TutorialManager.Instance.IsTutorialCompleted() && Setup.Instance.InventoryListener.NumFreePerformanceUpgrades > 0 && this.canUpgradeSelectedCategory)
			{
				NGUITools.SetActive(this._gachaButton, true);
				UIUtils.SetLabelContents(this._gachaButton, "gacha_label", Localizer.Format("ID_UI_PERF_GACHA_COUNT", new object[] { Setup.Instance.InventoryListener.NumFreePerformanceUpgrades }));
				NGUITools.SetActive(this._freeButton, false);
				NGUITools.SetActive(this._hardCurrencyButton, false);
				NGUITools.SetActive(this._softCurrencyButton, false);
			}
			else if (!TutorialManager.Instance.IsTutorialCompleted())
			{
				bool flag2 = !this.HasUpgradedCar() && !this._tutorialFreeUpgradePurchased;
				NGUITools.SetActive(this._freeButton, flag2);
				NGUITools.SetActive(this._gachaButton, false);
				NGUITools.SetActive(this._hardCurrencyButton, false);
				NGUITools.SetActive(this._softCurrencyButton, false);
			}
			else
			{
				NGUITools.SetActive(this._freeButton, false);
				NGUITools.SetActive(this._gachaButton, false);
				NGUITools.SetActive(this._hardCurrencyButton, true);
				NGUITools.SetActive(this._softCurrencyButton, true);
			}
		}
		else
		{
			Util.GetObjectExactMatch(base.gameObject, "DeliveryTime").SetActive(false);
			NGUITools.SetActive(this._softCurrencyLbl.transform.parent.transform.parent.gameObject, false);
		}
	}

	// Token: 0x0600143C RID: 5180 RVA: 0x000834E4 File Offset: 0x000816E4
	private string GetSmallIconName(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		return engineUpgradeCategory.ToString().ToLower() + "_small";
	}

	// Token: 0x0600143D RID: 5181 RVA: 0x00083500 File Offset: 0x00081700
	private string GetBigIconName(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		return engineUpgradeCategory.ToString().ToLower() + "_small";
	}

	// Token: 0x0600143E RID: 5182 RVA: 0x0008351C File Offset: 0x0008171C
	private bool HasUpgradedCar()
	{
		int[] engineUpgradeList = Profile.Instance.Recipe._engineUpgradeList;
		foreach (int num in engineUpgradeList)
		{
			if (num >= 0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600143F RID: 5183 RVA: 0x00083560 File Offset: 0x00081760
	private void OnBackClicked()
	{
		if (Profile.Instance.LastCompletedTutorialId >= 14 && !PerformanceUpgradeUI.IsFromRaceComplete)
		{
			base.StopAllCoroutines();
			ScreenManager.Instance.CloseScreen();
			UICameraController.Instance.SendMessage("BackSelected");
			global::EB.Sequence.Component.Activate(base.gameObject, "OnUpgradeBackClicked", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06001440 RID: 5184 RVA: 0x000835C4 File Offset: 0x000817C4
	private void OnPurchaseWithToken()
	{
		if (this._lockPanel.activeSelf)
		{
			return;
		}
		NGUITools.SetActive(this._fadePanel, false);
		ScreenManager.Instance.ShowConfirmationPerformance(this._currentSelectedCategory, "ID_UI_UPGRADE_CONFIRM_TITLE", "ID_UI_UPGRADE_CONFIRM_DESC", true, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			NGUITools.SetActive(this._fadePanel, true);
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.DoPurchaseWithToken();
			}
		}));
	}

	// Token: 0x06001441 RID: 5185 RVA: 0x0008361C File Offset: 0x0008181C
	private void OnPurchaseWithSoftCurrency()
	{
		if (this._lockPanel.activeSelf)
		{
			return;
		}
		NGUITools.SetActive(this._fadePanel, false);
		ScreenManager.Instance.ShowConfirmationPerformance(this._currentSelectedCategory, "ID_UI_UPGRADE_CONFIRM_TITLE", "ID_UI_UPGRADE_CONFIRM_DESC", true, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			NGUITools.SetActive(this._fadePanel, true);
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.DoPurchaseWithSoftCurrency();
			}
		}));
	}

	// Token: 0x06001442 RID: 5186 RVA: 0x00083674 File Offset: 0x00081874
	private void OnPrestige()
	{
		CarDB.CarMetaData metaData = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
		CarDB.CarMetaData prestigeCarMetaData = CarDB.GetCarMetaData(metaData.prestigeUpgradeList[(int)(Profile.Instance.Recipe.CarClass + 1)]);
		bool canPrestige = this.CanPrestige(metaData);
		bool isElite = Profile.Instance.Recipe.IsCurrentlyElite();
		PrestigeUI component = ScreenManager.Instance.OpenPopup("PrestigeUI", true).GetComponent<PrestigeUI>();
		if (component != null)
		{
			string text = string.Empty;
			if (canPrestige)
			{
				text = string.Empty;
			}
			else if (!this.FullyUpgraded())
			{
				text = "ID_UI_PRESTIGE_NO_UPGRADE_DESCRIPTION";
			}
			else if (metaData.isUsed && !Tuning.Instance.EnableUsedCarPrestige)
			{
				text = "ID_UI_PRESTIGE_NO_UPGRADE_USED";
				component.SetDescriptionLockedColor();
			}
			else if (!MapManager.Instance.IsUnlocked(Profile.Instance.Recipe.CarClass + 1))
			{
				text = Localizer.Format("ID_UI_PRESTIGE_NO_UPGRADE_UNLOCK", new object[]
				{
					metaData.friendlyName,
					(int)(Profile.Instance.Recipe.CarClass + 2)
				});
				component.SetDescriptionLockedColor();
			}
			else
			{
				text = Localizer.Format("ID_UI_PRESTIGE_NO_UPGRADE_LICENSE", new object[] { metaData.friendlyName });
			}
			int prestigeHardCost = ((prestigeCarMetaData.hardCostSale <= 0) ? prestigeCarMetaData.hardCost : prestigeCarMetaData.hardCostSale);
			int prestigeSoftCost = ((prestigeCarMetaData.softCostSale <= 0) ? prestigeCarMetaData.softCost : prestigeCarMetaData.softCostSale);
			string text2 = Localizer.Format("ID_UI_PRESTIGE_SUBTITLE", new object[] { (int)(Profile.Instance.Recipe.CarClass + 2) });
			PopupScript.POPUP_TYPE popup_TYPE = ((!canPrestige || isElite) ? PopupScript.POPUP_TYPE.OK : PopupScript.POPUP_TYPE.LEAVE_SOFT_HARD);
			int softXPReward = ((!canPrestige || isElite) ? 0 : Tuning.Instance.SoftCurPrestigeXpRewardPerCarClass[prestigeCarMetaData.carClass]);
			int num = ((!canPrestige || isElite) ? 0 : Tuning.Instance.HardCurPrestigeXpRewardPerCarClass[prestigeCarMetaData.carClass]);
			string text3 = ((!canPrestige) ? "ID_UI_COMMON_OK" : ((!isElite) ? string.Format("{0:0}", prestigeHardCost) : "ID_UI_PRESTIGE_PROMOTE"));
			string text4 = string.Format("{0:0}", prestigeSoftCost);
			component.FromClass = (int)(Profile.Instance.Recipe.CarClass + 1);
			component.SetXPReward(softXPReward, num);
			component.SetupLevelLabels();
			component.SetupCategoryCheckboxes(!canPrestige || isElite, Profile.Instance.Recipe, this._carEngineUpgrade);
			if (isElite)
			{
				component.SetupEliteLicense(Profile.Instance.Recipe.CurrentEliteLicense, (int)(Profile.Instance.Recipe.CarClass + 1));
				component.OverrideMainTexture();
			}
			if (canPrestige && !isElite)
			{
				component.SetupSalePrices(prestigeCarMetaData);
			}
			else
			{
				component.ToggleSaleBanners(false);
			}
			component.SetParameters("ID_UI_PRESTIGE_YOUR_CAR", text2, text, "ui_performanceupgrade/prestige_upgrade", 0, false, popup_TYPE, text3, text4, "ID_UI_COMMON_CANCEL", delegate(PopupScript.CALLBACK_BUTTON pressedButton)
			{
				if (pressedButton == PopupScript.CALLBACK_BUTTON.HARD_PURCHASE || pressedButton == PopupScript.CALLBACK_BUTTON.SOFT_PURCHASE || (pressedButton == PopupScript.CALLBACK_BUTTON.OK && isElite && canPrestige))
				{
					GameObject gameObject = ScreenManager.Instance.OpenPopup("ConfirmationUI", true);
					if (gameObject != null)
					{
						ConfirmationUI component2 = gameObject.GetComponent<ConfirmationUI>();
						if (component2 != null)
						{
							component2.SetParameters("ID_UI_PRESTIGE_YOUR_CAR", Localizer.Format("ID_UI_PRESTIGE_CONFIRMATION", new object[] { metaData.friendlyName }), PopupScript.POPUP_TYPE.OK_CANCEL, delegate(PopupScript.CALLBACK_BUTTON confirmedPressedButton)
							{
								if (confirmedPressedButton == PopupScript.CALLBACK_BUTTON.OK)
								{
									if (pressedButton == PopupScript.CALLBACK_BUTTON.HARD_PURCHASE || pressedButton == PopupScript.CALLBACK_BUTTON.SOFT_PURCHASE)
									{
										Profile.CURRENCY_TYPE payment = Profile.CURRENCY_TYPE.HARD;
										bool flag;
										int num2;
										int num3;
										if (pressedButton == PopupScript.CALLBACK_BUTTON.HARD_PURCHASE)
										{
											flag = Profile.Instance.HardCurrency >= prestigeHardCost;
											payment = Profile.CURRENCY_TYPE.HARD;
											num2 = prestigeHardCost;
											num3 = Tuning.Instance.HardCurPrestigeXpRewardPerCarClass[prestigeCarMetaData.carClass];
										}
										else
										{
											flag = Profile.Instance.SoftCurrency >= prestigeSoftCost;
											payment = Profile.CURRENCY_TYPE.SOFT;
											num2 = prestigeSoftCost;
											num3 = Tuning.Instance.SoftCurPrestigeXpRewardPerCarClass[prestigeCarMetaData.carClass];
										}
										if (flag)
										{
											ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
											CarManager.CarRecord car = CarManager.Instance.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
											string text5 = metaData.prestigeUpgradeList[prestigeCarMetaData.carClass];
											CarManager.Instance.PrestigeCar(car, text5, prestigeCarMetaData.carClass, payment, num2, num3, SafeAction.Wrap<bool>(this, delegate(bool result)
											{
												this.TransactionInProgress = false;
												ScreenManager.Instance.EnableQueue = true;
												if (result)
												{
													this._audioEmitter.Play((payment != Profile.CURRENCY_TYPE.HARD) ? this._purchaseSoft : this._purchaseHard);
													GameObject gameObject2 = GameObject.Find("LOCATOR_PLAYER");
													this._carEngineUpgrade = gameObject2.GetComponentInChildren<CarEngineUpgrade>();
													if (this._carEngineUpgrade)
													{
														CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
														int carClass = (int)Profile.Instance.Recipe.CarClass;
														string text6 = ((carClass <= 0 || carClass >= carMetaData.prestigeUpgradeList.Count) ? string.Empty : carMetaData.prestigeUpgradeList[carClass]);
														this._carEngineUpgrade.LoadTuningData(text6);
														this.RefreshScreen(this._currentSelectedCategory, true, false);
													}
												}
												ScreenManager.Instance.HideBlockingOperationUI();
											}));
										}
										else
										{
											ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
										}
									}
									else if (isElite)
									{
										global::EB.Debug.LogWarning("isElite!!!", new object[0]);
										ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
										if (Hub.Instance.InventoryManager.GetCount(global::InventoryListener.EliteCarLicenseName) >= Profile.Instance.Recipe.RequiredEliteLicenses)
										{
											Hub.Instance.InventoryManager.UseItem(global::InventoryListener.EliteCarLicenseName, Profile.Instance.Recipe.RequiredEliteLicenses);
											this._audioEmitter.Play(this._purchaseSoft);
											this.PurchasePrestigeUpgrade(prestigeSoftCost, 0, softXPReward);
										}
										else
										{
											ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
										}
										ScreenManager.Instance.HideBlockingOperationUI();
									}
								}
							});
						}
					}
				}
				else if (pressedButton == PopupScript.CALLBACK_BUTTON.CLOSE)
				{
					ScreenManager.Instance.ClosePopup("ConfirmationWithTexutreUI");
				}
			});
			if (canPrestige && !isElite)
			{
				component.ToggleButton(PopupScript.CALLBACK_BUTTON.SOFT_PURCHASE, prestigeCarMetaData.softCost != -1);
				component.ToggleButton(PopupScript.CALLBACK_BUTTON.HARD_PURCHASE, prestigeCarMetaData.hardCost != -1);
			}
			else if (canPrestige && isElite)
			{
				component.ToggleCurrencyIcon(PopupScript.CALLBACK_BUTTON.OK, false);
				component.TogglePrestigeIcon(PopupScript.CALLBACK_BUTTON.OK, true);
			}
			else
			{
				component.ToggleButton(PopupScript.CALLBACK_BUTTON.HARD_PURCHASE, true);
				component.ToggleCurrencyIcon(PopupScript.CALLBACK_BUTTON.OK, false);
			}
			component.SetupDescriptions(canPrestige && !isElite, metaData.friendlyName, Localizer.Format("ID_UI_PRESTIGE_DESCRIPTION_A", new object[] { (int)(Profile.Instance.Recipe.CarClass + 2) }), Localizer.Format("ID_UI_PRESTIGE_DESCRIPTION_B", new object[] { (int)(Profile.Instance.Recipe.CarClass + 2) }), Localizer.Format("ID_UI_PRESTIGE_DESCRIPTION_C", new object[] { (int)(Profile.Instance.Recipe.CarClass + 1) }), Localizer.Format("ID_UI_PRESTIGE_DESCRIPTION_D", new object[] { (int)(Profile.Instance.Recipe.CarClass + 1) }), "ID_UI_PRESTIGE_DESCRIPTION_E");
		}
	}

	// Token: 0x06001443 RID: 5187 RVA: 0x00083BF8 File Offset: 0x00081DF8
	private void PurchasePrestigeUpgrade(int softPaid, int hardPaid, int xp)
	{
		NGUITools.SetActive(this._prestigeButton, false);
		Profile.Instance.Recipe.ResetAllEngineUpgrades();
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
		int newCarClass = (int)(Profile.Instance.Recipe.CarClass + 1);
		this._carEngineUpgrade.PrestigeUpgradeCar(carMetaData.prestigeUpgradeList[newCarClass], (CarClass.CAR_CLASS)newCarClass, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			this.ResetUpgradedPIs();
			if (TournamentManager.Instance.Latest != null && TournamentManager.Instance.Latest.IsActive() && TournamentManager.Instance.Latest.isTestTrackEvent)
			{
				TournamentCarUseTracker.Instance.SetCarProgress(Profile.Instance.ActiveCarId, 0);
			}
			Hashtable hashtable = new Hashtable();
			hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
			hashtable["class"] = newCarClass;
			hashtable["soft"] = softPaid;
			hashtable["hard"] = hardPaid;
			hashtable["isElite"] = Profile.Instance.Recipe.IsCurrentlyElite();
			hashtable["xp"] = xp;
			hashtable["totalXp"] = Profile.Instance.XP;
			hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
			Telemetry.Event("custom/prestige_purchased", 1, hashtable);
		}));
	}

	// Token: 0x06001444 RID: 5188 RVA: 0x00083CA4 File Offset: 0x00081EA4
	private void DoPurchaseWithSoftCurrency()
	{
		this.TransactionInProgress = true;
		CarEngineUpgrade.UpgradeAttributes upgradeAttributes = this._carEngineUpgrade.GetUpgradeDetails(this._currentSelectedCategory, this._currentUpgradeIndex) as CarEngineUpgrade.UpgradeAttributes;
		float num = 0f;
		if (Profile.Instance.Recipe.IsCurrentlyElite())
		{
			num = Tuning.Instance.EliteCarUpgradeDiscount;
		}
		int softCurrency = upgradeAttributes.GetSoftCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num);
		int num2 = Economy.CalculateXPForSoftSpent(softCurrency, true);
		base.StartCoroutine(Profile.Instance.DebitSoftCurrency(softCurrency, upgradeAttributes._description, num2, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			if (result)
			{
				this._audioEmitter.Play(this._purchaseSoft);
				if (this._currentUpgradeIndex >= Tuning.Instance.UpgradeDeliveryStartIndex)
				{
					upgradeAttributes._deliveryTime = Tuning.Instance.GetDeliveryTime(this._currentCarClass, this._currentUpgradeIndex);
				}
				if (upgradeAttributes._deliveryTime > 0)
				{
					ScreenManager.Instance.OpenPopup("DeliveryTimeUI", true);
					if (upgradeAttributes.StartDeliveryTime == 0)
					{
						upgradeAttributes.StartDeliveryTime = global::EB.Time.Now;
					}
					GameObject objectExactMatch = Util.GetObjectExactMatch(this.transform.parent.gameObject, "DeliveryTimeUI");
					DeliveryTimeUI deliveryTimeUI = Util.FindComponent<DeliveryTimeUI>(objectExactMatch);
					deliveryTimeUI.upgradeAttributes = upgradeAttributes;
					deliveryTimeUI._itemIndex = this._currentUpgradeIndex;
					deliveryTimeUI._SelectedCategory = this._currentSelectedCategory;
					deliveryTimeUI.isWaitingCallback = SafeAction.Wrap<bool>(this, delegate(bool waiting)
					{
						this.RefreshScreen(this._currentSelectedCategory, !waiting, true);
						this.TransactionInProgress = false;
					});
				}
				else
				{
					this.UpgradeCar(this._currentSelectedCategory, SafeAction.Wrap<bool>(this, delegate(bool waiting)
					{
						this.RefreshScreen(this._currentSelectedCategory, true, true);
						this.TransactionInProgress = false;
					}));
				}
				this.PurchaseTelemetry(upgradeAttributes, true, false, false);
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
				this.TransactionInProgress = false;
			}
		})));
	}

	// Token: 0x06001445 RID: 5189 RVA: 0x00083D68 File Offset: 0x00081F68
	private void DoPurchaseWithToken()
	{
		this.TransactionInProgress = true;
		CarEngineUpgrade.UpgradeAttributes upgradeAttributes = this._carEngineUpgrade.GetUpgradeDetails(this._currentSelectedCategory, this._currentUpgradeIndex) as CarEngineUpgrade.UpgradeAttributes;
		Hub.Instance.InventoryManager.UseItem("pu", 1);
		UserGuideManager.Instance.ResetDisplayedGuideList();
		this._audioEmitter.Play(this._purchaseHard);
		this.UpgradeCar(this._currentSelectedCategory, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			this.TransactionInProgress = false;
			this.PurchaseTelemetry(upgradeAttributes, false, false, true);
		}));
	}

	// Token: 0x06001446 RID: 5190 RVA: 0x00083DFC File Offset: 0x00081FFC
	private void PurchaseTelemetry(CarEngineUpgrade.UpgradeAttributes upgradeData, bool softPaid, bool hardPaid, bool gachaTokenPaid)
	{
		float num = 0f;
		if (Profile.Instance.Recipe.IsCurrentlyElite())
		{
			num = Tuning.Instance.EliteCarUpgradeDiscount;
		}
		Hashtable hashtable = new Hashtable();
		hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
		hashtable["class"] = Profile.Instance.Recipe.CarClass;
		hashtable["type"] = this._currentSelectedCategory;
		hashtable["index"] = this._currentUpgradeIndex;
		hashtable["soft"] = ((!softPaid) ? 0 : Mathf.RoundToInt((float)upgradeData.GetSoftCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num)));
		hashtable["hard"] = ((!hardPaid) ? 0 : Mathf.RoundToInt((float)upgradeData.GetHardCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num)));
		hashtable["gacha"] = ((!gachaTokenPaid) ? 0 : 1);
		hashtable["delivery"] = ((!softPaid) ? 0 : upgradeData._deliveryTime);
		hashtable["eliteCostMultiplier"] = num;
		hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
		int num2 = 0;
		if (softPaid)
		{
			num2 += Economy.CalculateXPForSoftSpent(upgradeData.GetSoftCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num), true);
		}
		if (hardPaid)
		{
			num2 += Economy.CalculateXPForEngineUpgradeHardSpent(upgradeData, this._currentUpgradeIndex, true);
		}
		hashtable["xp"] = num2;
		hashtable["totalXp"] = Profile.Instance.XP;
		hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
		Telemetry.Event("custom/pu_purchased", 1, hashtable);
	}

	// Token: 0x06001447 RID: 5191 RVA: 0x00084024 File Offset: 0x00082224
	private void OnPurchaseWithHardCurrency()
	{
		if (this._lockPanel.activeSelf)
		{
			return;
		}
		NGUITools.SetActive(this._fadePanel, false);
		ScreenManager.Instance.ShowConfirmationPerformance(this._currentSelectedCategory, "ID_UI_UPGRADE_CONFIRM_TITLE", "ID_UI_UPGRADE_CONFIRM_DESC", true, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			NGUITools.SetActive(this._fadePanel, true);
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.DoPurchaseWithHardCurrency();
			}
		}));
	}

	// Token: 0x06001448 RID: 5192 RVA: 0x0008407C File Offset: 0x0008227C
	private void DoPurchaseWithHardCurrency()
	{
		ScreenManager.Instance.EnableQueue = false;
		this.TransactionInProgress = true;
		CarEngineUpgrade.UpgradeAttributes upgradeAttributes = this._carEngineUpgrade.GetUpgradeDetails(this._currentSelectedCategory, this._currentUpgradeIndex) as CarEngineUpgrade.UpgradeAttributes;
		float num = 0f;
		if (Profile.Instance.Recipe.IsCurrentlyElite())
		{
			num = Tuning.Instance.EliteCarUpgradeDiscount;
		}
		int hardCurrency = upgradeAttributes.GetHardCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num);
		int num2 = Economy.CalculateXPForEngineUpgradeHardSpent(upgradeAttributes, this._currentUpgradeIndex, true);
		CarManager.CarRecord car = CarManager.Instance.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
		int num3 = Profile.Instance.Recipe._engineUpgradeList[(int)this._currentSelectedCategory];
		int num4 = this._carEngineUpgrade.TotalUpgrades(this._currentSelectedCategory);
		int num5 = num3 + 1;
		if (num5 >= num4)
		{
			ScreenManager.Instance.ShowError("ID_SPARX_ERROR_UNKNOWN", null);
			this.TransactionInProgress = false;
			ScreenManager.Instance.EnableQueue = true;
			return;
		}
		global::EB.Debug.Log(string.Concat(new object[]
		{
			"Profile says ",
			Profile.Instance.HardCurrency,
			", cost is ",
			hardCurrency
		}), new object[0]);
		if (Profile.Instance.HardCurrency >= hardCurrency)
		{
			global::EB.Debug.Log("We have enough money", new object[0]);
			CarManager.Instance.PartUpgrade(car, (int)this._currentSelectedCategory, num5, hardCurrency, upgradeAttributes._description, num2, SafeAction.Wrap<bool>(this, delegate(bool result)
			{
				if (result)
				{
					global::ObjectivesManager.Instance.LogObjectiveAction(global::ObjectivesManager.ObjectiveRequirementType.PERFORMANCE_UPGRADE, true, null);
					global::ObjectivesManager.Instance.Report();
					this.RefreshScreen(this._currentSelectedCategory, true, true);
					UserGuideManager.Instance.ResetDisplayedGuideList();
					this._audioEmitter.Play(this._purchaseHard);
				}
				else
				{
					ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
				}
				this.ResetUpgradedPIs();
				this.UpdatePI();
				ScreenManager.Instance.EnableQueue = true;
				this.TransactionInProgress = false;
				this.PurchaseTelemetry(upgradeAttributes, false, true, false);
			}));
		}
		else
		{
			global::EB.Debug.Log("NSF", new object[0]);
			ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			this.TransactionInProgress = false;
			ScreenManager.Instance.EnableQueue = true;
		}
	}

	// Token: 0x06001449 RID: 5193 RVA: 0x00084274 File Offset: 0x00082474
	private void OnDeliverNow()
	{
		int num = Profile.Instance.TimeToDelivery(Profile.Instance.Recipe._upgradeTimesList[(int)this._currentSelectedCategory]);
		int deliveryCost = Tuning.Instance.GetDeliveryCost(Profile.Instance.Recipe.CarClass, num);
		if (num > 1)
		{
			this.TransactionInProgress = true;
			global::WalletListener.Instance.Debit(deliveryCost, "upgradetime", -1, SafeAction.Wrap<bool>(this, SafeAction.Wrap<bool>(this, delegate(bool result)
			{
				if (result)
				{
					Hashtable hashtable = new Hashtable();
					hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
					hashtable["type"] = this._currentSelectedCategory;
					hashtable["index"] = this._currentUpgradeIndex;
					hashtable["hard"] = deliveryCost;
					hashtable["remaining"] = Profile.Instance.TimeToDelivery(Profile.Instance.Recipe._upgradeTimesList[(int)this._currentSelectedCategory]);
					hashtable["xp"] = Economy.CalculateXPForHardSpent(deliveryCost, true);
					hashtable["totalXp"] = Profile.Instance.XP;
					hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
					Telemetry.Event("custom/deliver", 1, hashtable);
					CarDB.Recipe recipe = Profile.Instance.Recipe;
					recipe._upgradeTimesList[(int)this._currentSelectedCategory] = global::EB.Time.Now;
					recipe.savingUpgrades(SafeAction.Wrap<bool>(this, delegate(bool success)
					{
						this.ResetUpgradedPIs();
						this.RefreshScreen(this._currentSelectedCategory, true, true);
						this.TransactionInProgress = false;
					}));
				}
				else
				{
					ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
					this.TransactionInProgress = false;
				}
			})));
		}
	}

	// Token: 0x0600144A RID: 5194 RVA: 0x0008430C File Offset: 0x0008250C
	private void OnPurchaseForFree()
	{
		if (this._lockPanel.activeSelf)
		{
			return;
		}
		NGUITools.SetActive(this._freeButton, false);
		if (!TutorialManager.Instance.IsTutorialCompleted())
		{
			this._tutorialFreeUpgradePurchased = true;
		}
		this.UpgradeCar(this._currentSelectedCategory, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnFreeUpgrade", typeof(SequenceEvent_GameEvent));
		}));
	}

	// Token: 0x0600144B RID: 5195 RVA: 0x0008436C File Offset: 0x0008256C
	private void OnNextClicked()
	{
		if (this._onNext != null)
		{
			this._onNext();
		}
	}

	// Token: 0x0600144C RID: 5196 RVA: 0x00084384 File Offset: 0x00082584
	private void OnRedeemToken()
	{
		if (this._lockPanel.activeSelf)
		{
			return;
		}
		this.UpgradeCar(this._currentSelectedCategory, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			this.TogglePurchaseButtons(true);
		}));
	}

	// Token: 0x0600144D RID: 5197 RVA: 0x000843B8 File Offset: 0x000825B8
	private void ToggleUpgradeIsWaitingDelivery(bool isBeingDelivering)
	{
		this.TogglePurchaseButtons(!isBeingDelivering);
		this._deliveryTime.SetActive(isBeingDelivering);
	}

	// Token: 0x0600144E RID: 5198 RVA: 0x000843D0 File Offset: 0x000825D0
	private void Update()
	{
		if (this._UpdateDeliveryTime)
		{
			int currentSelectedCategory = (int)this._currentSelectedCategory;
			if (Profile.Instance.Recipe._upgradeTimesList[currentSelectedCategory] != 0)
			{
				this._UpdateDeliveryTime = false;
				base.StartCoroutine(this.DeliveryTimeUpdate());
				int num = Profile.Instance.TimeToDelivery(Profile.Instance.Recipe._upgradeTimesList[currentSelectedCategory]);
				if (num < 0)
				{
					num = 0;
				}
				UIUtils.SetLabelContents(this._deliveryTimeLabel.gameObject, Localizer.Format("ID_UI_PURCHASE_CONFIRM_DELIVER_TIME", new object[] { Localizer.FormatTime(num, true) }));
				this.UpdateDeliverNowCost(num);
			}
		}
	}

	// Token: 0x0600144F RID: 5199 RVA: 0x00084470 File Offset: 0x00082670
	private IEnumerator DeliveryTimeUpdate()
	{
		yield return new WaitForEndOfFrame();
		this._UpdateDeliveryTime = true;
		yield break;
	}

	// Token: 0x06001450 RID: 5200 RVA: 0x0008448C File Offset: 0x0008268C
	private void OnOpenLevelUpUI()
	{
		NGUITools.SetActive(this._fadePanel, false);
	}

	// Token: 0x06001451 RID: 5201 RVA: 0x0008449C File Offset: 0x0008269C
	private void OnCloseLevelUpUI()
	{
		NGUITools.SetActive(this._fadePanel, true);
	}

	// Token: 0x06001452 RID: 5202 RVA: 0x000844AC File Offset: 0x000826AC
	public void UpgradeCar(CarDB.ENGINE_UPGRADE_CATEGORY _currentSelectedCategory, global::EB.Action<bool> cb)
	{
		global::ObjectivesManager.Instance.LogObjectiveAction(global::ObjectivesManager.ObjectiveRequirementType.PERFORMANCE_UPGRADE, true, null);
		global::ObjectivesManager.Instance.Report();
		int num = Profile.Instance.Recipe._engineUpgradeList[(int)_currentSelectedCategory];
		int num2 = this._carEngineUpgrade.TotalUpgrades(_currentSelectedCategory);
		int num3 = num + 1;
		if (num3 >= num2)
		{
			cb(false);
			return;
		}
		CarDB.Recipe recipe = Profile.Instance.Recipe;
		recipe.SetUpgrade(_currentSelectedCategory, num3);
		AchievementManager.AddPurchasedEngineUpgrade();
		this._carEngineUpgrade.gameObject.GetComponent<CarEngine>().SetupEngineUpgrades(recipe, true);
		recipe._upgradeTimesList[(int)_currentSelectedCategory] = 0;
		Profile.Instance.SaveActiveRecipe(recipe, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			this._audioEmitter.Play(this._equipUpgrade);
			this.ResetUpgradedPIs();
			this.UpdatePI();
			if (cb != null)
			{
				cb(success);
			}
		}));
	}

	// Token: 0x06001453 RID: 5203 RVA: 0x00084578 File Offset: 0x00082778
	private void OnRecipeChange()
	{
		this.ResetUpgradedPIs();
		this.RefreshScreen(this._currentSelectedCategory, true, true);
	}

	// Token: 0x06001454 RID: 5204 RVA: 0x00084590 File Offset: 0x00082790
	private bool CanShowPrestigeButton()
	{
		if (this._carEngineUpgrade == null)
		{
			return false;
		}
		if (Profile.Instance.Recipe.CarClass == (CarClass.CAR_CLASS)(Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length - 1))
		{
			return false;
		}
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
		if (carMetaData.isUsed && !Tuning.Instance.EnableUsedCarPrestige)
		{
			return false;
		}
		int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
		return Profile.Instance.Recipe._engineUpgradeList[(int)this._currentSelectedCategory] >= this._carEngineUpgrade.TotalUpgrades(this._currentSelectedCategory) - 1;
	}

	// Token: 0x06001455 RID: 5205 RVA: 0x00084654 File Offset: 0x00082854
	private bool CanPrestige(CarDB.CarMetaData carMD = null)
	{
		if (this._carEngineUpgrade == null)
		{
			return false;
		}
		if (Profile.Instance.Recipe.CarClass == (CarClass.CAR_CLASS)(Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length - 1))
		{
			return false;
		}
		if (!MapManager.Instance.IsUnlocked(Profile.Instance.Recipe.CarClass + 1))
		{
			return false;
		}
		if (!this.FullyUpgraded())
		{
			return false;
		}
		if (Profile.Instance.Recipe.IsCurrentlyElite() && !Profile.Instance.Recipe.EliteLicenseComplete())
		{
			return false;
		}
		if (carMD == null)
		{
			carMD = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
		}
		return !carMD.isUsed || Tuning.Instance.EnableUsedCarPrestige;
	}

	// Token: 0x06001456 RID: 5206 RVA: 0x00084734 File Offset: 0x00082934
	private bool FullyUpgraded()
	{
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			if (Profile.Instance.Recipe._engineUpgradeList[(int)engine_UPGRADE_CATEGORY] < this._carEngineUpgrade.TotalUpgrades(engine_UPGRADE_CATEGORY) - 1)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001457 RID: 5207 RVA: 0x000847D4 File Offset: 0x000829D4
	private void OnTournamentXPScore(int score)
	{
		base.StartCoroutine(this.AnimateTournamentXp(score));
	}

	// Token: 0x06001458 RID: 5208 RVA: 0x000847E4 File Offset: 0x000829E4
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

	// Token: 0x06001459 RID: 5209 RVA: 0x00084810 File Offset: 0x00082A10
	private void UpdatePI()
	{
		if (this._upgradedPIs[(int)this._currentSelectedCategory] == 0)
		{
			this.CalculateUpgradedPI(this._currentSelectedCategory);
		}
		int pifromRecipe = CarStatsDisplayHelper.Instance.GetPIFromRecipe(Profile.Instance.Recipe);
		if (!this.CanUpgradeCategory(this._currentSelectedCategory))
		{
			NGUITools.SetActive(this._upgradePI, false);
			NGUITools.SetActive(this._noUpgradePI, true);
			NGUITools.SetActive(this._currentPI, true);
			UIUtils.SetLabelContents(this._currentPI, "LabelCurrentPI", pifromRecipe);
		}
		else
		{
			NGUITools.SetActive(this._upgradePI, true);
			NGUITools.SetActive(this._noUpgradePI, false);
			NGUITools.SetActive(this._currentPI, false);
			UIUtils.SetLabelContents(this._upgradePI, "LabelCurrentPI", pifromRecipe);
			UIUtils.SetLabelContents(this._upgradePI, "LabelUpdatedPI", this._upgradedPIs[(int)this._currentSelectedCategory]);
		}
		string currentStoryRace = Profile.Instance.GetCurrentStoryRace();
		if (string.IsNullOrEmpty(currentStoryRace) || Profile.Instance.GetHighestUnlockedClass() != MapManager.GetRaceClassFromCarClass(Profile.Instance.Recipe.CarClass))
		{
			NGUITools.SetActive(this._missionPI, false);
			NGUITools.SetActive(this._noMissionPI, true);
		}
		else
		{
			NGUITools.SetActive(this._missionPI, true);
			NGUITools.SetActive(this._noMissionPI, false);
			RaceDB.RaceData raceDB = RaceDB.GetRaceDB(currentStoryRace);
			if (raceDB != null)
			{
				GameObject objectExactMatch = Util.GetObjectExactMatch(this._specBox, "LabelMissionPI");
				if (objectExactMatch != null)
				{
					UILabel component = objectExactMatch.GetComponent<UILabel>();
					if (component != null)
					{
						component.text = Localizer.FormatNumber((float)raceDB.GetRequiredPI(), true);
						Color color = this.MissionReqMetColor;
						if (pifromRecipe < raceDB.GetRequiredPI())
						{
							color = this.MissionReqNotMetColor;
						}
						component.color = color;
						UIUtils.SetWidgetColor(this._specBox, "SpriteMissionPI", color);
					}
				}
			}
		}
	}

	// Token: 0x0600145A RID: 5210 RVA: 0x000849FC File Offset: 0x00082BFC
	private void ResetUpgradedPIs()
	{
		for (int i = 0; i < this._upgradedPIs.Count; i++)
		{
			this._upgradedPIs[i] = 0;
		}
	}

	// Token: 0x0600145B RID: 5211 RVA: 0x00084A34 File Offset: 0x00082C34
	private void CalculateUpgradedPI(CarDB.ENGINE_UPGRADE_CATEGORY upgradeCat)
	{
		if (this.CanUpgradeCategory(upgradeCat))
		{
			int num = Profile.Instance.Recipe._engineUpgradeList[(int)upgradeCat];
			int num2 = num + 1;
			CarDB.Recipe recipe = Profile.Instance.Recipe.Clone();
			recipe.SetUpgrade(upgradeCat, num2);
			this._upgradedPIs[(int)upgradeCat] = CarStatsDisplayHelper.Instance.GetPIAfterUpgrade(recipe);
		}
		else
		{
			this._upgradedPIs[(int)upgradeCat] = -1;
		}
	}

	// Token: 0x0600145C RID: 5212 RVA: 0x00084AA4 File Offset: 0x00082CA4
	private bool CanUpgradeCategory(CarDB.ENGINE_UPGRADE_CATEGORY upgradeCat)
	{
		int num = Profile.Instance.Recipe._engineUpgradeList[(int)upgradeCat];
		int num2 = this._carEngineUpgrade.TotalUpgrades(upgradeCat);
		return num < num2 - 1;
	}

	// Token: 0x040013FD RID: 5117
	[HideInInspector]
	public static bool IsFromRaceComplete;

	// Token: 0x040013FE RID: 5118
	public GameObject _scrollListItem;

	// Token: 0x040013FF RID: 5119
	public GameObject _animBGPrefab;

	// Token: 0x04001400 RID: 5120
	public UILabel _titleLbl;

	// Token: 0x04001401 RID: 5121
	public UILabel _descriptionLbl;

	// Token: 0x04001402 RID: 5122
	public UILabel _softCurrencyLbl;

	// Token: 0x04001403 RID: 5123
	public UILabel _hardCurrencyLbl;

	// Token: 0x04001404 RID: 5124
	public UILabel _upgradeLevelLbl;

	// Token: 0x04001405 RID: 5125
	public UILabel _upgradeLevelLblCurrent;

	// Token: 0x04001406 RID: 5126
	public UISprite _perfUpgradeSpr;

	// Token: 0x04001407 RID: 5127
	public UILabel _softXPRewardLbl;

	// Token: 0x04001408 RID: 5128
	public UILabel _hardXPRewardLbl;

	// Token: 0x04001409 RID: 5129
	public UILabel _softDeliveryLbl;

	// Token: 0x0400140A RID: 5130
	public UILabel _hardDeliveryLbl;

	// Token: 0x0400140B RID: 5131
	public UILabel _deliverNowXPRewardLbl;

	// Token: 0x0400140C RID: 5132
	private Color _greenColor;

	// Token: 0x0400140D RID: 5133
	private Color _redColor;

	// Token: 0x0400140E RID: 5134
	public GameObject _deliveryTime;

	// Token: 0x0400140F RID: 5135
	public AudioEvent _purchaseSoft;

	// Token: 0x04001410 RID: 5136
	public AudioEvent _purchaseHard;

	// Token: 0x04001411 RID: 5137
	public AudioEvent _equipUpgrade;

	// Token: 0x04001412 RID: 5138
	public float tournamentXpHoldTime = 1f;

	// Token: 0x04001413 RID: 5139
	private ScrollListPanel _scrollBar;

	// Token: 0x04001414 RID: 5140
	private CarEngineUpgrade _carEngineUpgrade;

	// Token: 0x04001415 RID: 5141
	private CarDB.ENGINE_UPGRADE_CATEGORY _currentSelectedCategory;

	// Token: 0x04001416 RID: 5142
	private int _currentUpgradeIndex;

	// Token: 0x04001417 RID: 5143
	public CarClass.CAR_CLASS _currentCarClass;

	// Token: 0x04001418 RID: 5144
	private bool _ignoreAnimCallbacks;

	// Token: 0x04001419 RID: 5145
	private List<ScrollListItemPerformanceUpgrade> _scrollItemList = new List<ScrollListItemPerformanceUpgrade>();

	// Token: 0x0400141A RID: 5146
	private UITexture _thumbnail;

	// Token: 0x0400141B RID: 5147
	private AudioEmitter _audioEmitter;

	// Token: 0x0400141C RID: 5148
	private UILabel _deliveryTimeLabel;

	// Token: 0x0400141D RID: 5149
	private GameObject _animBG;

	// Token: 0x0400141E RID: 5150
	private GameObject _staticBG;

	// Token: 0x0400141F RID: 5151
	private GameObject _topInfo;

	// Token: 0x04001420 RID: 5152
	private GameObject _iconBox;

	// Token: 0x04001421 RID: 5153
	private GameObject _upgradeLevel;

	// Token: 0x04001422 RID: 5154
	private GameObject _specBox;

	// Token: 0x04001423 RID: 5155
	private GameObject _missionPI;

	// Token: 0x04001424 RID: 5156
	private GameObject _noMissionPI;

	// Token: 0x04001425 RID: 5157
	private GameObject _upgradePI;

	// Token: 0x04001426 RID: 5158
	private GameObject _noUpgradePI;

	// Token: 0x04001427 RID: 5159
	private GameObject _currentPI;

	// Token: 0x04001428 RID: 5160
	private GameObject _softCurrencyButton;

	// Token: 0x04001429 RID: 5161
	private GameObject _hardCurrencyButton;

	// Token: 0x0400142A RID: 5162
	private GameObject _hardSaleBanner;

	// Token: 0x0400142B RID: 5163
	private GameObject _softSaleBanner;

	// Token: 0x0400142C RID: 5164
	private GameObject _prestigeButton;

	// Token: 0x0400142D RID: 5165
	private GameObject _freeButton;

	// Token: 0x0400142E RID: 5166
	private GameObject _gachaButton;

	// Token: 0x0400142F RID: 5167
	private GameObject _scrollBarBG;

	// Token: 0x04001430 RID: 5168
	private GameObject _fadePanel;

	// Token: 0x04001431 RID: 5169
	private GameObject _nextButton;

	// Token: 0x04001432 RID: 5170
	private UITexture _gachaTexture;

	// Token: 0x04001433 RID: 5171
	private List<AnimateText.TextAnimation> _textAnimations = new List<AnimateText.TextAnimation>();

	// Token: 0x04001434 RID: 5172
	private bool _isAnimatingInComplete;

	// Token: 0x04001435 RID: 5173
	private bool _UpdateDeliveryTime = true;

	// Token: 0x04001436 RID: 5174
	private Dictionary<GameObject, Vector3> _originalPositions = new Dictionary<GameObject, Vector3>();

	// Token: 0x04001437 RID: 5175
	private List<AnimatePosition> _positionAnimations = new List<AnimatePosition>();

	// Token: 0x04001438 RID: 5176
	public UILabel deliveryTimeLabel;

	// Token: 0x04001439 RID: 5177
	private GameObject _lockPanel;

	// Token: 0x0400143A RID: 5178
	private UIPanel _purchasePanel;

	// Token: 0x0400143B RID: 5179
	private int _currentlyLockedCategory;

	// Token: 0x0400143C RID: 5180
	public Color MissionReqMetColor;

	// Token: 0x0400143D RID: 5181
	public Color MissionReqNotMetColor;

	// Token: 0x0400143E RID: 5182
	private GameObject _tournamentXp;

	// Token: 0x0400143F RID: 5183
	public float _fadeTimeWhenLocked = 0.5f;

	// Token: 0x04001440 RID: 5184
	public bool _scaleGlowOnAnimation;

	// Token: 0x04001441 RID: 5185
	internal CarDB.ENGINE_UPGRADE_CATEGORY PartDelivered;

	// Token: 0x04001442 RID: 5186
	private bool _tutorialFreeUpgradePurchased;

	// Token: 0x04001443 RID: 5187
	private global::EB.Action _onNext;

	// Token: 0x04001444 RID: 5188
	private List<int> _upgradedPIs = new List<int>();

	// Token: 0x04001445 RID: 5189
	private bool _transactionInProgress;

	// Token: 0x020002BC RID: 700
	public enum PERFORMANCE_BAR_TYPE
	{
		// Token: 0x04001448 RID: 5192
		GRIP,
		// Token: 0x04001449 RID: 5193
		POWER,
		// Token: 0x0400144A RID: 5194
		WEIGHT,
		// Token: 0x0400144B RID: 5195
		GEARBOX,
		// Token: 0x0400144C RID: 5196
		SUSPENSION
	}

	// Token: 0x020002BD RID: 701
	private struct ProgressBarItem
	{
		// Token: 0x0400144D RID: 5197
		public UILabel _differenceLbl;

		// Token: 0x0400144E RID: 5198
		public UILabel _value;

		// Token: 0x0400144F RID: 5199
		public ProgressBar _progressBar;

		// Token: 0x04001450 RID: 5200
		public GameObject _difference_spr;
	}
}
