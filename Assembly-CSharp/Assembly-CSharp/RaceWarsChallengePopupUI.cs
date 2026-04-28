using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002C4 RID: 708
public class RaceWarsChallengePopupUI : MonoBehaviour
{
	// Token: 0x060014A4 RID: 5284 RVA: 0x00086A20 File Offset: 0x00084C20
	private void Awake()
	{
		this._useOneFuelBtn = Util.GetObjectExactMatch(base.gameObject, "Button_UseOneFuel");
		this._footerButtons[0] = this._useOneFuelBtn;
		this._doubleNOSBtn = Util.GetObjectExactMatch(base.gameObject, "Button_DoubleNOS");
		this._footerButtons[1] = this._doubleNOSBtn;
		this._superNOSBtn = Util.GetObjectExactMatch(base.gameObject, "Button_SuperNOS");
		this._footerButtons[2] = this._superNOSBtn;
		this._footerHolder = Util.GetObjectExactMatch(base.gameObject, "ButtonsFooter");
		this._raceButton = Util.GetObjectExactMatch(base.gameObject, "Button_Race");
		this._globalHolder = Util.GetObjectExactMatch(base.gameObject, "Layer1");
		this._globalHolder.transform.localScale = new Vector3(0.05f, 0.05f, 1f);
		this._myCarsHolder = Util.GetObjectExactMatch(base.gameObject, "CarSelectSlider");
		this._opponentsHolder = Util.GetObjectExactMatch(base.gameObject, "OpponentsSlider");
		this._bonusStampHolder = Util.GetObjectExactMatch(this._opponentsHolder, "BonusStamp");
		NGUITools.SetActive(this._bonusStampHolder, false);
		this._opponentsHolder.transform.localPosition = this._opponentsHolder.transform.localPosition + new Vector3(4000f, 0f, 0f);
		this._myCarsHolder.transform.localPosition = this._myCarsHolder.transform.localPosition - new Vector3(4000f, 0f, 0f);
		this._useOneFuelBtn.transform.localPosition = this._useOneFuelBtn.transform.localPosition + new Vector3(4000f, 0f, 0f);
		this._doubleNOSBtn.transform.localPosition = this._doubleNOSBtn.transform.localPosition + new Vector3(4000f, 0f, 0f);
		this._superNOSBtn.transform.localPosition = this._superNOSBtn.transform.localPosition + new Vector3(4000f, 0f, 0f);
		this._raceButton.transform.localPosition = this._raceButton.transform.localPosition + new Vector3(4000f, 0f, 0f);
		this._challengeInfo = RaceWarsManager.Instance.RWChallengeInfo;
		this._playerInfo = RaceWarsManager.Instance.PlayerInfo;
		this._challengeInfo.challengeActive = true;
		if (this._challengeInfo != null && this._challengeInfo.challengeDisplayedTime == 0)
		{
			this._challengeInfo.SetChallengeDisplayedTimeNow();
		}
		UICameraController.Instance.ToggleEnableInput(false);
		this._opponentNameLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "LabelOpponentName"));
		UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._useOneFuelBtn, "PvP_Label"));
		uilabel.text = Localizer.Format("ID_UI_RACEWARS_CHALLENGE_USE_PVP_FUEL", new object[] { 1 });
		UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._doubleNOSBtn, "DoubleNOS_Cost_Label"));
		uilabel2.text = Localizer.Format("ID_UI_RACEWARS_CHALLENGE_USE_PVP_FUEL", new object[] { Tuning.Instance.RaceWarsDoubleNosFuelCost });
		UILabel uilabel3 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "CurrentStreak_number_Label"));
		uilabel3.text = RaceWarsManager.Instance.PlayerInfo.currentStreak.ToString();
		this._elegibleCars = CarManager.Instance.OwnedCarsInClass(this._challengeInfo.carClass);
		this._elegibleCars.Sort(new Comparison<CarManager.CarRecord>(RaceWarsChallengePopupUI.SortByPI));
		CarManager.CarRecord car = CarManager.Instance.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
		if (car != null && this._elegibleCars.Contains(car))
		{
			this._elegibleCars.Remove(car);
			this._elegibleCars.Insert(0, car);
		}
		this._opponentCars = RaceWarsManager.Instance.RWChallengeInfo.currOpponents;
		this.InitializeSelectCarScrollList(this._scrollListItemOwnedCars, this._scrollListItemOpponents);
		this.PopulateCarPanels();
	}

	// Token: 0x060014A5 RID: 5285 RVA: 0x00086E74 File Offset: 0x00085074
	private void Start()
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnRaceWarsChallengePopupUIStart", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x060014A6 RID: 5286 RVA: 0x00086E90 File Offset: 0x00085090
	private IEnumerator DoOpenAnimations()
	{
		this._selectCarPanel.contents.transform.localPosition = this._selectCarPanel.contents.transform.localPosition + new Vector3(4000f, 0f, 0f);
		this._selectOpponentPanel.contents.transform.localPosition = this._selectOpponentPanel.contents.transform.localPosition + new Vector3(4000f, 0f, 0f);
		this.SetHoldersActiveStatus(false);
		yield return new WaitForEndOfFrame();
		this._allowInput = false;
		LerpScaleAnimation scaleAnim = Util.FindComponent<LerpScaleAnimation>(this._globalHolder);
		if (scaleAnim != null)
		{
			scaleAnim.BeginAnimation();
		}
		yield return new WaitForSeconds(scaleAnim.animationDuration * 0.25f);
		this.SetHoldersActiveStatus(true);
		this.ToggleFooterButtons(this._useOneFuelBtn);
		base.StartCoroutine(this.SlideInOutAnimation(this._myCarsHolder, this._animationDuration * 0.75f, this._myCarsHolder.transform.localPosition, this._myCarsHolder.transform.localPosition + new Vector3(4000f, 0f, 0f), -15f));
		base.StartCoroutine(this.SlideInOutAnimation(this._opponentsHolder, this._animationDuration * 0.75f, this._opponentsHolder.transform.localPosition, this._opponentsHolder.transform.localPosition - new Vector3(4000f, 0f, 0f), 15f));
		base.StartCoroutine(this.SlideInOutAnimation(this._selectCarPanel.contents.gameObject, this._animationDuration * 0.75f, this._myCarsHolder.transform.localPosition, this._myCarsHolder.transform.localPosition + new Vector3(4000f, 0f, 0f), -15f));
		base.StartCoroutine(this.SlideInOutAnimation(this._selectOpponentPanel.contents.gameObject, this._animationDuration * 0.75f, this._opponentsHolder.transform.localPosition, this._opponentsHolder.transform.localPosition - new Vector3(4000f, 0f, 0f), 15f));
		base.StartCoroutine(this.AlphaAnimation(this._anchorMyCars.gameObject, this._animationDuration, 0f, 1f));
		base.StartCoroutine(this.AlphaAnimation(this._anchorOpponent.gameObject, this._animationDuration, 0f, 1f));
		yield return new WaitForSeconds(this._animationDuration * 0.5f);
		base.StartCoroutine(this.AlphaAnimation(Util.GetObjectExactMatch(this._footerHolder, "frame"), this._animationDuration * 0.75f, 0f, 1f));
		yield return new WaitForSeconds(0.25f);
		StampAnimation stampVS = Util.FindComponent<StampAnimation>(Util.GetObjectExactMatch(base.gameObject, "VS_Label"));
		base.StartCoroutine(this.AlphaAnimation(stampVS.gameObject, this._animationDuration * 0.6f, 0f, 1f));
		stampVS._initialSizeMultiplier = 2f;
		stampVS._downScaleDuration = 0.5f;
		stampVS._minimumSizeMultiplier = 2f;
		stampVS._bounceDuration = 0.5f;
		stampVS.Begin(this._animationDuration * 0.25f, true);
		base.StartCoroutine(this.SlideInOutAnimation(this._useOneFuelBtn, this._animationDuration * 0.5f, this._useOneFuelBtn.transform.localPosition, this._useOneFuelBtn.transform.localPosition - new Vector3(4000f, 0f, 0f), 15f));
		base.StartCoroutine(this.AlphaAnimation(this._useOneFuelBtn, this._animationDuration, 0f, 1f));
		yield return new WaitForSeconds(this._animationDuration * 0.5f);
		base.StartCoroutine(this.SlideInOutAnimation(this._doubleNOSBtn, this._animationDuration * 0.5f, this._doubleNOSBtn.transform.localPosition, this._doubleNOSBtn.transform.localPosition - new Vector3(4000f, 0f, 0f), 15f));
		base.StartCoroutine(this.AlphaAnimation(this._doubleNOSBtn, this._animationDuration, 0f, 1f));
		yield return new WaitForSeconds(this._animationDuration * 0.5f);
		base.StartCoroutine(this.SlideInOutAnimation(this._superNOSBtn, this._animationDuration * 0.5f, this._superNOSBtn.transform.localPosition, this._superNOSBtn.transform.localPosition - new Vector3(4000f, 0f, 0f), 15f));
		base.StartCoroutine(this.AlphaAnimation(this._superNOSBtn, this._animationDuration, 0f, 1f));
		yield return new WaitForSeconds(this._animationDuration * 0.5f);
		base.StartCoroutine(this.SlideInOutAnimation(this._raceButton, this._animationDuration * 0.5f, this._raceButton.transform.localPosition, this._raceButton.transform.localPosition - new Vector3(4000f, 0f, 0f), 15f));
		yield return new WaitForSeconds(this._animationDuration * 0.5f);
		this._allowInput = true;
		yield break;
	}

	// Token: 0x060014A7 RID: 5287 RVA: 0x00086EAC File Offset: 0x000850AC
	private IEnumerator SlideInOutAnimation(GameObject objectToAnimate, float duration, Vector3 startPoint, Vector3 endPoint, float bounceDisplacement)
	{
		LerpAnimation slideAnim = Util.FindComponent<LerpAnimation>(objectToAnimate);
		if (slideAnim == null)
		{
			slideAnim = objectToAnimate.AddComponent<LerpAnimation>();
		}
		slideAnim.animationDuration = duration;
		slideAnim.startPoint = startPoint;
		slideAnim.endPoint = endPoint;
		slideAnim.BeginAnimation();
		while (slideAnim.IsAnimating())
		{
			yield return null;
		}
		if (bounceDisplacement != 0f)
		{
			yield return new WaitForFixedUpdate();
			slideAnim.startPoint = objectToAnimate.transform.localPosition;
			slideAnim.endPoint = objectToAnimate.transform.localPosition + new Vector3(bounceDisplacement, 0f, 0f);
			slideAnim.animationDuration = 0.1f;
			slideAnim.BeginAnimation();
			while (slideAnim.IsAnimating())
			{
				yield return null;
			}
			yield return new WaitForFixedUpdate();
			slideAnim.startPoint = objectToAnimate.transform.localPosition;
			slideAnim.endPoint = objectToAnimate.transform.localPosition - new Vector3(bounceDisplacement, 0f, 0f);
			slideAnim.animationDuration = 0.05f;
			slideAnim.BeginAnimation();
			while (slideAnim.IsAnimating())
			{
				yield return null;
			}
		}
		yield break;
	}

	// Token: 0x060014A8 RID: 5288 RVA: 0x00086F0C File Offset: 0x0008510C
	private IEnumerator AlphaAnimation(GameObject objectToAnimate, float duration, float startValue, float endValue)
	{
		LerpAlphaAnimation alphaAnim = Util.FindComponent<LerpAlphaAnimation>(objectToAnimate);
		if (alphaAnim == null)
		{
			alphaAnim = objectToAnimate.AddComponent<LerpAlphaAnimation>();
		}
		alphaAnim.animationDuration = duration;
		alphaAnim.startPoint = startValue;
		alphaAnim.endPoint = endValue;
		alphaAnim.BeginAnimation();
		while (alphaAnim.IsAnimating())
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x060014A9 RID: 5289 RVA: 0x00086F5C File Offset: 0x0008515C
	private void InitializeSelectCarScrollList(GameObject scrollListItemMyCars, GameObject scrollListItemOpponents)
	{
		if (this._selectCarPanel != null)
		{
			global::UnityEngine.Object.Destroy(this._selectCarPanel.gameObject);
		}
		if (this._selectOpponentPanel != null)
		{
			global::UnityEngine.Object.Destroy(this._selectOpponentPanel.gameObject);
		}
		this._selectCarPanel = (global::UnityEngine.Object.Instantiate(Assets.Load("UI/Widgets/ScrollList/ScrollListPanelSimplified")) as GameObject).GetComponent<ScrollListPanel>();
		this._selectCarPanel.GridItemPrefab = scrollListItemMyCars;
		Util.GetObjectExactMatch(this._selectCarPanel.gameObject, "contents").GetComponent<UIDraggablePanel>().restrictWithinPanel = false;
		this._selectOpponentPanel = (global::UnityEngine.Object.Instantiate(Assets.Load("UI/Widgets/ScrollList/ScrollListPanelSimplified")) as GameObject).GetComponent<ScrollListPanel>();
		this._selectOpponentPanel.GridItemPrefab = scrollListItemOpponents;
		Util.GetObjectExactMatch(this._selectOpponentPanel.gameObject, "contents").GetComponent<UIDraggablePanel>().restrictWithinPanel = false;
		this._selectCarPanel.gameObject.transform.parent = this._myCarsHolder.transform;
		this._selectCarPanel.gameObject.transform.localScale = Vector3.one;
		this._selectCarPanel.gameObject.transform.localPosition = new Vector3(-380f, -530f, 0f);
		this._selectOpponentPanel.gameObject.transform.parent = this._opponentsHolder.transform;
		this._selectOpponentPanel.gameObject.transform.localScale = Vector3.one;
		this._selectOpponentPanel.gameObject.transform.localPosition = new Vector3(-380f, -530f, 0f);
		this._anchorMyCars = this._selectCarPanel.gameObject.AddComponent<UIAnchor>();
		this._anchorMyCars.uiCamera = GameObject.Find("Camera").camera;
		this._anchorMyCars.panelContainer = Util.FindComponent<UIPanel>(base.gameObject);
		this._anchorMyCars.side = UIAnchor.Side.Center;
		this._anchorMyCars.relativeOffset = new Vector2(0f, -0.115f);
		this._anchorOpponent = this._selectOpponentPanel.gameObject.AddComponent<UIAnchor>();
		this._anchorOpponent.uiCamera = GameObject.Find("Camera").camera;
		this._anchorOpponent.panelContainer = Util.FindComponent<UIPanel>(base.gameObject);
		this._anchorOpponent.side = UIAnchor.Side.Center;
		this._anchorOpponent.relativeOffset = new Vector2(0f, 0.065f);
		this._selectCarPanel.contents.clipRange = new Vector4(0f, 0f, 736f, 0f);
		this._selectOpponentPanel.contents.clipRange = new Vector4(0f, 0f, 736f, 0f);
	}

	// Token: 0x060014AA RID: 5290 RVA: 0x00087234 File Offset: 0x00085434
	private void PopulateCarPanels()
	{
		for (int i = 0; i < this._elegibleCars.Count; i++)
		{
			CarManager.CarRecord carRecord = this._elegibleCars[i];
			string text = string.Concat(new string[]
			{
				"file://",
				Application.persistentDataPath,
				"/CarThumb_",
				Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
				"_",
				carRecord.carId,
				"_",
				carRecord.recipe.GetVisualUpgradeString(),
				".jpg"
			});
			ScrollListItemRaceWars scrollListItemRaceWars = this._selectCarPanel.AddItemToPanel(ScrollListItemRaceWars.ITEM_TYPE.MYCAR, text, carRecord.recipe.Name, 8f);
			this._scrollItemListMyCars.Add(scrollListItemRaceWars);
			scrollListItemRaceWars._myIndex = i;
			scrollListItemRaceWars._myCarRecord = carRecord;
			scrollListItemRaceWars._myPI = CarStatsDisplayHelper.Instance.GetPI(carRecord.recipe.Name, carRecord.carId, carRecord.recipe.hash);
			global::EB.Debug.Log(string.Concat(new object[]
			{
				"my name is  = ",
				scrollListItemRaceWars._myCarRecord.recipe.Name,
				" and my type is = ",
				scrollListItemRaceWars._myType
			}), new object[0]);
			scrollListItemRaceWars.LoadTextures();
			if (i == 0)
			{
				this.OnCarClicked(scrollListItemRaceWars.gameObject);
			}
			UIGrid uigrid = Util.FindComponent<UIGrid>(this._selectCarPanel.contents.gameObject);
			uigrid.Reposition();
		}
		for (int j = 0; j < this._opponentCars.Count; j++)
		{
			CarManager.CarRecord carRecord2 = this._opponentCars[j].carRecord;
			string text2 = string.Concat(new string[]
			{
				"file://",
				Application.persistentDataPath,
				"/CarThumb_",
				Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
				"_",
				carRecord2.carId,
				"_",
				carRecord2.recipe.GetVisualUpgradeString(),
				".jpg"
			});
			ScrollListItemRaceWars scrollListItemRaceWars2 = this._selectOpponentPanel.AddItemToPanel(ScrollListItemRaceWars.ITEM_TYPE.OPPONENT, text2, carRecord2.recipe.Name, 8f);
			this._scrollItemListOpponents.Add(scrollListItemRaceWars2);
			User user = Hub.Instance.UserManager.GetUser(carRecord2.ToHashtable() as Hashtable);
			if (user != null && user.HasName)
			{
				scrollListItemRaceWars2._myName = user.Name;
			}
			scrollListItemRaceWars2._opponentInfo = this._opponentCars[j];
			scrollListItemRaceWars2._myIndex = j;
			scrollListItemRaceWars2._myCarRecord = carRecord2;
			scrollListItemRaceWars2._myPI = this._opponentCars[j].opponentPI;
			global::EB.Debug.Log(string.Concat(new object[]
			{
				"my name is  = ",
				scrollListItemRaceWars2._myCarRecord.recipe.Name,
				" and my type is = ",
				scrollListItemRaceWars2._myType
			}), new object[0]);
			scrollListItemRaceWars2.LoadTextures();
			scrollListItemRaceWars2.ToggleIcons();
			if (j == 0)
			{
				RaceWarsManager.Instance.CurrentOpponent = this._opponentCars[0];
				this.OnCarClicked(scrollListItemRaceWars2.gameObject);
			}
			UIGrid uigrid2 = Util.FindComponent<UIGrid>(this._selectOpponentPanel.contents.gameObject);
			uigrid2.Reposition();
		}
		base.StartCoroutine(this.DoOpenAnimations());
	}

	// Token: 0x060014AB RID: 5291 RVA: 0x000875C4 File Offset: 0x000857C4
	public static int SortByPI(CarManager.CarRecord a, CarManager.CarRecord b)
	{
		return CarStatsDisplayHelper.Instance.GetPIFromRecipe(b.recipe) - CarStatsDisplayHelper.Instance.GetPIFromRecipe(a.recipe);
	}

	// Token: 0x060014AC RID: 5292 RVA: 0x000875F4 File Offset: 0x000857F4
	private void OnUseSuperNosClicked(GameObject caller)
	{
		if (!this._allowInput)
		{
			return;
		}
		this._allowInput = false;
		this._selectedBonus = RaceWarsChallengePopupUI.SELECTED_BONUS.SUPER_NOS;
		ScreenManager.Instance.OpenPopup("RaceWarsSuperNosPopupUI", true);
		this.ToggleFooterButtons(caller);
	}

	// Token: 0x060014AD RID: 5293 RVA: 0x00087634 File Offset: 0x00085834
	private void OnUseDoubleNosClicked(GameObject caller)
	{
		if (!this._allowInput)
		{
			return;
		}
		this._selectedBonus = RaceWarsChallengePopupUI.SELECTED_BONUS.DOUBLE_NOS;
		if (this.CheckOnlineFuel((int)this._selectedBonus))
		{
			this.ToggleFooterButtons(caller);
		}
		else
		{
			this.ToggleFooterButtons(caller);
			this.OpenRaceWarsInventoryUI();
		}
	}

	// Token: 0x060014AE RID: 5294 RVA: 0x00087674 File Offset: 0x00085874
	private void OnUseOnePvPFuelClicked(GameObject caller)
	{
		if (!this._allowInput)
		{
			return;
		}
		this._selectedBonus = RaceWarsChallengePopupUI.SELECTED_BONUS.USE_ONE_FUEL;
		if (this.CheckOnlineFuel((int)this._selectedBonus))
		{
			this.ToggleFooterButtons(caller);
		}
		else
		{
			this.ToggleFooterButtons(caller);
			this.OpenRaceWarsInventoryUI();
		}
	}

	// Token: 0x060014AF RID: 5295 RVA: 0x000876B4 File Offset: 0x000858B4
	private void OnRaceClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		if (RaceWarsManager.Instance.CurrentOpponent == null)
		{
			return;
		}
		if (this.CheckOnlineFuel((int)this._selectedBonus))
		{
			if (this._selectedBonus == RaceWarsChallengePopupUI.SELECTED_BONUS.DOUBLE_NOS)
			{
				RaceManager.Instance.EnableDoubleNOS = true;
				Profile.Instance.UseOnlineFuel(3, "DoubleNos");
			}
			else if (this._selectedBonus == RaceWarsChallengePopupUI.SELECTED_BONUS.USE_ONE_FUEL)
			{
				Profile.Instance.UseOnlineFuel(1, "UseOneFuel");
			}
			if (RaceWarsManager.Instance.CurrentOpponent.doubleNOS)
			{
				RaceManager.Instance.EnableAiDoubleNOS = true;
			}
			ScreenManager.Instance.ClearPersistentScreens();
			this.StartRace();
			this.OnClose();
		}
		else
		{
			this.OpenRaceWarsInventoryUI();
		}
	}

	// Token: 0x060014B0 RID: 5296 RVA: 0x00087778 File Offset: 0x00085978
	private void OnCarClicked(GameObject caller)
	{
		if (!this._allowInput)
		{
			return;
		}
		ScrollListItemRaceWars scrollListItemRaceWars = Util.FindComponent<ScrollListItemRaceWars>(caller);
		int myIndex = scrollListItemRaceWars._myIndex;
		if (scrollListItemRaceWars._myType == ScrollListItemRaceWars.ITEM_TYPE.MYCAR)
		{
			if (myIndex < this._scrollItemListMyCars.Count)
			{
				scrollListItemRaceWars = this._scrollItemListMyCars[myIndex];
			}
			float num = scrollListItemRaceWars.transform.parent.localPosition.x + scrollListItemRaceWars.transform.localPosition.x;
			SpringPanel.Begin(this._selectCarPanel.contents.gameObject, this._selectCarPanel.contents.transform.localPosition - new Vector3(num, 0f, 0f), 8f, false);
			this._selectedCar = scrollListItemRaceWars;
			bool flag = scrollListItemRaceWars._myCarRecord.recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS) > -1;
			this.ToggleDoubleNosButton(flag);
		}
		else if (scrollListItemRaceWars._myType == ScrollListItemRaceWars.ITEM_TYPE.OPPONENT)
		{
			if (myIndex < this._scrollItemListOpponents.Count)
			{
				scrollListItemRaceWars = this._scrollItemListOpponents[myIndex];
			}
			float num2 = scrollListItemRaceWars.transform.parent.localPosition.x + scrollListItemRaceWars.transform.localPosition.x;
			SpringPanel.Begin(this._selectOpponentPanel.contents.gameObject, this._selectOpponentPanel.contents.transform.localPosition - new Vector3(num2, 0f, 0f), 8f, false);
			RaceWarsManager.Instance.CurrentOpponent = scrollListItemRaceWars._opponentInfo;
			this._selectedOpponent = scrollListItemRaceWars;
			this._opponentNameLabel.text = scrollListItemRaceWars._myName;
		}
		if (this._selectedCar != null && this._selectedOpponent != null)
		{
			if (this._selectedCar._myCarRecord.recipe.IsCurrentlyElite())
			{
				float eliteCarMulti = RaceWarsManager.Instance.EliteCarMulti;
				UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._bonusStampHolder, "LabelEventPoints_Bonus"));
				uilabel.text = ((int)((float)RaceWarsManager.Instance.CurrentOpponent.eventPointScore * eliteCarMulti)).ToString();
				UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._bonusStampHolder, "Label_multiplier"));
				uilabel2.text = "X" + eliteCarMulti.ToString();
				NGUITools.SetActive(this._bonusStampHolder, true);
				StampAnimation stampAnimation = Util.FindComponent<StampAnimation>(this._bonusStampHolder);
				base.StartCoroutine(this.AlphaAnimation(this._bonusStampHolder, this._animationDuration * 0.25f, 0f, 1f));
				stampAnimation.Begin(this._animationDuration * 0.5f, false);
			}
			else
			{
				NGUITools.SetActive(this._bonusStampHolder, false);
			}
			UILabel uilabel3 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "LabelEventPoints_Number"));
			uilabel3.text = RaceWarsManager.Instance.CurrentOpponent.eventPointScore.ToString();
			global::EB.Debug.Log(RaceWarsManager.Instance.CurrentOpponent.eventPointScore, new object[0]);
		}
	}

	// Token: 0x060014B1 RID: 5297 RVA: 0x00087A98 File Offset: 0x00085C98
	private void OnCarsRightClicked()
	{
		if (!this._allowInput || this._scrollItemListMyCars.Count == 0)
		{
			return;
		}
		this.CarScroll(1, this._scrollItemListMyCars, this._selectedCar);
	}

	// Token: 0x060014B2 RID: 5298 RVA: 0x00087ACC File Offset: 0x00085CCC
	private void OnCarsLeftClicked()
	{
		if (!this._allowInput || this._scrollItemListMyCars.Count == 0)
		{
			return;
		}
		this.CarScroll(-1, this._scrollItemListMyCars, this._selectedCar);
	}

	// Token: 0x060014B3 RID: 5299 RVA: 0x00087B00 File Offset: 0x00085D00
	private void OnOpponentsRightClicked()
	{
		if (!this._allowInput || this._scrollItemListOpponents.Count == 0)
		{
			return;
		}
		this.CarScroll(1, this._scrollItemListOpponents, this._selectedOpponent);
	}

	// Token: 0x060014B4 RID: 5300 RVA: 0x00087B34 File Offset: 0x00085D34
	private void OnOpponentsLeftClicked()
	{
		if (!this._allowInput || this._scrollItemListOpponents.Count == 0)
		{
			return;
		}
		this.CarScroll(-1, this._scrollItemListOpponents, this._selectedOpponent);
	}

	// Token: 0x060014B5 RID: 5301 RVA: 0x00087B68 File Offset: 0x00085D68
	private void CarScroll(int increment, List<ScrollListItemRaceWars> itemList, ScrollListItemRaceWars currentSelection)
	{
		int i;
		for (i = 0; i < itemList.Count; i++)
		{
			if (currentSelection == itemList[i])
			{
				break;
			}
		}
		if (increment > 0)
		{
			if (i + increment < itemList.Count - 1)
			{
				this.OnCarClicked(itemList[i + increment].gameObject);
			}
			else
			{
				this.OnCarClicked(itemList[itemList.Count - 1].gameObject);
			}
		}
		else if (increment < 0)
		{
			if (i + increment > 0)
			{
				this.OnCarClicked(itemList[i + increment].gameObject);
			}
			else
			{
				this.OnCarClicked(itemList[0].gameObject);
			}
		}
	}

	// Token: 0x060014B6 RID: 5302 RVA: 0x00087C2C File Offset: 0x00085E2C
	private bool CheckOnlineFuel(int minRequired)
	{
		return Profile.Instance.OnlineFuel >= minRequired;
	}

	// Token: 0x060014B7 RID: 5303 RVA: 0x00087C40 File Offset: 0x00085E40
	private void OpenRaceWarsInventoryUI()
	{
		AudioControl.PlayOutOfFuel();
		GameObject gameObject = ScreenManager.Instance.OpenPopup("RaceWarsInventoryPopupUI", true);
	}

	// Token: 0x060014B8 RID: 5304 RVA: 0x00087C64 File Offset: 0x00085E64
	private void OnCloseButtonClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		base.StartCoroutine(this.DoClosingAnimation());
	}

	// Token: 0x060014B9 RID: 5305 RVA: 0x00087C80 File Offset: 0x00085E80
	private IEnumerator DoClosingAnimation()
	{
		this._allowInput = false;
		LerpScaleAnimation minAnim = this._globalHolder.GetComponent<LerpScaleAnimation>();
		if (minAnim != null)
		{
			minAnim.startPoint = Vector3.one;
			minAnim.endPoint = new Vector3(0.01f, 0.01f, 1f);
			minAnim.animationDuration = 0.2f;
			minAnim.BeginAnimation();
			yield return new WaitForSeconds(minAnim.animationDuration);
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnRaceWarsChallengePopupMinimized", typeof(SequenceEvent_GameEvent));
		this.OnClose();
		yield return null;
		yield break;
	}

	// Token: 0x060014BA RID: 5306 RVA: 0x00087C9C File Offset: 0x00085E9C
	private void OnClose()
	{
		ScreenManager.Instance.BroadcastMessage("OnRaceWarsChallengeClosed", SendMessageOptions.DontRequireReceiver);
		UICameraController.Instance.ToggleEnableInput(true);
		ScreenManager.Instance.CloseScreen();
	}

	// Token: 0x060014BB RID: 5307 RVA: 0x00087CD0 File Offset: 0x00085ED0
	private void ToggleFooterButtons(GameObject selectedItem)
	{
		bool flag = false;
		if (this._selectedCar != null)
		{
			flag = this._selectedCar._myCarRecord.recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS) > -1;
		}
		foreach (GameObject gameObject in this._footerButtons)
		{
			UISlicedSprite uislicedSprite = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(gameObject, "BG"));
			GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "Glow");
			if (!(gameObject == this._doubleNOSBtn) || flag)
			{
				if (gameObject == selectedItem || selectedItem.transform.IsChildOf(gameObject.transform))
				{
					if (objectExactMatch != null)
					{
						uislicedSprite.spriteName = "Customize_Tray_Button_Selected";
						NGUITools.SetActive(objectExactMatch, true);
					}
				}
				else if (objectExactMatch != null)
				{
					uislicedSprite.spriteName = "Customize_Tray_Button";
					NGUITools.SetActive(objectExactMatch, false);
				}
			}
		}
	}

	// Token: 0x060014BC RID: 5308 RVA: 0x00087DD0 File Offset: 0x00085FD0
	private void SetHoldersActiveStatus(bool enable)
	{
		NGUITools.SetActive(this._myCarsHolder, enable);
		NGUITools.SetActive(this._opponentsHolder, enable);
		NGUITools.SetActive(this._footerHolder, enable);
		NGUITools.SetActive(this._raceButton, enable);
	}

	// Token: 0x060014BD RID: 5309 RVA: 0x00087E10 File Offset: 0x00086010
	private void ToggleDoubleNosButton(bool enable)
	{
		UISlicedSprite uislicedSprite = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._doubleNOSBtn, "BG"));
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._doubleNOSBtn, "DoubleNOS_Label");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._doubleNOSBtn, "DoubleNOS_Cost_Label");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(this._doubleNOSBtn, "Disabled_Label");
		uislicedSprite.gameObject.collider.enabled = enable;
		NGUITools.SetActive(objectExactMatch, enable);
		NGUITools.SetActive(objectExactMatch2, enable);
		NGUITools.SetActive(objectExactMatch3, !enable);
		this.ToggleFooterButtons(this._useOneFuelBtn);
		this._selectedBonus = RaceWarsChallengePopupUI.SELECTED_BONUS.USE_ONE_FUEL;
		if (Profile.DlcItemOwned(Profile.DLC_TYPE.SUPER_NOS) && enable)
		{
			uislicedSprite.spriteName = "PerformanceScr_Level_Flipboard";
			uislicedSprite.gameObject.collider.enabled = false;
			NGUITools.SetActive(objectExactMatch, true);
			NGUITools.SetActive(objectExactMatch2, true);
			NGUITools.SetActive(objectExactMatch3, false);
		}
		else if (enable)
		{
			uislicedSprite.spriteName = "Customize_Tray_Button";
			uislicedSprite.color = Color.white;
		}
		else
		{
			uislicedSprite.spriteName = "PerformanceScr_Level_Flipboard";
		}
	}

	// Token: 0x060014BE RID: 5310 RVA: 0x00087F18 File Offset: 0x00086118
	public void OnSuperNosPurchaseFailed()
	{
		this._allowInput = true;
		this.ToggleFooterButtons(this._useOneFuelBtn);
		this._selectedBonus = RaceWarsChallengePopupUI.SELECTED_BONUS.USE_ONE_FUEL;
	}

	// Token: 0x060014BF RID: 5311 RVA: 0x00087F34 File Offset: 0x00086134
	public void OnSuperNosPurchaseSucceeded()
	{
		global::EB.Debug.Log("SuperNOSpurchaseSucceded", new object[0]);
		this.StartRace();
	}

	// Token: 0x060014C0 RID: 5312 RVA: 0x00087F4C File Offset: 0x0008614C
	private void BonusSelectedTelemetry(string bonusType)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["streak"] = RaceWarsManager.Instance.PlayerInfo.currentStreak;
		hashtable["type"] = this._selectedOpponent._opponentInfo.raceType.ToString();
		hashtable["carpi"] = this._selectedCar._myPI;
		hashtable["opppi"] = this._selectedOpponent._myPI;
		Telemetry.Event("custom/racewars_" + bonusType, 1, hashtable);
	}

	// Token: 0x060014C1 RID: 5313 RVA: 0x00087FF0 File Offset: 0x000861F0
	public void StartRace()
	{
		if (this._challengeInfo != null && this._selectedCar != null && this._selectedCar._myCarRecord != null)
		{
			this._challengeInfo.SetRaceStarted();
			Profile.Instance.SetActiveRecipe(this._selectedCar._myCarRecord.recipe.hash, this._selectedCar._myCarRecord.carId);
			RaceWarsManager.Instance.SetNextRacewarsTrack();
			this.BonusSelectedTelemetry(this._selectedBonus.ToString().ToLower());
			Camera.mainCamera.transform.position = new Vector3(Camera.mainCamera.transform.position.x, 400f, Camera.mainCamera.transform.position.z);
			Camera.mainCamera.transform.eulerAngles = new Vector3(90f, -90f, 0f);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnRaceTrackLoading", typeof(SequenceEvent_GameEvent));
			ScreenManager.Instance.ClearPersistentScreens();
			ScreenManager.Instance.CloseAllScreens();
		}
		else
		{
			global::EB.Debug.LogError(string.Concat(new object[]
			{
				"Start Race failed: _challengeInfo != null = ",
				this._challengeInfo != null,
				", _selectedCar != null = ",
				this._selectedCar != null,
				", or selected car might not have a record?"
			}), new object[0]);
			base.StartCoroutine(this.DoClosingAnimation());
		}
	}

	// Token: 0x060014C2 RID: 5314 RVA: 0x00088188 File Offset: 0x00086388
	private void DebugPrintObjectsPositions()
	{
		for (int i = 0; i < this._scrollItemListMyCars.Count; i++)
		{
			global::EB.Debug.Log(string.Concat(new object[]
			{
				"My index is: ",
				i,
				"; my localPosition is: ",
				this._scrollItemListMyCars[i].transform.localPosition,
				"; my OnScreenPosition is: ",
				this._scrollItemListMyCars[i].transform.parent.localPosition + this._scrollItemListMyCars[i].transform.localPosition
			}), new object[0]);
		}
	}

	// Token: 0x060014C3 RID: 5315 RVA: 0x00088244 File Offset: 0x00086444
	public void OnDrag()
	{
		this.HandleScrollListDrag(this._scrollItemListOpponents);
		this.HandleScrollListDrag(this._scrollItemListMyCars);
	}

	// Token: 0x060014C4 RID: 5316 RVA: 0x00088260 File Offset: 0x00086460
	private void HandleScrollListDrag(List<ScrollListItemRaceWars> scrollList)
	{
		global::EB.Debug.Log("HandleScrollListDrag", new object[0]);
		GameObject gameObject = null;
		foreach (ScrollListItemRaceWars scrollListItemRaceWars in scrollList)
		{
			float x = scrollListItemRaceWars.transform.parent.localPosition.x;
			if (gameObject == null || Mathf.Abs(gameObject.transform.localPosition.x + x) - Mathf.Abs(scrollListItemRaceWars.gameObject.transform.localPosition.x + x) > 0f)
			{
				global::EB.Debug.Log("Selecting " + scrollListItemRaceWars.name, new object[0]);
				gameObject = scrollListItemRaceWars.gameObject;
			}
		}
		if (gameObject != null)
		{
			this.OnCarClicked(gameObject);
		}
	}

	// Token: 0x04001473 RID: 5235
	private const string BG_TEXTURE_NAME_SELECTED = "Customize_Tray_Button_Selected";

	// Token: 0x04001474 RID: 5236
	private const string BG_TEXTURE_NAME_UNSELECTED = "Customize_Tray_Button";

	// Token: 0x04001475 RID: 5237
	private const string BG_TEXTURE_NAME_DISABLED = "PerformanceScr_Level_Flipboard";

	// Token: 0x04001476 RID: 5238
	public GameObject _scrollListItemOwnedCars;

	// Token: 0x04001477 RID: 5239
	public GameObject _scrollListItemOpponents;

	// Token: 0x04001478 RID: 5240
	private RaceWarsChallengePopupUI.SELECTED_BONUS _selectedBonus = RaceWarsChallengePopupUI.SELECTED_BONUS.USE_ONE_FUEL;

	// Token: 0x04001479 RID: 5241
	private GameObject seqObj;

	// Token: 0x0400147A RID: 5242
	private GameObject _globalHolder;

	// Token: 0x0400147B RID: 5243
	private GameObject _myCarsHolder;

	// Token: 0x0400147C RID: 5244
	private GameObject _opponentsHolder;

	// Token: 0x0400147D RID: 5245
	private GameObject _footerHolder;

	// Token: 0x0400147E RID: 5246
	private GameObject _bonusStampHolder;

	// Token: 0x0400147F RID: 5247
	private UIAnchor _anchorOpponent;

	// Token: 0x04001480 RID: 5248
	private UIAnchor _anchorMyCars;

	// Token: 0x04001481 RID: 5249
	private GameObject _useOneFuelBtn;

	// Token: 0x04001482 RID: 5250
	private GameObject _doubleNOSBtn;

	// Token: 0x04001483 RID: 5251
	private GameObject _superNOSBtn;

	// Token: 0x04001484 RID: 5252
	private GameObject _raceButton;

	// Token: 0x04001485 RID: 5253
	private GameObject[] _footerButtons = new GameObject[3];

	// Token: 0x04001486 RID: 5254
	private UILabel _opponentNameLabel;

	// Token: 0x04001487 RID: 5255
	private List<ScrollListItemRaceWars> _scrollItemListMyCars = new List<ScrollListItemRaceWars>();

	// Token: 0x04001488 RID: 5256
	private List<ScrollListItemRaceWars> _scrollItemListOpponents = new List<ScrollListItemRaceWars>();

	// Token: 0x04001489 RID: 5257
	private ScrollListPanel _selectCarPanel;

	// Token: 0x0400148A RID: 5258
	private ScrollListPanel _selectOpponentPanel;

	// Token: 0x0400148B RID: 5259
	private bool _repositionNow;

	// Token: 0x0400148C RID: 5260
	private bool _allowInput = true;

	// Token: 0x0400148D RID: 5261
	private float _animationDuration = 1.25f;

	// Token: 0x0400148E RID: 5262
	private ScrollListItemRaceWars _selectedCar;

	// Token: 0x0400148F RID: 5263
	private ScrollListItemRaceWars _selectedOpponent;

	// Token: 0x04001490 RID: 5264
	private string _raceID = "e_online_01";

	// Token: 0x04001491 RID: 5265
	private List<CarManager.CarRecord> _elegibleCars = new List<CarManager.CarRecord>();

	// Token: 0x04001492 RID: 5266
	private List<RaceWarsManager.RaceWarsOpponent> _opponentCars = new List<RaceWarsManager.RaceWarsOpponent>();

	// Token: 0x04001493 RID: 5267
	private RaceWarsManager.ChallengeInfo _challengeInfo;

	// Token: 0x04001494 RID: 5268
	private RaceWarsManager.RaceWarsPlayerInfo _playerInfo;

	// Token: 0x020002C5 RID: 709
	public enum SELECTED_BONUS
	{
		// Token: 0x04001496 RID: 5270
		SUPER_NOS,
		// Token: 0x04001497 RID: 5271
		USE_ONE_FUEL,
		// Token: 0x04001498 RID: 5272
		NONE,
		// Token: 0x04001499 RID: 5273
		DOUBLE_NOS
	}
}
