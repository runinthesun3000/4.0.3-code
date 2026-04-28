using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using GooglePlayGames;
using UnityEngine;

// Token: 0x020001E7 RID: 487
public class AchievementManager : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x170001F3 RID: 499
	// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x00047DCC File Offset: 0x00045FCC
	// (set) Token: 0x06000BF6 RID: 3062 RVA: 0x00047DD4 File Offset: 0x00045FD4
	public static AchievementManager Instance { get; private set; }

	// Token: 0x06000BF7 RID: 3063 RVA: 0x00047DDC File Offset: 0x00045FDC
	private void Awake()
	{
		AchievementManager.Instance = this;
	}

	// Token: 0x06000BF8 RID: 3064 RVA: 0x00047DE4 File Offset: 0x00045FE4
	private void Start()
	{
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x06000BF9 RID: 3065 RVA: 0x00047DF8 File Offset: 0x00045FF8
	public static void AddRaceWon(string raceID)
	{
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(raceID);
		AchievementManager.AddClassRaceCompleted(raceDB);
		AchievementManager.AddPlayerBeat(raceDB);
		AchievementManager.AddRaceWon(raceDB);
	}

	// Token: 0x06000BFA RID: 3066 RVA: 0x00047E20 File Offset: 0x00046020
	public static void AddPurchasedCar(CarManager.CarRecord record)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		AchievementManager.ReportProgress("BUY_CAR", 100.0);
		List<CarManager.CarRecord> ownedCars = CarManager.Instance.OwnedCars;
		foreach (CarManager.CarRecord carRecord in ownedCars)
		{
			string text = CarDB.GetCarMetaData(carRecord.recipe.hash).friendlyName.ToString();
			if (text.ToUpper().Contains("BMW"))
			{
				AchievementManager.ReportProgress("OWN_BMW", 100.0);
				num++;
			}
			else if (text.ToUpper().Contains("FORD"))
			{
				AchievementManager.ReportProgress("OWN_FORD", 100.0);
				num2++;
			}
			else if (text.ToUpper().Contains("HONDA"))
			{
				AchievementManager.ReportProgress("OWN_HONDA", 100.0);
				num3++;
			}
			else if (text.ToUpper().Contains("DODGE"))
			{
				AchievementManager.ReportProgress("OWN_DODGE", 100.0);
				num4++;
			}
		}
		if (num >= 0)
		{
			AchievementManager.ReportProgress("OWN_BMW_5", (double)(Mathf.Clamp01((float)num / 5f) * 100f));
		}
		if (num2 >= 0)
		{
			AchievementManager.ReportProgress("OWN_FORD_5", (double)(Mathf.Clamp01((float)num2 / 5f) * 100f));
		}
		if (num3 >= 0)
		{
			AchievementManager.ReportProgress("OWN_HONDA_4", (double)(Mathf.Clamp01((float)num3 / 4f) * 100f));
		}
		if (num4 >= 0)
		{
			AchievementManager.ReportProgress("OWN_DODGE_5", (double)(Mathf.Clamp01((float)num4 / 5f) * 100f));
		}
	}

	// Token: 0x06000BFB RID: 3067 RVA: 0x0004801C File Offset: 0x0004621C
	public static void AddPurchasedVisualUpgrade(CarDB.VisualUpgradeMetaData visualUpgradeMetaData)
	{
		AchievementManager.ReportProgress("BUY_" + visualUpgradeMetaData.VisualUpgradeCategory.ToString(), 100.0);
	}

	// Token: 0x06000BFC RID: 3068 RVA: 0x00048054 File Offset: 0x00046254
	public static void AddPurchasedEngineUpgrade()
	{
		Dictionary<CarClass.CAR_CLASS, int> dictionary = new Dictionary<CarClass.CAR_CLASS, int>();
		foreach (object obj in Enum.GetValues(typeof(CarClass.CAR_CLASS)))
		{
			CarClass.CAR_CLASS car_CLASS = (CarClass.CAR_CLASS)((int)obj);
			dictionary.Add(car_CLASS, 0);
		}
		List<CarManager.CarRecord> ownedCars = CarManager.Instance.OwnedCars;
		foreach (CarManager.CarRecord carRecord in ownedCars)
		{
			if (AchievementManager.FullyUpgraded(carRecord.recipe))
			{
				Dictionary<CarClass.CAR_CLASS, int> dictionary3;
				Dictionary<CarClass.CAR_CLASS, int> dictionary2 = (dictionary3 = dictionary);
				CarClass.CAR_CLASS carClass;
				CarClass.CAR_CLASS car_CLASS2 = (carClass = carRecord.recipe.CarClass);
				int num = dictionary3[carClass];
				dictionary2[car_CLASS2] = num + 1;
			}
		}
		foreach (object obj2 in Enum.GetValues(typeof(CarClass.CAR_CLASS)))
		{
			CarClass.CAR_CLASS car_CLASS3 = (CarClass.CAR_CLASS)((int)obj2);
			int num2 = (int)(car_CLASS3 + 1);
			if (dictionary[car_CLASS3] > 0)
			{
				AchievementManager.ReportProgress("UPGRADE_LVL5_CLASS_" + num2, 100.0);
				AchievementManager.ReportProgress("UPGRADE_LVL5_3_CLASS_" + num2, (double)(Mathf.Clamp01((float)dictionary[car_CLASS3] / 3f) * 100f));
			}
		}
	}

	// Token: 0x06000BFD RID: 3069 RVA: 0x00048234 File Offset: 0x00046434
	public static void AddRaceFinished(string raceID, float finishTime, float topSpeedInMilesPerHour)
	{
		if (StatManager.Instance.GetStat(StatManager.STAT_TYPE.TOTAL_DISTANCE_DRIVEN) * 0.00062137f >= 50f)
		{
			AchievementManager.ReportProgress("DRIVE_50", 100.0);
		}
		else
		{
			AchievementManager.ReportProgress("DRIVE_50", (double)(Mathf.Clamp01(StatManager.Instance.GetStat(StatManager.STAT_TYPE.TOTAL_DISTANCE_DRIVEN) * 0.00062137f / 50f) * 100f));
		}
		if (Profile.Instance.LastCompletedTutorialId < 17)
		{
			return;
		}
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(raceID);
		if (raceDB.raceMode != RaceDB.RACE_MODE.DAILY)
		{
			if (finishTime <= 14f)
			{
				AchievementManager.ReportProgress("RACE_WITH_14", 100.0);
			}
			if (finishTime <= 12f)
			{
				AchievementManager.ReportProgress("RACE_WITH_12", 100.0);
			}
			if (finishTime <= 10f)
			{
				AchievementManager.ReportProgress("RACE_WITH_10", 100.0);
			}
			if (topSpeedInMilesPerHour >= 115f)
			{
				AchievementManager.ReportProgress("REACH_115", 100.0);
			}
			if (topSpeedInMilesPerHour >= 130f)
			{
				AchievementManager.ReportProgress("REACH_130", 100.0);
			}
			if (topSpeedInMilesPerHour >= 145f)
			{
				AchievementManager.ReportProgress("REACH_145", 100.0);
			}
			if (topSpeedInMilesPerHour >= 165f)
			{
				AchievementManager.ReportProgress("REACH_165", 100.0);
			}
		}
	}

	// Token: 0x06000BFE RID: 3070 RVA: 0x0004839C File Offset: 0x0004659C
	public static void AddHeistLost(GateHeist.HEIST_GATE_TYPE gateType)
	{
		switch (gateType)
		{
		case GateHeist.HEIST_GATE_TYPE.TIRE_SPIKE:
			AchievementManager.ReportProgress("LOSE_2", 100.0);
			break;
		case GateHeist.HEIST_GATE_TYPE.BOLLARD:
			AchievementManager.ReportProgress("LOSE_1", 100.0);
			break;
		case GateHeist.HEIST_GATE_TYPE.FLIP_CAR:
			AchievementManager.ReportProgress("LOSE_3", 100.0);
			break;
		}
	}

	// Token: 0x06000BFF RID: 3071 RVA: 0x0004840C File Offset: 0x0004660C
	public static void OnLoggedInToKabam()
	{
		if (Hub.Instance.LoginManager.LocalUser.HasEmail)
		{
			AchievementManager.ReportProgress("ONLINE_CONNECT_KABAM", 100.0);
		}
	}

	// Token: 0x06000C00 RID: 3072 RVA: 0x00048448 File Offset: 0x00046648
	public static void AddDailyRaceWon()
	{
		global::EB.Debug.Log("DailyUpdate you have completed " + DailyRaceManager.Instance.TotalConsecutiveJackpotWon + " Daily Challenges", new object[0]);
		AchievementManager.ReportProgress("WIN_DAILY_1", (double)AchievementManager.Instance.CalculateDailyProgress(1f, (float)DailyRaceManager.Instance.TotalConsecutiveJackpotWon));
		AchievementManager.ReportProgress("WIN_DAILY_3", (double)AchievementManager.Instance.CalculateDailyProgress(3f, (float)DailyRaceManager.Instance.TotalConsecutiveJackpotWon));
		AchievementManager.ReportProgress("WIN_DAILY_5", (double)AchievementManager.Instance.CalculateDailyProgress(5f, (float)DailyRaceManager.Instance.TotalConsecutiveJackpotWon));
		AchievementManager.ReportProgress("WIN_DAILY_7", (double)AchievementManager.Instance.CalculateDailyProgress(7f, (float)DailyRaceManager.Instance.TotalConsecutiveJackpotWon));
	}

	// Token: 0x06000C01 RID: 3073 RVA: 0x00048514 File Offset: 0x00046714
	private float CalculateDailyProgress(float consecutiveDaysNeeded, float consecutiveDaysCompleted)
	{
		global::EB.Debug.Log(string.Concat(new object[] { "you need ", consecutiveDaysNeeded, " but you have only completed ", consecutiveDaysCompleted }), new object[0]);
		if (consecutiveDaysCompleted >= consecutiveDaysNeeded)
		{
			return 100f;
		}
		float num = consecutiveDaysCompleted / consecutiveDaysNeeded;
		global::EB.Debug.Log(num * 100f, new object[0]);
		return num * 100f;
	}

	// Token: 0x06000C02 RID: 3074 RVA: 0x00048588 File Offset: 0x00046788
	private static void AddClassRaceCompleted(RaceDB.RaceData raceData)
	{
		if (raceData.raceMode == RaceDB.RACE_MODE.LADDER || (raceData.raceMode == RaceDB.RACE_MODE.STORY && raceData.RaceType == RaceDB.RACE_TYPE.HEIST))
		{
			float num = AchievementManager.GetCompletionPercenetage(raceData) * 100f;
			AchievementManager.ReportProgress(string.Concat(new object[]
			{
				raceData.RaceType,
				"_",
				raceData.raceMode,
				"_",
				(int)raceData.raceClass
			}), (double)num);
		}
		else if (raceData.raceMode == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
		{
			List<string> raceIds = RaceDB.GetRaceIds(RaceDB.RACE_MODE.BOSS_PINK_SLIP);
			int num2 = 0;
			foreach (string text in raceIds)
			{
				if (Profile.Instance.IsRaceWon(text))
				{
					num2++;
				}
			}
			AchievementManager.ReportProgress("WIN_BOSS_PINK_SLIP_FIVE", (double)(Mathf.Clamp01((float)num2 / 5f) * 100f));
		}
	}

	// Token: 0x06000C03 RID: 3075 RVA: 0x000486AC File Offset: 0x000468AC
	private static void AddPlayerBeat(RaceDB.RaceData raceData)
	{
		if (raceData.RaceType == RaceDB.RACE_TYPE.DRAG && raceData.aiName.StartsWith("ID_UI_NAME_"))
		{
			string text = raceData.aiName.Substring("ID_UI_NAME_".Length).ToUpper();
			AchievementManager.ReportProgress("BEAT_" + text, 100.0);
		}
	}

	// Token: 0x06000C04 RID: 3076 RVA: 0x00048710 File Offset: 0x00046910
	private static void AddRaceWon(RaceDB.RaceData raceData)
	{
		if (raceData.RaceType == RaceDB.RACE_TYPE.HEIST)
		{
			AchievementManager.ReportProgress("WIN_HEIST", 100.0);
		}
		if (raceData.raceMode == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
		{
			AchievementManager.ReportProgress("WIN_BOSS_PINK_SLIP", 100.0);
		}
	}

	// Token: 0x06000C05 RID: 3077 RVA: 0x0004875C File Offset: 0x0004695C
	private static float GetCompletionPercenetage(RaceDB.RaceData raceData)
	{
		List<string> raceIds = RaceDB.GetRaceIds(raceData.raceClass, raceData.raceMode, raceData.RaceType);
		int num = 0;
		foreach (string text in raceIds)
		{
			if (Profile.Instance.IsRaceWon(text))
			{
				num++;
			}
		}
		return (float)num / (float)raceIds.Count;
	}

	// Token: 0x06000C06 RID: 3078 RVA: 0x000487F0 File Offset: 0x000469F0
	private static bool FullyUpgraded(CarDB.Recipe recipe)
	{
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			if (recipe.GetUpgrade(engine_UPGRADE_CATEGORY) < 4)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000C07 RID: 3079 RVA: 0x00048878 File Offset: 0x00046A78
	private static void ReportProgress(string achievementId, double progress)
	{
		string text = achievementId;
		if (AchievementManager.Instance != null)
		{
			text = AchievementManager.Instance.GetGooglePGAchievementId(achievementId);
		}
		Hub.Instance.GameCenterManager.ReportProgress(text, progress);
		AchievementManager.Instance.UpdateAchievementData(achievementId, progress);
	}

	// Token: 0x06000C08 RID: 3080 RVA: 0x000488C0 File Offset: 0x00046AC0
	public void UpdateAchievementData(string achievementId, double progress)
	{
		string ebgachievementId = this.GetEBGAchievementId(achievementId);
		if (!string.IsNullOrEmpty(ebgachievementId))
		{
			bool flag = this._achievements.ContainsKey(ebgachievementId) && (double)this._achievements[ebgachievementId] < 100.0;
			this._achievements[ebgachievementId] = progress;
			if (flag && progress >= 100.0)
			{
				GameCenterChallengeManager.Instance.OnAchievementPosted(achievementId);
			}
			this.Save();
		}
	}

	// Token: 0x06000C09 RID: 3081 RVA: 0x0004894C File Offset: 0x00046B4C
	public void ReportAllAchievementsToGameCenter()
	{
		foreach (object obj in this._achievements)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
			Hub.Instance.GameCenterManager.ReportProgress(this.GetGameCenterAchievementId(dictionaryEntry.Key.ToString()), (double)dictionaryEntry.Value);
		}
	}

	// Token: 0x06000C0A RID: 3082 RVA: 0x000489E4 File Offset: 0x00046BE4
	private string GetEBGAchievementId(string achievementId)
	{
		if (AchievementManager.GameCenterToEBGAchievementKey.ContainsKey(achievementId))
		{
			return AchievementManager.GameCenterToEBGAchievementKey[achievementId];
		}
		return null;
	}

	// Token: 0x06000C0B RID: 3083 RVA: 0x00048A04 File Offset: 0x00046C04
	private string GetGooglePGAchievementId(string achievementName)
	{
		foreach (KeyValuePair<string, string> keyValuePair in AchievementManager.GooglePlayToEBGAchievementKey)
		{
			if (keyValuePair.Key.Equals(achievementName))
			{
				return this.googleAchievementPrefix + keyValuePair.Value;
			}
		}
		return null;
	}

	// Token: 0x06000C0C RID: 3084 RVA: 0x00048A94 File Offset: 0x00046C94
	private void UpdateGoogleAchievement(string achievementId, int updatedProgress)
	{
		string googleAchievementId = this.GetGooglePGAchievementId(achievementId);
		string ebgachievementId = this.GetEBGAchievementId(achievementId);
		int num = 0;
		if (AchievementManager.GooglePlayToEBGAchievementKey.ContainsKey(achievementId))
		{
			if (this._achievements.ContainsKey(ebgachievementId))
			{
				foreach (object obj in this._achievements)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					if (dictionaryEntry.Key.Equals(ebgachievementId))
					{
						num = (int)((double)dictionaryEntry.Value);
						break;
					}
				}
			}
			int increment = updatedProgress - num;
			global::EB.Debug.Log(string.Concat(new object[] { "AchievementId: ", achievementId, ", AchivementKey: ", ebgachievementId, ", current progress = ", num, ", incrementing by = ", increment }), new object[0]);
			if (increment > 0)
			{
				PlayGamesPlatform.Instance.IncrementAchievement(googleAchievementId, increment, delegate(bool success)
				{
					global::EB.Debug.Log(string.Concat(new object[] { "IncrementAchievement ", googleAchievementId, " by ", increment, " status: ", success }), new object[0]);
				});
			}
		}
	}

	// Token: 0x06000C0D RID: 3085 RVA: 0x00048C08 File Offset: 0x00046E08
	private string GetGameCenterAchievementId(string ebgAchievementId)
	{
		foreach (KeyValuePair<string, string> keyValuePair in AchievementManager.GameCenterToEBGAchievementKey)
		{
			if (keyValuePair.Value.Equals(ebgAchievementId))
			{
				return keyValuePair.Key;
			}
		}
		global::EB.Debug.LogError("There is no equivalent EBG achievement Id for game center achievement Id. EBGAchievementId: " + ebgAchievementId, new object[0]);
		return null;
	}

	// Token: 0x06000C0E RID: 3086 RVA: 0x00048CA0 File Offset: 0x00046EA0
	private void DebugPrintAhievements()
	{
		foreach (object obj in this._achievements)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
			global::EB.Debug.Log(string.Concat(new object[]
			{
				"User Achievements - ",
				dictionaryEntry.Key.ToString(),
				": ",
				(double)dictionaryEntry.Value,
				"    GameCenterId: ",
				this.GetGameCenterAchievementId(dictionaryEntry.Key.ToString())
			}), new object[0]);
		}
	}

	// Token: 0x06000C0F RID: 3087 RVA: 0x00048D70 File Offset: 0x00046F70
	public Coroutine Save()
	{
		return Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x06000C10 RID: 3088 RVA: 0x00048D8C File Offset: 0x00046F8C
	private void FixupWonRaces()
	{
		List<string> racesWon = Profile.Instance.GetRacesWon();
		foreach (string text in racesWon)
		{
			if (!string.IsNullOrEmpty(text))
			{
				RaceDB.RaceData raceDB = RaceDB.GetRaceDB(text);
				if (raceDB != null)
				{
					if (raceDB.raceMode == RaceDB.RACE_MODE.LADDER || (raceDB.raceMode == RaceDB.RACE_MODE.STORY && raceDB.RaceType == RaceDB.RACE_TYPE.HEIST))
					{
						float num = AchievementManager.GetCompletionPercenetage(raceDB) * 100f;
						string text2 = string.Concat(new object[]
						{
							raceDB.RaceType,
							"_",
							raceDB.raceMode,
							"_",
							(int)raceDB.raceClass
						});
						string ebgachievementId = this.GetEBGAchievementId(text2);
						if (!string.IsNullOrEmpty(ebgachievementId))
						{
							float num2 = Dot.Single(ebgachievementId, this._achievements, 0f);
							if (num2 != num)
							{
								global::EB.Debug.LogWarning("Fixing up progress for achievement " + text2, new object[0]);
								this._postLoadSaveRequired = true;
								this._achievements[ebgachievementId] = (double)num;
								Hub.Instance.GameCenterManager.ReportProgress(text2, (double)num);
							}
						}
					}
				}
				else
				{
					global::EB.Debug.LogWarning("RaceData is null for " + text, new object[0]);
				}
			}
		}
	}

	// Token: 0x06000C11 RID: 3089 RVA: 0x00048F18 File Offset: 0x00047118
	public IEnumerator Save(Id userId, Hashtable data)
	{
		data["values"] = this._achievements;
		yield break;
	}

	// Token: 0x06000C12 RID: 3090 RVA: 0x00048F44 File Offset: 0x00047144
	public IEnumerator Load(Id userId, Hashtable data)
	{
		this._achievements = Dot.Object("values", data, new Hashtable());
		this.FixupWonRaces();
		this.ReportAllAchievementsToGameCenter();
		yield break;
	}

	// Token: 0x06000C13 RID: 3091 RVA: 0x00048F70 File Offset: 0x00047170
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x170001F4 RID: 500
	// (get) Token: 0x06000C14 RID: 3092 RVA: 0x00048F84 File Offset: 0x00047184
	public string Key
	{
		get
		{
			return "achievements";
		}
	}

	// Token: 0x170001F5 RID: 501
	// (get) Token: 0x06000C15 RID: 3093 RVA: 0x00048F8C File Offset: 0x0004718C
	public bool PostLoadSaveRequired
	{
		get
		{
			return this._postLoadSaveRequired;
		}
	}

	// Token: 0x04000B5E RID: 2910
	private const float METER_TO_MILES = 0.00062137f;

	// Token: 0x04000B5F RID: 2911
	public static Dictionary<string, string> GameCenterToEBGAchievementKey = new Dictionary<string, string>
	{
		{ "DRAG_LADDER_1", "G1" },
		{ "DRAG_LADDER_2", "G2" },
		{ "DRAG_LADDER_3", "G3" },
		{ "DRAG_LADDER_4", "G4" },
		{ "DRAG_LADDER_5", "G5" },
		{ "DRIFT_LADDER_1", "T1" },
		{ "DRIFT_LADDER_2", "T2" },
		{ "DRIFT_LADDER_3", "T3" },
		{ "DRIFT_LADDER_4", "T4" },
		{ "DRIFT_LADDER_5", "T5" },
		{ "HEIST_STORY_1", "S1" },
		{ "HEIST_STORY_2", "S2" },
		{ "HEIST_STORY_3", "S3" },
		{ "HEIST_STORY_4", "S4" },
		{ "HEIST_STORY_5", "S5" },
		{ "RACE_WITH_14", "Q4" },
		{ "RACE_WITH_12", "Q2" },
		{ "RACE_WITH_10", "Q0" },
		{ "BEAT_TEJ", "TJ" },
		{ "BEAT_ROMAN", "TM" },
		{ "BEAT_GISELE", "GI" },
		{ "BEAT_HAN", "HN" },
		{ "BEAT_BRIAN", "BR" },
		{ "WIN_HEIST", "WH" },
		{ "WIN_BOSS_PINK_SLIP", "WB" },
		{ "WIN_BOSS_PINK_SLIP_FIVE", "WS" },
		{ "WIN_DAILY_1", "W1" },
		{ "WIN_DAILY_3", "W3" },
		{ "WIN_DAILY_5", "W5" },
		{ "WIN_DAILY_7", "W7" },
		{ "OWN_BMW", "BM" },
		{ "OWN_FORD", "FO" },
		{ "OWN_HONDA", "HO" },
		{ "OWN_DODGE", "DO" },
		{ "OWN_BMW_5", "M5" },
		{ "OWN_FORD_5", "F5" },
		{ "OWN_HONDA_4", "H4" },
		{ "OWN_DODGE_5", "D5" },
		{ "BUY_CAR", "OC" },
		{ "LOSE_1", "L1" },
		{ "LOSE_2", "L2" },
		{ "LOSE_3", "L3" },
		{ "BUY_SPOILER", "B1" },
		{ "BUY_DECAL_HOOD", "B2" },
		{ "BUY_DECAL_BODY", "B3" },
		{ "BUY_UNDERGLOW", "B4" },
		{ "BUY_RIM", "B5" },
		{ "BUY_BODY", "B6" },
		{ "BUY_VINYL", "B7" },
		{ "REACH_115", "R1" },
		{ "REACH_130", "R2" },
		{ "REACH_145", "R3" },
		{ "REACH_165", "R4" },
		{ "DRIVE_50", "D1" },
		{ "UPGRADE_LVL5_CLASS_1", "01" },
		{ "UPGRADE_LVL5_CLASS_2", "02" },
		{ "UPGRADE_LVL5_CLASS_3", "03" },
		{ "UPGRADE_LVL5_CLASS_4", "04" },
		{ "UPGRADE_LVL5_CLASS_5", "05" },
		{ "UPGRADE_LVL5_3_CLASS_1", "06" },
		{ "UPGRADE_LVL5_3_CLASS_2", "07" },
		{ "UPGRADE_LVL5_3_CLASS_3", "08" },
		{ "UPGRADE_LVL5_3_CLASS_4", "09" },
		{ "UPGRADE_LVL5_3_CLASS_5", "10" },
		{ "ONLINE_SHARE_FB", "O1" },
		{ "ONLINE_CONNECT_FB", "O2" },
		{ "ONLINE_CONNECT_KABAM", "O3" }
	};

	// Token: 0x04000B60 RID: 2912
	public static Dictionary<string, string> GooglePlayToEBGAchievementKey = new Dictionary<string, string>
	{
		{ "DRAG_LADDER_1", "Dw" },
		{ "DRAG_LADDER_2", "EA" },
		{ "DRAG_LADDER_3", "EQ" },
		{ "DRAG_LADDER_4", "Eg" },
		{ "DRAG_LADDER_5", "Ew" },
		{ "DRIFT_LADDER_1", "FA" },
		{ "DRIFT_LADDER_2", "FQ" },
		{ "DRIFT_LADDER_3", "Fg" },
		{ "DRIFT_LADDER_4", "Fw" },
		{ "DRIFT_LADDER_5", "GA" },
		{ "HEIST_STORY_1", "GQ" },
		{ "HEIST_STORY_2", "Gg" },
		{ "HEIST_STORY_3", "Gw" },
		{ "HEIST_STORY_4", "HA" },
		{ "HEIST_STORY_5", "HQ" },
		{ "RACE_WITH_14", "Hg" },
		{ "RACE_WITH_12", "IA" },
		{ "RACE_WITH_10", "IQ" },
		{ "BEAT_TEJ", "Iw" },
		{ "BEAT_ROMAN", "JA" },
		{ "BEAT_GISELE", "JQ" },
		{ "BEAT_HAN", "Jg" },
		{ "BEAT_BRIAN", "Jw" },
		{ "WIN_HEIST", "Kg" },
		{ "WIN_BOSS_PINK_SLIP", "LA" },
		{ "WIN_BOSS_PINK_SLIP_FIVE", "Lg" },
		{ "WIN_DAILY_1", "Lw" },
		{ "WIN_DAILY_3", "Mg" },
		{ "WIN_DAILY_5", "Mw" },
		{ "WIN_DAILY_7", "NQ" },
		{ "OWN_BMW", "OQ" },
		{ "OWN_FORD", "Ow" },
		{ "OWN_HONDA", "PQ" },
		{ "OWN_DODGE", "Pw" },
		{ "OWN_BMW_5", "QQ" },
		{ "OWN_FORD_5", "Qw" },
		{ "OWN_HONDA_4", "RQ" },
		{ "OWN_DODGE_5", "Rg" },
		{ "BUY_CAR", "Nw" },
		{ "LOSE_1", "SA" },
		{ "LOSE_2", "Sg" },
		{ "LOSE_3", "TA" },
		{ "BUY_SPOILER", "Tg" },
		{ "BUY_DECAL_HOOD", "Tw" },
		{ "BUY_DECAL_BODY", "UQ" },
		{ "BUY_UNDERGLOW", "UA" },
		{ "BUY_RIM", "TQ" },
		{ "BUY_BODY", "Sw" },
		{ "BUY_VINYL", "SQ" },
		{ "REACH_115", "Rw" },
		{ "REACH_130", "RA" },
		{ "REACH_145", "Qg" },
		{ "REACH_165", "QA" },
		{ "DRIVE_50", "Pg" },
		{ "UPGRADE_LVL5_CLASS_1", "PA" },
		{ "UPGRADE_LVL5_CLASS_2", "Og" },
		{ "UPGRADE_LVL5_CLASS_3", "OA" },
		{ "UPGRADE_LVL5_CLASS_4", "Ng" },
		{ "UPGRADE_LVL5_CLASS_5", "NA" },
		{ "UPGRADE_LVL5_3_CLASS_1", "MQ" },
		{ "UPGRADE_LVL5_3_CLASS_2", "MA" },
		{ "UPGRADE_LVL5_3_CLASS_3", "LQ" },
		{ "UPGRADE_LVL5_3_CLASS_4", "Kw" },
		{ "UPGRADE_LVL5_3_CLASS_5", "KQ" },
		{ "ONLINE_SHARE_FB", "KA" },
		{ "ONLINE_CONNECT_FB", "Ig" },
		{ "ONLINE_CONNECT_KABAM", "Hw" }
	};

	// Token: 0x04000B61 RID: 2913
	private Hashtable _achievements = new Hashtable();

	// Token: 0x04000B62 RID: 2914
	private string googleAchievementPrefix = "CgkI1ebZx5ATEAIQ";

	// Token: 0x04000B63 RID: 2915
	private bool _postLoadSaveRequired;
}
