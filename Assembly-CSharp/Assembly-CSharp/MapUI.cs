using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000299 RID: 665
public class MapUI : MonoBehaviour
{
	// Token: 0x170002A6 RID: 678
	// (get) Token: 0x060012A2 RID: 4770 RVA: 0x000737B4 File Offset: 0x000719B4
	public static MapUI Instance
	{
		get
		{
			return MapUI._instance;
		}
	}

	// Token: 0x170002A7 RID: 679
	// (get) Token: 0x060012A3 RID: 4771 RVA: 0x000737BC File Offset: 0x000719BC
	// (set) Token: 0x060012A4 RID: 4772 RVA: 0x000737C4 File Offset: 0x000719C4
	public bool IgnoreInput
	{
		get
		{
			return this._ignoreInput;
		}
		set
		{
			this._ignoreInput = value;
		}
	}

	// Token: 0x060012A5 RID: 4773 RVA: 0x000737D0 File Offset: 0x000719D0
	private void Awake()
	{
		MapUI._instance = this;
		this.OrigLabelColor = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._raceSelectorContainers[0], "Label")).color;
		this._transitioning = false;
		this._ignoreInput = false;
		this._pinkSlipRaceClicked = false;
		this._emitter = base.GetComponent<AudioEmitter>();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "MapTopBarUI");
		if (objectExactMatch != null)
		{
			this._mapTopUI = objectExactMatch.GetComponent<MapTopBarUI>();
		}
	}

	// Token: 0x060012A6 RID: 4774 RVA: 0x00073854 File Offset: 0x00071A54
	private void Start()
	{
		this._raceCompletedFlagGameObj = Util.GetObjectExactMatch(base.gameObject, "RaceCompletedFlag");
		this._BGSelected = Util.GetObjectExactMatch(this._raceSelector, "BG_Selected");
		this._heistHardRewardGameObj = Util.GetObjectExactMatch(base.gameObject, "heistHardReward");
		this._tournamentInfoTab = Util.GetObjectExactMatch(base.gameObject, "TournamentInfoTab");
		this._raceWarsInfoTab = Util.GetObjectExactMatch(base.gameObject, "RaceWarsInfoTab");
		this._rwChallengeInfo = RaceWarsManager.Instance.RWChallengeInfo;
		if (RaceWarsManager.Instance.ShouldDisplayInfoTab())
		{
			OnlineRaceManager.Instance.ResetTimer();
			NGUITools.SetActive(this._raceWarsInfoTab, true);
		}
		else
		{
			NGUITools.SetActive(this._raceWarsInfoTab, false);
		}
		this._zoomIcon = this._zoomButton.GetComponentInChildren<UISprite>();
		this._infoPanel.GetComponent<UIAnchor>().enabled = false;
		this._infoPanelOrigLoc = this._infoPanel.transform.localPosition;
		this._infoPanel.transform.localPosition = new Vector3(0f, -784f, 0f);
		foreach (MapIcon mapIcon in MapManager.Instance.GetComponentsInChildren<MapIcon>())
		{
			mapIcon.Initialize();
		}
		MapManager.Instance.LerpRegionColors(false, 1f);
		MapManager.Instance.CalculateMapBounds();
		NGUITools.SetActive(this._overlayPanel, false);
		NGUITools.SetActive(this._heistHardRewardGameObj, false);
		this.SetInitialColor();
		this._zoomIcon.enabled = false;
		NGUITools.SetActive(this._raceCompletedFlagGameObj, false);
		global::EB.Sequence.Component.Activate(base.gameObject, "MapUIOpened", typeof(SequenceEvent_GameEvent));
		base.StartCoroutine(this.WaitToAnimateIn(2f));
	}

	// Token: 0x060012A7 RID: 4775 RVA: 0x00073A18 File Offset: 0x00071C18
	private void Update()
	{
		this.ManageRWChallengeTimeOut();
	}

	// Token: 0x060012A8 RID: 4776 RVA: 0x00073A20 File Offset: 0x00071C20
	private void ManageRWChallengeTimeOut()
	{
		if (!Tuning.Instance.RaceWarsToggle || !RaceWarsManager.Instance.RaceWarsOn)
		{
			return;
		}
	}

	// Token: 0x060012A9 RID: 4777 RVA: 0x00073A44 File Offset: 0x00071C44
	private IEnumerator WaitToAnimateIn(float delay)
	{
		this._transitioning = false;
		yield return new WaitForEndOfFrame();
		foreach (MapIcon mi in MapManager.Instance.GetComponentsInChildren<MapIcon>())
		{
			mi.transform.localScale = Vector3.zero;
		}
		this._zoomButtonOrigLoc = this._zoomButton.transform.localPosition;
		this._zoomButton.GetComponent<UIAnchor>().enabled = false;
		this._zoomButton.transform.localPosition = new Vector3(this._zoomButtonOrigLoc.x - 300f, this._zoomButtonOrigLoc.y, this._zoomButtonOrigLoc.z);
		this.ToggleZoomButton(false);
		this.Show(delay);
		yield return new WaitForSeconds(1f);
		if (ScreenManager.Instance.IsLoadingScreenOn())
		{
			ScreenManager.Instance.DisplayLoadingScreen(false, "ResetGarage");
		}
		yield return new WaitForSeconds(1f);
		if (this._mapTopUI != null)
		{
			this._mapTopUI.Initialize();
		}
		yield break;
	}

	// Token: 0x060012AA RID: 4778 RVA: 0x00073A70 File Offset: 0x00071C70
	public void Show(float delay)
	{
		AnimatePosition.Do(this._zoomButton, EZAnimation.ANIM_MODE.To, this._zoomButtonOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, delay + 0.25f, null, null);
		AnimatePosition.Do(this._infoPanel, EZAnimation.ANIM_MODE.To, this._infoPanelOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, delay, null, delegate(EZAnimation obj)
		{
			bool flag = RaceWarsManager.Instance.RaceWarsOn && !RaceWarsManager.Instance.RWChallengeInfo.challengeActive && Profile.Instance.IsRaceWon("e_story_06") && Profile.Instance.OnlineFuel > 0;
			if (global::ObjectivesManager.Instance.ShouldShowObjectiveScreen && TutorialManager.Instance.IsTutorialCompleted() && (!flag || RaceWarsManager.Instance.CompletedFTE))
			{
				foreach (global::ObjectivesManager.ObjectiveData objectiveData in global::ObjectivesManager.Instance.Objectives)
				{
					if (objectiveData.Objective.IsComplete && !objectiveData.Rewarded)
					{
						ScreenManager.Instance.OpenScreen("DailyGoalUI", true);
						break;
					}
				}
			}
		});
	}

	// Token: 0x060012AB RID: 4779 RVA: 0x00073AF0 File Offset: 0x00071CF0
	public void Hide(float delay)
	{
		AnimatePosition.Do(this._infoPanel, EZAnimation.ANIM_MODE.By, new Vector3(0f, -400f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, delay, null, null);
		AnimatePosition.Do(this._zoomButton, EZAnimation.ANIM_MODE.To, new Vector3(this._zoomButtonOrigLoc.x - 300f, this._zoomButtonOrigLoc.y, this._zoomButtonOrigLoc.z), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, delay, null, null);
	}

	// Token: 0x060012AC RID: 4780 RVA: 0x00073B80 File Offset: 0x00071D80
	public IEnumerator DisplayMapElements(bool show)
	{
		global::EB.Debug.LogWarning("DisplayMapElements: " + show, new object[0]);
		float delay = 0f;
		float duration = 0f;
		this._mapTopUI.ToggleInput(false);
		yield return new WaitForEndOfFrame();
		foreach (GameObject mapElement in GameObject.FindGameObjectsWithTag("MapElement"))
		{
			Vector3 selectedScale = ((!show) ? (Vector3.one * 0.001f) : new Vector3(150f, 150f, 1f));
			Vector3 notSelectedScale = ((!show) ? (Vector3.one * 0.001f) : new Vector3(150f, 150f, 1f));
			Vector3 vector = ((!show) ? (Vector3.up * 100f) : (Vector3.up * -100f));
			if (show)
			{
				mapElement.transform.localScale = Vector3.zero;
				delay = 0.3f;
				duration = 0.5f;
				string mapId = mapElement.GetComponent<MapIcon>().Parent._mapId;
				if (mapId.StartsWith(MapManager.GetClassPrefix(this._mapTopUI._currentClass)) && MapManager.Instance.IsMapIDEnabled(mapId))
				{
					MapManager.Instance.ShowOnMap(mapId);
					mapElement.GetComponent<MapIcon>().CheckNewMissionConditions();
					if (mapElement.GetComponent<MapIcon>().IsSelected)
					{
						AnimateScale.Do(mapElement, EZAnimation.ANIM_MODE.To, selectedScale, new EZAnimation.Interpolator(EZAnimation.quarticOut), global::UnityEngine.Random.Range(delay, duration), global::UnityEngine.Random.Range(0f, delay), null, null);
					}
					else
					{
						AnimateScale.Do(mapElement, EZAnimation.ANIM_MODE.To, notSelectedScale, new EZAnimation.Interpolator(EZAnimation.quarticOut), global::UnityEngine.Random.Range(delay, duration), global::UnityEngine.Random.Range(0f, delay), null, null);
					}
				}
				else
				{
					MapManager.Instance.HideOnMap(mapId);
				}
			}
			else
			{
				mapElement.GetComponent<MapIcon>().Select(false);
				mapElement.transform.localScale = new Vector3(150f, 150f, 1f);
				delay = 0.15f;
				duration = 0.35f;
				if (mapElement.GetComponent<MapIcon>().IsSelected)
				{
					AnimateScale.Do(mapElement, EZAnimation.ANIM_MODE.To, selectedScale, new EZAnimation.Interpolator(EZAnimation.linear), duration, delay, null, null);
				}
				else
				{
					AnimateScale.Do(mapElement, EZAnimation.ANIM_MODE.To, notSelectedScale, new EZAnimation.Interpolator(EZAnimation.sinusIn), duration, delay, null, null);
				}
			}
		}
		if (show)
		{
			yield return new WaitForSeconds(delay + duration);
			yield return new WaitForEndOfFrame();
			this._mapTopUI.ToggleInput(true);
			global::EB.Sequence.Component.Activate(base.gameObject, "MapUIReady", typeof(SequenceEvent_GameEvent));
			if (RaceWarsManager.Instance.RaceWarsOn && this._raceWarsInfoTab != null && this._raceWarsInfoTab.activeInHierarchy)
			{
				GameObject rwInfoHolder = Util.GetObjectExactMatch(this._raceWarsInfoTab, "GlobalHolder");
				if (rwInfoHolder != null)
				{
					TweenPosition tween = rwInfoHolder.GetComponent<TweenPosition>();
					tween.Play(true);
				}
			}
		}
		yield break;
	}

	// Token: 0x060012AD RID: 4781 RVA: 0x00073BAC File Offset: 0x00071DAC
	private void OnRaceClicked()
	{
		if (this._ignoreInput)
		{
			return;
		}
		Telemetry.Event("map/" + this._currentMapInfo.mapId, 1, null);
		if (this._currentMapInfo.raceType == MapDBObject.RaceType.NonRaceExternalLink)
		{
			this.ProcessLink(this._currentMapInfo);
			return;
		}
		int num = (int)(Profile.Instance.Recipe.CarClass + 1);
		int @class = (int)MapManager.GetClass(this._currentMapInfo.mapId);
		bool flag = num == @class;
		bool flag2 = RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.RACE_WARS;
		if (!flag2)
		{
			bool flag3 = this._currentRace.raceMode == RaceDB.RACE_MODE.TEST_TRACK;
			if (flag3)
			{
				if (TournamentCarUseTracker.Instance.IsCarComplete(Profile.Instance.ActiveCarId) && flag)
				{
					ScreenManager.Instance.OpenScreen("MyCarsUI", false);
					UICameraController.Instance.SelectionMade("MY_CARS");
					ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
					return;
				}
				if (!TournamentManager.Instance.Latest.IsActive())
				{
					global::EB.Debug.Log("Trials not active. Sending to race wars", new object[0]);
					return;
				}
			}
			bool flag4 = RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.DAILY;
			if (num != @class && !flag4 && !flag2)
			{
				ScreenManager.Instance.ShowConfirmation("ID_UI_MAP_CAR_REQUIRED_TITLE", Localizer.Format((@class != 6) ? "ID_UI_MAP_CAR_REQUIRED_DESC" : "ID_UI_MAP_PROMOTE_REQUIRED_DESC", new object[] { @class }), true, null);
			}
			else
			{
				if (this._currentRace.raceMode == RaceDB.RACE_MODE.STORY && (!RaceDB.IsPIRequirementMet(this._currentRace) || !RaceDB.IsSuspensionRequirementMet(this._currentRace)))
				{
					ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", false);
					UICameraController.Instance.SelectionMade("PERFORMANCE");
					ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
					return;
				}
				if (!flag2)
				{
					CarDB.CarMetaData storyCar = Profile.Instance.GetStoryCar(Profile.Instance.CurrentRaceId);
					CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(Profile.Instance.ActiveRecipeHash);
					global::EB.Debug.LogWarning("requiredCar is " + ((storyCar == null) ? "none" : storyCar.name), new object[0]);
					string text = ((!string.IsNullOrEmpty(carMetaData.unlockName)) ? carMetaData.unlockName : string.Empty);
					if (storyCar != null && carMetaData != null && !text.Equals(storyCar.name) && !carMetaData.name.Equals(storyCar.name))
					{
						ScreenManager.Instance.ShowConfirmation("ID_UI_MAP_CAR_REQUIRED_TITLE", Localizer.Format("ID_UI_MAP_STORY_CAR_REQUIRED_DESC", new object[] { storyCar.friendlyName }), true, null);
					}
					else
					{
						bool flag5 = RaceDB.GetRaceMode(this._currentMapInfo.mapId) == RaceDB.RACE_MODE.ONLINE;
						bool flag6 = ((!flag5 || !Tuning.Instance.UseOnlineFuel) ? (Profile.Instance.Energy > 0) : (Profile.Instance.OnlineFuel > 0));
						if (!Tuning.Instance.DailyRacesCostFuel && flag4)
						{
							flag6 = true;
						}
						if (flag6)
						{
							this._ignoreInput = true;
							this.Hide(0f);
							base.StartCoroutine(this.DisplayMapElements(false));
							if (Hub.Instance.LoginManager.LoginState == LoginState.LoggedIn && flag5)
							{
								base.StartCoroutine(this.GetOnlineRecipes());
							}
							else if (RaceDB.GetRaceMode(this._currentMapInfo.mapId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
							{
								this._pinkSlipRaceClicked = true;
								global::EB.Sequence.Component.Activate(base.gameObject, "StartBossPinkSlipSequence", typeof(SequenceEvent_GameEvent));
							}
							else
							{
								global::EB.Sequence.Component.Activate(base.gameObject, "OnMapRaceClicked", typeof(SequenceEvent_GameEvent));
								this.StartRace();
							}
						}
						else
						{
							AudioControl.PlayOutOfFuel();
							OutOfFuelUI.Source = this._currentMapInfo.mapId;
							GameObject gameObject = ScreenManager.Instance.OpenPopup("OutOfFuelUI", true);
							if (gameObject != null)
							{
								OutOfFuelUI component = gameObject.GetComponent<OutOfFuelUI>();
								if (component != null)
								{
									OutOfFuelUI.FuelType fuelType = ((!flag5) ? OutOfFuelUI.FuelType.Energy : OutOfFuelUI.FuelType.OnlineFuel);
									component.Init(fuelType);
								}
							}
						}
					}
				}
			}
			return;
		}
		if (CarManager.Instance.OwnedCarsInClass(MapManager.GetCarClassFromRaceClass(MapManager.GetClass(this._currentMapInfo.mapId))).Count <= 0)
		{
			ScreenManager.Instance.ShowConfirmation("ID_UI_MAP_CAR_REQUIRED_TITLE", Localizer.Format((@class != 6) ? "ID_UI_MAP_CAR_REQUIRED_DESC" : "ID_UI_MAP_PROMOTE_REQUIRED_DESC", new object[] { @class }), true, null);
			return;
		}
		MapManager.Class raceClassFromCarClass = MapManager.GetRaceClassFromCarClass(this._rwChallengeInfo.carClass);
		if (RaceWarsManager.Instance.RWChallengeInfo.challengeActive && raceClassFromCarClass != (MapManager.Class)@class)
		{
			this._raceWarsChallengeRedirect = true;
			this._mapTopUI.OnClassSelected(MapManager.GetRaceClassFromCarClass(RaceWarsManager.Instance.RWChallengeInfo.carClass), true, true);
			return;
		}
		MapManager.Class class2 = RaceDB.GetClass(Profile.Instance.CurrentRaceId);
		string mapId = MapManager.GetMapId(class2, RaceDB.RACE_MODE.RACE_WARS, RaceDB.RACE_TYPE.DRAG);
		if (RaceWarsManager.Instance.Opponents == null || RaceWarsManager.Instance.Opponents.Count == 0)
		{
			ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", false);
			base.StartCoroutine(RaceWarsManager.Instance.GetOpponentsForRace(mapId));
			this.SetRaceBtnLabel("ID_UI_MAP_SEARCH_RACEWARS");
			this._ignoreInput = true;
		}
		else
		{
			ScreenManager.Instance.OpenScreen("RaceWarsChallengePopupUI", true);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnChallengeClicked", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x060012AE RID: 4782 RVA: 0x00074174 File Offset: 0x00072374
	private void ProcessLink(MapDBObject.MapInfo _mapInfo)
	{
		if (_mapInfo.mapId == "special_movies")
		{
			Application.OpenURL(Tuning.Instance.PROMO_URL_GOOGLE);
		}
		else if (_mapInfo.mapId == "special_trailer")
		{
			Application.OpenURL(Tuning.Instance.URL_TRAILER_GOOGLE);
		}
		else if (_mapInfo.mapId == "special_soundtrack")
		{
			Application.OpenURL(Tuning.Instance.URL_SOUNDTRACK_GOOGLE);
		}
		else if (_mapInfo.mapId == "special_amc")
		{
			Application.OpenURL(Tuning.Instance.URL_AMC_GOOGLE);
		}
	}

	// Token: 0x060012AF RID: 4783 RVA: 0x00074220 File Offset: 0x00072420
	private void StartRace()
	{
		bool flag = RaceDB.GetRaceMode(this._currentMapInfo.mapId) == RaceDB.RACE_MODE.ONLINE;
		bool flag2 = RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.DAILY;
		bool flag3;
		if (flag2 && !Tuning.Instance.DailyRacesCostFuel)
		{
			flag3 = true;
		}
		else if (flag)
		{
			flag3 = Profile.Instance.UseOnlineFuel(1, Profile.Instance.CurrentRaceId);
			OnlineRaceManager.Instance.ResetTimer();
			OnlineRaceManager.Instance.RaceState = OnlineRaceManager.RACE_STATE.LOST;
			int num = Mathf.RoundToInt((float)RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).respectPenalty * Tuning.Instance.GetRespectMultiplier(Tuning.Instance.RespectTableForLoss, Profile.Instance.RespectPoints));
			if (num < 0)
			{
				num += Mathf.RoundToInt((float)num * OnlineRaceManager.Instance.Multiplier);
				Profile.Instance.AddFailsafeRespect(num);
			}
		}
		else
		{
			flag3 = Profile.Instance.UseEnergy(1, Profile.Instance.CurrentRaceId);
		}
		if (flag3)
		{
			if (this._raceWarsInfoTab != null)
			{
				NGUITools.SetActive(this._raceWarsInfoTab, false);
			}
			if (this._tournamentInfoTab != null)
			{
				NGUITools.SetActive(this._tournamentInfoTab, false);
			}
			if (this._mapTopUI != null)
			{
				NGUITools.SetActive(this._mapTopUI.gameObject, false);
			}
			UICameraController.Instance.RaceHit();
			ScreenManager.Instance.ClearPersistentScreens();
			if (Tuning.Instance.RaceWarsToggle && TutorialManager.Instance.IsTutorialCompleted() && Profile.Instance.IsRaceWon("e_story_06"))
			{
				this._rwChallengeInfo.racesBeforeChallenge++;
			}
		}
	}

	// Token: 0x060012B0 RID: 4784 RVA: 0x000743DC File Offset: 0x000725DC
	private IEnumerator GetOnlineRecipes()
	{
		RaceDB.RaceData raceData = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		yield return OnlineRaceManager.Instance.FindCar(MapManager.GetCarClassFromRaceClass(raceData.raceClass), delegate(CarManager.CarRecord selectedRecord)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (selectedRecord != null)
			{
				selectedRecord.recipe.SetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION, Profile.Instance.Recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION));
				selectedRecord.recipe.SetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES, Profile.Instance.Recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES));
				selectedRecord.recipe.SanitizeRecipe();
				CarManager.Instance.OnlinePlayerRecord = selectedRecord;
				bool flag = false;
				if (OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() > 0)
				{
					int num = OnlineRaceManager.Instance.OnlineExpiryTime - global::EB.Time.Now;
					flag = num <= 0 || OnlineRaceManager.Instance.RaceState == OnlineRaceManager.RACE_STATE.LOST;
				}
				if (flag)
				{
					GameObject gameObject = ScreenManager.Instance.OpenPopup("StreakEndedUI", true);
					StreakEndedUI component = gameObject.GetComponent<StreakEndedUI>();
					component.SetCallback(delegate(PopupScript.CALLBACK_BUTTON cbButton)
					{
						global::EB.Debug.Log("streak ended UI callback: " + cbButton.ToString(), new object[0]);
						if (cbButton != PopupScript.CALLBACK_BUTTON.CLOSE)
						{
							this.StartRace();
						}
						else
						{
							this.Show(0f);
							base.StartCoroutine(this.DisplayMapElements(true));
							this._ignoreInput = false;
						}
					});
				}
				else
				{
					this.StartRace();
				}
			}
			else
			{
				this._ignoreInput = false;
				global::EB.Debug.LogWarning("No player recipes found that matches quartermile times", new object[0]);
				ScreenManager.Instance.ShowError("ID_UI_ERROR_ONLINE_RECIPE", delegate(PopupScript.CALLBACK_BUTTON callbackButton)
				{
					this.Show(0f);
					base.StartCoroutine(this.DisplayMapElements(true));
				});
			}
		});
		yield break;
	}

	// Token: 0x060012B1 RID: 4785 RVA: 0x000743F8 File Offset: 0x000725F8
	public void LoadRace()
	{
		ScreenManager.Instance.CloseAllScreens();
		global::EB.Sequence.Component.Activate(base.gameObject, "OnRaceTrackLoading", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x060012B2 RID: 4786 RVA: 0x0007442C File Offset: 0x0007262C
	public void UpdateInfoPanel(MapDBObject.MapInfo selectedMap, MapSubIcon subIcon = null)
	{
		this._currentRace = this.GetCurrentRace(selectedMap, subIcon);
		if (selectedMap.raceType == MapDBObject.RaceType.NonRaceExternalLink)
		{
			this.UpdateNonRaceInfo(this._currentRace);
			return;
		}
		this.UpdateRaceInfo(this._currentRace);
	}

	// Token: 0x060012B3 RID: 4787 RVA: 0x00074464 File Offset: 0x00072664
	public void SetRaceBtnLabel(string label)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Race_btn");
		if (objectExactMatch != null)
		{
			UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(objectExactMatch, "Label"));
			if (uilabel != null)
			{
				uilabel.text = label;
			}
		}
	}

	// Token: 0x060012B4 RID: 4788 RVA: 0x000744B4 File Offset: 0x000726B4
	public void UpdateNonRaceInfo(RaceDB.RaceData selectedRace)
	{
		global::EB.Debug.Log("UPDATING NON RACE INFO", new object[0]);
		NGUITools.SetActive(this._raceCompletedFlagGameObj, false);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Race_btn");
		if (selectedRace.raceID.Equals("special_soundtrack"))
		{
			Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_LISTEN";
		}
		else if (selectedRace.raceID.Equals("special_movies"))
		{
			Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = Localizer.GetString(Tuning.Instance.PROMO_BUTTON);
		}
		else if (selectedRace.raceID.Equals("special_amc"))
		{
			Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_GO";
		}
		else if (selectedRace.raceID.Equals("special_trailer"))
		{
			Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_WATCH";
		}
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "RewardOnline"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Difficulty"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "FLAG_scale"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "StreakEnded"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "STREAK"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "TestTrackReward"), false);
		Util.GetObjectExactMatch(base.gameObject, "DETAILED_DESCRIPTION").transform.localPosition = new Vector3(-284f, 151f, 0f);
		this._selectorBack_btn.isEnabled = false;
		this._selectorNext_btn.isEnabled = false;
		this._classFlag.color = Color.clear;
		this._classTitle.text = string.Empty;
		if (selectedRace.raceID.Equals("special_movies"))
		{
			this._description.text = Localizer.GetString(Tuning.Instance.PROMO_TITLE);
			this._detailedDescription.text = Localizer.GetString(Tuning.Instance.PROMO_DESCRIPTION);
		}
		else
		{
			this._description.text = selectedRace.title;
			this._detailedDescription.text = Localizer.GetString("ID_UI_" + selectedRace.raceID.ToUpper() + "_DESCRIPTION");
		}
		if (!this._usedRaceThumbnails.Contains(selectedRace.raceIcon))
		{
			this._usedRaceThumbnails.Add(selectedRace.raceIcon);
		}
		global::EB.Debug.Log("Loading thumbnail: " + selectedRace.raceIcon, new object[0]);
		TexturePoolManager.Instance.LoadTexture(selectedRace.raceIcon, this, new global::EB.Action<Texture2D>(this.OnThumbnailTextureLoaded));
		this._raceSelector.SetActive(false);
		UICameraController uicameraController = Util.FindComponent<UICameraController>(GameObject.Find("3D_UI_MANAGER(Clone)"));
		uicameraController._isRaceSelectorUp = false;
		this._softReward.text = string.Empty;
		this._hardReward.text = string.Empty;
		this.SetDifficulty(0);
		this.SetClass(RaceDB.GetRaceDB(selectedRace.raceID).raceClass);
	}

	// Token: 0x060012B5 RID: 4789 RVA: 0x0007480C File Offset: 0x00072A0C
	public void UpdateRaceInfo(RaceDB.RaceData selectedRace)
	{
		if (selectedRace == null)
		{
			return;
		}
		if (this._tournamentInfoTab != null && TutorialManager.Instance.IsTutorialCompleted())
		{
			TournamentInfoTab component = this._tournamentInfoTab.GetComponent<TournamentInfoTab>();
			component.DisplayTournamentInfo(selectedRace);
		}
		bool flag = MapManager.Instance.IsSeriesCompleted(selectedRace);
		NGUITools.SetActive(this._raceCompletedFlagGameObj, Profile.Instance.IsRaceWon(selectedRace.raceID));
		global::EB.Debug.Log("UPDATING RACE INFO", new object[0]);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Race_btn");
		NGUITools.SetActive(objectExactMatch, !flag);
		UILabel component2 = Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>();
		component2.text = "ID_UI_MAP_RACE";
		component2.MakePixelPerfect();
		if (selectedRace.raceMode == RaceDB.RACE_MODE.RACE_WARS)
		{
			component2.text = "ID_UI_MAP_CHALLENGE";
			if (NGUIMath.CalculateAbsoluteWidgetBounds(component2.transform).size.x > 0.5f)
			{
				component2.transform.localScale = new Vector3(28f, 28f, 1f);
			}
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "RewardOnline");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "STREAK");
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "StreakEnded");
		bool flag2 = false;
		int num = (int)(Profile.Instance.Recipe.CarClass + 1);
		int @class = (int)MapManager.GetClass(this._currentMapInfo.mapId);
		bool flag3 = num == @class;
		bool flag4 = selectedRace.AiCarType == RaceDB.CAR_TYPE.RANDOM_MATCHING_PLAYER_CLASS || selectedRace.AiCarType == RaceDB.CAR_TYPE.PINK_SLIP_MATCHED;
		int difficulty = this.GetDifficulty(selectedRace, flag4);
		if (selectedRace.raceMode == RaceDB.RACE_MODE.RACE_WARS)
		{
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), false);
			NGUITools.SetActive(objectExactMatch2, false);
			NGUITools.SetActive(objectExactMatch3, false);
			NGUITools.SetActive(objectExactMatch4, false);
		}
		else if (selectedRace.raceMode != RaceDB.RACE_MODE.ONLINE)
		{
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), !flag);
			NGUITools.SetActive(objectExactMatch2, false);
			NGUITools.SetActive(objectExactMatch3, false);
			NGUITools.SetActive(objectExactMatch4, false);
		}
		else
		{
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), false);
			NGUITools.SetActive(objectExactMatch2, true);
			NGUITools.SetActive(objectExactMatch3, true);
			bool flag5 = (OnlineRaceManager.Instance.RaceState == OnlineRaceManager.RACE_STATE.LOST || OnlineRaceManager.Instance.OnlineExpiryTime - global::EB.Time.Now <= 0) && OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() > 0;
			NGUITools.SetActive(objectExactMatch4, flag5);
		}
		if (selectedRace.raceMode == RaceDB.RACE_MODE.TEST_TRACK)
		{
			flag2 = TournamentCarUseTracker.Instance.IsCarComplete(Profile.Instance.ActiveCarId);
			this._showRaceSelector = false;
			bool flag6 = flag2 && TournamentManager.Instance.Latest.IsActive() && flag3;
			NGUITools.SetActive(this._raceCompletedFlagGameObj, flag6);
			if (TournamentManager.Instance.Latest == null || !TournamentManager.Instance.Latest.IsActive())
			{
				this.SetupClosedTestTrack();
			}
			else if (!flag2 || !flag3)
			{
				this.SetupActiveTestTrack(selectedRace);
			}
			else
			{
				this.SetupCompletedTestTrack();
			}
		}
		else
		{
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "TestTrackReward"), false);
		}
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "RequiredPI");
		GameObject objectExactMatch6 = Util.GetObjectExactMatch(base.gameObject, "Suspension_Req");
		GameObject objectExactMatch7 = Util.GetObjectExactMatch(base.gameObject, "Reward");
		GameObject objectExactMatch8 = Util.GetObjectExactMatch(base.gameObject, "LockIcon");
		if (selectedRace.raceMode == RaceDB.RACE_MODE.STORY && !flag)
		{
			Color color = new Color(0.11f, 0.72f, 0.03f, 1f);
			UILabel component3 = Util.GetObjectExactMatch(objectExactMatch5, "PI_Label").GetComponent<UILabel>();
			UILabel component4 = Util.GetObjectExactMatch(objectExactMatch6, "Req_Label").GetComponent<UILabel>();
			CheckboxWidget component5 = Util.GetObjectExactMatch(objectExactMatch5, "CheckBox_PI").GetComponent<CheckboxWidget>();
			CheckboxWidget component6 = Util.GetObjectExactMatch(objectExactMatch6, "CheckBox_Sus").GetComponent<CheckboxWidget>();
			GameObject objectExactMatch9 = Util.GetObjectExactMatch(base.gameObject, "PI_Icon");
			Color color2 = Tuning.Instance.TierColors[(int)Profile.Instance.Recipe.CarClass];
			int requiredPI = selectedRace.GetRequiredPI();
			int num2 = selectedRace.GetRequiredSuspensionLevel() + 1;
			if (RaceDB.IsPIRequirementMet(selectedRace))
			{
				component5.Check();
				component3.color = color;
			}
			else
			{
				component5.UnCheck();
				component3.color = Color.white;
			}
			if (RaceDB.IsSuspensionRequirementMet(selectedRace))
			{
				component6.Check();
				component4.color = color;
			}
			else
			{
				component6.UnCheck();
				component4.color = Color.white;
			}
			if (!RaceDB.IsSuspensionRequirementMet(selectedRace) || !RaceDB.IsPIRequirementMet(selectedRace))
			{
				Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_UPGRADE";
				NGUITools.SetActive(objectExactMatch8, !flag);
			}
			else
			{
				Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_RACE";
				NGUITools.SetActive(objectExactMatch8, false);
			}
			UIUtils.SetWidgetColor(objectExactMatch9, color2);
			NGUITools.SetActive(objectExactMatch5, true);
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Difficulty"), false);
			component3.text = Localizer.FormatNumber((float)requiredPI, true);
			component4.text = Localizer.Format("ID_UI_MAP_SUSPENSION_REQ", new object[] { num2 });
			objectExactMatch7.transform.localPosition = new Vector3(145f, objectExactMatch7.transform.localPosition.y, objectExactMatch7.transform.localPosition.z);
			GameObject objectExactMatch10 = Util.GetObjectExactMatch(objectExactMatch7, "heistHardReward");
			objectExactMatch10.transform.localPosition = new Vector3(-10f, objectExactMatch10.transform.localPosition.y, objectExactMatch10.transform.localPosition.z);
			if (!this._usedRaceThumbnails.Contains("ui_misc/icon_lock3d"))
			{
				this._usedRaceThumbnails.Add("ui_misc/icon_lock3d");
				TexturePoolManager.Instance.LoadTexture("ui_misc/icon_lock3d", this, new global::EB.Action<Texture2D>(this.OnLockIconLoaded));
			}
		}
		else
		{
			NGUITools.SetActive(objectExactMatch8, false);
			objectExactMatch7.transform.localPosition = new Vector3(0f, objectExactMatch7.transform.localPosition.y, objectExactMatch7.transform.localPosition.z);
			NGUITools.SetActive(objectExactMatch5, false);
			if ((selectedRace.raceMode == RaceDB.RACE_MODE.TEST_TRACK && (!flag2 || !flag3) && TournamentManager.Instance.Latest.IsActive()) || selectedRace.raceMode != RaceDB.RACE_MODE.TEST_TRACK)
			{
				NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Difficulty"), true);
			}
		}
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "FLAG_scale"), true);
		Util.GetObjectExactMatch(base.gameObject, "DETAILED_DESCRIPTION").transform.localPosition = new Vector3(-239f, 151f, 0f);
		this._selectorBack_btn.isEnabled = false;
		this._selectorNext_btn.isEnabled = false;
		UISlicedSprite uislicedSprite = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._selectorBack_btn.gameObject, "Background"));
		UISlicedSprite uislicedSprite2 = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._selectorBack_btn.gameObject, "Arrow"));
		uislicedSprite.color = new Color(uislicedSprite.color.r, uislicedSprite.color.g, uislicedSprite.color.b, 0.25f);
		uislicedSprite2.color = new Color(uislicedSprite2.color.r, uislicedSprite2.color.g, uislicedSprite2.color.b, 0.12f);
		UISlicedSprite uislicedSprite3 = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._selectorNext_btn.gameObject, "Background"));
		UISlicedSprite uislicedSprite4 = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._selectorNext_btn.gameObject, "Arrow"));
		uislicedSprite3.color = new Color(uislicedSprite3.color.r, uislicedSprite3.color.g, uislicedSprite3.color.b, 0.25f);
		uislicedSprite4.color = new Color(uislicedSprite4.color.r, uislicedSprite4.color.g, uislicedSprite4.color.b, 0.12f);
		this._classFlag.color = Tuning.Instance.TierColors[Mathf.Clamp(selectedRace.raceClass - MapManager.Class.ONE, 0, 10)];
		UILabel classTitle = this._classTitle;
		int raceClass = (int)selectedRace.raceClass;
		classTitle.text = raceClass.ToString();
		this._description.text = selectedRace.title;
		CarDB.CarMetaData storyCar = Profile.Instance.GetStoryCar(selectedRace.raceID);
		if (selectedRace.raceMode == RaceDB.RACE_MODE.STORY && (!RaceDB.IsPIRequirementMet(selectedRace) || !RaceDB.IsSuspensionRequirementMet(selectedRace)))
		{
			this._detailedDescription.text = Localizer.GetString("ID_UI_MAP_LOCKED_RACE_DESCRIPTION");
		}
		else if (storyCar == null)
		{
			this._detailedDescription.text = Localizer.GetString("ID_UI_" + selectedRace.raceID.ToUpper() + "_DESCRIPTION");
		}
		else
		{
			this._detailedDescription.text = Localizer.Format("ID_UI_" + selectedRace.raceID.ToUpper() + "_DESCRIPTION", new object[] { storyCar.friendlyName });
		}
		if (selectedRace.raceMode == RaceDB.RACE_MODE.TEST_TRACK && TournamentCarUseTracker.Instance.IsCarComplete(Profile.Instance.ActiveCarId) && flag3)
		{
			this._detailedDescription.text = "ID_UI_MAP_SUCCESSFULLY_COMPLETED";
		}
		else if (selectedRace.raceMode == RaceDB.RACE_MODE.TEST_TRACK && !TournamentManager.Instance.Latest.IsActive())
		{
			UIUtils.SetLabelContents(this._detailedDescription.gameObject, "ID_UI_MAP_TEST_TRACK_CLOSED");
		}
		if (flag)
		{
			this._detailedDescription.text = "ID_UI_MAP_SERIES_COMPLETE";
		}
		if (selectedRace.raceMode == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
		{
			if (selectedRace.raceID == "d_boss_pink_slip_01")
			{
				this._detailedDescription.text = Localizer.GetString("ID_UI_E_BOSS_PINK_SLIP_01_DESCRIPTION");
			}
			else if (selectedRace.raceID == "c_boss_pink_slip_01")
			{
				this._detailedDescription.text = Localizer.GetString("ID_UI_D_BOSS_PINK_SLIP_01_DESCRIPTION");
			}
			else if (selectedRace.raceID == "b_boss_pink_slip_01")
			{
				this._detailedDescription.text = Localizer.GetString("ID_UI_C_BOSS_PINK_SLIP_01_DESCRIPTION");
			}
			else if (selectedRace.raceID == "a_boss_pink_slip_01")
			{
				this._detailedDescription.text = Localizer.GetString("ID_UI_B_BOSS_PINK_SLIP_01_DESCRIPTION");
			}
			else if (selectedRace.raceID == "a_boss_pink_slip_02")
			{
				this._detailedDescription.text = Localizer.GetString("ID_UI_A_BOSS_PINK_SLIP_01_DESCRIPTION");
			}
			else
			{
				global::EB.Debug.LogError("Current RaceID does not match any valid pink slip race ID! RaceID = {0}", new object[] { selectedRace.raceID });
			}
		}
		if (!this._usedRaceThumbnails.Contains(selectedRace.raceIcon))
		{
			this._usedRaceThumbnails.Add(selectedRace.raceIcon);
		}
		TexturePoolManager.Instance.LoadTexture(selectedRace.raceIcon, this, new global::EB.Action<Texture2D>(this.OnThumbnailTextureLoaded));
		if (this._showRaceSelector)
		{
			List<string> list = this.FilterRaceIdList(this._currentMapInfo.raceIDList, this._currentRace.RaceType);
			this._raceSelector.SetActive(true);
			if (this._showRaceSelectorArrows)
			{
				if (this._currentRaceIndex == 0)
				{
					if (list.Count > 1 && (Profile.Instance.IsRaceWon(RaceDB.GetRaceDB(list[this._currentRaceIndex]).raceID) || selectedRace.raceMode == RaceDB.RACE_MODE.CHALLENGE))
					{
						this._selectorNext_btn.isEnabled = true;
						uislicedSprite3.color = new Color(uislicedSprite3.color.r, uislicedSprite3.color.g, uislicedSprite3.color.b, 1f);
						uislicedSprite4.color = new Color(uislicedSprite4.color.r, uislicedSprite4.color.g, uislicedSprite4.color.b, 1f);
					}
				}
				else if (this._currentRaceIndex > 0 && this._currentRaceIndex < list.Count - 1)
				{
					this._selectorBack_btn.isEnabled = true;
					uislicedSprite.color = new Color(uislicedSprite.color.r, uislicedSprite.color.g, uislicedSprite.color.b, 1f);
					uislicedSprite2.color = new Color(uislicedSprite2.color.r, uislicedSprite2.color.g, uislicedSprite2.color.b, 1f);
					if (Profile.Instance.IsRaceWon(RaceDB.GetRaceDB(list[this._currentRaceIndex]).raceID) || selectedRace.raceMode == RaceDB.RACE_MODE.CHALLENGE)
					{
						this._selectorNext_btn.isEnabled = true;
						uislicedSprite3.color = new Color(uislicedSprite3.color.r, uislicedSprite3.color.g, uislicedSprite3.color.b, 1f);
						uislicedSprite4.color = new Color(uislicedSprite4.color.r, uislicedSprite4.color.g, uislicedSprite4.color.b, 1f);
					}
				}
				else
				{
					this._selectorBack_btn.isEnabled = true;
					uislicedSprite.color = new Color(uislicedSprite.color.r, uislicedSprite.color.g, uislicedSprite.color.b, 1f);
					uislicedSprite2.color = new Color(uislicedSprite2.color.r, uislicedSprite2.color.g, uislicedSprite2.color.b, 1f);
				}
				this._prevRaceBtnColor = uislicedSprite.color;
				this._nextRaceBtnColor = uislicedSprite3.color;
			}
			else
			{
				this._selectorNext_btn.isEnabled = false;
				this._selectorBack_btn.isEnabled = false;
			}
		}
		else
		{
			this.TurnOffRaceSelector();
		}
		if (this._raceSelector.activeSelf)
		{
			List<string> list2 = this.FilterRaceIdList(this._currentMapInfo.raceIDList, this._currentRace.RaceType);
			if (this._currentRaceIndex == list2.Count)
			{
				this._currentRaceIndex--;
			}
			Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._raceSelectorContainers[this._LastIndex], "Label")).color = this.OrigLabelColor;
			this._LastIndex = this._currentRaceIndex;
			if (this._BGSelectedAnim != null)
			{
				this._BGSelectedAnim.End();
			}
			int count = list2.Count;
			this.newestRaceIndex = 0;
			int num3 = 0;
			for (int i = 0; i < this._raceSelectorContainers.Count; i++)
			{
				if (count < i + 1)
				{
					this._raceSelectorContainers[i].SetActive(false);
				}
				else
				{
					num3++;
					this._raceSelectorContainers[i].SetActive(true);
					if (selectedRace.raceMode == RaceDB.RACE_MODE.CHALLENGE)
					{
						Util.GetObjectExactMatch(this._raceSelectorContainers[i], "Locked").SetActive(false);
						Util.GetObjectExactMatch(this._raceSelectorContainers[i], "Label").SetActive(true);
					}
					else if (this._currentRaceIndex > i)
					{
						Util.GetObjectExactMatch(this._raceSelectorContainers[i], "Locked").SetActive(false);
						Util.GetObjectExactMatch(this._raceSelectorContainers[i], "Label").SetActive(true);
						this.newestRaceIndex = i + 1;
					}
					else if (!Profile.Instance.IsRaceWon(selectedRace.raceID))
					{
						Util.GetObjectExactMatch(this._raceSelectorContainers[i], "Locked").SetActive(true);
						Util.GetObjectExactMatch(this._raceSelectorContainers[i], "Label").SetActive(false);
					}
				}
			}
			Util.GetObjectExactMatch(this._raceSelectorContainers[this.newestRaceIndex], "Locked").SetActive(false);
			Util.GetObjectExactMatch(this._raceSelectorContainers[this.newestRaceIndex], "Label").SetActive(true);
			int num4 = Mathf.Min(this._currentRaceIndex + 1, count);
			this._BGSelected.transform.parent = this._raceSelectorContainers[this._currentRaceIndex].transform;
			this._BGSelectedAnim = AnimatePosition.Do(this._BGSelected, EZAnimation.ANIM_MODE.FromTo, new Vector3(-1.86f, 1.4f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.2f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
			{
				this._currentRaceIndex = ((this._raceSelectorContainers.Count > this._currentRaceIndex) ? this._currentRaceIndex : (this._raceSelectorContainers.Count - 1));
				Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._raceSelectorContainers[this._currentRaceIndex], "Label")).color = Color.black;
			}));
			this.PositionRaceSelector(num3);
		}
		int num5 = ((!Profile.Instance.IsRaceWon(selectedRace.raceID)) ? selectedRace.softReward : selectedRace.softReward2);
		if (num5 < 10000)
		{
			this._softReward.text = num5.ToString("###,##0");
		}
		else
		{
			this._softReward.text = Localizer.Format("ID_UI_MAP_RACE_REWARD_THOUSANDS", new object[] { num5 / 1000 });
		}
		if (selectedRace.RaceType == RaceDB.RACE_TYPE.HEIST)
		{
			string mapId = MapManager.GetMapId(selectedRace.raceClass, RaceDB.RACE_MODE.STORY, RaceDB.RACE_TYPE.DRAG);
			int raceIndex = MapManager.Instance.GetRaceIndex(selectedRace.raceID);
			int mapRaceCount = MapManager.Instance.GetMapRaceCount(mapId);
			if (raceIndex + 1 >= mapRaceCount && selectedRace.raceClass != MapManager.Class.FIVE)
			{
				GameObject objectExactMatch11 = Util.GetObjectExactMatch(base.gameObject, "FreeCarLabel");
				NGUITools.SetActive(objectExactMatch11, true);
				objectExactMatch11.GetComponent<UILabel>().text = Localizer.Format("ID_UI_MAP_FREE_CAR", new object[] { (int)(selectedRace.raceClass + 1) });
				NGUITools.SetActive(this._heistHardRewardGameObj, false);
				NGUITools.SetActive(this._softReward.gameObject, false);
				NGUITools.SetActive(this._hardReward.gameObject, false);
				NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "CoinIcon"), false);
			}
			else
			{
				NGUITools.SetActive(this._softReward.gameObject, true);
				GameObject objectExactMatch12 = Util.GetObjectExactMatch(base.gameObject, "FreeCarLabel");
				NGUITools.SetActive(objectExactMatch12, false);
				int num6 = 0;
				if (!int.TryParse(selectedRace.heistReward, out num6))
				{
					num6 = 0;
				}
				int num7 = 0;
				if (!Profile.Instance.IsRaceWon(selectedRace.raceID) && int.TryParse(selectedRace.heistHardCurrencyReward, out num7))
				{
					this._hardReward.text = num7.ToString("###,##0");
					NGUITools.SetActive(this._hardReward.gameObject, true);
				}
				NGUITools.SetActive(this._heistHardRewardGameObj, num7 != 0);
			}
		}
		else
		{
			NGUITools.SetActive(this._heistHardRewardGameObj, false);
			NGUITools.SetActive(this._softReward.gameObject, true);
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "CoinIcon"), true);
			GameObject objectExactMatch13 = Util.GetObjectExactMatch(base.gameObject, "FreeCarLabel");
			NGUITools.SetActive(objectExactMatch13, false);
		}
		if (selectedRace.raceMode == RaceDB.RACE_MODE.ONLINE)
		{
			UIUtils.SetLabelContents(objectExactMatch3, Localizer.Format("ID_UI_MAP_CURRENT_STREAK", new object[] { OnlineRaceManager.Instance.GetOnlineRaceTotalStreak().ToString("###,##0") }));
			UIUtils.SetLabelContents(Util.GetObjectExactMatch(objectExactMatch2, "Bonus"), Localizer.Format("ID_UI_MAP_ONLINE_BONUS", new object[] { OnlineRaceUIHelper.GetDisplayBonusForStreak(OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() + 1) }));
			float multiplierForStreak = OnlineRaceUIHelper.GetMultiplierForStreak(OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() + 1);
			float num8 = (float)((Profile.Instance.TotalWon(selectedRace.raceID) <= 0) ? selectedRace.xpReward : selectedRace.xpReward2);
			num8 *= Tuning.Instance.RaceXpMultiplier;
			UIUtils.SetLabelContents(Util.GetObjectExactMatch(objectExactMatch2, "TotalXp"), Mathf.RoundToInt(num8 * multiplierForStreak).ToString("###,##0"));
			UIUtils.SetLabelContents(Util.GetObjectExactMatch(objectExactMatch2, "TotalRespect"), Mathf.RoundToInt((float)selectedRace.respectReward * multiplierForStreak).ToString("###,##0"));
		}
		this._playerQuartermileTime = Profile.Instance.QuarterMileTime;
		GameObject objectExactMatch14 = Util.GetObjectExactMatch(base.gameObject, "Difficulty");
		GameObject objectExactMatch15 = Util.GetObjectExactMatch(base.gameObject, "RaceWarsChallenge");
		if (selectedRace.raceMode == RaceDB.RACE_MODE.RACE_WARS)
		{
			this._description.text = "ID_UI_MAP_TITLE_RACEWARS";
			MapManager.Class class2 = RaceDB.GetClass(Profile.Instance.CurrentRaceId);
			MapManager.Class raceClassFromCarClass = MapManager.GetRaceClassFromCarClass(this._rwChallengeInfo.carClass);
			if (this._rwChallengeInfo.challengeActive && raceClassFromCarClass != class2)
			{
				Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_GO";
				UILabel detailedDescription = this._detailedDescription;
				string text = "ID_UI_MAP_CHALLENGE_ACTIVE";
				object[] array = new object[1];
				int num9 = 0;
				int num10 = (int)raceClassFromCarClass;
				array[num9] = num10.ToString();
				detailedDescription.text = Localizer.Format(text, array);
			}
			else
			{
				this._detailedDescription.text = "ID_UI_MAP_DESC_RACEWARS";
			}
			int num11 = RaceWarsManager.Instance.PlayerInfo.currentStreak % 3;
			if (objectExactMatch15 != null)
			{
				NGUITools.SetActive(objectExactMatch15, true);
			}
			if (objectExactMatch14 != null)
			{
				NGUITools.SetActive(objectExactMatch14, false);
			}
			this.SetRWStreakProgress(num11);
		}
		else if (selectedRace.raceMode != RaceDB.RACE_MODE.STORY)
		{
			if (objectExactMatch15 != null)
			{
				NGUITools.SetActive(objectExactMatch15, false);
			}
			if (objectExactMatch14 != null)
			{
				NGUITools.SetActive(objectExactMatch14, true);
			}
			this.SetDifficulty(difficulty);
		}
		else
		{
			if (objectExactMatch15 != null)
			{
				NGUITools.SetActive(objectExactMatch15, false);
			}
			if (objectExactMatch14 != null)
			{
				NGUITools.SetActive(objectExactMatch14, false);
			}
		}
		this.SetClass(RaceDB.GetRaceDB(selectedRace.raceID).raceClass);
		global::EB.Sequence.Component.Activate(base.gameObject, selectedRace.raceID, typeof(SequenceEvent_OnRaceSelected));
		if (this._currentRace.raceMode == RaceDB.RACE_MODE.RACE_WARS && this._raceWarsChallengeRedirect)
		{
			this._raceWarsChallengeRedirect = false;
			this.OnRaceClicked();
		}
	}

	// Token: 0x060012B6 RID: 4790 RVA: 0x00075F58 File Offset: 0x00074158
	private void SetupActiveTestTrack(RaceDB.RaceData selectedRace)
	{
		this._currentRaceIndex = TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TestTrackReward");
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), false);
		NGUITools.SetActive(objectExactMatch, true);
		int count = this._currentMapInfo.raceIDList.Count;
		int carProgress = TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "ProgressDisplay");
		int epforTestTrack = TournamentManager.Instance.GetEPForTestTrack(RaceDB.GetRaceDB(selectedRace.raceID).raceClass, this._currentRaceIndex);
		UIUtils.SetLabelContents(objectExactMatch2, Localizer.FormatNumber((float)epforTestTrack, true));
	}

	// Token: 0x060012B7 RID: 4791 RVA: 0x00076010 File Offset: 0x00074210
	private void SetupCompletedTestTrack()
	{
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Difficulty"), false);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TestTrackReward");
		this.TurnOffRaceSelector();
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), false);
		NGUITools.SetActive(objectExactMatch, false);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ProgressDisplay");
		this._detailedDescription.text = "ID_UI_MAP_SUCCESSFULLY_COMPLETED";
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "Race_btn");
		Util.GetObjectExactMatch(objectExactMatch3, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_CHOOSE_CAR";
	}

	// Token: 0x060012B8 RID: 4792 RVA: 0x000760B4 File Offset: 0x000742B4
	private void SetupClosedTestTrack()
	{
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Difficulty"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "TestTrackReward"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), false);
		UIUtils.SetLabelContents(this._detailedDescription.gameObject, "ID_UI_MAP_TEST_TRACK_CLOSED");
		this.TurnOffRaceSelector();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Race_btn");
		Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_INFO";
	}

	// Token: 0x060012B9 RID: 4793 RVA: 0x0007614C File Offset: 0x0007434C
	private void OnThumbnailTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._raceThumbnail.mainTexture = texture;
		}
	}

	// Token: 0x060012BA RID: 4794 RVA: 0x00076168 File Offset: 0x00074368
	private void OnLockIconLoaded(Texture2D t)
	{
		if (t != null)
		{
			Util.GetObjectExactMatch(base.gameObject, "LockIcon").GetComponent<UITexture>().mainTexture = t;
		}
	}

	// Token: 0x060012BB RID: 4795 RVA: 0x0007619C File Offset: 0x0007439C
	private void PositionRaceSelector(int visibleRaces)
	{
		int num = visibleRaces / 2;
		this._raceSelectorContainers[num].transform.localPosition = new Vector3(0f, this._raceSelectorContainers[num].transform.localPosition.y, 0f);
		Vector3 vector = this._raceSelectorContainers[num].transform.localPosition;
		for (int i = num + 1; i < visibleRaces; i++)
		{
			this._raceSelectorContainers[i].transform.localPosition = vector + new Vector3(44.1f, 0f, 0f);
			vector = this._raceSelectorContainers[i].transform.localPosition;
		}
		vector = this._raceSelectorContainers[num].transform.localPosition;
		for (int j = num - 1; j >= 0; j--)
		{
			this._raceSelectorContainers[j].transform.localPosition = vector + new Vector3(-44.1f, 0f, 0f);
			vector = this._raceSelectorContainers[j].transform.localPosition;
		}
		this._selectorBack_btn.transform.localPosition = this._raceSelectorContainers[0].transform.localPosition + new Vector3(-62.5f, 0f, 0f);
		this._selectorNext_btn.transform.localPosition = this._raceSelectorContainers[visibleRaces - 1].transform.localPosition + new Vector3(59.5f, 0f, 0f);
		UISlicedSprite uislicedSprite = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._selectorNext_btn.gameObject, "Background"));
		Camera camera = Util.FindComponent<Camera>(Util.GetObjectExactMatch(base.transform.root.gameObject, "Camera"));
		Vector3 vector2 = camera.WorldToScreenPoint(this._selectorNext_btn.transform.position) + new Vector3(uislicedSprite.transform.localScale.x / 3f, 0f, 0f);
		Vector3 vector3 = camera.WorldToScreenPoint(this._selectorBack_btn.transform.position) + new Vector3(-uislicedSprite.transform.localScale.x / 3f, 0f, 0f);
		UICameraController uicameraController = Util.FindComponent<UICameraController>(GameObject.Find("3D_UI_MANAGER(Clone)"));
		uicameraController._isRaceSelectorUp = true;
		uicameraController._mapNextButtonPositionX = vector2.x;
		uicameraController._mapPrevButtonPositionX = vector3.x;
	}

	// Token: 0x060012BC RID: 4796 RVA: 0x00076458 File Offset: 0x00074658
	public int GetDifficulty(RaceDB.RaceData selectedRace, bool matchPlayer)
	{
		float num = selectedRace.aiTargetTime;
		float num2;
		if (selectedRace.raceMode == RaceDB.RACE_MODE.ONLINE)
		{
			CarClass.CAR_CLASS carClassFromMapClass = this.GetCarClassFromMapClass(selectedRace.raceClass);
			num = OnlineRaceManager.Instance.GetCurOnlineRaceAiQuarterMileTime(carClassFromMapClass);
			num2 = this._playerQuartermileTime - num;
		}
		else if (selectedRace.RaceType == RaceDB.RACE_TYPE.DRAG || selectedRace.RaceType == RaceDB.RACE_TYPE.DRIFT)
		{
			num2 = this._playerQuartermileTime - CarStatsDisplayHelper.Instance.GetAdjustedQuarterMileTime(null, selectedRace);
		}
		else
		{
			num2 = this._playerQuartermileTime - num;
		}
		int carClass = (int)Profile.Instance.Recipe.CarClass;
		int num3;
		if (num == -1f || matchPlayer)
		{
			num3 = 2;
		}
		else if (num2 < Tuning.Instance.GetRaceDifficultyThreshold("easy", carClass))
		{
			num3 = 1;
		}
		else if (num2 < Tuning.Instance.GetRaceDifficultyThreshold("medium", carClass))
		{
			num3 = 2;
		}
		else if (num2 < Tuning.Instance.GetRaceDifficultyThreshold("hard", carClass))
		{
			num3 = 3;
		}
		else
		{
			num3 = 4;
		}
		return num3;
	}

	// Token: 0x060012BD RID: 4797 RVA: 0x00076568 File Offset: 0x00074768
	public void SetRWStreakProgress(int prog)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Won_1");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Won_2");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "Won_3");
		switch (prog)
		{
		case 0:
			NGUITools.SetActive(objectExactMatch, false);
			NGUITools.SetActive(objectExactMatch2, false);
			NGUITools.SetActive(objectExactMatch3, false);
			break;
		case 1:
			NGUITools.SetActive(objectExactMatch, true);
			NGUITools.SetActive(objectExactMatch2, false);
			NGUITools.SetActive(objectExactMatch3, false);
			break;
		case 2:
			NGUITools.SetActive(objectExactMatch, true);
			NGUITools.SetActive(objectExactMatch2, true);
			NGUITools.SetActive(objectExactMatch3, false);
			break;
		case 3:
			NGUITools.SetActive(objectExactMatch, true);
			NGUITools.SetActive(objectExactMatch2, true);
			NGUITools.SetActive(objectExactMatch3, true);
			break;
		}
	}

	// Token: 0x060012BE RID: 4798 RVA: 0x00076630 File Offset: 0x00074830
	public void SetDifficulty(int diff)
	{
		if (diff == 0)
		{
			this._difficulty[0].enabled = false;
			this._difficulty[1].enabled = false;
			this._difficulty[2].enabled = false;
			this._difficulty[3].enabled = false;
		}
		else if (diff == 1)
		{
			this._difficulty[0].enabled = true;
			this._difficulty[1].enabled = false;
			this._difficulty[2].enabled = false;
			this._difficulty[3].enabled = false;
			this._difficulty[0].spriteName = "difficulty_easy";
		}
		else if (diff == 2)
		{
			this._difficulty[0].enabled = true;
			this._difficulty[1].enabled = true;
			this._difficulty[2].enabled = false;
			this._difficulty[3].enabled = false;
			this._difficulty[0].spriteName = "difficulty_medium";
			this._difficulty[1].spriteName = "difficulty_medium";
		}
		else if (diff == 3)
		{
			this._difficulty[0].enabled = true;
			this._difficulty[1].enabled = true;
			this._difficulty[2].enabled = true;
			this._difficulty[3].enabled = false;
			this._difficulty[0].spriteName = "difficulty_hard";
			this._difficulty[1].spriteName = "difficulty_hard";
			this._difficulty[2].spriteName = "difficulty_hard";
		}
		else if (diff == 4)
		{
			this._difficulty[0].enabled = true;
			this._difficulty[1].enabled = true;
			this._difficulty[2].enabled = true;
			this._difficulty[3].enabled = true;
			this._difficulty[0].spriteName = "difficulty_harder";
			this._difficulty[1].spriteName = "difficulty_harder";
			this._difficulty[2].spriteName = "difficulty_harder";
			this._difficulty[3].spriteName = "difficulty_harder";
		}
		this._difficulty[0].MakePixelPerfect();
		this._difficulty[1].MakePixelPerfect();
		this._difficulty[2].MakePixelPerfect();
		this._difficulty[3].MakePixelPerfect();
	}

	// Token: 0x060012BF RID: 4799 RVA: 0x00076874 File Offset: 0x00074A74
	private void OnBackClicked()
	{
		GameObject gameObject = GameObject.Find("TopBarUI");
		if (gameObject != null)
		{
			TopBarUI component = gameObject.GetComponent<TopBarUI>();
			if (component != null && !component.BackButtonEnabled)
			{
				return;
			}
		}
		if (UICameraController.Instance.CameraTransitionProgress != 1f || UICameraController.Instance.ZoomProgress != 1f)
		{
			return;
		}
		if (!this._zoomedOut)
		{
			ScreenManager.Instance.CloseScreen();
			UICameraController.Instance.SendMessage("BackSelected");
		}
		else if (!this._transitioning)
		{
			MapManager.Class @class = MapManager.Class.ONE;
			if (!Profile.Instance.CurrentMapId.StartsWith("special"))
			{
				@class = MapManager.GetClass(Profile.Instance.CurrentMapId);
			}
			this.ZoomIn(@class);
		}
	}

	// Token: 0x060012C0 RID: 4800 RVA: 0x00076948 File Offset: 0x00074B48
	private void OnNextRaceClicked()
	{
		if (this._nextRaceBtnColor.a == 1f)
		{
			this._currentRaceIndex++;
			List<string> list = this.FilterRaceIdList(this._currentMapInfo.raceIDList, this._currentRace.RaceType);
			if (this._currentRaceIndex < list.Count)
			{
				string text = list[this._currentRaceIndex];
				if (list.Contains(text))
				{
					Profile.Instance.CurrentRaceId = text;
					this._currentRace = RaceDB.GetRaceDB(text);
					this.UpdateRaceInfo(RaceDB.GetRaceDB(text));
				}
			}
		}
	}

	// Token: 0x060012C1 RID: 4801 RVA: 0x000769E4 File Offset: 0x00074BE4
	private void OnPrevRaceClicked()
	{
		if (this._prevRaceBtnColor.a == 1f)
		{
			this._currentRaceIndex = ((this._currentRaceIndex < 0) ? 0 : (this._currentRaceIndex - 1));
			List<string> list = this.FilterRaceIdList(this._currentMapInfo.raceIDList, this._currentRace.RaceType);
			if (this._currentRaceIndex < list.Count)
			{
				string text = list[this._currentRaceIndex];
				if (list.Contains(text))
				{
					Profile.Instance.CurrentRaceId = text;
					this._currentRace = RaceDB.GetRaceDB(text);
					this.UpdateRaceInfo(RaceDB.GetRaceDB(text));
				}
			}
		}
	}

	// Token: 0x060012C2 RID: 4802 RVA: 0x00076A90 File Offset: 0x00074C90
	private void OnRaceSelectorClicked(GameObject caller)
	{
		if (this._currentRace.raceMode == RaceDB.RACE_MODE.TEST_TRACK)
		{
			return;
		}
		string text = caller.name.Remove(0, 9);
		int num = 0;
		if (int.TryParse(text, out num))
		{
			string text2 = this.FilterRaceIdList(this._currentMapInfo.raceIDList, this._currentRace.RaceType)[num];
			RaceDB.RaceData raceDB = RaceDB.GetRaceDB(text2);
			if (raceDB.raceMode == RaceDB.RACE_MODE.CHALLENGE || num == 0)
			{
				this.OnSetRace(num);
			}
			else
			{
				string text3 = this._currentMapInfo.raceIDList[num - 1];
				if (Profile.Instance.IsRaceWon(text3))
				{
					this.OnSetRace(num);
				}
			}
		}
		else
		{
			global::EB.Debug.LogError("Could not parse an int from the name of the button pressed to call 'OnRaceSelectorClicked'. Is it named in the format 'Container##'?", new object[0]);
		}
	}

	// Token: 0x060012C3 RID: 4803 RVA: 0x00076B58 File Offset: 0x00074D58
	private void OnSetRace(int index)
	{
		index = Mathf.Min(index, this._currentMapInfo.raceIDList.Count - 1);
		this._currentRaceIndex = index;
		string text = this.FilterRaceIdList(this._currentMapInfo.raceIDList, this._currentRace.RaceType)[this._currentRaceIndex];
		Profile.Instance.CurrentRaceId = text;
		this._currentRace = RaceDB.GetRaceDB(text);
		this.UpdateRaceInfo(this._currentRace);
	}

	// Token: 0x060012C4 RID: 4804 RVA: 0x00076BD4 File Offset: 0x00074DD4
	private List<string> FilterRaceIdList(List<string> idList, RaceDB.RACE_TYPE raceType)
	{
		List<string> list = new List<string>();
		foreach (string text in idList)
		{
			if (text.Contains("story") || text.Contains(raceType.ToString().ToLower()))
			{
				list.Add(text);
			}
		}
		return list;
	}

	// Token: 0x060012C5 RID: 4805 RVA: 0x00076C68 File Offset: 0x00074E68
	public RaceDB.RaceData GetCurrentRace(MapDBObject.MapInfo selectedMap, MapSubIcon subIcon = null)
	{
		this._currentMapInfo = selectedMap;
		this._currentRaceIndex = 0;
		string text = selectedMap.raceIDList[this._currentRaceIndex];
		this._showRaceSelector = false;
		this._showRaceSelectorArrows = false;
		switch (selectedMap.raceType)
		{
		case MapDBObject.RaceType.Ladder:
		{
			List<string> list;
			if (subIcon != null)
			{
				list = this.FilterRaceIdList(this._currentMapInfo.raceIDList, subIcon._raceType);
			}
			else
			{
				list = this._currentMapInfo.raceIDList;
			}
			foreach (string text2 in list)
			{
				if (!Profile.Instance.IsRaceWon(text2))
				{
					break;
				}
				this._currentRaceIndex++;
			}
			this._currentRaceIndex = ((this._currentRaceIndex < list.Count) ? this._currentRaceIndex : (this._currentRaceIndex - 1));
			text = list[this._currentRaceIndex];
			break;
		}
		case MapDBObject.RaceType.Story:
			this._showRaceSelector = false;
			this._showRaceSelectorArrows = false;
			foreach (string text3 in selectedMap.raceIDList)
			{
				if (!Profile.Instance.IsRaceWon(text3))
				{
					text = text3;
					break;
				}
				if (this._currentRaceIndex == selectedMap.raceIDList.Count - 1)
				{
					text = text3;
				}
				this._currentRaceIndex++;
			}
			break;
		case MapDBObject.RaceType.Challenge:
		{
			this._showRaceSelector = true;
			this._showRaceSelectorArrows = true;
			this._playerQuartermileTime = Profile.Instance.QuarterMileTime;
			List<string> list2;
			if (subIcon != null)
			{
				list2 = this.FilterRaceIdList(this._currentMapInfo.raceIDList, subIcon._raceType);
			}
			else
			{
				list2 = this._currentMapInfo.raceIDList;
			}
			for (int i = 0; i < list2.Count; i++)
			{
				string text4 = list2[i];
				RaceDB.RaceData raceDB = RaceDB.GetRaceDB(text4);
				if (this.GetDifficulty(raceDB, false) < 3)
				{
					this._currentRaceIndex = i;
				}
			}
			text = list2[this._currentRaceIndex];
			break;
		}
		case MapDBObject.RaceType.DailyRace:
			text = DailyRaceManager.Instance.GetNextDailyRace();
			this._currentRaceIndex = DailyRaceManager.Instance.GetNextDailyRaceIndex();
			break;
		case MapDBObject.RaceType.TestTrack:
			this._showRaceSelector = true;
			this._showRaceSelectorArrows = false;
			this._currentRaceIndex = TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId);
			if (this._currentRaceIndex >= selectedMap.raceIDList.Count - 1)
			{
				this._currentRaceIndex = selectedMap.raceIDList.Count - 1;
			}
			text = selectedMap.raceIDList[this._currentRaceIndex];
			break;
		}
		Profile.Instance.CurrentRaceId = text;
		return RaceDB.GetRaceDB(text);
	}

	// Token: 0x060012C6 RID: 4806 RVA: 0x00076FB8 File Offset: 0x000751B8
	private void TurnOffRaceSelector()
	{
		this._raceSelector.SetActive(false);
		this._showRaceSelector = false;
		UICameraController uicameraController = Util.FindComponent<UICameraController>(GameObject.Find("3D_UI_MANAGER(Clone)"));
		uicameraController._isRaceSelectorUp = false;
	}

	// Token: 0x060012C7 RID: 4807 RVA: 0x00076FF0 File Offset: 0x000751F0
	public void ToggleZoomButton(bool enable)
	{
		if (this._zoomButton != null)
		{
			NGUITools.SetActive(this._zoomButton, enable);
		}
	}

	// Token: 0x060012C8 RID: 4808 RVA: 0x00077010 File Offset: 0x00075210
	private void OnZoomOut(GameObject caller)
	{
		if (!this._transitioning)
		{
			this._zoomedOut = true;
			this._transitioning = true;
			this.Hide(0f);
			UICameraController.Instance.ZoomOut();
			base.StartCoroutine(this.DisplayMapElements(false));
			NGUITools.SetActive(this._overlayPanel, true);
			this.fader.GetComponent<UISlicedSprite>().color = new Color(1f, 1f, 1f, 0f);
			TweenColor.Begin(this.fader, Tuning.Instance.CameraLerpSpeed * 0.5f, new Color(1f, 1f, 1f, 0.882352948f));
			base.StartCoroutine(this.TransitionAlpha(0f, 1f, Tuning.Instance.CameraLerpSpeed, Tuning.Instance.CameraLerpSpeed * 0.75f));
			this._emitter.Play(this._zoomOut);
		}
	}

	// Token: 0x060012C9 RID: 4809 RVA: 0x00077108 File Offset: 0x00075308
	private void ZoomIn(MapManager.Class Class)
	{
		if (!this._transitioning)
		{
			this._transitioning = true;
			base.StartCoroutine(this.DoZoomIn(Class));
			this._emitter.Play(this._zoomOut);
		}
	}

	// Token: 0x060012CA RID: 4810 RVA: 0x00077148 File Offset: 0x00075348
	private IEnumerator DoZoomIn(MapManager.Class _class)
	{
		this.Show(Tuning.Instance.CameraLerpSpeed * 0.75f);
		UICameraController.Instance.ZoomIn(_class);
		TweenColor.Begin(this.fader, Tuning.Instance.CameraLerpSpeed * 0.5f, new Color(1f, 1f, 1f, 0f));
		yield return base.StartCoroutine(this.TransitionAlpha(1f, 0f, Tuning.Instance.CameraLerpSpeed * 0.5f, 0f));
		this._zoomedOut = false;
		NGUITools.SetActive(this._overlayPanel, false);
		base.StartCoroutine(this.DisplayMapElements(true));
		this._transitioning = false;
		yield break;
	}

	// Token: 0x060012CB RID: 4811 RVA: 0x00077174 File Offset: 0x00075374
	private IEnumerator TransitionAlpha(float begin, float end, float duration, float delay)
	{
		UIPanel panel = this._contentPanel.GetComponent<UIPanel>();
		if (panel != null)
		{
			panel.alpha = begin;
		}
		yield return new WaitForSeconds(delay);
		if (this._overlayPanel != null && panel != null)
		{
			float timer = 0f;
			while (timer < duration)
			{
				panel.alpha = Mathf.Lerp(begin, end, timer / duration);
				timer += global::UnityEngine.Time.deltaTime;
				yield return new WaitForFixedUpdate();
			}
			panel.alpha = end;
		}
		this._transitioning = false;
		yield break;
	}

	// Token: 0x060012CC RID: 4812 RVA: 0x000771CC File Offset: 0x000753CC
	public void SetClass(MapManager.Class currentClass)
	{
	}

	// Token: 0x060012CD RID: 4813 RVA: 0x000771D0 File Offset: 0x000753D0
	private void SetInitialColor()
	{
		MapManager.Class @class = MapManager.GetClass(Profile.Instance.CurrentMapId);
		this.SetClass(@class);
	}

	// Token: 0x060012CE RID: 4814 RVA: 0x000771F4 File Offset: 0x000753F4
	private void OnRaceWarsChallengeClosed()
	{
	}

	// Token: 0x060012CF RID: 4815 RVA: 0x000771F8 File Offset: 0x000753F8
	private CarClass.CAR_CLASS GetCarClassFromMapClass(MapManager.Class mapClass)
	{
		switch (mapClass)
		{
		case MapManager.Class.ONE:
			return CarClass.CAR_CLASS.ONE;
		case MapManager.Class.TWO:
			return CarClass.CAR_CLASS.TWO;
		case MapManager.Class.THREE:
			return CarClass.CAR_CLASS.THREE;
		case MapManager.Class.FOUR:
			return CarClass.CAR_CLASS.FOUR;
		case MapManager.Class.FIVE:
			return CarClass.CAR_CLASS.FIVE;
		case MapManager.Class.SIX:
			return CarClass.CAR_CLASS.SIX;
		default:
			global::EB.Debug.LogError("Map Class '{0}' has no Car Class equivalent!", new object[] { mapClass.ToString() });
			return CarClass.CAR_CLASS.ONE;
		}
	}

	// Token: 0x060012D0 RID: 4816 RVA: 0x00077258 File Offset: 0x00075458
	public void OnPinkSlipChallengeCancelled()
	{
		this.Show(0f);
		base.StartCoroutine(this.DisplayMapElements(true));
		this._ignoreInput = false;
		if (this._pinkSlipRaceClicked)
		{
			this._pinkSlipRaceClicked = false;
		}
	}

	// Token: 0x170002A8 RID: 680
	// (get) Token: 0x060012D1 RID: 4817 RVA: 0x00077298 File Offset: 0x00075498
	public MapDBObject.MapInfo CurrentMapInfo
	{
		get
		{
			return this._currentMapInfo;
		}
	}

	// Token: 0x060012D2 RID: 4818 RVA: 0x000772A0 File Offset: 0x000754A0
	private void OnDestroy()
	{
		foreach (string text in this._usedRaceThumbnails)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
		if (Hub.Instance != null)
		{
			Profile.Instance.Save();
		}
	}

	// Token: 0x040012BA RID: 4794
	private const float animationTime = 0.5f;

	// Token: 0x040012BB RID: 4795
	public GameObject _loadingScreenUI;

	// Token: 0x040012BC RID: 4796
	private static MapUI _instance;

	// Token: 0x040012BD RID: 4797
	public GameObject _infoPanel;

	// Token: 0x040012BE RID: 4798
	public GameObject _zoomButton;

	// Token: 0x040012BF RID: 4799
	public UISprite _zoomIcon;

	// Token: 0x040012C0 RID: 4800
	public GameObject _overlayPanel;

	// Token: 0x040012C1 RID: 4801
	public GameObject fader;

	// Token: 0x040012C2 RID: 4802
	public GameObject _contentPanel;

	// Token: 0x040012C3 RID: 4803
	public GameObject _stripe;

	// Token: 0x040012C4 RID: 4804
	public UILabel _description;

	// Token: 0x040012C5 RID: 4805
	public UILabel _detailedDescription;

	// Token: 0x040012C6 RID: 4806
	public GameObject _raceSequence;

	// Token: 0x040012C7 RID: 4807
	public UILabel _softReward;

	// Token: 0x040012C8 RID: 4808
	public UILabel _hardReward;

	// Token: 0x040012C9 RID: 4809
	public UISprite[] _difficulty;

	// Token: 0x040012CA RID: 4810
	public UISprite _classFlag;

	// Token: 0x040012CB RID: 4811
	public UILabel _classTitle;

	// Token: 0x040012CC RID: 4812
	public UITexture _raceThumbnail;

	// Token: 0x040012CD RID: 4813
	private Vector3 _infoPanelStartPosition;

	// Token: 0x040012CE RID: 4814
	private RaceDB.RaceData _currentRace;

	// Token: 0x040012CF RID: 4815
	private MapDBObject.MapInfo _currentMapInfo;

	// Token: 0x040012D0 RID: 4816
	public MapTopBarUI _mapTopUI;

	// Token: 0x040012D1 RID: 4817
	private bool _showRaceSelector;

	// Token: 0x040012D2 RID: 4818
	private bool _showRaceSelectorArrows;

	// Token: 0x040012D3 RID: 4819
	private Vector3 _infoPanelOrigLoc;

	// Token: 0x040012D4 RID: 4820
	private Vector3 _zoomButtonOrigLoc;

	// Token: 0x040012D5 RID: 4821
	private int _currentRaceIndex;

	// Token: 0x040012D6 RID: 4822
	private float _playerQuartermileTime = 13f;

	// Token: 0x040012D7 RID: 4823
	public Vector3 ZoomOutFocusTarget = new Vector3(150f, 106f, 190f);

	// Token: 0x040012D8 RID: 4824
	private bool _transitioning;

	// Token: 0x040012D9 RID: 4825
	private bool _zoomedOut;

	// Token: 0x040012DA RID: 4826
	public List<GameObject> _raceSelectorContainers = new List<GameObject>();

	// Token: 0x040012DB RID: 4827
	public GameObject _raceSelector;

	// Token: 0x040012DC RID: 4828
	private GameObject _BGSelected;

	// Token: 0x040012DD RID: 4829
	public UIButton _selectorBack_btn;

	// Token: 0x040012DE RID: 4830
	public UIButton _selectorNext_btn;

	// Token: 0x040012DF RID: 4831
	private Color OrigLabelColor;

	// Token: 0x040012E0 RID: 4832
	private EZAnimation _BGSelectedAnim;

	// Token: 0x040012E1 RID: 4833
	private int newestRaceIndex;

	// Token: 0x040012E2 RID: 4834
	private int _LastIndex;

	// Token: 0x040012E3 RID: 4835
	private List<string> _usedRaceThumbnails = new List<string>();

	// Token: 0x040012E4 RID: 4836
	private Color _nextRaceBtnColor;

	// Token: 0x040012E5 RID: 4837
	private Color _prevRaceBtnColor;

	// Token: 0x040012E6 RID: 4838
	private GameObject _raceCompletedFlagGameObj;

	// Token: 0x040012E7 RID: 4839
	private GameObject _heistHardRewardGameObj;

	// Token: 0x040012E8 RID: 4840
	private GameObject _raceWarsInfoTab;

	// Token: 0x040012E9 RID: 4841
	private RaceWarsManager.ChallengeInfo _rwChallengeInfo;

	// Token: 0x040012EA RID: 4842
	private GameObject _tournamentInfoTab;

	// Token: 0x040012EB RID: 4843
	public AudioEvent _zoomOut;

	// Token: 0x040012EC RID: 4844
	public AudioEvent _zoomIn;

	// Token: 0x040012ED RID: 4845
	private AudioEmitter _emitter;

	// Token: 0x040012EE RID: 4846
	private bool _ignoreInput;

	// Token: 0x040012EF RID: 4847
	private bool _pinkSlipRaceClicked;

	// Token: 0x040012F0 RID: 4848
	private bool _raceWarsChallengeRedirect;
}
