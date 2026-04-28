using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using GooglePlayGames;
using UnityEngine;

// Token: 0x0200027E RID: 638
public class GarageUI : MonoBehaviour
{
	// Token: 0x06001180 RID: 4480 RVA: 0x0006AF7C File Offset: 0x0006917C
	private void Awake()
	{
		ScreenManager.Instance.AddPersistentScreen("ItemDeliveredPanelUI", 0f);
		ScreenManager.Instance.AddPersistentScreen("GoalProgressPanelUI", 0f);
		ScreenManager.Instance.AddPersistentScreen("TopBarUI", 0f);
		AudioControl.EnableJukebox(true);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TrialPay_btn");
		this._trialSliderGameObj = Util.GetObjectExactMatch(objectExactMatch, "Content");
		this._trialSliderGameObj.transform.localPosition = this._trialTabLocations[GarageUI.TRIAL_PLAY_STATUS.HIDE];
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Gacha_btn");
		this._gachaIconTexture = Util.GetObjectExactMatch(objectExactMatch2, "Background").GetComponent<UITexture>();
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "DailyGoal_btn");
		this._dailyGoalTexture = Util.GetObjectExactMatch(objectExactMatch3, "Background").GetComponent<UITexture>();
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "TrayMenu_btn");
		this._trayMenuIconTexture = Util.GetObjectExactMatch(objectExactMatch4, "Background").GetComponent<UITexture>();
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "MainBadgeHolder");
		this._mainTrayBadge = Util.FindComponent<NotificationBadge>(objectExactMatch5);
		this._motdIconTexture = Util.GetObjectExactMatch(objectExactMatch4, "Motd_icon").GetComponent<UITexture>();
		this._tournamentButton = Util.GetObjectExactMatch(objectExactMatch4, "Tournment_btn").GetComponent<UIButton>();
		this._tournamentIconTexture = Util.GetObjectExactMatch(objectExactMatch4, "Tournment_icon").GetComponent<UITexture>();
		GameObject objectExactMatch6 = Util.GetObjectExactMatch(base.gameObject, "TournmentBadgeHolder");
		this._tournmentBadge = Util.FindComponent<NotificationBadge>(objectExactMatch6);
		this._prizeButton = Util.GetObjectExactMatch(objectExactMatch4, "Prize_btn").GetComponent<UIButton>();
		this._prizeIconTexture = Util.GetObjectExactMatch(objectExactMatch4, "Prize_icon").GetComponent<UITexture>();
		GameObject objectExactMatch7 = Util.GetObjectExactMatch(base.gameObject, "PrizeBadgeHolder");
		this._prizeBadge = Util.FindComponent<NotificationBadge>(objectExactMatch7);
		this._messageButton = Util.GetObjectExactMatch(objectExactMatch4, "Message_btn").GetComponent<UIButton>();
		this._messageIconTexture = Util.GetObjectExactMatch(objectExactMatch4, "Message_icon").GetComponent<UITexture>();
		this._loginRewardButton = Util.GetObjectExactMatch(objectExactMatch4, "LoginReward_btn").GetComponent<UIButton>();
		this._loginRewardIconTexture = Util.GetObjectExactMatch(objectExactMatch4, "LoginReward_icon").GetComponent<UITexture>();
		GameObject objectExactMatch8 = Util.GetObjectExactMatch(base.gameObject, "MessageBadgeHolder");
		this._messageBadge = Util.FindComponent<NotificationBadge>(objectExactMatch8);
		GameObject objectExactMatch9 = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_btn");
		this._gamecenterIconTexture = Util.GetObjectExactMatch(objectExactMatch9, "Background").GetComponent<UITexture>();
		GameObject objectExactMatch10 = Util.GetObjectExactMatch(base.gameObject, "Leaderboards_btn");
		this._leaderboardsIconTexture = Util.GetObjectExactMatch(objectExactMatch10, "Background").GetComponent<UITexture>();
		GameObject objectExactMatch11 = Util.GetObjectExactMatch(base.gameObject, "Achievements_btn");
		this._achievementsIconTexture = Util.GetObjectExactMatch(objectExactMatch11, "Background").GetComponent<UITexture>();
		GameObject objectExactMatch12 = Util.GetObjectExactMatch(base.gameObject, "Challenges_btn");
		this._challengesIconTexture = Util.GetObjectExactMatch(objectExactMatch12, "Background").GetComponent<UITexture>();
		NGUITools.SetActive(objectExactMatch9, false);
		this.InitFlag("Cars_btn", "SaleBanner", Tuning.Instance.GarageShowCarSaleFlag);
		this.InitFlag("Cars_btn", "NewBanner", !Tuning.Instance.GarageShowCarSaleFlag && Tuning.Instance.GarageShowNewCarFlag);
		this.InitFlag("Gacha_btn", "SaleBanner", Tuning.Instance.GarageShowGachaSaleFlag);
		this.InitFlag("Parts_btn", "SaleBanner", Tuning.Instance.GarageShowPUSaleFlag);
		this.InitFlag("Style_btn", "SaleBanner", Tuning.Instance.GarageShowVUSaleFlag);
		if (!Setup.Instance.loginListener.JustLoggedIn && !GarageUI._initialLoad && TutorialManager.Instance.IsTutorialCompleted() && !FlashSaleManager.Instance.ActiveSale.IsActive)
		{
			this._shouldGoToMap = true;
		}
		this.SetTournmentIcon();
		RaceWarsManager.Instance.Refresh();
		if (TutorialManager.Instance.IsTutorialCompleted() && !UnlocksManager.Instance.IsUnlocked("hol_dec"))
		{
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, CarDB.GetVisualUpgradeMetaData(-1444774063));
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, CarDB.GetVisualUpgradeMetaData(-1444774062));
			UnlocksManager.Instance.Unlock("hol_dec");
		}
		if (Device.MobilePlatform != "amazonapp")
		{
			PlayGamesPlatform.Instance.RegisterRevokeCallback(new global::System.Action(this.OnGooglePlayRevokePermissions));
		}
		OpenXManager.Instance.UserLevel = Profile.Instance.Level;
		OpenXManager.Instance.TutorialComplete = TutorialManager.Instance.IsTutorialCompleted();
		global::EB.Debug.Log(string.Concat(new object[]
		{
			"Setting OpenX Level and Tutorial Complete to = ",
			OpenXManager.Instance.UserLevel,
			", ",
			OpenXManager.Instance.TutorialComplete
		}), new object[0]);
	}

	// Token: 0x06001181 RID: 4481 RVA: 0x0006B468 File Offset: 0x00069668
	private void InitFlag(string buttonName, string flagName, bool show)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, buttonName);
		if (objectExactMatch != null)
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, flagName);
			if (objectExactMatch2 != null)
			{
				NGUITools.SetActive(objectExactMatch2, show);
			}
		}
	}

	// Token: 0x06001182 RID: 4482 RVA: 0x0006B4AC File Offset: 0x000696AC
	private void Start()
	{
		if (GarageUI._initialLoad)
		{
			base.StartCoroutine(this.OpenTrayOnFirstLoad());
		}
		this._raceWarsTimerObj = Util.GetObjectExactMatch(base.gameObject, "RaceWarsChallengeTimer");
		Profile.Instance.GrantAllCachedRewards();
		RaceManager.Instance.IsOnlineOpponent = false;
		ScreenManager.Instance.BroadcastMessage("ShowBackButton", false, SendMessageOptions.DontRequireReceiver);
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "Options_btn");
		UIButtonTextureOnClick uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnOptionsClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Parts_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnPartsClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Style_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnStyleClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Cars_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnCarsClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Next_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnNextClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Cars_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnCarsClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Gacha_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnGachaClicked;
		this._gachaArrow = gameObject.GetComponent<UITutorialArrow>();
		gameObject = Util.GetObjectExactMatch(base.gameObject, "DailyGoal_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnDailyGoalClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "TrialPay_btn");
		if (this.ShouldShowTrialPay())
		{
			if (CheckForSale.SaleOn())
			{
				AnimatePosition.Do(this._trialSliderGameObj, EZAnimation.ANIM_MODE.To, this._trialTabLocations[GarageUI.TRIAL_PLAY_STATUS.SHOW_SALE_ON], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, 1f, null, null);
			}
			else
			{
				AnimatePosition.Do(this._trialSliderGameObj, EZAnimation.ANIM_MODE.To, this._trialTabLocations[GarageUI.TRIAL_PLAY_STATUS.SHOW], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, 1f, null, null);
			}
		}
		else
		{
			AnimatePosition.Do(this._trialSliderGameObj, EZAnimation.ANIM_MODE.To, this._trialTabLocations[GarageUI.TRIAL_PLAY_STATUS.HIDE], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, 1f, null, null);
		}
		if (Device.MobilePlatform != "amazonapp")
		{
			gameObject = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_btn");
			uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
			uibuttonTextureOnClick.onButtonClick += this.OnGameCenterClicked;
			NGUITools.SetActive(gameObject, true);
		}
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Achievements_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnAchievementClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Leaderboards_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnLeaderboardClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Challenges_btn");
		NGUITools.SetActive(gameObject, false);
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_arrow");
		if (!PlayGamesPlatform.Instance.IsAuthenticated())
		{
			NGUITools.SetActive(gameObject, false);
		}
		this._badgeObj = Util.GetObjectExactMatch(base.gameObject, "badge");
		NGUITools.SetActive(this._badgeObj, false);
		gameObject = Util.GetObjectExactMatch(base.gameObject, "TrayMenu_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnTrayMenuClicked;
		MapManager.Instance.ShowMap(false);
		if (Hub.Instance.LoginManager.LoginState == LoginState.Disconnected)
		{
			Setup.Instance.Login(false);
		}
		else if (!Hub.Instance.LoginManager.LocalUser.HasName && Profile.Instance.LastCompletedTutorialId >= 17)
		{
			Hub.Instance.LoginManager.ChangeName();
		}
		global::EB.Debug.Log("isActive = " + base.gameObject.activeSelf, new object[0]);
		base.StartCoroutine(this.CheckUpgrades());
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGarageStart", typeof(SequenceEvent_GameEvent));
		UserGuideManager.Instance.StartGuideInGarage();
		this.LoadMiscTextures();
		string text = "ui_gacha/Gacha_Box_3";
		this.texturesLoaded.Add(text);
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnGachaTextureLoaded));
		if (this.ShouldShowChartboost())
		{
			ChartboostPlugin.Instance.ShowInterstitial(string.Empty);
			OpenXManager.Instance.ShowInterstitial();
		}
		if (RaceWarsManager.Instance.ShouldDisplayInfoTab())
		{
			if (RaceWarsManager.Instance.RWChallengeInfo.challengeDisplayedTime != 0)
			{
				NGUITools.SetActive(this._raceWarsTimerObj, true);
			}
			else
			{
				NGUITools.SetActive(this._raceWarsTimerObj, false);
			}
		}
		else
		{
			NGUITools.SetActive(this._raceWarsTimerObj, false);
		}
		GarageUI._initialLoad = false;
	}

	// Token: 0x06001183 RID: 4483 RVA: 0x0006B9C0 File Offset: 0x00069BC0
	private void Update()
	{
		this.ManageRWChallengeTimeOut();
	}

	// Token: 0x06001184 RID: 4484 RVA: 0x0006B9C8 File Offset: 0x00069BC8
	private bool CheckForClassComplete()
	{
		string justFinishedRaceId = Profile.Instance.JustFinishedRaceId;
		if (justFinishedRaceId == null || justFinishedRaceId == string.Empty)
		{
			return false;
		}
		RaceDB.RACE_MODE raceMode = RaceDB.GetRaceMode(justFinishedRaceId);
		if (raceMode != RaceDB.RACE_MODE.STORY)
		{
			return false;
		}
		string mapId = MapManager.GetMapId(RaceDB.GetClass(justFinishedRaceId), raceMode, RaceDB.RACE_TYPE.DRAG);
		bool flag = Profile.Instance.IsRaceWon(justFinishedRaceId);
		int raceIndex = MapManager.Instance.GetRaceIndex(justFinishedRaceId);
		int mapRaceCount = MapManager.Instance.GetMapRaceCount(mapId);
		return mapRaceCount > 1 && flag && raceIndex >= mapRaceCount - 1;
	}

	// Token: 0x06001185 RID: 4485 RVA: 0x0006BA60 File Offset: 0x00069C60
	private bool CheckForRacewarsFTE()
	{
		return RaceWarsManager.Instance.RaceWarsOn && !RaceWarsManager.Instance.CompletedFTE && RaceWarsManager.Instance.RuningLastTutorial;
	}

	// Token: 0x06001186 RID: 4486 RVA: 0x0006BA98 File Offset: 0x00069C98
	private void ManageRWChallengeTimeOut()
	{
		if (!Tuning.Instance.RaceWarsToggle || !RaceWarsManager.Instance.RaceWarsOn || ScreenManager.Instance.PopupOpen)
		{
			return;
		}
		if ((float)RaceWarsManager.Instance.RWChallengeInfo.GetChallengeTimeRemaining() < 0f && !RaceWarsTimeExpiredPopupUI._timeoutOpen && RaceWarsManager.Instance.RWChallengeInfo.challengeDisplayedTime != 0)
		{
			RaceWarsTimeExpiredPopupUI._timeoutOpen = true;
			ScreenManager.Instance.OpenPopup("RaceWarsTimeExpiredPopupUI", true);
			NGUITools.SetActive(this._raceWarsTimerObj, false);
		}
	}

	// Token: 0x06001187 RID: 4487 RVA: 0x0006BB30 File Offset: 0x00069D30
	private void LoadMiscTextures()
	{
		string text = ((TournamentManager.Instance.Latest == null || !TournamentManager.Instance.Latest.isTestTrackEvent) ? "ui_misc/tournament_icon" : "ui_misc/test_track_banner_icon");
		string text2 = "ui_misc/prize_icon";
		string text3 = "ui_misc/message_icon";
		string text4 = "ui_misc/motd_icon";
		string text5 = "ui_misc/tray_icon";
		string text6 = "ui_misc/daily_login_reward_icon";
		string text7 = string.Empty;
		string text8 = "ui_misc/gc_leaderboards";
		string text9 = "ui_misc/gc_achievements";
		string text10 = "ui_misc/daily_goals_icon";
		string text11 = "ui_misc/daily_goals_icon_completed";
		this.texturesLoaded.Add(text);
		this.texturesLoaded.Add(text2);
		this.texturesLoaded.Add(text3);
		this.texturesLoaded.Add(text4);
		this.texturesLoaded.Add(text6);
		this.texturesLoaded.Add(text5);
		this.texturesLoaded.Add(text9);
		this.texturesLoaded.Add(text8);
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnTournamentIconTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text2, this, new global::EB.Action<Texture2D>(this.OnPrizeIconTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text3, this, new global::EB.Action<Texture2D>(this.OnMessageIconTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text4, this, new global::EB.Action<Texture2D>(this.OnMessageOfTheDayTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text6, this, new global::EB.Action<Texture2D>(this.OnLoginRewardTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text5, this, new global::EB.Action<Texture2D>(this.OnTrayMenuTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text8, this, new global::EB.Action<Texture2D>(this.OnLeaderboardsTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text9, this, new global::EB.Action<Texture2D>(this.OnAchievementsTextureLoaded));
		text7 = ((!PlayGamesPlatform.Instance.IsAuthenticated()) ? "ui_misc/googleplus_icon" : "ui_misc/googleplay_icon");
		this.texturesLoaded.Add(text7);
		TexturePoolManager.Instance.LoadTexture(text7, this, new global::EB.Action<Texture2D>(this.OnGamecenterTextureLoaded));
		if (global::ObjectivesManager.Instance.AllObjectivesComplete())
		{
			this.texturesLoaded.Add(text11);
			TexturePoolManager.Instance.LoadTexture(text11, this, new global::EB.Action<Texture2D>(this.OnDailyGoalTextureLoaded));
		}
		else
		{
			this.texturesLoaded.Add(text10);
			TexturePoolManager.Instance.LoadTexture(text10, this, new global::EB.Action<Texture2D>(this.OnDailyGoalTextureLoaded));
		}
	}

	// Token: 0x06001188 RID: 4488 RVA: 0x0006BD88 File Offset: 0x00069F88
	private void OnTournamentIconTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			if (TournamentManager.Instance.Latest != null && TournamentManager.Instance.Latest.isTestTrackEvent)
			{
				this._tournamentIconTexture.gameObject.transform.rotation = new Quaternion(0f, 0f, 0f, 0f);
				this._tournamentIconTexture.gameObject.transform.localScale = new Vector3(52f, 52f, 1f);
			}
			this._tournamentIconTexture.mainTexture = texture;
		}
	}

	// Token: 0x06001189 RID: 4489 RVA: 0x0006BE28 File Offset: 0x0006A028
	private void OnPrizeIconTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._prizeIconTexture.mainTexture = texture;
			this._prizeIconTexture.transform.localScale = new Vector3(112f, 112f, 1f);
		}
	}

	// Token: 0x0600118A RID: 4490 RVA: 0x0006BE74 File Offset: 0x0006A074
	private void OnMessageIconTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._messageIconTexture.mainTexture = texture;
			this._messageIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x0600118B RID: 4491 RVA: 0x0006BE9C File Offset: 0x0006A09C
	private void OnMessageOfTheDayTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._motdIconTexture.mainTexture = texture;
			this._motdIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x0600118C RID: 4492 RVA: 0x0006BEC4 File Offset: 0x0006A0C4
	private void OnLoginRewardTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._loginRewardIconTexture.mainTexture = texture;
			this._loginRewardIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x0600118D RID: 4493 RVA: 0x0006BEEC File Offset: 0x0006A0EC
	private void OnTrayMenuTextureLoaded(Texture2D texture)
	{
		this._trayMenuIconTexture.mainTexture = texture;
	}

	// Token: 0x0600118E RID: 4494 RVA: 0x0006BEFC File Offset: 0x0006A0FC
	private void OnGamecenterTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._gamecenterIconTexture.mainTexture = texture;
			this._gamecenterIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x0600118F RID: 4495 RVA: 0x0006BF24 File Offset: 0x0006A124
	private void OnLeaderboardsTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._leaderboardsIconTexture.mainTexture = texture;
			this._leaderboardsIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06001190 RID: 4496 RVA: 0x0006BF4C File Offset: 0x0006A14C
	private void OnAchievementsTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._achievementsIconTexture.mainTexture = texture;
			this._achievementsIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06001191 RID: 4497 RVA: 0x0006BF74 File Offset: 0x0006A174
	private void OnChallengesTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._challengesIconTexture.mainTexture = texture;
			this._challengesIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06001192 RID: 4498 RVA: 0x0006BF9C File Offset: 0x0006A19C
	private void OnGachaTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._gachaIconTexture.mainTexture = texture;
		}
	}

	// Token: 0x06001193 RID: 4499 RVA: 0x0006BFB8 File Offset: 0x0006A1B8
	private void OnDailyGoalTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._dailyGoalTexture.mainTexture = texture;
			this._dailyGoalTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06001194 RID: 4500 RVA: 0x0006BFE0 File Offset: 0x0006A1E0
	private void OnOpenScreen()
	{
		ScreenManager.Instance.DisplayLoadingScreen(false, "ResetGarage");
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", false, SendMessageOptions.DontRequireReceiver);
		base.gameObject.BroadcastMessage("Init");
		global::EB.Debug.Log("isActive = " + base.gameObject.activeSelf, new object[0]);
		if (OnlineRaceManager.Instance.ShouldDisplayWhileAwayRewardScreen())
		{
			ScreenManager.Instance.QueuePopup("OnlineRaceWhileAwayUI", true, null);
		}
		else
		{
			OnlineRaceManager.Instance.SetWhileAwayRewardScreenDisplayed();
		}
		this.UpdateDailyGoalBadge();
		GameCenterChallengeManager.Instance.RefreshReceivedChallenges();
		GameCenterChallengeManager.Instance.GameCenterChallengeDisplayUI();
		if (this._shouldGoToMap)
		{
			this._shouldGoToMap = false;
			if (!this.CheckForRacewarsFTE() && !this.CheckForClassComplete() && !UserGuideManager.Instance.ShouldStayInGarage)
			{
				this.OnNextClicked(base.gameObject);
			}
			else
			{
				this.OnGarageReady();
				ScreenManager.Instance.DisplayLoadingScreen(false, "ResetGarage");
			}
		}
		else
		{
			if (!this.CheckForRacewarsFTE() && TutorialManager.Instance.IsTutorialCompleted() && ((GarageUI._initialLoad && global::ObjectivesManager.Instance.Objectives.Count > 0) || global::ObjectivesManager.Instance.AnyObjectiveComplete(true)))
			{
				this._shouldShowObjectives = true;
			}
			this.SetupMOTDButton();
			this.OnGarageReady();
		}
	}

	// Token: 0x06001195 RID: 4501 RVA: 0x0006C154 File Offset: 0x0006A354
	private IEnumerator CheckUpgrades()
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
			yield return new WaitForSeconds(1f);
		}
		yield break;
	}

	// Token: 0x06001196 RID: 4502 RVA: 0x0006C170 File Offset: 0x0006A370
	private void OnNextClicked(GameObject caller)
	{
		if (!MapManager.Instance.IsUnlocked(Profile.Instance.Recipe.CarClass))
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("ConfirmationUI", true);
			ConfirmationUI component = gameObject.GetComponent<ConfirmationUI>();
			if (component != null)
			{
				component.SetParameters("ID_UI_UNLOCK_REQUIRED_TITLE", "ID_UI_UNLOCK_REQUIRED_BODY", PopupScript.POPUP_TYPE.OK, "ID_UI_COMMON_OK", string.Empty, null);
			}
		}
		else
		{
			ScreenManager.Instance.OpenScreen("MapUI", false);
			UICameraController.Instance.SendMessage("NextSelected");
			ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGarageNextClicked", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06001197 RID: 4503 RVA: 0x0006C230 File Offset: 0x0006A430
	private bool ShouldOpenAndroidRewardScreen()
	{
		return false;
	}

	// Token: 0x06001198 RID: 4504 RVA: 0x0006C234 File Offset: 0x0006A434
	private void OnBackClicked()
	{
		ScreenManager.Instance.OpenPopup("BackConfirmationUI", true);
	}

	// Token: 0x06001199 RID: 4505 RVA: 0x0006C248 File Offset: 0x0006A448
	private void OnCameraClicked()
	{
		ScreenManager.Instance.OpenScreen("CameraUI", false);
		UICameraController.Instance.SelectionMade("CAMERA");
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
	}

	// Token: 0x0600119A RID: 4506 RVA: 0x0006C28C File Offset: 0x0006A48C
	private void OnFBClicked()
	{
		if (!Hub.Instance.FacebookManager.IsLoggedIn)
		{
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
			Hub.Instance.LoginManager.LoginFacebook();
		}
	}

	// Token: 0x0600119B RID: 4507 RVA: 0x0006C2D4 File Offset: 0x0006A4D4
	private void OnStyleClicked(GameObject caller)
	{
		ScreenManager.Instance.OpenScreen("VisualUpgradeUI", false);
		UICameraController.Instance.SelectionMade("VISUAL");
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnStyleClicked", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x0600119C RID: 4508 RVA: 0x0006C330 File Offset: 0x0006A530
	private void OnPartsClicked(GameObject caller)
	{
		ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", false);
		UICameraController.Instance.SelectionMade("PERFORMANCE");
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGaragePartsClicked", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x0600119D RID: 4509 RVA: 0x0006C38C File Offset: 0x0006A58C
	private void OnCarsClicked(GameObject caller)
	{
		ScreenManager.Instance.OpenScreen("MyCarsUI", false);
		UICameraController.Instance.SelectionMade("MY_CARS");
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
	}

	// Token: 0x0600119E RID: 4510 RVA: 0x0006C3D0 File Offset: 0x0006A5D0
	private void OnGachaClicked(GameObject caller)
	{
		global::EB.Sequence.Component.Activate(null, "OnGachaClicked", typeof(SequenceEvent_GameEvent));
		bool flag = true;
		if (this._gachaArrow != null && this._gachaArrow.isArrowActive)
		{
			flag = false;
		}
		if (flag)
		{
			ScreenManager.Instance.OpenScreen("GachaUI", false);
		}
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
	}

	// Token: 0x0600119F RID: 4511 RVA: 0x0006C444 File Offset: 0x0006A644
	private void OnDailyGoalClicked(GameObject caller)
	{
		GameObject gameObject = ScreenManager.Instance.OpenScreen("DailyGoalUI", true);
		gameObject.GetComponent<DailyGoalUI>().OnClose = new global::EB.Action(this.UpdateDailyGoalBadge);
	}

	// Token: 0x060011A0 RID: 4512 RVA: 0x0006C47C File Offset: 0x0006A67C
	private void OnMotdClicked(GameObject caller)
	{
		global::EB.Debug.LogWarning("OnMotdClicked", new object[0]);
		ScreenManager.Instance.OpenPopup("MotdPopupUI", true);
	}

	// Token: 0x060011A1 RID: 4513 RVA: 0x0006C4A0 File Offset: 0x0006A6A0
	private void OnTrialPayClicked(GameObject caller)
	{
		string text = "TrialPay_Android";
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		Hub.Instance.WalletManager.GetOfferUrl(text, SafeAction.Wrap<string, string>(this, delegate(string err, string url)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (!string.IsNullOrEmpty(url))
			{
				Application.OpenURL(url);
			}
		}));
	}

	// Token: 0x060011A2 RID: 4514 RVA: 0x0006C4FC File Offset: 0x0006A6FC
	private void OnOptionsClicked(GameObject caller)
	{
		ScreenManager.Instance.OpenScreen("OptionsUI", false);
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
	}

	// Token: 0x060011A3 RID: 4515 RVA: 0x0006C530 File Offset: 0x0006A730
	private void OnTrayMenuClicked(GameObject caller)
	{
		this._trayMenuOpen = !this._trayMenuOpen;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Tray_menu");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "TrayMenu_arrow");
		float num = this.trayMenuDeltaY;
		if (objectExactMatch != null)
		{
			LerpAnimation lerpAnimation = Util.FindComponent<LerpAnimation>(objectExactMatch);
			if (!lerpAnimation.IsAnimating())
			{
				lerpAnimation.startPoint.y = lerpAnimation.endPoint.y;
				lerpAnimation.endPoint.y = -lerpAnimation.startPoint.y + num;
				lerpAnimation.BeginAnimation();
			}
		}
		if (objectExactMatch2 != null)
		{
			LerpRotationAnimation lerpRotationAnimation = Util.FindComponent<LerpRotationAnimation>(objectExactMatch2);
			if (!lerpRotationAnimation.IsAnimating())
			{
				lerpRotationAnimation.startPoint = objectExactMatch2.transform.eulerAngles;
				lerpRotationAnimation.endPoint = objectExactMatch2.transform.eulerAngles - new Vector3(0f, 0f, 180f);
				lerpRotationAnimation.BeginAnimation();
			}
		}
	}

	// Token: 0x060011A4 RID: 4516 RVA: 0x0006C62C File Offset: 0x0006A82C
	private void OnGameCenterClicked(GameObject caller)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_options");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_arrow");
		float num = this.gameCenterDeltaY_Android;
		if (!PlayGamesPlatform.Instance.IsAuthenticated())
		{
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
			PlayGamesPlatform.Instance.Authenticate(delegate(bool success)
			{
				ScreenManager.Instance.HideBlockingOperationUI();
				if (success)
				{
					this.OnGpgConnected();
					this.OnGameCenterClicked(base.gameObject);
				}
			});
			return;
		}
		if (objectExactMatch != null)
		{
			LerpAnimation lerpAnimation = Util.FindComponent<LerpAnimation>(objectExactMatch);
			if (!lerpAnimation.IsAnimating())
			{
				lerpAnimation.startPoint.y = lerpAnimation.endPoint.y;
				lerpAnimation.endPoint.y = -lerpAnimation.startPoint.y + num;
				lerpAnimation.BeginAnimation();
			}
		}
		if (objectExactMatch2 != null)
		{
			LerpRotationAnimation lerpRotationAnimation = Util.FindComponent<LerpRotationAnimation>(objectExactMatch2);
			if (!lerpRotationAnimation.IsAnimating())
			{
				lerpRotationAnimation.startPoint = objectExactMatch2.transform.eulerAngles;
				lerpRotationAnimation.endPoint = objectExactMatch2.transform.eulerAngles - new Vector3(0f, 0f, 180f);
				lerpRotationAnimation.BeginAnimation();
			}
		}
	}

	// Token: 0x060011A5 RID: 4517 RVA: 0x0006C75C File Offset: 0x0006A95C
	private void OnGooglePlayRevokePermissions()
	{
		if (!PlayGamesPlatform.Instance.IsAuthenticated())
		{
			global::EB.Debug.LogWarning("Google Play Games is not authenticated!", new object[0]);
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_arrow");
			NGUITools.SetActive(objectExactMatch, false);
			string text = "ui_misc/googleplus_icon";
			if (!this.texturesLoaded.Contains(text))
			{
				this.texturesLoaded.Add(text);
			}
			TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnGamecenterTextureLoaded));
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_options");
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_arrow");
			float num = this.gameCenterDeltaY_Android;
			if (objectExactMatch2 != null)
			{
				LerpAnimation lerpAnimation = Util.FindComponent<LerpAnimation>(objectExactMatch2);
				if (!lerpAnimation.IsAnimating())
				{
					lerpAnimation.startPoint.y = lerpAnimation.endPoint.y;
					lerpAnimation.endPoint.y = -lerpAnimation.startPoint.y + num;
					lerpAnimation.BeginAnimation();
				}
			}
			if (objectExactMatch3 != null)
			{
				LerpRotationAnimation lerpRotationAnimation = Util.FindComponent<LerpRotationAnimation>(objectExactMatch3);
				if (!lerpRotationAnimation.IsAnimating())
				{
					lerpRotationAnimation.startPoint = objectExactMatch3.transform.eulerAngles;
					lerpRotationAnimation.endPoint = objectExactMatch3.transform.eulerAngles - new Vector3(0f, 0f, 180f);
					lerpRotationAnimation.BeginAnimation();
				}
			}
		}
	}

	// Token: 0x060011A6 RID: 4518 RVA: 0x0006C8CC File Offset: 0x0006AACC
	private void OnGpgConnected()
	{
		string text = "ui_misc/googleplay_icon";
		if (!this.texturesLoaded.Contains(text))
		{
			this.texturesLoaded.Add(text);
		}
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnGamecenterTextureLoaded));
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_arrow");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, true);
		}
	}

	// Token: 0x060011A7 RID: 4519 RVA: 0x0006C938 File Offset: 0x0006AB38
	private void OnAchievementClicked(GameObject caller)
	{
		Hub.Instance.GameCenterManager.ShowAchievementsUI();
	}

	// Token: 0x060011A8 RID: 4520 RVA: 0x0006C94C File Offset: 0x0006AB4C
	private void OnChallengeClicked(GameObject caller)
	{
		Hub.Instance.GameCenterManager.DisplayGcChallengeUI();
	}

	// Token: 0x060011A9 RID: 4521 RVA: 0x0006C960 File Offset: 0x0006AB60
	private void OnLeaderboardClicked(GameObject caller)
	{
		Hub.Instance.GameCenterManager.ShowLeaderboardUI();
	}

	// Token: 0x060011AA RID: 4522 RVA: 0x0006C974 File Offset: 0x0006AB74
	private void SetupMOTDButton()
	{
		if (!TutorialManager.Instance.IsTutorialCompleted())
		{
			this._motdIconTexture.gameObject.collider.enabled = false;
			this._motdIconTexture.alpha = 0.3f;
			return;
		}
		if (Hub.Instance.MOTDManager.Templates.Count == 0)
		{
			this._motdIconTexture.gameObject.collider.enabled = false;
			this._motdIconTexture.alpha = 0.3f;
		}
		GameObject gameObject = GameObject.Find("GoalProgressPanelUI");
		if (gameObject != null)
		{
			gameObject.GetComponent<GoalProgressPanel>().ShowProgress();
		}
	}

	// Token: 0x060011AB RID: 4523 RVA: 0x0006CA18 File Offset: 0x0006AC18
	private void OnGarageReady()
	{
		global::EB.Debug.Log("Daily reward not shown, firing OnGarageReady", new object[0]);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGarageReady", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x060011AC RID: 4524 RVA: 0x0006CA50 File Offset: 0x0006AC50
	private bool WillShowNewTournamentPopup()
	{
		TournamentManager.TournamentInfo latest = TournamentManager.Instance.Latest;
		if (latest == null)
		{
			return false;
		}
		int num = latest.ends - global::EB.Time.Now;
		return num > 0 && latest.SeenStatus == TournamentManager.TournamentInfo.TOURNAMENT_SEEN_STATUS.NOT_SEEN;
	}

	// Token: 0x060011AD RID: 4525 RVA: 0x0006CA94 File Offset: 0x0006AC94
	private GarageUI.TOURNAMENT_STATUS GetTournamentStatus()
	{
		TournamentManager.TournamentInfo latest = TournamentManager.Instance.Latest;
		if (latest == null)
		{
			return GarageUI.TOURNAMENT_STATUS.NONE;
		}
		int num = latest.ends - global::EB.Time.Now;
		if (num > 0)
		{
			return GarageUI.TOURNAMENT_STATUS.LIVE;
		}
		if (!latest.ended)
		{
			return GarageUI.TOURNAMENT_STATUS.CALCULATING_RESULTS;
		}
		if (latest.rank == -1)
		{
			return GarageUI.TOURNAMENT_STATUS.ENDED;
		}
		return GarageUI.TOURNAMENT_STATUS.ENDED;
	}

	// Token: 0x060011AE RID: 4526 RVA: 0x0006CAE8 File Offset: 0x0006ACE8
	private void UpdateDailyGoalBadge()
	{
		int num = global::ObjectivesManager.Instance.GetCompletedCount() - Profile.Instance.NewGoalsCompleted;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "DailyGoal_badge");
		UIPanel component = objectExactMatch.GetComponent<UIPanel>();
		UILabel component2 = Util.GetObjectExactMatch(objectExactMatch, "label_circle").GetComponent<UILabel>();
		component2.text = num.ToString();
		component.alpha = ((num <= 0) ? 0f : 1f);
	}

	// Token: 0x060011AF RID: 4527 RVA: 0x0006CB60 File Offset: 0x0006AD60
	private void UpdateTournamentCounter()
	{
		TournamentManager.TournamentInfo latest = TournamentManager.Instance.Latest;
		if (latest != null)
		{
			int num = Mathf.Max(0, latest.ends - global::EB.Time.Now);
			this._tournamentDescLabel.text = Localizer.FormatTime(num, true);
		}
	}

	// Token: 0x060011B0 RID: 4528 RVA: 0x0006CBA4 File Offset: 0x0006ADA4
	private GarageUI.MESSAGE_STATUS GetMessageStatus()
	{
		if (TournamentManager.Instance.MessageCount > 0)
		{
			return GarageUI.MESSAGE_STATUS.MESSAGE;
		}
		return GarageUI.MESSAGE_STATUS.NONE;
	}

	// Token: 0x060011B1 RID: 4529 RVA: 0x0006CBBC File Offset: 0x0006ADBC
	private void SetPrizeIcon()
	{
		GarageUI.PRIZE_STATUS status = GarageUI.PRIZE_STATUS.NONE;
		this._forceUpdate = true;
		TournamentManager.Instance.FetchPrizes(this._forceUpdate, SafeAction.Wrap(this, delegate
		{
			if (TournamentManager.Instance.PrizeCount > 0)
			{
				status = GarageUI.PRIZE_STATUS.PRIZE;
			}
			if (status == GarageUI.PRIZE_STATUS.PRIZE)
			{
				this._prizeBadge.Notifications = TournamentManager.Instance.PrizeCount;
				this._prizeIconTexture.alpha = 1f;
				this._prizeIconTexture.gameObject.collider.enabled = true;
			}
			else
			{
				this._prizeBadge.Notifications = 0;
				this._prizeIconTexture.alpha = 0.3f;
				this._prizeIconTexture.gameObject.collider.enabled = false;
			}
			this.SetMessageIcon();
			this.SetTrayNotifications();
		}));
		this._forceUpdate = false;
	}

	// Token: 0x060011B2 RID: 4530 RVA: 0x0006CC10 File Offset: 0x0006AE10
	private void SetMessageIcon()
	{
		GarageUI.MESSAGE_STATUS messageStatus = this.GetMessageStatus();
		if (messageStatus == GarageUI.MESSAGE_STATUS.MESSAGE)
		{
			this._messageIconTexture.alpha = 1f;
			this._messageIconTexture.gameObject.collider.enabled = true;
		}
		else
		{
			this._messageIconTexture.alpha = 0.3f;
			this._messageIconTexture.gameObject.collider.enabled = false;
		}
		this._messageBadge.Notifications = TournamentManager.Instance.MessageCount;
	}

	// Token: 0x060011B3 RID: 4531 RVA: 0x0006CC94 File Offset: 0x0006AE94
	private void SetTournmentIcon()
	{
		TournamentManager.Instance.Fetch(this._forceUpdate, SafeAction.Wrap(this, delegate
		{
			Coroutines.ClearInterval(GarageUI._tournamentUpdate);
			GarageUI.TOURNAMENT_STATUS tournamentStatus = this.GetTournamentStatus();
			if (GarageUI._tournmentStatus != tournamentStatus)
			{
				GarageUI._tournmentStatus = tournamentStatus;
				switch (GarageUI._tournmentStatus)
				{
				case GarageUI.TOURNAMENT_STATUS.NONE:
					this._tournmentBadge.Notifications = 0;
					this._tournamentIconTexture.gameObject.collider.enabled = false;
					this._tournamentIconTexture.alpha = 0.3f;
					break;
				case GarageUI.TOURNAMENT_STATUS.LIVE:
					this._tournmentBadge.Notifications = 1;
					this._tournamentIconTexture.gameObject.collider.enabled = true;
					this._tournamentIconTexture.alpha = 1f;
					break;
				case GarageUI.TOURNAMENT_STATUS.CALCULATING_RESULTS:
					this._tournmentBadge.Notifications = 1;
					this._tournamentIconTexture.gameObject.collider.enabled = true;
					this._tournamentIconTexture.alpha = 1f;
					break;
				case GarageUI.TOURNAMENT_STATUS.ENDED:
					this._tournmentBadge.Notifications = 0;
					this._tournamentIconTexture.gameObject.collider.enabled = true;
					this._tournamentIconTexture.alpha = 1f;
					break;
				}
			}
			this.SetPrizeIcon();
		}));
		this._forceUpdate = false;
	}

	// Token: 0x060011B4 RID: 4532 RVA: 0x0006CCC0 File Offset: 0x0006AEC0
	private void OnTabClicked(GameObject caller)
	{
		this.EnableGlow(caller.transform.parent.gameObject);
		ScreenManager.OpenWebView(ScreenManager.PageType.TournamentInfo, false);
		this._tournmentBadge.Notifications = 0;
		this.SetTrayNotifications();
	}

	// Token: 0x060011B5 RID: 4533 RVA: 0x0006CCFC File Offset: 0x0006AEFC
	private void OnPrizeTabClicked(GameObject caller)
	{
		this.EnableGlow(caller.transform.parent.gameObject);
		ScreenManager.OpenWebView(ScreenManager.PageType.Prizes, false);
		this._prizeBadge.Notifications = 0;
		this.SetTrayNotifications();
	}

	// Token: 0x060011B6 RID: 4534 RVA: 0x0006CD38 File Offset: 0x0006AF38
	private void OnMessageTabClicked(GameObject caller)
	{
		this.EnableGlow(caller.transform.parent.gameObject);
		ScreenManager.OpenWebView(ScreenManager.PageType.Messages, false);
		this._messageBadge.Notifications = 0;
		this.SetTrayNotifications();
	}

	// Token: 0x060011B7 RID: 4535 RVA: 0x0006CD74 File Offset: 0x0006AF74
	private void OnDailyRewardTabClicked(GameObject caller)
	{
		this.EnableGlow(caller.transform.parent.gameObject);
		ScreenManager.Instance.OpenPopup("DailyRewardUI", true);
	}

	// Token: 0x060011B8 RID: 4536 RVA: 0x0006CDA8 File Offset: 0x0006AFA8
	private void OnRaceWarsChallengeClosed()
	{
		NGUITools.SetActive(this._raceWarsTimerObj, true);
	}

	// Token: 0x060011B9 RID: 4537 RVA: 0x0006CDB8 File Offset: 0x0006AFB8
	private void ReleaseTexture()
	{
		foreach (string text in this.texturesLoaded)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x060011BA RID: 4538 RVA: 0x0006CE24 File Offset: 0x0006B024
	private void OnDestroy()
	{
		Coroutines.ClearInterval(GarageUI._tournamentUpdate);
		this.ReleaseTexture();
		if (Device.MobilePlatform != "amazonapp")
		{
			PlayGamesPlatform.Instance.UnregisterRevokeCallback();
		}
		OpenXManager.Instance.CreateInterstitial(Tuning.Instance.OpenXHostNameAndroid, Tuning.Instance.OpenXAdIdAndroidLandscape, Tuning.Instance.OpenXAdIdAndroidLandscape, 0.6f, ClosePosition.SCREEN_TOP_RIGHT);
	}

	// Token: 0x060011BB RID: 4539 RVA: 0x0006CE90 File Offset: 0x0006B090
	private void UpdateMessageBadge()
	{
		int num = GameCenterChallengeManager.Instance.ActiveChallengeData.Count;
		if (num > 0)
		{
			NGUITools.SetActive(this._badgeObj, true);
			num = Mathf.Min(99, num);
			UIUtils.SetLabelContents(this._badgeObj, "label_circle", num.ToString());
		}
		else
		{
			NGUITools.SetActive(this._badgeObj, false);
		}
	}

	// Token: 0x060011BC RID: 4540 RVA: 0x0006CEF4 File Offset: 0x0006B0F4
	private void OnInboxClicked(GameObject caller)
	{
		ScreenManager.Instance.OpenPopup("GameCenterChallengeActiveChallengesUI", true);
	}

	// Token: 0x060011BD RID: 4541 RVA: 0x0006CF08 File Offset: 0x0006B108
	private bool ShouldShowTrialPay()
	{
		return (Tuning.Instance.EnableTrialPay && this.TrialPayCheckRevenue() && this.TrialPayCheckCohortDate() && this.TrialPayCheckCountry() && TutorialManager.Instance.IsTutorialCompleted()) || GarageUI.debugForceShowTrialPay;
	}

	// Token: 0x060011BE RID: 4542 RVA: 0x0006CF64 File Offset: 0x0006B164
	private void ShowControls()
	{
		global::EB.Debug.LogError(string.Concat(new object[]
		{
			"TODO-moko: show control",
			EBGamepad.Instance.GamepadType,
			" = ",
			EBGamepad.Instance.GamepadType.ToString()
		}), new object[0]);
		if (EBGamepad.Instance.GamepadType == EBGamepad.GAMEPAD_TYPE.KEYBOARD)
		{
			ScreenManager.Instance.OpenPopup("KeyboardControlsUI", true);
		}
		else
		{
			ScreenManager.Instance.OpenPopup("ControlsUI", true);
		}
	}

	// Token: 0x060011BF RID: 4543 RVA: 0x0006CFF8 File Offset: 0x0006B1F8
	private bool TrialPayCheckRevenue()
	{
		return Hub.Instance.LoginManager.LocalUser.Revenue == 0;
	}

	// Token: 0x060011C0 RID: 4544 RVA: 0x0006D01C File Offset: 0x0006B21C
	private bool TrialPayCheckCountry()
	{
		string text = global::EB.Version.GetCountry().ToString().ToLower();
		char[] array = new char[] { ',' };
		string[] array2 = Tuning.Instance.TrialPayCountries.Split(array, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text2 in array2)
		{
			if (text2.ToLower().Equals("all") || text2.ToLower().Equals(text))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060011C1 RID: 4545 RVA: 0x0006D0A8 File Offset: 0x0006B2A8
	private bool TrialPayCheckCohortDate()
	{
		return global::EB.Time.Now - Hub.Instance.LoginManager.LocalUser.CohortDate > Tuning.Instance.TrialPayTime;
	}

	// Token: 0x060011C2 RID: 4546 RVA: 0x0006D0DC File Offset: 0x0006B2DC
	private bool ShouldShowChartboost()
	{
		return Tuning.Instance.EnableChartboost && !GarageUI._initialLoad && TutorialManager.Instance.IsTutorialCompleted();
	}

	// Token: 0x060011C3 RID: 4547 RVA: 0x0006D110 File Offset: 0x0006B310
	private void SetTrayNotifications()
	{
		this._mainTrayBadge.Notifications = this._messageBadge.Notifications + this._prizeBadge.Notifications + this._tournmentBadge.Notifications;
	}

	// Token: 0x060011C4 RID: 4548 RVA: 0x0006D14C File Offset: 0x0006B34C
	private IEnumerator OpenTrayOnFirstLoad()
	{
		this.OnTrayMenuClicked(base.gameObject);
		yield return new WaitForSeconds(Tuning.Instance.GarageTrayOpenSeconds);
		if (this._trayMenuOpen)
		{
			this.OnTrayMenuClicked(base.gameObject);
		}
		yield break;
	}

	// Token: 0x060011C5 RID: 4549 RVA: 0x0006D168 File Offset: 0x0006B368
	private void EnableGlow(GameObject parent)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(parent, "glow");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, true);
		}
		base.StartCoroutine(this.DisableAfterSeconds(objectExactMatch, 1f));
	}

	// Token: 0x060011C6 RID: 4550 RVA: 0x0006D1A8 File Offset: 0x0006B3A8
	private IEnumerator DisableAfterSeconds(GameObject aGameObject, float seconds)
	{
		yield return new WaitForSeconds(seconds);
		if (aGameObject != null)
		{
			NGUITools.SetActive(aGameObject, false);
		}
		yield break;
	}

	// Token: 0x04001180 RID: 4480
	private const int HOLIDAY_HOOD_DECAL_HASH = -1444774063;

	// Token: 0x04001181 RID: 4481
	private const int HOLIDAY_BODY_DECAL_HASH = -1444774062;

	// Token: 0x04001182 RID: 4482
	private Dictionary<GarageUI.TOURNAMENT_STATUS, Vector3> _tournamentTabLocations = new Dictionary<GarageUI.TOURNAMENT_STATUS, Vector3>
	{
		{
			GarageUI.TOURNAMENT_STATUS.NONE,
			new Vector3(210f, 36f, 0f)
		},
		{
			GarageUI.TOURNAMENT_STATUS.LIVE,
			new Vector3(-35f, 36f, 0f)
		},
		{
			GarageUI.TOURNAMENT_STATUS.CALCULATING_RESULTS,
			new Vector3(-156f, 36f, 0f)
		},
		{
			GarageUI.TOURNAMENT_STATUS.ENDED,
			new Vector3(70f, 36f, 0f)
		}
	};

	// Token: 0x04001183 RID: 4483
	private GameObject _tournamentSliderGameObj;

	// Token: 0x04001184 RID: 4484
	private GameObject _tournamentTabGameObj;

	// Token: 0x04001185 RID: 4485
	private GameObject _trialSliderGameObj;

	// Token: 0x04001186 RID: 4486
	private UIButton _tournamentButton;

	// Token: 0x04001187 RID: 4487
	private UITexture _tournamentBgTexture;

	// Token: 0x04001188 RID: 4488
	private UITexture _tournamentIconTexture;

	// Token: 0x04001189 RID: 4489
	private UILabel _tournamentTitleLabel;

	// Token: 0x0400118A RID: 4490
	private UILabel _tournamentDescLabel;

	// Token: 0x0400118B RID: 4491
	private Dictionary<GarageUI.PRIZE_STATUS, Vector3> _prizeTabLocations = new Dictionary<GarageUI.PRIZE_STATUS, Vector3>
	{
		{
			GarageUI.PRIZE_STATUS.NONE,
			new Vector3(210f, 110f, 0f)
		},
		{
			GarageUI.PRIZE_STATUS.PRIZE,
			new Vector3(70f, 110f, 0f)
		}
	};

	// Token: 0x0400118C RID: 4492
	private Dictionary<GarageUI.MESSAGE_STATUS, Vector3> _messageTabLocations = new Dictionary<GarageUI.MESSAGE_STATUS, Vector3>
	{
		{
			GarageUI.MESSAGE_STATUS.NONE,
			new Vector3(210f, 184f, 0f)
		},
		{
			GarageUI.MESSAGE_STATUS.MESSAGE,
			new Vector3(70f, 184f, 0f)
		}
	};

	// Token: 0x0400118D RID: 4493
	private Dictionary<GarageUI.TRIAL_PLAY_STATUS, Vector3> _trialTabLocations = new Dictionary<GarageUI.TRIAL_PLAY_STATUS, Vector3>
	{
		{
			GarageUI.TRIAL_PLAY_STATUS.HIDE,
			new Vector3(220f, 0f, 0f)
		},
		{
			GarageUI.TRIAL_PLAY_STATUS.SHOW,
			new Vector3(-95f, 0f, 0f)
		},
		{
			GarageUI.TRIAL_PLAY_STATUS.SHOW_SALE_ON,
			new Vector3(-95f, -45f, 0f)
		}
	};

	// Token: 0x0400118E RID: 4494
	private UIButton _prizeButton;

	// Token: 0x0400118F RID: 4495
	private UITexture _prizeIconTexture;

	// Token: 0x04001190 RID: 4496
	private UIButton _messageButton;

	// Token: 0x04001191 RID: 4497
	private UITexture _messageIconTexture;

	// Token: 0x04001192 RID: 4498
	private UITexture _motdIconTexture;

	// Token: 0x04001193 RID: 4499
	private UITexture _gamecenterIconTexture;

	// Token: 0x04001194 RID: 4500
	private UITexture _leaderboardsIconTexture;

	// Token: 0x04001195 RID: 4501
	private UITexture _achievementsIconTexture;

	// Token: 0x04001196 RID: 4502
	private UITexture _challengesIconTexture;

	// Token: 0x04001197 RID: 4503
	private UITexture _gachaIconTexture;

	// Token: 0x04001198 RID: 4504
	private UITexture _trayMenuIconTexture;

	// Token: 0x04001199 RID: 4505
	private UITexture _dailyGoalTexture;

	// Token: 0x0400119A RID: 4506
	private UIButton _loginRewardButton;

	// Token: 0x0400119B RID: 4507
	private UITexture _loginRewardIconTexture;

	// Token: 0x0400119C RID: 4508
	private GameObject _badgeObj;

	// Token: 0x0400119D RID: 4509
	private GameObject _raceWarsInfoTab;

	// Token: 0x0400119E RID: 4510
	private GameObject _raceWarsTimerObj;

	// Token: 0x0400119F RID: 4511
	private UITutorialArrow _gachaArrow;

	// Token: 0x040011A0 RID: 4512
	private bool _trayMenuOpen;

	// Token: 0x040011A1 RID: 4513
	private NotificationBadge _messageBadge;

	// Token: 0x040011A2 RID: 4514
	private NotificationBadge _prizeBadge;

	// Token: 0x040011A3 RID: 4515
	private NotificationBadge _tournmentBadge;

	// Token: 0x040011A4 RID: 4516
	private NotificationBadge _mainTrayBadge;

	// Token: 0x040011A5 RID: 4517
	private List<string> texturesLoaded = new List<string>();

	// Token: 0x040011A6 RID: 4518
	private bool _motdOnDemand;

	// Token: 0x040011A7 RID: 4519
	public static bool debugForceShowTrialPay;

	// Token: 0x040011A8 RID: 4520
	private static bool _initialLoad = true;

	// Token: 0x040011A9 RID: 4521
	private bool _shouldGoToMap;

	// Token: 0x040011AA RID: 4522
	private bool _shouldShowObjectives;

	// Token: 0x040011AB RID: 4523
	private static GarageUI.TOURNAMENT_STATUS _tournmentStatus;

	// Token: 0x040011AC RID: 4524
	public float trayMenuDeltaY = 500f;

	// Token: 0x040011AD RID: 4525
	public float gameCenterDeltaY_iOS = 290f;

	// Token: 0x040011AE RID: 4526
	public float gameCenterDeltaY_Android = 220f;

	// Token: 0x040011AF RID: 4527
	private static object _tournamentUpdate;

	// Token: 0x040011B0 RID: 4528
	private bool _forceUpdate;

	// Token: 0x0200027F RID: 639
	public enum TOURNAMENT_STATUS
	{
		// Token: 0x040011B3 RID: 4531
		NONE,
		// Token: 0x040011B4 RID: 4532
		LIVE,
		// Token: 0x040011B5 RID: 4533
		CALCULATING_RESULTS,
		// Token: 0x040011B6 RID: 4534
		ENDED
	}

	// Token: 0x02000280 RID: 640
	public enum PRIZE_STATUS
	{
		// Token: 0x040011B8 RID: 4536
		NONE,
		// Token: 0x040011B9 RID: 4537
		PRIZE
	}

	// Token: 0x02000281 RID: 641
	public enum MESSAGE_STATUS
	{
		// Token: 0x040011BB RID: 4539
		NONE,
		// Token: 0x040011BC RID: 4540
		MESSAGE
	}

	// Token: 0x02000282 RID: 642
	public enum TRIAL_PLAY_STATUS
	{
		// Token: 0x040011BE RID: 4542
		HIDE,
		// Token: 0x040011BF RID: 4543
		SHOW,
		// Token: 0x040011C0 RID: 4544
		SHOW_SALE_ON
	}
}
