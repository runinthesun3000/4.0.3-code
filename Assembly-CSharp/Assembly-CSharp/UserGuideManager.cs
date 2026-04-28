using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000202 RID: 514
public class UserGuideManager : MonoBehaviour
{
	// Token: 0x17000242 RID: 578
	// (get) Token: 0x06000D65 RID: 3429 RVA: 0x0004ECF8 File Offset: 0x0004CEF8
	// (set) Token: 0x06000D66 RID: 3430 RVA: 0x0004ED00 File Offset: 0x0004CF00
	public static UserGuideManager Instance { get; private set; }

	// Token: 0x06000D67 RID: 3431 RVA: 0x0004ED08 File Offset: 0x0004CF08
	public void Awake()
	{
		UserGuideManager.Instance = this;
	}

	// Token: 0x06000D68 RID: 3432 RVA: 0x0004ED10 File Offset: 0x0004CF10
	private void Start()
	{
		this.UpdateRacesPlayedAtLastSuggestion();
	}

	// Token: 0x17000243 RID: 579
	// (get) Token: 0x06000D69 RID: 3433 RVA: 0x0004ED18 File Offset: 0x0004CF18
	// (set) Token: 0x06000D6A RID: 3434 RVA: 0x0004ED20 File Offset: 0x0004CF20
	public bool CanDisplay
	{
		get
		{
			return this._canDisplay;
		}
		set
		{
			this._canDisplay = value;
		}
	}

	// Token: 0x17000244 RID: 580
	// (get) Token: 0x06000D6B RID: 3435 RVA: 0x0004ED2C File Offset: 0x0004CF2C
	// (set) Token: 0x06000D6C RID: 3436 RVA: 0x0004ED44 File Offset: 0x0004CF44
	public bool ShouldStayInGarage
	{
		get
		{
			if (this._stayInGarage)
			{
				this._stayInGarage = false;
				return true;
			}
			return false;
		}
		set
		{
			this._stayInGarage = value;
		}
	}

