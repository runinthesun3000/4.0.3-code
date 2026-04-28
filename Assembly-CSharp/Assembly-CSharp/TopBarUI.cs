using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002EE RID: 750
public class TopBarUI : MonoBehaviour
{
	// Token: 0x06001669 RID: 5737 RVA: 0x00099250 File Offset: 0x00097450
	private void Awake()
	{
		this.OrangeSprite = Util.FindComponent<UISprite>(this.OrangeLabelGlow);
		this.OrigColor = this.OrangeSprite.color;
		this.whiteGlowOrigPos = this.WhiteGlow.transform.localPosition;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Currency");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "LabelHard");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(objectExactMatch, "LabelSoft");
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(objectExactMatch, "LabelToken");
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "ProgressData");
		GameObject objectExactMatch6 = Util.GetObjectExactMatch(objectExactMatch5, "LabelLevel");
		if (objectExactMatch6 != null)
		{
			this.labelLevel = objectExactMatch6.GetComponent<UILabel>();
		}
		GameObject objectExactMatch7 = Util.GetObjectExactMatch(objectExactMatch5, "Respect");
		GameObject objectExactMatch8 = Util.GetObjectExactMatch(objectExactMatch5, "LabelXpCurrent");
		if (objectExactMatch8 != null)
		{
			this.labelXpCurrent = objectExactMatch8.GetComponent<UILabel>();
			this.LabelColor = this.labelXpCurrent.color;
		}
		GameObject objectExactMatch9 = Util.GetObjectExactMatch(objectExactMatch5, "XPBar");
		if (objectExactMatch9 != null)
		{
			this._firstBarGameObj = Util.GetObjectExactMatch(objectExactMatch9, "FirstBar");
			this._initialProgressBarLength = this._firstBarGameObj.transform.localScale.x;
			this._progressBar = objectExactMatch9.GetComponent<ProgressBar>();
			this._progressBar.ResetAll();
			this._progressBar.SetSecondBarValue(0f, 0f, 0f, true);
		}
		this._gachaBarGameObj = Util.GetObjectExactMatch(base.gameObject, "GachaBar");
		this._upperBarGameObj = Util.GetObjectExactMatch(base.gameObject, "UpperBar");
		this._lowerbarOnlineFuelGameObj = Util.GetObjectExactMatch(base.gameObject, "LowerBarOnlineFuel");
		this._tokenAmountLbl = Util.GetObjectExactMatch(this._gachaBarGameObj, "Token_Amount_lbl").GetComponent<UILabel>();
		this.backButton = Util.GetObjectExactMatch(base.gameObject, "BackButton");
		this.backButtonBlocker = Util.GetObjectExactMatch(this.backButton, "blocker");
		this.backButtonImg = this.backButton.GetComponentInChildren<UISprite>();
		UIButtonTextureOnClick uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(this.backButton);
		uibuttonTextureOnClick.onButtonClick += this.OnBack;
		GameObject objectExactMatch10 = Util.GetObjectExactMatch(base.gameObject, "AddButton");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(objectExactMatch10);
		uibuttonTextureOnClick.onButtonClick += this.OnGetMore;
		this._saleButton = Util.GetObjectExactMatch(base.gameObject, "Sale_btn");
		this._bonusButton = Util.GetObjectExactMatch(base.gameObject, "Bonus_btn");
		this.EnableBanners();
		if (Tuning.Instance.UseOnlineFuel)
		{
			GameObject objectExactMatch11 = Util.GetObjectExactMatch(base.gameObject, "LowerBar");
			NGUITools.SetActive(objectExactMatch11, false);
			GameObject objectExactMatch12 = Util.GetObjectExactMatch(base.gameObject, "LowerBarOnlineFuel");
			NGUITools.SetActive(objectExactMatch12, true);
			GameObject objectExactMatch13 = Util.GetObjectExactMatch(objectExactMatch12, "NosData");
			this.nosBottles = Util.GetObjectExactMatch(objectExactMatch13, "BottleIndicators");
			GameObject objectExactMatch14 = Util.GetObjectExactMatch(objectExactMatch12, "OnlineFuelData");
			this.onlineFuelBottles = Util.GetObjectExactMatch(objectExactMatch14, "BottleIndicators");
			this._nosIcon = Util.GetObjectExactMatch(objectExactMatch12, "NosIcon").GetComponent<UISprite>();
			this._nosIconOrigAlpha = this._nosIcon.alpha;
			this._onlineFuelIcon = Util.GetObjectExactMatch(objectExactMatch12, "OnlineFuelIcon").GetComponent<UISprite>();
			this._onlineFuelIconOrigAlpha = this._onlineFuelIcon.alpha;
		}
		else
		{
			GameObject objectExactMatch15 = Util.GetObjectExactMatch(base.gameObject, "LowerBarOnlineFuel");
			NGUITools.SetActive(objectExactMatch15, false);
			this.onlineFuelBottles = null;
			GameObject objectExactMatch16 = Util.GetObjectExactMatch(base.gameObject, "LowerBar");
			NGUITools.SetActive(objectExactMatch16, true);
			GameObject objectExactMatch17 = Util.GetObjectExactMatch(objectExactMatch16, "NosData");
			this.nosBottles = Util.GetObjectExactMatch(objectExactMatch17, "BottleIndicators");
			this._nosIcon = Util.GetObjectExactMatch(objectExactMatch16, "NosIcon").GetComponent<UISprite>();
			this._nosIconOrigAlpha = this._nosIcon.alpha;
		}
		if (objectExactMatch2 != null)
		{
			this.labelHardCurrency = objectExactMatch2.GetComponent<UILabel>();
			this._displayObjsLocs.Add(objectExactMatch2.transform.parent.gameObject, 2);
		}
		if (objectExactMatch3 != null)
		{
			this.labelSoftCurrency = objectExactMatch3.GetComponent<UILabel>();
			this._displayObjsLocs.Add(objectExactMatch3.transform.parent.gameObject, 1);
		}
		if (objectExactMatch4 != null)
		{
			this.labelTokenCurrency = objectExactMatch4.GetComponent<UILabel>();
			this._displayObjsLocs.Add(objectExactMatch4.transform.parent.gameObject, 0);
		}
		if (objectExactMatch7 != null)
		{
			this._labelRespect = objectExactMatch7.GetComponentInChildren<UILabel>();
		}
		this._energy = -1;
		this._onlineFuel = -1;
		this._xp = -1;
		this._hard = -1;
		this._soft = -1;
		this._carTokens = -1;
		this._respect = 0;
		this._level = Profile.Instance.Level;
		this.softCurrencyGlow = Util.GetObjectExactMatch(base.gameObject, "SoftCoinIcon_Glow");
		this.hardCurrencyGlow = Util.GetObjectExactMatch(base.gameObject, "HardCoinIcon_Glow");
		this.tokenCurrencyGlow = Util.GetObjectExactMatch(base.gameObject, "TokenIcon_Glow");
		this._respectGlow = Util.GetObjectExactMatch(base.gameObject, "Respecticon_glow");
		this._topGlow = Util.GetObjectExactMatch(base.gameObject, "Glow").GetComponent<UISprite>();
		this._sodaBtn = Util.GetObjectExactMatch(base.gameObject, "Soda_btn");
		this._sodaIcon = Util.GetObjectExactMatch(this._sodaBtn, "Soda_icon");
		UIEventListener uieventListener = UIEventListener.Get(this._sodaIcon);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnSodaClicked));
		this._soda = Hub.Instance.GetManager<SodaManager>();
		TexturePoolManager.Instance.LoadTexture(this._sodaTexture, this, new global::EB.Action<Texture2D>(this.OnSodaTextureLoaded));
	}

	// Token: 0x0600166A RID: 5738 RVA: 0x00099830 File Offset: 0x00097A30
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Lowerbar");
		if (objectExactMatch != null)
		{
			if (Tuning.Instance.EnergyMax < 8)
			{
				objectExactMatch.transform.localPosition = new Vector3(20f, 0f, 0f);
			}
			else if (Tuning.Instance.EnergyMax > 8)
			{
				objectExactMatch.transform.localPosition = new Vector3(-30f, 0f, 0f);
			}
			else
			{
				objectExactMatch.transform.localPosition = Vector3.zero;
			}
		}
		this.Update();
		this.UpdateCarData();
		this.FinishAnimations();
		this.ToggleGachaBar(false);
		Coroutines.Run(this.AnimateCurrencyDisplay());
	}

	// Token: 0x0600166B RID: 5739 RVA: 0x000998F8 File Offset: 0x00097AF8
	private void FinishAnimations()
	{
		foreach (object obj in this.textAnimations)
		{
			AnimateText.TextAnimation textAnimation = (AnimateText.TextAnimation)obj;
			textAnimation.End();
		}
	}

	// Token: 0x0600166C RID: 5740 RVA: 0x00099968 File Offset: 0x00097B68
	private void ShowBackButton(bool show)
	{
		if (this.backButtonBlocker != null)
		{
			NGUITools.SetActive(this.backButtonBlocker, !show);
		}
		if (this.backButtonImg != null)
		{
			this.backButtonImg.alpha = ((!show) ? Tuning.Instance.ButtonDisableAlpha : 1f);
		}
	}

	// Token: 0x0600166D RID: 5741 RVA: 0x000999CC File Offset: 0x00097BCC
	private void Update()
	{
		if (this._sodaBtn != null)
		{
			bool flag = this._soda != null && this._soda.ShouldShowBomb && TutorialManager.Instance.IsTutorialCompleted();
			if (this._sodaBtn.activeSelf != flag)
			{
				this._sodaBtn.SetActive(flag);
			}
		}
		this._showNoCar = Profile.Instance.LastCompletedTutorialId == 6;
		Profile instance = Profile.Instance;
		if (this.labelHardCurrency != null)
		{
			int num = (int)instance.GetCurrency(Profile.CURRENCY_TYPE.HARD);
			if (num != this._hard)
			{
				int hard = this._hard;
				this._hard = num;
				if (hard >= 0 && this._hard - hard > 0)
				{
					base.StartCoroutine(this.AnimateNumberRaise(this.labelHardCurrency, this.hardCurrencyGlow, hard, this._hard));
				}
				else
				{
					this.FinishAnimations();
					this.textAnimations.Add(AnimateText.Do(this.labelHardCurrency, (float)hard, (float)this._hard, null, null, AnimateText.Formatting.Int, this.CalculateNumberAnimationDuration(hard, this._hard), 0f, null, null));
				}
			}
		}
		if (this.labelSoftCurrency != null && this.checkSoftCurrency)
		{
			int num2 = (int)instance.GetCurrency(Profile.CURRENCY_TYPE.SOFT);
			if (num2 != this._soft)
			{
				int soft = this._soft;
				this._soft = num2;
				if (soft >= 0 && this._soft - soft > 0)
				{
					base.StartCoroutine(this.AnimateNumberRaise(this.labelSoftCurrency, this.softCurrencyGlow, soft, this._soft));
				}
				else
				{
					this.FinishAnimations();
					this.textAnimations.Add(AnimateText.Do(this.labelSoftCurrency, (float)soft, (float)this._soft, null, null, AnimateText.Formatting.Int, this.CalculateNumberAnimationDuration(soft, this._soft), 0f, null, null));
				}
			}
		}
		if (this.labelTokenCurrency != null && this.checkCarTokenCurrency)
		{
			int numCarTokens = Setup.Instance.InventoryListener.NumCarTokens;
			if (numCarTokens != this._carTokens)
			{
				int carTokens = this._carTokens;
				this._carTokens = numCarTokens;
				if (carTokens >= 0 && this._carTokens - carTokens > 0)
				{
					base.StartCoroutine(this.AnimateNumberRaise(this.labelTokenCurrency, this.tokenCurrencyGlow, carTokens, this._carTokens));
				}
				else
				{
					this.FinishAnimations();
					this.textAnimations.Add(AnimateText.Do(this.labelTokenCurrency, (float)carTokens, (float)this._carTokens, null, null, AnimateText.Formatting.Int, this.CalculateNumberAnimationDuration(carTokens, this._carTokens), 0f, null, null));
				}
			}
		}
		if (this._labelRespect != null)
		{
			int respectPoints = instance.RespectPoints;
			if (respectPoints != this._respect)
			{
				int respect = this._respect;
				this._respect = respectPoints;
				if (respect >= 0 && this._respect - respect > 0)
				{
					base.StartCoroutine(this.AnimateNumberRaise(this._labelRespect, this._respectGlow, respect, this._respect));
				}
				else
				{
					this.FinishAnimations();
					this.textAnimations.Add(AnimateText.Do(this._labelRespect, (float)respect, (float)this._respect, null, null, AnimateText.Formatting.Int, this.CalculateNumberAnimationDuration(respect, this._respect), 0f, null, null));
				}
			}
		}
		if (this.nosBottles != null)
		{
			int energy = instance.Energy;
			if (energy != this._energy)
			{
				this.UpdateEnergy();
			}
		}
		if (this.onlineFuelBottles != null)
		{
			int onlineFuel = instance.OnlineFuel;
			if (onlineFuel != this._onlineFuel)
			{
				this.UpdateOnlineFuel();
			}
		}
		if (this._xp != instance.XP)
		{
			this.UpdateXp();
			this._xp = instance.XP;
			this._level = instance.Level;
		}
		if (this.HasToScale && this.labelXpCurrent.text == this._xp.ToString() && !ScreenManager.Instance.BlockingOperationUIIsOpen)
		{
			this.OnAnimationFinished();
		}
		if (this.checkCarTokenCurrency && this._carTokens != Setup.Instance.InventoryListener.NumCarTokens)
		{
			this._carTokens = Setup.Instance.InventoryListener.NumCarTokens;
			this._tokenAmountLbl.text = Localizer.FormatNumber((float)this._carTokens, true);
		}
		if (this._firstBarGameObj.transform.localScale.x <= 1f)
		{
			this._firstBarGameObj.transform.localScale = new Vector3(1f, 6f, 1f);
		}
	}

	// Token: 0x0600166E RID: 5742 RVA: 0x00099E8C File Offset: 0x0009808C
	public void ToggleGachaBar(bool enable)
	{
		NGUITools.SetActive(this._lowerbarOnlineFuelGameObj, !enable);
		NGUITools.SetActive(this._upperBarGameObj, !enable);
		NGUITools.SetActive(this._gachaBarGameObj, enable);
		if (enable)
		{
			this._carTokens = Setup.Instance.InventoryListener.NumCarTokens;
			this._tokenAmountLbl.text = string.Format("{0:0}", this._carTokens);
		}
	}

	// Token: 0x0600166F RID: 5743 RVA: 0x00099F00 File Offset: 0x00098100
	public void EnableBanners()
	{
		NGUITools.SetActive(this._saleButton, CheckForSale.SaleOn());
		NGUITools.SetActive(this._bonusButton, !CheckForSale.SaleOn() && Tuning.Instance.TopBarShowBonusFlag);
	}

	// Token: 0x06001670 RID: 5744 RVA: 0x00099F40 File Offset: 0x00098140
	public void DisableBanners()
	{
		NGUITools.SetActive(this._saleButton, false);
		NGUITools.SetActive(this._bonusButton, false);
	}

	// Token: 0x06001671 RID: 5745 RVA: 0x00099F5C File Offset: 0x0009815C
	private int GetMagnitude(int value)
	{
		return (int)Mathf.Pow(10f, (float)Mathf.FloorToInt(Mathf.Log10((float)value)));
	}

	// Token: 0x06001672 RID: 5746 RVA: 0x00099F78 File Offset: 0x00098178
	private int GetGlowIncrement(int diff)
	{
		if (diff < 100)
		{
			return 100;
		}
		float num = Mathf.Log10((float)diff);
		float num2 = (float)Mathf.FloorToInt(num);
		float num3 = Mathf.Log10(5f);
		int num4 = (int)Mathf.Pow(10f, num2);
		int num5 = diff / num4;
		if (num5 > 5)
		{
			num4 *= 2;
		}
		else if (num5 < 2)
		{
			num4 /= 2;
		}
		return num4;
	}

	// Token: 0x06001673 RID: 5747 RVA: 0x00099FDC File Offset: 0x000981DC
	private float CalculateNumberAnimationDuration(int oldValue, int newValue)
	{
		float num = 1.5f;
		int num2 = Mathf.Abs(newValue - oldValue);
		int magnitude = this.GetMagnitude(num2);
		int num3 = ((magnitude >= 100) ? (5 * magnitude) : 100);
		return num * (float)num2 / (float)num3;
	}

	// Token: 0x06001674 RID: 5748 RVA: 0x0009A020 File Offset: 0x00098220
	private int GetNextGlowValue(int prevValue, int glowIncrement)
	{
		return glowIncrement * Mathf.FloorToInt((float)(prevValue + glowIncrement) / (float)glowIncrement);
	}

	// Token: 0x06001675 RID: 5749 RVA: 0x0009A030 File Offset: 0x00098230
	private IEnumerator AnimateNumberRaise(UILabel label, GameObject glow, int oldValue, int newValue)
	{
		glow.SetActive(true);
		int diff = newValue - oldValue;
		int glowIncrement = this.GetGlowIncrement(diff);
		float totalTime = this.CalculateNumberAnimationDuration(oldValue, newValue);
		this.textAnimations.Add(AnimateText.Do(label, (float)oldValue, (float)newValue, null, null, AnimateText.Formatting.Int, totalTime, 0f, null, null));
		int prevGlowValue = oldValue;
		int curGlowValue = Mathf.Min(this.GetNextGlowValue(prevGlowValue, glowIncrement), newValue);
		do
		{
			float waitDuration = totalTime * (float)(curGlowValue - prevGlowValue) / (float)diff;
			yield return new WaitForSeconds(waitDuration);
			this.GlowText(label, curGlowValue.ToString());
			prevGlowValue = curGlowValue;
			curGlowValue = Mathf.Min(this.GetNextGlowValue(prevGlowValue, glowIncrement), newValue);
		}
		while (curGlowValue > prevGlowValue);
		glow.SetActive(false);
		this.GlowIcon(glow);
		yield return null;
		yield break;
	}

	// Token: 0x06001676 RID: 5750 RVA: 0x0009A088 File Offset: 0x00098288
	private void GlowIcon(GameObject glowObj)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate(glowObj) as GameObject;
		gameObject.transform.parent = glowObj.transform.parent;
		gameObject.transform.localScale = glowObj.transform.localScale;
		gameObject.transform.localRotation = glowObj.transform.localRotation;
		gameObject.transform.localPosition = glowObj.transform.localPosition;
		gameObject.SetActive(true);
		TweenAlpha tweenAlpha = gameObject.AddComponent<TweenAlpha>();
		tweenAlpha.from = 1f;
		tweenAlpha.to = 0f;
		tweenAlpha.duration = 0.5f;
		tweenAlpha.style = UITweener.Style.Once;
		tweenAlpha.enabled = true;
		tweenAlpha.onFinished = delegate(UITweener tween)
		{
			global::UnityEngine.Object.Destroy(tween.gameObject);
		};
		TweenScale tweenScale = gameObject.AddComponent<TweenScale>();
		tweenScale.from = gameObject.transform.localScale;
		tweenScale.to = gameObject.transform.localScale * 2.5f;
		tweenScale.duration = 0.5f;
		tweenScale.style = UITweener.Style.Once;
		tweenScale.enabled = true;
	}

	// Token: 0x06001677 RID: 5751 RVA: 0x0009A1A8 File Offset: 0x000983A8
	public void OnRecipeChange(CarDB.Recipe recipe)
	{
		if (recipe != null)
		{
			this.UpdateCarData(recipe);
		}
		else
		{
			this.UpdateCarData();
		}
	}

	// Token: 0x06001678 RID: 5752 RVA: 0x0009A1C4 File Offset: 0x000983C4
	public void ToggleEnableBackButton(bool enable)
	{
		global::EB.Debug.Log("BACK BUTTON ENABLED: " + enable, new object[0]);
		this._backBtnEnabled = enable;
		this.ShowBackButton(enable);
	}

	// Token: 0x170002C3 RID: 707
	// (get) Token: 0x06001679 RID: 5753 RVA: 0x0009A1F0 File Offset: 0x000983F0
	public bool BackButtonEnabled
	{
		get
		{
			return this._backBtnEnabled;
		}
	}

	// Token: 0x0600167A RID: 5754 RVA: 0x0009A1F8 File Offset: 0x000983F8
	public void ToggleTopBar(bool enable)
	{
		NGUITools.SetActive(base.gameObject, enable);
	}

	// Token: 0x0600167B RID: 5755 RVA: 0x0009A208 File Offset: 0x00098408
	private void UpdateCarData()
	{
		this.UpdateCarData(Profile.Instance.Recipe);
	}

	// Token: 0x0600167C RID: 5756 RVA: 0x0009A21C File Offset: 0x0009841C
	private void UpdateCarData(CarDB.Recipe recipe)
	{
		GameObject gameObject = ((!Tuning.Instance.UseOnlineFuel) ? Util.GetObjectExactMatch(base.gameObject, "LowerBar") : Util.GetObjectExactMatch(base.gameObject, "LowerBarOnlineFuel"));
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelCarName");
		if (objectExactMatch != null)
		{
			UILabel component = objectExactMatch.GetComponent<UILabel>();
			if (component != null)
			{
				if (!this._showNoCar)
				{
					CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(recipe.hash);
					component.text = carMetaData.friendlyName;
				}
				else
				{
					component.text = "ID_UI_TOPBAR_NO_CAR";
				}
			}
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(gameObject, "LabelClass");
		if (objectExactMatch2 != null)
		{
			UILabel component2 = objectExactMatch2.GetComponent<UILabel>();
			if (component2 != null)
			{
				if (!this._showNoCar)
				{
					component2.text = ((int)(recipe.CarClass + 1)).ToString();
				}
				else
				{
					component2.text = "ID_UI_TOPBAR_DEFAULT_RECIPE";
				}
			}
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(gameObject, "LabelPerf");
		if (objectExactMatch3 != null)
		{
			UILabel component3 = objectExactMatch3.GetComponent<UILabel>();
			if (!this._showNoCar)
			{
				component3.text = CarStatsDisplayHelper.Instance.GetPIFromRecipe(recipe).ToString();
			}
			else
			{
				component3.text = "ID_UI_TOPBAR_DEFAULT_RECIPE";
			}
		}
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(gameObject, "Class_Icon");
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(gameObject, "PI_Icon");
		Color color = (this._showNoCar ? Tuning.Instance.DefaultCarColor : Tuning.Instance.TierColors[(int)recipe.CarClass]);
		UIUtils.SetWidgetColor(objectExactMatch4, color);
		UIUtils.SetWidgetColor(objectExactMatch5, color);
		this._topGlow.color = new Color(color.r, color.g, color.b, this._topGlow.color.a);
	}

	// Token: 0x0600167D RID: 5757 RVA: 0x0009A41C File Offset: 0x0009861C
	private void UpdateEnergy()
	{
		bool flag = this._energy == -1;
		this._energy = Profile.Instance.Energy;
		for (int i = 0; i < this.maxNosBottles; i++)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(this.nosBottles, "NosItem" + i);
			if (objectExactMatch != null)
			{
				NGUITools.SetActive(objectExactMatch, true);
				UISprite component = objectExactMatch.GetComponent<UISprite>();
				if (component != null)
				{
					if (i < this._energy)
					{
						component.spriteName = "TopBar_Nos_Bar_Fill";
					}
					else if (i < Profile.Instance.EnergyMax)
					{
						if (!flag && component.spriteName.Equals("TopBar_Nos_Bar_Fill"))
						{
							base.StartCoroutine(this.AnimateEnergyDrain(component, this._nosIcon, this._nosIconOrigAlpha));
						}
						component.spriteName = "TopBar_Nos_Bar_Back";
					}
					else
					{
						NGUITools.SetActive(objectExactMatch, false);
					}
					component.MakePixelPerfect();
				}
			}
		}
	}

	// Token: 0x0600167E RID: 5758 RVA: 0x0009A51C File Offset: 0x0009871C
	private void UpdateOnlineFuel()
	{
		bool flag = this._onlineFuel == -1;
		this._onlineFuel = Profile.Instance.OnlineFuel;
		for (int i = 0; i < this.maxNosBottles; i++)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(this.onlineFuelBottles, "NosItem" + i);
			if (objectExactMatch != null)
			{
				NGUITools.SetActive(objectExactMatch, true);
				UISprite component = objectExactMatch.GetComponent<UISprite>();
				if (component != null)
				{
					if (i < this._onlineFuel)
					{
						component.spriteName = "TopBar_Nos_Bar_Fill";
					}
					else if (i < Profile.Instance.OnlineFuelMax)
					{
						if (!flag && component.spriteName.Equals("TopBar_Nos_Bar_Fill"))
						{
							base.StartCoroutine(this.AnimateEnergyDrain(component, this._onlineFuelIcon, this._onlineFuelIconOrigAlpha));
						}
						component.spriteName = "TopBar_Nos_Bar_Back";
					}
					else
					{
						NGUITools.SetActive(objectExactMatch, false);
					}
					component.MakePixelPerfect();
				}
			}
		}
	}

	// Token: 0x0600167F RID: 5759 RVA: 0x0009A61C File Offset: 0x0009881C
	private IEnumerator AnimateEnergyDrain(UISprite originalSprite, UISprite iconSprite, float iconOrigAlpha)
	{
		GameObject spriteContainer = new GameObject("NosAnim");
		spriteContainer.layer = originalSprite.gameObject.layer;
		spriteContainer.transform.parent = originalSprite.transform.parent;
		spriteContainer.transform.localPosition = originalSprite.transform.localPosition + new Vector3(0f, 0f, -2f);
		spriteContainer.transform.localRotation = Quaternion.identity;
		spriteContainer.transform.localScale = Vector3.one;
		GameObject sprite = global::UnityEngine.Object.Instantiate(originalSprite.gameObject) as GameObject;
		sprite.name = "NosAnimSprite";
		sprite.transform.parent = spriteContainer.transform;
		sprite.transform.localPosition = Vector3.zero;
		sprite.transform.localRotation = originalSprite.transform.localRotation;
		sprite.transform.localScale = originalSprite.transform.localScale;
		UIPanel panel = spriteContainer.AddComponent<UIPanel>();
		panel.clipping = UIDrawCall.Clipping.HardClip;
		panel.clipRange = new Vector4(-sprite.transform.localScale.x / 2f, -1f, sprite.transform.localScale.x * 2f, sprite.transform.localScale.y);
		originalSprite.spriteName = "TopBar_Nos_Bar_Back";
		yield return new WaitForFixedUpdate();
		float timer = 0f;
		float fullXClip = panel.clipRange.z;
		float newXClip = fullXClip;
		float maxDuration = Mathf.Max(this.EnergyBottleAnimDuration, this.EnergyIconAnimDuration);
		while (timer <= maxDuration)
		{
			timer += global::UnityEngine.Time.deltaTime;
			if (timer <= this.EnergyBottleAnimDuration)
			{
				newXClip = Mathf.Max(1f, fullXClip - timer / this.EnergyBottleAnimDuration * fullXClip);
				panel.clipRange = new Vector4(panel.clipRange.x, panel.clipRange.y, newXClip, panel.clipRange.w);
			}
			if (timer <= this.EnergyIconAnimDuration)
			{
				iconSprite.alpha = Mathf.Abs(0.5f * iconOrigAlpha - timer / this.EnergyIconAnimDuration) * 2f;
			}
			yield return new WaitForFixedUpdate();
		}
		global::UnityEngine.Object.Destroy(spriteContainer);
		iconSprite.alpha = iconOrigAlpha;
		yield break;
	}

	// Token: 0x06001680 RID: 5760 RVA: 0x0009A664 File Offset: 0x00098864
	private void UpdateXp()
	{
		int num = this._level;
		int xp = Profile.Instance.XP;
		Tuning.LevelInfo levelInfo = Tuning.Instance.GetLevelInfo(num);
		if (this.labelLevel != null)
		{
			this.labelLevel.text = levelInfo.Name;
		}
		int num2 = num + 1;
		int num3 = Tuning.Instance.GetLevelInfo(num2).XP;
		if (this.labelXpCurrent != null)
		{
			this.textAnimations.Add(AnimateText.Do(this.labelXpCurrent, (float)this._xp, (float)xp, null, null, AnimateText.Formatting.Int, Tuning.Instance.TopBarTextAnimDuration, 0f, null, null));
			this.HasToScale = true;
		}
		if (this._progressBar != null)
		{
			int num4 = levelInfo.XP;
			int num5 = xp - num4;
			float num6 = 0f;
			float num7 = Tuning.Instance.TopBarTextAnimDuration;
			bool flag = false;
			do
			{
				if (xp >= num3 || xp == num3)
				{
					global::EB.Debug.LogWarning("new xp > next level!", new object[0]);
					int num8 = num3 - this._xp;
					float num9 = (float)num8 / (float)(xp - this._xp) * Tuning.Instance.TopBarTextAnimDuration;
					num7 = Mathf.Max(0f, num7 - num9);
					global::EB.Debug.LogWarning("time1 =  " + num9, new object[0]);
					if (!flag)
					{
						this._progressBar.SetFirstBarValue(this._initialProgressBarLength, num9, 0f, true);
					}
					num6 = num9;
					num = num2;
					num4 = num3;
					num5 = xp - num4;
					num2 = num + 1;
					num3 = Tuning.Instance.GetLevelInfo(num2).XP;
					flag = true;
				}
			}
			while (xp >= num3 && num3 != num4);
			if (num3 != num4)
			{
				if ((float)num5 != 0f)
				{
					NGUITools.SetActive(this._progressBar.gameObject, true);
				}
				float num10 = (float)num5 / (float)(num3 - num4);
				base.StartCoroutine(this.AnimateXpBarNextLevel(flag, num6, num10, num7));
			}
			else
			{
				float num10 = 0f;
				base.StartCoroutine(this.AnimateXpBarNextLevel(flag, num6, num10, num7));
			}
		}
	}

	// Token: 0x06001681 RID: 5761 RVA: 0x0009A88C File Offset: 0x00098A8C
	public void OnAnimationFinished()
	{
		this.GlowText(this.labelXpCurrent, null);
		this.HasToScale = false;
	}

	// Token: 0x06001682 RID: 5762 RVA: 0x0009A8A4 File Offset: 0x00098AA4
	private void GlowText(UILabel label, string labelText = null)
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
		TweenScale tweenScale = gameObject2.AddComponent<TweenScale>();
		tweenScale.from = gameObject2.transform.localScale * this.textGlowScaleStart;
		tweenScale.to = gameObject2.transform.localScale * this.textGlowScaleEnd;
		tweenScale.duration = this.textGlowDurationSecs;
		tweenScale.enabled = true;
		TweenAlpha tweenAlpha = gameObject2.AddComponent<TweenAlpha>();
		tweenAlpha.from = this.textGlowAlphaStart;
		tweenAlpha.to = this.textGlowAlphaEnd;
		tweenAlpha.duration = this.textGlowDurationSecs;
		tweenAlpha.enabled = true;
		tweenAlpha.onFinished = delegate(UITweener tween)
		{
			global::UnityEngine.Object.Destroy(tween.gameObject);
		};
	}

	// Token: 0x06001683 RID: 5763 RVA: 0x0009AA34 File Offset: 0x00098C34
	private IEnumerator AnimateXpBarNextLevel(bool reset, float delay, float fillAmt, float duration)
	{
		yield return new WaitForEndOfFrame();
		GameObject BlockingOperations = Util.GetObjectExactMatch(base.transform.root.gameObject, "BlockingOperationUI");
		while (BlockingOperations != null)
		{
			BlockingOperations = Util.GetObjectExactMatch(base.transform.root.gameObject, "BlockingOperationUI");
			yield return null;
		}
		if (ScreenManager.Instance.GetActiveScreen() != null && !ScreenManager.Instance.GetActiveScreen().ToString().StartsWith("GarageUI"))
		{
			this.GlowText(this.labelXpCurrent, null);
			this.WhiteGlow.transform.localPosition = this.whiteGlowOrigPos;
			this.OrangeGlow.SetActive(true);
			this.OrangeLabelGlow.SetActive(true);
			base.StartCoroutine(this.AnimateOrangeGLow());
			this.labelXpCurrent.color = new Color(1f, 1f, 1f, 1f);
			Vector3 GlowLocalScale = new Vector3(this._initialProgressBarLength * fillAmt + (base.transform.localPosition.x - this._XPbar.transform.localPosition.x), this.OrangeGlow.transform.localScale.y, this.OrangeGlow.transform.localScale.z);
			AnimateScale.Do(this.OrangeGlow, EZAnimation.ANIM_MODE.FromTo, GlowLocalScale, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		}
		yield return new WaitForSeconds(delay);
		if (reset)
		{
			this._progressBar.ResetFirstBar();
		}
		this._progressBar.SetFirstBarValue(this._initialProgressBarLength * fillAmt, duration, 0f, true);
		Tuning.LevelInfo currentLevelInfo = Tuning.Instance.GetLevelInfo(this._level);
		if (this.labelLevel != null)
		{
			this.labelLevel.text = currentLevelInfo.Name;
		}
		if (ScreenManager.Instance.GetActiveScreen() != null && !ScreenManager.Instance.GetActiveScreen().ToString().StartsWith("GarageUI"))
		{
			int nextLevel = this._level + 1;
			int nextLevelXp = Tuning.Instance.GetLevelInfo(nextLevel).XP;
			string xpString = "/" + nextLevelXp.ToString();
			yield return new WaitForSeconds(1f);
			base.StartCoroutine(this.AnimateTextColor());
			yield return new WaitForSeconds(1f);
			this.OrangeGlow.SetActive(false);
			this.OrangeLabelGlow.SetActive(false);
			this.OrangeSprite.color = this.OrigColor;
			Util.FindComponent<UISprite>(this.OrangeGlow).color = this.OrigColor;
			if (this.whiteGlowOrigPos.x + this._XPbar.transform.localScale.x - 40f > this.whiteGlowOrigPos.x)
			{
				this.WhiteGlow.SetActive(true);
				base.StartCoroutine(this.AnimateWhiteGlow());
			}
			else
			{
				this.WhiteGlow.SetActive(false);
				this.OrangeLabelGlow.SetActive(false);
			}
		}
		if (fillAmt == 0f)
		{
			NGUITools.SetActive(this._progressBar.gameObject, false);
		}
		yield break;
	}

	// Token: 0x06001684 RID: 5764 RVA: 0x0009AA8C File Offset: 0x00098C8C
	private IEnumerator AnimateWhiteGlow()
	{
		AnimatePosition.Do(this.WhiteGlow, EZAnimation.ANIM_MODE.FromTo, new Vector3(this.WhiteGlow.transform.localPosition.x + this._XPbar.transform.localScale.x - 40f, this.WhiteGlow.transform.localPosition.y, this.WhiteGlow.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.2f, 0f, null, null);
		TweenColor tween = Util.FindComponent<TweenColor>(this.WhiteGlow);
		UISprite sprite = Util.FindComponent<UISprite>(this.WhiteGlow);
		tween.enabled = true;
		yield return new WaitForSeconds(0.2f);
		this.WhiteGlow.SetActive(false);
		sprite.color = new Color(1f, 1f, 1f, 1f);
		yield break;
	}

	// Token: 0x06001685 RID: 5765 RVA: 0x0009AAA8 File Offset: 0x00098CA8
	private IEnumerator AnimateOrangeGLow()
	{
		TweenColor OrangeGlowTween = Util.FindComponent<TweenColor>(this.OrangeGlow);
		OrangeGlowTween.enabled = true;
		OrangeGlowTween.Play(true);
		TweenColor OrangeGlowLabelTween = Util.FindComponent<TweenColor>(this.OrangeLabelGlow);
		OrangeGlowLabelTween.enabled = true;
		OrangeGlowLabelTween.Play(true);
		yield return new WaitForSeconds(1f);
		OrangeGlowTween.Play(false);
		OrangeGlowLabelTween.Play(false);
		yield return new WaitForSeconds(1f);
		OrangeGlowTween.enabled = false;
		OrangeGlowLabelTween.enabled = false;
		yield break;
	}

	// Token: 0x06001686 RID: 5766 RVA: 0x0009AAC4 File Offset: 0x00098CC4
	private IEnumerator AnimateTextColor()
	{
		TweenColor LabelColorTween = this.labelXpCurrent.gameObject.AddComponent<TweenColor>();
		LabelColorTween.from = new Color(1f, 1f, 1f, 1f);
		LabelColorTween.to = this.LabelColor;
		LabelColorTween.duration = 0.7f;
		LabelColorTween.Play(true);
		yield return new WaitForSeconds(LabelColorTween.duration);
		global::UnityEngine.Object.Destroy(LabelColorTween);
		yield break;
	}

	// Token: 0x06001687 RID: 5767 RVA: 0x0009AAE0 File Offset: 0x00098CE0
	private IEnumerator AnimateCurrencyDisplay()
	{
		List<GameObject> keys = new List<GameObject>(this._displayObjsLocs.Keys);
		for (;;)
		{
			foreach (GameObject obj in keys)
			{
				if (!(obj == null))
				{
					LerpAnimation anim = obj.GetComponent<LerpAnimation>();
					if (anim == null)
					{
						obj.AddComponent<LerpAnimation>();
					}
					if (ScreenManager.Instance.GetScreen("PerformanceUpgradeUI") != null || ScreenManager.Instance.GetScreen("VisualUpgradeUI") != null)
					{
						if (obj.name == "Soft" && this._displayObjsLocs[obj] == 1)
						{
							continue;
						}
						if (obj.name == "Token" && this._displayObjsLocs[obj] == 3)
						{
							continue;
						}
						if (obj.name == "Hard" && this._displayObjsLocs[obj] == 2)
						{
							continue;
						}
					}
					if (ScreenManager.Instance.GetScreen("MyCarsUI") != null || ScreenManager.Instance.GetScreen("CarDetailsUI") != null || ScreenManager.Instance.GetScreen("GachaUI") != null)
					{
						if (obj.name == "Soft" && this._displayObjsLocs[obj] == 3)
						{
							continue;
						}
						if (obj.name == "Token" && this._displayObjsLocs[obj] == 2)
						{
							continue;
						}
						if (obj.name == "Hard" && this._displayObjsLocs[obj] == 1)
						{
							continue;
						}
					}
					if (ScreenManager.Instance.GetScreen("ResultsUI") != null)
					{
						if (obj.name == "Soft" && this._displayObjsLocs[obj] == 1)
						{
							continue;
						}
						if (obj.name == "Token" && this._displayObjsLocs[obj] != 3)
						{
							this._displayObjsLocs[obj] = 3;
							obj.transform.localPosition = new Vector3(anim.transform.localPosition.x, (float)this._Ypositions[this._displayObjsLocs[obj]], anim.transform.localPosition.z);
							continue;
						}
						if (obj.name == "Token" && this._displayObjsLocs[obj] == 3)
						{
							continue;
						}
						if (obj.name == "Hard" && this._displayObjsLocs[obj] == 2)
						{
							continue;
						}
					}
					this._displayObjsLocs[obj] = ((this._displayObjsLocs[obj] <= 2) ? this._displayObjsLocs[obj] : 0);
					anim.transform.localPosition = new Vector3(anim.transform.localPosition.x, (float)this._Ypositions[this._displayObjsLocs[obj]], anim.transform.localPosition.z);
					anim.startPoint = anim.transform.localPosition;
					anim.endPoint = new Vector3(anim.transform.localPosition.x, (float)this._Ypositions[this._displayObjsLocs[obj] + 1], anim.transform.localPosition.z);
					anim.animationDuration = 1f;
					anim.BeginAnimation();
					Dictionary<GameObject, int> displayObjsLocs;
					Dictionary<GameObject, int> dictionary = (displayObjsLocs = this._displayObjsLocs);
					GameObject gameObject2;
					GameObject gameObject = (gameObject2 = obj);
					int num = displayObjsLocs[gameObject2];
					dictionary[gameObject] = num + 1;
				}
			}
			yield return new WaitForSeconds(2.5f);
		}
		yield break;
	}

	// Token: 0x06001688 RID: 5768 RVA: 0x0009AAFC File Offset: 0x00098CFC
	private void OnBack(GameObject caller)
	{
		if (!this._backBtnEnabled)
		{
			return;
		}
		GameObject activeScreen = ScreenManager.Instance.GetActiveScreen();
		if (activeScreen != null)
		{
			activeScreen.SendMessage("OnBackClicked", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06001689 RID: 5769 RVA: 0x0009AB38 File Offset: 0x00098D38
	private void OnGetMore(GameObject caller)
	{
		ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
	}

	// Token: 0x0600168A RID: 5770 RVA: 0x0009AB4C File Offset: 0x00098D4C
	private void OnSodaClicked(GameObject caller)
	{
		if (this._soda != null)
		{
			this._soda.ShowUI();
		}
	}

	// Token: 0x0600168B RID: 5771 RVA: 0x0009AB64 File Offset: 0x00098D64
	private void OnSodaTextureLoaded(Texture2D texture)
	{
		if (texture != null && this._sodaIcon != null)
		{
			UITexture component = this._sodaIcon.GetComponent<UITexture>();
			if (component != null)
			{
				component.mainTexture = texture;
				component.MakePixelPerfect();
			}
		}
	}

	// Token: 0x0600168C RID: 5772 RVA: 0x0009ABB4 File Offset: 0x00098DB4
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._sodaTexture);
	}

	// Token: 0x0600168D RID: 5773 RVA: 0x0009ABC8 File Offset: 0x00098DC8
	private void OnDisconnect()
	{
		ScreenManager.Instance.RmvPersistentScreen("TopBarUI");
	}

	// Token: 0x0600168E RID: 5774 RVA: 0x0009ABDC File Offset: 0x00098DDC
	private void OnCloseLevelUpUI()
	{
		this.UpdateXp();
	}

	// Token: 0x040016B7 RID: 5815
	[NonSerialized]
	public bool checkSoftCurrency = true;

	// Token: 0x040016B8 RID: 5816
	[NonSerialized]
	public bool checkCarTokenCurrency = true;

	// Token: 0x040016B9 RID: 5817
	private int _soft;

	// Token: 0x040016BA RID: 5818
	private int _carTokens;

	// Token: 0x040016BB RID: 5819
	private int _hard;

	// Token: 0x040016BC RID: 5820
	private int _energy;

	// Token: 0x040016BD RID: 5821
	private int _onlineFuel;

	// Token: 0x040016BE RID: 5822
	private int _xp;

	// Token: 0x040016BF RID: 5823
	private int _level;

	// Token: 0x040016C0 RID: 5824
	private int _respect;

	// Token: 0x040016C1 RID: 5825
	private UILabel labelHardCurrency;

	// Token: 0x040016C2 RID: 5826
	private UILabel labelSoftCurrency;

	// Token: 0x040016C3 RID: 5827
	private UILabel labelTokenCurrency;

	// Token: 0x040016C4 RID: 5828
	private UILabel _labelRespect;

	// Token: 0x040016C5 RID: 5829
	private UILabel labelLevel;

	// Token: 0x040016C6 RID: 5830
	private UILabel labelXpCurrent;

	// Token: 0x040016C7 RID: 5831
	private UIFilledSprite levelBar;

	// Token: 0x040016C8 RID: 5832
	private UILabel carClass;

	// Token: 0x040016C9 RID: 5833
	private UILabel performanceIndex;

	// Token: 0x040016CA RID: 5834
	private GameObject softCurrencyGlow;

	// Token: 0x040016CB RID: 5835
	private GameObject hardCurrencyGlow;

	// Token: 0x040016CC RID: 5836
	private GameObject tokenCurrencyGlow;

	// Token: 0x040016CD RID: 5837
	private GameObject _respectGlow;

	// Token: 0x040016CE RID: 5838
	private ProgressBar _progressBar;

	// Token: 0x040016CF RID: 5839
	private float _initialProgressBarLength;

	// Token: 0x040016D0 RID: 5840
	private GameObject nosBottles;

	// Token: 0x040016D1 RID: 5841
	private GameObject onlineFuelBottles;

	// Token: 0x040016D2 RID: 5842
	public int maxNosBottles = 10;

	// Token: 0x040016D3 RID: 5843
	private GameObject backButtonBlocker;

	// Token: 0x040016D4 RID: 5844
	private UISprite backButtonImg;

	// Token: 0x040016D5 RID: 5845
	private GameObject backButton;

	// Token: 0x040016D6 RID: 5846
	private bool HasToScale;

	// Token: 0x040016D7 RID: 5847
	private UISprite _topGlow;

	// Token: 0x040016D8 RID: 5848
	private UISprite _nosIcon;

	// Token: 0x040016D9 RID: 5849
	private float _nosIconOrigAlpha;

	// Token: 0x040016DA RID: 5850
	private UISprite _onlineFuelIcon;

	// Token: 0x040016DB RID: 5851
	private float _onlineFuelIconOrigAlpha;

	// Token: 0x040016DC RID: 5852
	private bool _backBtnEnabled = true;

	// Token: 0x040016DD RID: 5853
	public GameObject WhiteGlow;

	// Token: 0x040016DE RID: 5854
	public GameObject OrangeGlow;

	// Token: 0x040016DF RID: 5855
	public GameObject OrangeLabelGlow;

	// Token: 0x040016E0 RID: 5856
	private UISprite OrangeSprite;

	// Token: 0x040016E1 RID: 5857
	public GameObject _XPbar;

	// Token: 0x040016E2 RID: 5858
	private ArrayList textAnimations = new ArrayList();

	// Token: 0x040016E3 RID: 5859
	private Color OrigColor;

	// Token: 0x040016E4 RID: 5860
	private Vector3 whiteGlowOrigPos;

	// Token: 0x040016E5 RID: 5861
	private GameObject _gachaBarGameObj;

	// Token: 0x040016E6 RID: 5862
	private GameObject _upperBarGameObj;

	// Token: 0x040016E7 RID: 5863
	private GameObject _lowerbarOnlineFuelGameObj;

	// Token: 0x040016E8 RID: 5864
	private GameObject _firstBarGameObj;

	// Token: 0x040016E9 RID: 5865
	private UILabel _tokenAmountLbl;

	// Token: 0x040016EA RID: 5866
	private GameObject _saleButton;

	// Token: 0x040016EB RID: 5867
	private GameObject _bonusButton;

	// Token: 0x040016EC RID: 5868
	private bool _showNoCar;

	// Token: 0x040016ED RID: 5869
	public float textGlowDurationSecs = 0.3f;

	// Token: 0x040016EE RID: 5870
	public float textGlowScaleStart = 1f;

	// Token: 0x040016EF RID: 5871
	public float textGlowScaleEnd = 2f;

	// Token: 0x040016F0 RID: 5872
	public float textGlowAlphaStart = 1f;

	// Token: 0x040016F1 RID: 5873
	public float textGlowAlphaEnd;

	// Token: 0x040016F2 RID: 5874
	private Color LabelColor;

	// Token: 0x040016F3 RID: 5875
	private bool AnimateAgain;

	// Token: 0x040016F4 RID: 5876
	public float EnergyBottleAnimDuration = 0.5f;

	// Token: 0x040016F5 RID: 5877
	public float EnergyIconAnimDuration = 1f;

	// Token: 0x040016F6 RID: 5878
	private int[] _Ypositions = new int[] { -51, -18, 15, 48 };

	// Token: 0x040016F7 RID: 5879
	private Dictionary<GameObject, int> _displayObjsLocs = new Dictionary<GameObject, int>();

	// Token: 0x040016F8 RID: 5880
	private SodaManager _soda;

	// Token: 0x040016F9 RID: 5881
	private GameObject _sodaBtn;

	// Token: 0x040016FA RID: 5882
	private GameObject _sodaIcon;

	// Token: 0x040016FB RID: 5883
	private string _sodaTexture = "ui_misc/kabam_rewards_icon";
}