	// Token: 0x06000D6D RID: 3437 RVA: 0x0004ED50 File Offset: 0x0004CF50
	public bool StartGuideOnLossRestart(global::EB.Action del)
	{
		if (!Tuning.Instance.UserGuideEnabled)
		{
			return false;
		}
		if (!this._canDisplay || !TutorialManager.Instance.IsTutorialCompleted())
		{
			return false;
		}
		if (RaceManager.Instance.HasPlayerWon())
		{
			return false;
		}
		if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
		{
			return false;
		}
		if (Profile.Instance.Energy <= 0)
		{
			return false;
		}
		UserGuideManager.PromptType promptType;
		if (!this.CurrentPhaseConditionsAreMet(out promptType))
		{
			return false;
		}
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.JustFinishedRaceId);
		CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = CarDB.ENGINE_UPGRADE_CATEGORY.BODY;
		int num = -1;
		bool flag;
		if (raceDB.RaceType == RaceDB.RACE_TYPE.DRAG)
		{
			flag = this.GetRecommendedUpgrade(Tuning.Instance.UserGuideDragUpgradeParts, ref engine_UPGRADE_CATEGORY, ref num);
			if (!flag)
			{
				flag = this.GetRecommendedUpgrade(Tuning.Instance.UserGuideDriftUpgradeParts, ref engine_UPGRADE_CATEGORY, ref num);
			}
		}
		else
		{
			flag = this.GetRecommendedUpgrade(Tuning.Instance.UserGuideDriftUpgradeParts, ref engine_UPGRADE_CATEGORY, ref num);
			if (!flag)
			{
				flag = this.GetRecommendedUpgrade(Tuning.Instance.UserGuideDragUpgradeParts, ref engine_UPGRADE_CATEGORY, ref num);
			}
		}
		if (flag)
		{
			this._onLossRestartCancel = del;
			this.AddDisplayedGuideText(engine_UPGRADE_CATEGORY, num);
			this._canDisplay = false;
			this.DisplayPopup(engine_UPGRADE_CATEGORY, num + 1, promptType);
			return true;
		}
		return false;
	}

	// Token: 0x06000D6E RID: 3438 RVA: 0x0004EE8C File Offset: 0x0004D08C
	private bool GetRecommendedUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY[] userGuideUpgradeParts, ref CarDB.ENGINE_UPGRADE_CATEGORY recommendedUpgrade, ref int nextUpgradeLevel)
	{
		recommendedUpgrade = userGuideUpgradeParts[0];
		bool flag = false;
		foreach (CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY in userGuideUpgradeParts)
		{
			int upgrade = Profile.Instance.Recipe.GetUpgrade(engine_UPGRADE_CATEGORY);
			if (upgrade < CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL)
			{
				if (!this.AlreadyDisplayedGuide(engine_UPGRADE_CATEGORY, upgrade + 1))
				{
					if (this.IsUnlocked(engine_UPGRADE_CATEGORY, upgrade + 1))
					{
						if (!this.IsWaitingForDelivery(engine_UPGRADE_CATEGORY))
						{
							if (engine_UPGRADE_CATEGORY == recommendedUpgrade)
							{
								flag = true;
								nextUpgradeLevel = Profile.Instance.Recipe.GetUpgrade(recommendedUpgrade) + 1;
							}
							if (upgrade < Profile.Instance.Recipe.GetUpgrade(recommendedUpgrade) || this.AlreadyDisplayedGuide(recommendedUpgrade, Profile.Instance.Recipe.GetUpgrade(recommendedUpgrade) + 1) || !this.IsUnlocked(recommendedUpgrade, Profile.Instance.Recipe.GetUpgrade(recommendedUpgrade) + 1))
							{
								recommendedUpgrade = engine_UPGRADE_CATEGORY;
								nextUpgradeLevel = Profile.Instance.Recipe.GetUpgrade(recommendedUpgrade) + 1;
								flag = true;
							}
						}
					}
				}
			}
		}
		return flag;
	}

	// Token: 0x06000D6F RID: 3439 RVA: 0x0004EFAC File Offset: 0x0004D1AC
	private bool GetAffordedRecommendedUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY[] userGuideUpgradeParts, CarEngineUpgrade carEngineUpgrade, int minUpgradeLevel, ref CarDB.ENGINE_UPGRADE_CATEGORY recommendedUpgrade, ref int nextUpgradeLevel)
	{
		recommendedUpgrade = userGuideUpgradeParts[0];
		foreach (CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY in userGuideUpgradeParts)
		{
			int upgrade = Profile.Instance.Recipe.GetUpgrade(engine_UPGRADE_CATEGORY);
			if (upgrade < CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL && upgrade >= minUpgradeLevel)
			{
				if (!this.AlreadyDisplayedGuide(engine_UPGRADE_CATEGORY, upgrade + 1))
				{
					if (this.IsUnlocked(engine_UPGRADE_CATEGORY, upgrade + 1))
					{
						if (!this.IsWaitingForDelivery(engine_UPGRADE_CATEGORY))
						{
							CarEngineUpgrade.UpgradeAttributes upgradeAttributes = carEngineUpgrade.GetUpgradeDetails(engine_UPGRADE_CATEGORY, upgrade + 1) as CarEngineUpgrade.UpgradeAttributes;
							int softCurrency = upgradeAttributes.GetSoftCurrency(Profile.Instance.Recipe.CarClass, upgrade + 1, 0f);
							int hardCurrency = upgradeAttributes.GetHardCurrency(Profile.Instance.Recipe.CarClass, upgrade + 1, 0f);
							if (upgradeAttributes.BaseSoftCurrency != -1f && Profile.Instance.SoftCurrency >= softCurrency)
							{
								recommendedUpgrade = engine_UPGRADE_CATEGORY;
								nextUpgradeLevel = upgrade + 1;
								return true;
							}
							if (upgradeAttributes.BaseHardCurrency != -1f && Profile.Instance.HardCurrency >= hardCurrency)
							{
								recommendedUpgrade = engine_UPGRADE_CATEGORY;
								nextUpgradeLevel = upgrade + 1;
								return true;
							}
						}
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000D70 RID: 3440 RVA: 0x0004F0E8 File Offset: 0x0004D2E8
	public bool StartGuideInGarage()
	{
		if (RaceManager.Instance == null)
		{
			return false;
		}
		this._onLossRestartCancel = null;
		if (RaceManager.Instance.HasPlayerWon())
		{
			return this.StartGuideOnWon();
		}
		return this.StartGuideOnLoss();
	}

	// Token: 0x06000D71 RID: 3441 RVA: 0x0004F12C File Offset: 0x0004D32C
	private bool StartGuideOnLoss()
	{
		if (!Tuning.Instance.UserGuideEnabled)
		{
			return false;
		}
		if (!this._canDisplay || !TutorialManager.Instance.IsTutorialCompleted())
		{
			return false;
		}
		if (RaceManager.Instance.HasPlayerWon())
		{
			return false;
		}
		if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
		{
			return false;
		}
		UserGuideManager.PromptType promptType;
		if (!this.CurrentPhaseConditionsAreMet(out promptType))
		{
			return false;
		}
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject == null)
		{
			return false;
		}
		CarEngineUpgrade componentInChildren = gameObject.GetComponentInChildren<CarEngineUpgrade>();
		if (componentInChildren == null)
		{
			return false;
		}
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.JustFinishedRaceId);
		CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = CarDB.ENGINE_UPGRADE_CATEGORY.BODY;
		int num = -1;
		bool flag = false;
		if (raceDB != null)
		{
			if (raceDB.RaceType == RaceDB.RACE_TYPE.DRAG)
			{
				flag = this.GetAffordedRecommendedUpgrade(Tuning.Instance.UserGuideDragUpgradeParts, componentInChildren, -1, ref engine_UPGRADE_CATEGORY, ref num);
				if (!flag)
				{
					flag = this.GetAffordedRecommendedUpgrade(Tuning.Instance.UserGuideDriftUpgradeParts, componentInChildren, -1, ref engine_UPGRADE_CATEGORY, ref num);
				}
			}
			else
			{
				flag = this.GetAffordedRecommendedUpgrade(Tuning.Instance.UserGuideDriftUpgradeParts, componentInChildren, -1, ref engine_UPGRADE_CATEGORY, ref num);
				if (!flag)
				{
					flag = this.GetAffordedRecommendedUpgrade(Tuning.Instance.UserGuideDragUpgradeParts, componentInChildren, -1, ref engine_UPGRADE_CATEGORY, ref num);
				}
			}
		}
		if (flag)
		{
			this.AddDisplayedGuideText(engine_UPGRADE_CATEGORY, num);
			this._canDisplay = false;
			this.DisplayPopup(engine_UPGRADE_CATEGORY, num + 1, promptType);
			return true;
		}
		return false;
	}

	// Token: 0x06000D72 RID: 3442 RVA: 0x0004F290 File Offset: 0x0004D490
	private bool StartGuideOnWon()
	{
		if (!Tuning.Instance.UserGuideEnabled)
		{
			return false;
		}
		if (!this._canDisplay || !TutorialManager.Instance.IsTutorialCompleted())
		{
			return false;
		}
		if (!RaceManager.Instance.HasPlayerWon())
		{
			return false;
		}
		if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
		{
			return false;
		}
		if (this.BossPinkSlipRaceAvailable())
		{
			return false;
		}
		UserGuideManager.PromptType promptType;
		if (!this.CurrentPhaseConditionsAreMet(out promptType))
		{
			return false;
		}
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject == null)
		{
			return false;
		}
		CarEngineUpgrade componentInChildren = gameObject.GetComponentInChildren<CarEngineUpgrade>();
		if (componentInChildren == null)
		{
			return false;
		}
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.JustFinishedRaceId);
		CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = CarDB.ENGINE_UPGRADE_CATEGORY.BODY;
		int num = -1;
		int num2 = ((!Profile.Instance.IsRaceWon(Tuning.Instance.UserGuideAlwaysPromptUntilRaceId)) ? (-1) : 0);
		bool affordedRecommendedUpgrade = this.GetAffordedRecommendedUpgrade(Tuning.Instance.UserGuideOveralPartPriorityOrder, componentInChildren, num2, ref engine_UPGRADE_CATEGORY, ref num);
		if (affordedRecommendedUpgrade)
		{
			this.AddDisplayedGuideText(engine_UPGRADE_CATEGORY, num);
			this._canDisplay = false;
			this.DisplayPopup(engine_UPGRADE_CATEGORY, num + 1, promptType);
			return true;
		}
		return false;
	}

	// Token: 0x06000D73 RID: 3443 RVA: 0x0004F3B8 File Offset: 0x0004D5B8
	private bool BossPinkSlipRaceAvailable()
	{
		foreach (object obj in Enum.GetValues(typeof(MapManager.Class)))
		{
			MapManager.Class @class = (MapManager.Class)((int)obj);
			if ((float)(Profile.Instance.GetBossPinkSlipExpiryTime(@class) - global::EB.Time.Now) > 0f)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000D74 RID: 3444 RVA: 0x0004F450 File Offset: 0x0004D650
	public void ResetDisplayedGuideList()
	{
		this._displayedGuide.Clear();
	}

	// Token: 0x06000D75 RID: 3445 RVA: 0x0004F460 File Offset: 0x0004D660
	private bool AlreadyDisplayedGuide(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeLevel)
	{
		return this._displayedGuide.Contains(this.GetDisplayedGuideText(category, upgradeLevel));
	}

	// Token: 0x06000D76 RID: 3446 RVA: 0x0004F478 File Offset: 0x0004D678
	private string GetDisplayedGuideText(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeLevel)
	{
		return string.Concat(new object[]
		{
			CarDB.GetCarMetaData(Profile.Instance.ActiveRecipeHash).name,
			"_",
			category,
			"_",
			upgradeLevel
		});
	}

	// Token: 0x06000D77 RID: 3447 RVA: 0x0004F4CC File Offset: 0x0004D6CC
	private bool IsUnlocked(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeLevel)
	{
		return upgradeLevel < Tuning.Instance.LockedUpgradeIndex || UnlocksManager.Instance.IsUnlocked("ID_UI_REWARD_" + category.ToString() + "_UPGRADE_" + (upgradeLevel + 1).ToString());
	}

	// Token: 0x06000D78 RID: 3448 RVA: 0x0004F51C File Offset: 0x0004D71C
	private void AddDisplayedGuideText(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeLevel)
	{
		if (this.AlreadyDisplayedGuide(category, upgradeLevel))
		{
			return;
		}
		this._displayedGuide.Add(this.GetDisplayedGuideText(category, upgradeLevel));
	}

	// Token: 0x06000D79 RID: 3449 RVA: 0x0004F540 File Offset: 0x0004D740
	private void DisplayPopup(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeLevel, UserGuideManager.PromptType promptType)
	{
		UserGuideUpgradeUI component = ScreenManager.Instance.OpenPopup("UserGuideUpgradeUI", true).GetComponent<UserGuideUpgradeUI>();
		if (component != null)
		{
			string @string = Localizer.GetString("ID_UI_PERF_UPGRADE_" + category.ToString());
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			if (promptType == UserGuideManager.PromptType.HavingTrouble)
			{
				text = "ID_UI_GUIDE_SHOULD_UPGRADE";
				text3 = "ID_UI_PURCHASE_CONFIRM_DELIVER_DELIVERED_SHOW";
				string text4 = string.Empty;
				RaceDB.RACE_TYPE raceType = RaceManager.Instance.RaceData.RaceType;
				if (raceType != RaceDB.RACE_TYPE.DRAG)
				{
					if (raceType != RaceDB.RACE_TYPE.DRIFT)
					{
						text4 = Localizer.GetString("ID_UI_GUIDE_HAVING_TROUBLE");
					}
					else
					{
						text4 = Localizer.GetString("ID_UI_GUIDE_HAVING_TROUBLE_DRIFT");
					}
				}
				else
				{
					text4 = Localizer.GetString("ID_UI_GUIDE_HAVING_TROUBLE_DRAG");
				}
				text2 = Localizer.Format(text, new object[]
				{
					text4,
					@string,
					this.GetPartDescription(category)
				});
			}
			else if (promptType == UserGuideManager.PromptType.YouCanAfford)
			{
				text = "ID_UI_GUIDE_SHOULD_AFFORD";
				text3 = "ID_UI_GARAGE_PARTS";
				text2 = Localizer.Format(text, new object[]
				{
					@string,
					this.GetPartDescription(category)
				});
			}
			component.SetUpgradeLevel(true, upgradeLevel);
			component.SetParameters("ID_UI_UPGRADE", @string, text2, this.GetThumbnailPath(category), 0, PopupScript.POPUP_TYPE.OK_CANCEL, text3, "ID_UI_BEGINNERSALE_NO_THANKS", delegate(PopupScript.CALLBACK_BUTTON pressedButton)
			{
				if (pressedButton == PopupScript.CALLBACK_BUTTON.OK)
				{
					this._mustLoadPerformanceUpgradeScreen = true;
					this._recommendedEngineUpgrade = category;
					if (ScreenManager.Instance.IsScreenOpen("GarageUI"))
					{
						ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", false);
						UICameraController.Instance.SelectionMade("PERFORMANCE");
					}
					else
					{
						Setup.Instance.LoadMainScene();
					}
				}
				else if (this._onLossRestartCancel != null)
				{
					this._onLossRestartCancel();
				}
			});
		}
	}

	// Token: 0x06000D7A RID: 3450 RVA: 0x0004F6C8 File Offset: 0x0004D8C8
	public void SetPerformanceUpgradeScreenLoaded()
	{
		this._mustLoadPerformanceUpgradeScreen = false;
	}

	// Token: 0x06000D7B RID: 3451 RVA: 0x0004F6D4 File Offset: 0x0004D8D4
	public bool MustLoadPerformanceUpgrade()
	{
		return this._mustLoadPerformanceUpgradeScreen;
	}

	// Token: 0x06000D7C RID: 3452 RVA: 0x0004F6DC File Offset: 0x0004D8DC
	public CarDB.ENGINE_UPGRADE_CATEGORY GetRecommendedEngineUpgrade()
	{
		return this._recommendedEngineUpgrade;
	}

	// Token: 0x06000D7D RID: 3453 RVA: 0x0004F6E4 File Offset: 0x0004D8E4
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

	// Token: 0x06000D7E RID: 3454 RVA: 0x0004F720 File Offset: 0x0004D920
	private bool IsWaitingForDelivery(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		int num = Profile.Instance.Recipe._upgradeTimesList[(int)engineUpgradeCategory];
		return num != 0 && global::EB.Time.Now < num;
	}

	// Token: 0x06000D7F RID: 3455 RVA: 0x0004F750 File Offset: 0x0004D950
	private string GetPartDescription(CarDB.ENGINE_UPGRADE_CATEGORY category)
	{
		switch (category)
		{
		case CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE:
			return Localizer.GetString("ID_UI_GUIDE_ENGINE");
		case CarDB.ENGINE_UPGRADE_CATEGORY.INTAKE:
			return Localizer.GetString("ID_UI_GUIDE_INTAKE");
		case CarDB.ENGINE_UPGRADE_CATEGORY.EXHAUST:
			return Localizer.GetString("ID_UI_GUIDE_EXHAUST");
		case CarDB.ENGINE_UPGRADE_CATEGORY.GEARBOX:
			return Localizer.GetString("ID_UI_GUIDE_GEARBOX");
		case CarDB.ENGINE_UPGRADE_CATEGORY.FLYWHEEL:
			return Localizer.GetString("ID_UI_GUIDE_FLYWHEEL");
		case CarDB.ENGINE_UPGRADE_CATEGORY.TIRES:
			return Localizer.GetString("ID_UI_GUIDE_TIRES");
		case CarDB.ENGINE_UPGRADE_CATEGORY.BODY:
			return Localizer.GetString("ID_UI_GUIDE_BODY");
		case CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS:
			return Localizer.GetString("ID_UI_GUIDE_NITROUS");
		case CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION:
			return Localizer.GetString("ID_UI_GUIDE_SUSPENSION");
		default:
			global::EB.Debug.LogError("Could not find string ID for category {0}!", new object[] { category.ToString() });
			return string.Empty;
		}
	}

	// Token: 0x06000D80 RID: 3456 RVA: 0x0004F814 File Offset: 0x0004DA14
	private bool CurrentPhaseConditionsAreMet(out UserGuideManager.PromptType promptType)
	{
		promptType = UserGuideManager.PromptType.Null;
		if (this.DoFirstDragLossPrompt() || this.DoFirstDriftLossPrompt())
		{
			promptType = UserGuideManager.PromptType.HavingTrouble;
			return true;
		}
		switch (this.GetCurrentPhase())
		{
		case 0:
			return this.PhaseZeroConditions(ref promptType);
		case 1:
			return this.PhaseOneConditions(ref promptType);
		case 2:
			return this.PhaseTwoConditions(ref promptType);
		case 3:
			return this.PhaseThreeConditions(ref promptType);
		default:
			return false;
		}
	}

	// Token: 0x06000D81 RID: 3457 RVA: 0x0004F884 File Offset: 0x0004DA84
	private bool PhaseZeroConditions(ref UserGuideManager.PromptType promptType)
	{
		if (this.GetRacesSinceLastSuggestion() == 2)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		return false;
	}

	// Token: 0x06000D82 RID: 3458 RVA: 0x0004F898 File Offset: 0x0004DA98
	private bool PhaseOneConditions(ref UserGuideManager.PromptType promptType)
	{
		if (!RaceManager.Instance.HasPlayerWon() && RaceManager.Instance.RaceData.raceMode == RaceDB.RACE_MODE.STORY && StatManager.Instance.GetStat(StatManager.STAT_TYPE.LOSSES) % 2f == 0f)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		if (this.GetRacesSinceLastSuggestion() == 3)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		return false;
	}

	// Token: 0x06000D83 RID: 3459 RVA: 0x0004F8FC File Offset: 0x0004DAFC
	private bool PhaseTwoConditions(ref UserGuideManager.PromptType promptType)
	{
		if (!RaceManager.Instance.HasPlayerWon() && StatManager.Instance.GetStat(StatManager.STAT_TYPE.LOSS_STREAK) % 3f == 0f)
		{
			promptType = UserGuideManager.PromptType.HavingTrouble;
			return true;
		}
		if (!RaceManager.Instance.HasPlayerWon() && StatManager.Instance.GetStat(StatManager.STAT_TYPE.LOSS_STREAK) % 2f == 0f)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		if (this.GetRacesSinceLastSuggestion() == 4)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		return false;
	}

	// Token: 0x06000D84 RID: 3460 RVA: 0x0004F97C File Offset: 0x0004DB7C
	private bool PhaseThreeConditions(ref UserGuideManager.PromptType promptType)
	{
		if (!RaceManager.Instance.HasPlayerWon() && StatManager.Instance.GetStat(StatManager.STAT_TYPE.LOSS_STREAK) % 5f == 0f)
		{
			promptType = UserGuideManager.PromptType.HavingTrouble;
			return true;
		}
		if (!RaceManager.Instance.HasPlayerWon() && StatManager.Instance.GetStat(StatManager.STAT_TYPE.LOSS_STREAK) % 3f == 0f)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		if (this.GetRacesSinceLastSuggestion() == 6)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		return false;
	}

	// Token: 0x06000D85 RID: 3461 RVA: 0x0004F9FC File Offset: 0x0004DBFC
	private bool DoFirstDragLossPrompt()
	{
		if (!UnlocksManager.Instance.IsUnlocked("tutorial_drag_upgrade"))
		{
			RaceDB.RaceData raceData = RaceManager.Instance.RaceData;
			if (raceData != null && !RaceManager.Instance.HasPlayerWon() && raceData.RaceType == RaceDB.RACE_TYPE.DRAG)
			{
				UnlocksManager.Instance.Unlock("tutorial_drag_upgrade");
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000D86 RID: 3462 RVA: 0x0004FA5C File Offset: 0x0004DC5C
	private bool DoFirstDriftLossPrompt()
	{
		if (!UnlocksManager.Instance.IsUnlocked("tutorial_drift_upgrade"))
		{
			RaceDB.RaceData raceData = RaceManager.Instance.RaceData;
			if (raceData != null && !RaceManager.Instance.HasPlayerWon() && raceData.RaceType == RaceDB.RACE_TYPE.DRIFT)
			{
				UnlocksManager.Instance.Unlock("tutorial_drift_upgrade");
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000D87 RID: 3463 RVA: 0x0004FABC File Offset: 0x0004DCBC
	private int GetCurrentPhase()
	{
		if (StatManager.Instance.GetStat(StatManager.STAT_TYPE.WINS) < 7f)
		{
			return 0;
		}
		if (!Profile.Instance.IsRaceWon("e_story_06"))
		{
			return 1;
		}
		if (!Profile.Instance.IsRaceWon("d_story_01"))
		{
			return 2;
		}
		return 3;
	}

	// Token: 0x06000D88 RID: 3464 RVA: 0x0004FB10 File Offset: 0x0004DD10
	private void UpdateRacesPlayedAtLastSuggestion()
	{
		this._racesPlayedAtLastSuggestion = (int)StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED);
	}

	// Token: 0x06000D89 RID: 3465 RVA: 0x0004FB24 File Offset: 0x0004DD24
	private int GetRacesSinceLastSuggestion()
	{
		return (int)StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED) - this._racesPlayedAtLastSuggestion;
	}

	// Token: 0x04000C18 RID: 3096
	private List<string> _displayedGuide = new List<string>();

	// Token: 0x04000C19 RID: 3097
	private bool _canDisplay;

	// Token: 0x04000C1A RID: 3098
	private bool _mustLoadPerformanceUpgradeScreen;

	// Token: 0x04000C1B RID: 3099
	private CarDB.ENGINE_UPGRADE_CATEGORY _recommendedEngineUpgrade;

	// Token: 0x04000C1C RID: 3100
	private global::EB.Action _onLossRestartCancel;

	// Token: 0x04000C1D RID: 3101
	private int _racesPlayedAtLastSuggestion;

	// Token: 0x04000C1E RID: 3102
	private bool _stayInGarage;

	// Token: 0x02000203 RID: 515
	private enum PromptType
	{
		// Token: 0x04000C21 RID: 3105
		Null,
		// Token: 0x04000C22 RID: 3106
		HavingTrouble,
		// Token: 0x04000C23 RID: 3107
		YouCanAfford
	}
}
