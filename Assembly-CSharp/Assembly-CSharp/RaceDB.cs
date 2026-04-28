using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000206 RID: 518
public class RaceDB
{
	// Token: 0x06000D93 RID: 3475 RVA: 0x0004FC14 File Offset: 0x0004DE14
	public static string SanitizeRaceId(string raceId)
	{
		char[] array = new char[] { '\r', '\n' };
		if (!string.IsNullOrEmpty(raceId))
		{
			return raceId.TrimEnd(array);
		}
		return string.Empty;
	}

	// Token: 0x06000D94 RID: 3476 RVA: 0x0004FC4C File Offset: 0x0004DE4C
	public static RaceDB.RaceData GetRaceDBbyHash(int hash)
	{
		RaceDB.RaceData raceData = null;
		if (RaceDB._RaceDataDicByHash.TryGetValue(hash, out raceData))
		{
			return raceData;
		}
		return null;
	}

	// Token: 0x06000D95 RID: 3477 RVA: 0x0004FC70 File Offset: 0x0004DE70
	public static RaceDB.RaceData GetRaceDB(string raceId)
	{
		int num = Hash.StringHash(RaceDB.SanitizeRaceId(raceId).Trim());
		return RaceDB.GetRaceDBbyHash(num);
	}

	// Token: 0x06000D96 RID: 3478 RVA: 0x0004FC94 File Offset: 0x0004DE94
	public static void Initialize(string fileName)
	{
		Memory.Unlock(RaceDB._RaceDataDicByHash);
		if (RaceDB._isInitialized)
		{
			return;
		}
		TextAsset textAsset = Assets.Load<TextAsset>(fileName);
		if (textAsset == null)
		{
			global::EB.Debug.LogError("File Not Found " + RaceDB._filename, new object[0]);
		}
		else
		{
			RaceDB.LoadRaceData(textAsset);
		}
		if (RaceDB._isInitialized)
		{
			RaceDB._filename = fileName;
		}
		Memory.Lock(RaceDB._RaceDataDicByHash, true);
	}

	// Token: 0x06000D97 RID: 3479 RVA: 0x0004FD0C File Offset: 0x0004DF0C
	public static void LoadRaceData(TextAsset textAsset)
	{
		bool flag = false;
		string[] array = textAsset.text.Split(new char[] { '\n' });
		for (int i = 1; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(new char[] { ',' });
			if (array2.Length != 1)
			{
				if (array2.Length != 31)
				{
					global::EB.Debug.LogError(string.Concat(new object[] { " RaceDB file wrong number of colums :", array2.Length, " instead of:", 31 }), new object[0]);
				}
				try
				{
					RaceDB.RaceData raceData = new RaceDB.RaceData();
					raceData.raceID = RaceDB.SanitizeRaceId(array2[0]);
					raceData.SetRaceType(array2[1]);
					raceData.sceneName = array2[2];
					raceData.trackCode = array2[3];
					raceData.title = array2[4];
					raceData.description = array2[5];
					raceData.raceIcon = array2[6];
					raceData.popupStartRace = array2[23];
					raceData.popupEndRace = array2[24];
					raceData.SetDifficulty(array2[25]);
					raceData.rewardAiCar = !array2[26].Equals(string.Empty) && Convert.ToBoolean(Convert.ToInt32(array2[26]));
					raceData.SetAiVehicle(array2[20]);
					raceData.aiName = array2[18];
					raceData.SetPlayerVehicle(array2[27]);
					raceData.playerVisual = array2[29];
					if (!float.TryParse(array2[28], out raceData.playerTargetTime))
					{
						raceData.playerTargetTime = 0f;
					}
					if (!int.TryParse(array2[7], out raceData.hardReward))
					{
						raceData.hardReward = 0;
					}
					if (!int.TryParse(array2[9], out raceData.softReward))
					{
						raceData.softReward = 0;
					}
					if (!int.TryParse(array2[11], out raceData.xpReward))
					{
						raceData.xpReward = 0;
					}
					if (!int.TryParse(array2[8], out raceData.hardReward2))
					{
						raceData.hardReward2 = 0;
					}
					if (!int.TryParse(array2[10], out raceData.softReward2))
					{
						raceData.softReward2 = 0;
					}
					if (!int.TryParse(array2[12], out raceData.xpReward2))
					{
						raceData.xpReward2 = 0;
					}
					if (!int.TryParse(array2[13], out raceData.respectReward))
					{
						raceData.respectReward = 0;
					}
					if (!int.TryParse(array2[14], out raceData.respectPenalty))
					{
						raceData.respectPenalty = 0;
					}
					if (!int.TryParse(array2[30], out raceData.requiredPI))
					{
						raceData.requiredPI = 0;
					}
					raceData.heistReward = array2[15];
					raceData.heistHardCurrencyReward = array2[16];
					raceData.heistRewardTexture = array2[17];
					if (!float.TryParse(array2[19], out raceData.aiTargetTime))
					{
						raceData.aiTargetTime = 0f;
					}
					raceData.aiVisual = array2[21];
					raceData.raceClass = RaceDB.GetClass(raceData.raceID);
					raceData.raceMode = RaceDB.GetRaceMode(raceData.raceID);
					string[] array3 = array2[22].Split(new char[] { '&' });
					if (array3.Length == 0)
					{
						raceData.heistGateTimes = new float[1];
					}
					else
					{
						raceData.heistGateTimes = new float[array3.Length];
						for (int j = 0; j < array3.Length; j++)
						{
							if (!float.TryParse(array3[j], out raceData.heistGateTimes[j]))
							{
								raceData.heistGateTimes[j] = 0f;
							}
						}
					}
					if (!RaceDB._RaceDataDicByHash.ContainsKey(raceData.Hash))
					{
						RaceDB._RaceDataDicByHash[raceData.Hash] = raceData;
						RaceDB._RaceIDList.Add(raceData.raceID);
					}
					else
					{
						global::EB.Debug.LogError("Duplicated Race ID on CSV file! Fix it!", new object[0]);
					}
				}
				catch (Exception ex)
				{
					global::EB.Debug.Log(string.Concat(new object[]
					{
						"Failed to parse RaceDB line:",
						i,
						"   ",
						ex.ToString()
					}), new object[0]);
					flag = true;
				}
			}
		}
		foreach (string text in RaceDB._RaceIDList)
		{
			string text2 = RaceDB.GetRaceDB(text).raceClass + "_" + RaceDB.GetRaceDB(text).raceMode;
			if (RaceDB.GetRaceIds(RaceDB.GetRaceDB(text).raceClass, RaceDB.GetRaceDB(text).raceMode) == null)
			{
				RaceDB._raceIdsByClassAndMode[text2] = new List<string>();
			}
			RaceDB._raceIdsByClassAndMode[text2].Add(text);
			text2 = RaceDB.GetRaceDB(text).raceClass + "_" + RaceDB.GetRaceDB(text).RaceType;
			if (RaceDB.GetRaceIds(RaceDB.GetRaceDB(text).raceClass, RaceDB.GetRaceDB(text).RaceType) == null)
			{
				RaceDB._raceIdsByClassAndType[text2] = new List<string>();
			}
			RaceDB._raceIdsByClassAndType[text2].Add(text);
		}
		RaceDB._isInitialized = !flag;
	}

	// Token: 0x06000D98 RID: 3480 RVA: 0x0005028C File Offset: 0x0004E48C
	public static List<string> GetRaceIds(MapManager.Class raceClass, RaceDB.RACE_TYPE raceType)
	{
		List<string> list = null;
		if (RaceDB._raceIdsByClassAndType.TryGetValue(raceClass + "_" + raceType, out list))
		{
			return list;
		}
		return null;
	}

	// Token: 0x06000D99 RID: 3481 RVA: 0x000502C8 File Offset: 0x0004E4C8
	public static List<string> GetRaceIds(MapManager.Class raceClass, RaceDB.RACE_MODE raceMode)
	{
		List<string> list = null;
		if (RaceDB._raceIdsByClassAndMode.TryGetValue(raceClass + "_" + raceMode, out list))
		{
			return list;
		}
		return null;
	}

	// Token: 0x06000D9A RID: 3482 RVA: 0x00050304 File Offset: 0x0004E504
	public static List<string> GetRaceIds(MapManager.Class raceClass, RaceDB.RACE_MODE raceMode, RaceDB.RACE_TYPE raceType)
	{
		List<string> raceIds = RaceDB.GetRaceIds(raceClass, raceMode);
		if (raceIds == null)
		{
			return null;
		}
		List<string> list = new List<string>();
		foreach (string text in raceIds)
		{
			if (RaceDB.GetRaceDB(text).RaceType == raceType)
			{
				list.Add(text);
			}
		}
		if (list.Count > 0)
		{
			return list;
		}
		return null;
	}

	// Token: 0x06000D9B RID: 3483 RVA: 0x0005039C File Offset: 0x0004E59C
	public static List<string> GetRaceIds(RaceDB.RACE_MODE raceMode)
	{
		List<string> list = new List<string>();
		foreach (string text in RaceDB._RaceIDList)
		{
			if (RaceDB.GetRaceDB(text).raceMode == raceMode)
			{
				list.Add(text);
			}
		}
		if (list.Count > 0)
		{
			return list;
		}
		return null;
	}

	// Token: 0x06000D9C RID: 3484 RVA: 0x00050428 File Offset: 0x0004E628
	public static List<string> GetAllRaceIds()
	{
		return RaceDB._RaceIDList;
	}

	// Token: 0x06000D9D RID: 3485 RVA: 0x00050430 File Offset: 0x0004E630
	public static bool IsPIRequirementMet(RaceDB.RaceData selectedRace)
	{
		if (!TutorialManager.Instance.IsTutorialCompleted() || selectedRace.raceID.Contains("racewars"))
		{
			return true;
		}
		int requiredPI = selectedRace.GetRequiredPI();
		int pifromRecipe = CarStatsDisplayHelper.Instance.GetPIFromRecipe(Profile.Instance.Recipe);
		return selectedRace.raceMode != RaceDB.RACE_MODE.STORY || (selectedRace.raceMode == RaceDB.RACE_MODE.STORY && pifromRecipe >= requiredPI);
	}

	// Token: 0x06000D9E RID: 3486 RVA: 0x000504A4 File Offset: 0x0004E6A4
	public static bool IsSuspensionRequirementMet(RaceDB.RaceData selectedRace)
	{
		if (!TutorialManager.Instance.IsTutorialCompleted())
		{
			return true;
		}
		int requiredSuspensionLevel = selectedRace.GetRequiredSuspensionLevel();
		int upgrade = Profile.Instance.Recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION);
		return selectedRace.raceMode != RaceDB.RACE_MODE.STORY || (selectedRace.raceMode == RaceDB.RACE_MODE.STORY && upgrade >= requiredSuspensionLevel);
	}

	// Token: 0x06000D9F RID: 3487 RVA: 0x00050500 File Offset: 0x0004E700
	public static void LoadTuningData()
	{
		Memory.Unlock(RaceDB._RaceDataDicByHash);
		TuningManager tuningManager = Hub.Instance.TuningManager;
		foreach (string text in RaceDB._RaceIDList)
		{
			RaceDB.RaceData raceDB = RaceDB.GetRaceDB(text);
			tuningManager.Apply(raceDB, "race." + StringUtil.SafeKey(text));
		}
		Memory.Lock(RaceDB._RaceDataDicByHash, true);
	}

	// Token: 0x06000DA0 RID: 3488 RVA: 0x0005059C File Offset: 0x0004E79C
	public static string GetAllRaceInfoDebugString()
	{
		string text = string.Empty;
		foreach (string text2 in RaceDB._RaceIDList)
		{
			text = text + RaceDB.GetRaceInfoDebugString(text2) + "\n";
		}
		return text;
	}

	// Token: 0x06000DA1 RID: 3489 RVA: 0x00050614 File Offset: 0x0004E814
	public static string GetRaceInfoDebugString(string raceId)
	{
		int num = Hash.StringHash(raceId);
		string text = string.Empty;
		foreach (float num2 in RaceDB._RaceDataDicByHash[num].heistGateTimes)
		{
			text = text + num2 + " ";
		}
		return string.Concat(new object[]
		{
			" \n Race ID:\t\t\t\t",
			raceId,
			" \n Race Type:\t\t\t",
			RaceDB._RaceDataDicByHash[num].RaceType.ToString(),
			" \n Scene Name:\t\t",
			RaceDB._RaceDataDicByHash[num].sceneName,
			" \n Track Code:\t\t\t",
			RaceDB._RaceDataDicByHash[num].trackCode,
			" \n description:\t\t\t",
			RaceDB._RaceDataDicByHash[num].title,
			" \n hard Reward:\t\t",
			RaceDB._RaceDataDicByHash[num].hardReward,
			" \n soft Reward:\t\t\t",
			RaceDB._RaceDataDicByHash[num].softReward,
			" \n Ai Name:\t\t\t\t",
			RaceDB._RaceDataDicByHash[num].aiName,
			" \n Ai Target Time:\t\t",
			RaceDB._RaceDataDicByHash[num].aiTargetTime,
			" \n Ai Vehicle:\t\t\t",
			RaceDB._RaceDataDicByHash[num].AiCarPrefabName,
			" \n Ai Visual:\t\t\t\t",
			RaceDB._RaceDataDicByHash[num].aiVisual,
			" \n Heist Gate Times:\t\t",
			text,
			" \n Reward AI Car:\t\t",
			RaceDB._RaceDataDicByHash[num].rewardAiCar
		});
	}

	// Token: 0x06000DA2 RID: 3490 RVA: 0x000507EC File Offset: 0x0004E9EC
	public static void BuildServerRaceDB()
	{
		if (!Directory.Exists("../../../../work/sparx-fast/config/parts"))
		{
			Directory.CreateDirectory("../../../../work/sparx-fast/config/parts");
		}
		string fullPath = Path.GetFullPath(Path.Combine("../../../../work/sparx-fast/config/parts", "races.json"));
		List<Hashtable> list = new List<Hashtable>();
		foreach (KeyValuePair<int, RaceDB.RaceData> keyValuePair in RaceDB._RaceDataDicByHash)
		{
			list.Add(new Hashtable { 
			{
				"id",
				keyValuePair.Value.raceID
			} });
		}
		File.WriteAllText(fullPath, JSON.Stringify(new Hashtable { { "races", list } }));
	}

	// Token: 0x06000DA3 RID: 3491 RVA: 0x000508CC File Offset: 0x0004EACC
	public static RaceDB.RACE_MODE GetRaceMode(string raceId)
	{
		if (raceId.Contains("_daily_"))
		{
			return RaceDB.RACE_MODE.DAILY;
		}
		if (raceId.Contains("_ladder_") || raceId.Contains("ladder"))
		{
			return RaceDB.RACE_MODE.LADDER;
		}
		if (raceId.Contains("_challenge_") || raceId.Contains("challenge"))
		{
			return RaceDB.RACE_MODE.CHALLENGE;
		}
		if (raceId.Contains("_story_"))
		{
			return RaceDB.RACE_MODE.STORY;
		}
		if (raceId.Contains("_boss_pink_slip"))
		{
			return RaceDB.RACE_MODE.BOSS_PINK_SLIP;
		}
		if (raceId.Contains("_online_"))
		{
			return RaceDB.RACE_MODE.ONLINE;
		}
		if (raceId.Contains("_trial_"))
		{
			return RaceDB.RACE_MODE.TEST_TRACK;
		}
		if (raceId.Contains("_racewars_") && !raceId.Contains("_trial_"))
		{
			return RaceDB.RACE_MODE.RACE_WARS;
		}
		if (raceId.Contains("_underground_"))
		{
			return RaceDB.RACE_MODE.UNDERGROUND;
		}
		return RaceDB.RACE_MODE.MISC;
	}

	// Token: 0x06000DA4 RID: 3492 RVA: 0x000509B0 File Offset: 0x0004EBB0
	public static MapManager.Class GetClass(string raceId)
	{
		return MapManager.GetClass(raceId);
	}

	// Token: 0x04000C2C RID: 3116
	public static List<string> _RaceIDList = new List<string>();

	// Token: 0x04000C2D RID: 3117
	private static Dictionary<int, RaceDB.RaceData> _RaceDataDicByHash = new Dictionary<int, RaceDB.RaceData>();

	// Token: 0x04000C2E RID: 3118
	private static Dictionary<string, List<string>> _raceIdsByClassAndMode = new Dictionary<string, List<string>>();

	// Token: 0x04000C2F RID: 3119
	private static Dictionary<string, List<string>> _raceIdsByClassAndType = new Dictionary<string, List<string>>();

	// Token: 0x04000C30 RID: 3120
	public static bool _isInitialized;

	// Token: 0x04000C31 RID: 3121
	public static string _filename;

	// Token: 0x02000207 RID: 519
	public enum RACE_TYPE
	{
		// Token: 0x04000C33 RID: 3123
		DRAG,
		// Token: 0x04000C34 RID: 3124
		DRIFT,
		// Token: 0x04000C35 RID: 3125
		HEIST,
		// Token: 0x04000C36 RID: 3126
		WAREHOUSE,
		// Token: 0x04000C37 RID: 3127
		LAP,
		// Token: 0x04000C38 RID: 3128
		SPEED_TRAP,
		// Token: 0x04000C39 RID: 3129
		DRIFT_LAP
	}

	// Token: 0x02000208 RID: 520
	public enum RACE_MODE
	{
		// Token: 0x04000C3B RID: 3131
		LADDER,
		// Token: 0x04000C3C RID: 3132
		DAILY,
		// Token: 0x04000C3D RID: 3133
		CHALLENGE,
		// Token: 0x04000C3E RID: 3134
		STORY,
		// Token: 0x04000C3F RID: 3135
		BOSS_PINK_SLIP,
		// Token: 0x04000C40 RID: 3136
		MISC,
		// Token: 0x04000C41 RID: 3137
		ONLINE,
		// Token: 0x04000C42 RID: 3138
		RACE_WARS,
		// Token: 0x04000C43 RID: 3139
		TEST_TRACK,
		// Token: 0x04000C44 RID: 3140
		UNDERGROUND
	}

	// Token: 0x02000209 RID: 521
	public enum CAR_TYPE
	{
		// Token: 0x04000C46 RID: 3142
		NONE,
		// Token: 0x04000C47 RID: 3143
		SPECIFIED,
		// Token: 0x04000C48 RID: 3144
		RANDOM_MATCHING_CLASS,
		// Token: 0x04000C49 RID: 3145
		RANDOM_MATCHING_PLAYER_CLASS,
		// Token: 0x04000C4A RID: 3146
		RANDOM,
		// Token: 0x04000C4B RID: 3147
		PINK_SLIP_MATCHED,
		// Token: 0x04000C4C RID: 3148
		MANAGER
	}

	// Token: 0x0200020A RID: 522
	public enum RaceField
	{
		// Token: 0x04000C4E RID: 3150
		raceID,
		// Token: 0x04000C4F RID: 3151
		type,
		// Token: 0x04000C50 RID: 3152
		SceneName,
		// Token: 0x04000C51 RID: 3153
		trackCode,
		// Token: 0x04000C52 RID: 3154
		title,
		// Token: 0x04000C53 RID: 3155
		description,
		// Token: 0x04000C54 RID: 3156
		raceIcon,
		// Token: 0x04000C55 RID: 3157
		hardReward,
		// Token: 0x04000C56 RID: 3158
		hardReward2,
		// Token: 0x04000C57 RID: 3159
		softReward,
		// Token: 0x04000C58 RID: 3160
		softReward2,
		// Token: 0x04000C59 RID: 3161
		xpReward,
		// Token: 0x04000C5A RID: 3162
		xpReward2,
		// Token: 0x04000C5B RID: 3163
		respectReward,
		// Token: 0x04000C5C RID: 3164
		respectPenalty,
		// Token: 0x04000C5D RID: 3165
		heistReward,
		// Token: 0x04000C5E RID: 3166
		heistHardCurrencyReward,
		// Token: 0x04000C5F RID: 3167
		heistRewardTexture,
		// Token: 0x04000C60 RID: 3168
		aiName,
		// Token: 0x04000C61 RID: 3169
		aiTargetTime,
		// Token: 0x04000C62 RID: 3170
		aiVehicle,
		// Token: 0x04000C63 RID: 3171
		aiVisual,
		// Token: 0x04000C64 RID: 3172
		heistGateTimes,
		// Token: 0x04000C65 RID: 3173
		popupStartRace,
		// Token: 0x04000C66 RID: 3174
		popupEndRace,
		// Token: 0x04000C67 RID: 3175
		difficulty,
		// Token: 0x04000C68 RID: 3176
		rewardAiCar,
		// Token: 0x04000C69 RID: 3177
		playerVehicle,
		// Token: 0x04000C6A RID: 3178
		playerTargetTime,
		// Token: 0x04000C6B RID: 3179
		playerVisual,
		// Token: 0x04000C6C RID: 3180
		requiredPI,
		// Token: 0x04000C6D RID: 3181
		K_LENGTH
	}

	// Token: 0x0200020B RID: 523
	public enum POPUP_FIELDS
	{
		// Token: 0x04000C6F RID: 3183
		TAG,
		// Token: 0x04000C70 RID: 3184
		SIZE,
		// Token: 0x04000C71 RID: 3185
		NAME,
		// Token: 0x04000C72 RID: 3186
		MESSAGE,
		// Token: 0x04000C73 RID: 3187
		COUNT
	}

	// Token: 0x0200020C RID: 524
	public enum STORY_POPUP_TYPES
	{
		// Token: 0x04000C75 RID: 3189
		SA,
		// Token: 0x04000C76 RID: 3190
		SUF,
		// Token: 0x04000C77 RID: 3191
		WSA,
		// Token: 0x04000C78 RID: 3192
		WSO,
		// Token: 0x04000C79 RID: 3193
		LSA,
		// Token: 0x04000C7A RID: 3194
		LSO,
		// Token: 0x04000C7B RID: 3195
		LSG
	}

	// Token: 0x0200020D RID: 525
	[global::EB.Serializable(Tag = "racedata")]
	public class RaceData
	{
		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x000509C0 File Offset: 0x0004EBC0
		public int Hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = global::EB.Hash.StringHash(RaceDB.SanitizeRaceId(this.raceID).Trim());
				}
				return this._hash;
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x000509FC File Offset: 0x0004EBFC
		// (set) Token: 0x06000DA8 RID: 3496 RVA: 0x00050A04 File Offset: 0x0004EC04
		public RaceDB.RACE_TYPE RaceType
		{
			get
			{
				return this._raceType;
			}
			set
			{
				this._raceType = value;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000DA9 RID: 3497 RVA: 0x00050A10 File Offset: 0x0004EC10
		// (set) Token: 0x06000DAA RID: 3498 RVA: 0x00050A18 File Offset: 0x0004EC18
		public UserSettings.DIFFICULTY LaunchDifficulty
		{
			get
			{
				return this._launchDifficulty;
			}
			set
			{
				this._launchDifficulty = value;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000DAB RID: 3499 RVA: 0x00050A24 File Offset: 0x0004EC24
		// (set) Token: 0x06000DAC RID: 3500 RVA: 0x00050A2C File Offset: 0x0004EC2C
		public UserSettings.DIFFICULTY ShiftDifficulty
		{
			get
			{
				return this._shiftDifficulty;
			}
			set
			{
				this._shiftDifficulty = value;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x00050A38 File Offset: 0x0004EC38
		// (set) Token: 0x06000DAE RID: 3502 RVA: 0x00050A40 File Offset: 0x0004EC40
		public UserSettings.DIFFICULTY DriftDifficulty
		{
			get
			{
				return this._driftDifficulty;
			}
			set
			{
				this._driftDifficulty = value;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000DAF RID: 3503 RVA: 0x00050A4C File Offset: 0x0004EC4C
		public CarClass.CAR_CLASS AiCarClass
		{
			get
			{
				return this._aiCarClass;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x00050A54 File Offset: 0x0004EC54
		public RaceDB.CAR_TYPE AiCarType
		{
			get
			{
				return (this._overriddenAICarType == RaceDB.CAR_TYPE.NONE) ? this._aiCarType : this._overriddenAICarType;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x00050A74 File Offset: 0x0004EC74
		public RaceDB.CAR_TYPE PlayerCarType
		{
			get
			{
				return this._playerCarType;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x00050A7C File Offset: 0x0004EC7C
		public CarClass.CAR_CLASS PlayerCarClass
		{
			get
			{
				return this._playerCarClass;
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000DB3 RID: 3507 RVA: 0x00050A84 File Offset: 0x0004EC84
		public string AiCarPrefabName
		{
			get
			{
				return this._aiCarPrefabName;
			}
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x00050A8C File Offset: 0x0004EC8C
		public void SetRaceType(string raceType)
		{
			if (raceType.Equals("drag"))
			{
				this.RaceType = RaceDB.RACE_TYPE.DRAG;
			}
			else if (raceType.Equals("drift"))
			{
				this.RaceType = RaceDB.RACE_TYPE.DRIFT;
			}
			else if (raceType.Equals("heist"))
			{
				this.RaceType = RaceDB.RACE_TYPE.HEIST;
			}
			else if (raceType.Equals("warehouse"))
			{
				this.RaceType = RaceDB.RACE_TYPE.WAREHOUSE;
			}
			else if (raceType.Equals("lap"))
			{
				this.RaceType = RaceDB.RACE_TYPE.LAP;
			}
			else if (raceType.Equals("drift_lap"))
			{
				this.RaceType = RaceDB.RACE_TYPE.DRIFT_LAP;
			}
			else if (raceType.Equals("speed_trap"))
			{
				this.RaceType = RaceDB.RACE_TYPE.SPEED_TRAP;
			}
			else
			{
				global::EB.Debug.LogError("Wrong race type string stored in RaceDB. race type string: " + raceType, new object[0]);
			}
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x00050B74 File Offset: 0x0004ED74
		public void SetDifficulty(string difficulty)
		{
			string[] array = difficulty.Split(new char[] { '&' });
			if (array.Length != 1 && array.Length != 3)
			{
				global::EB.Debug.LogError("Wrong number of difficulty levels found. Total found: " + array.Length, new object[0]);
				return;
			}
			this.LaunchDifficulty = this.GetDifficultyEnum(array[0]);
			this.ShiftDifficulty = ((array.Length <= 1) ? this.GetDifficultyEnum(array[0]) : this.GetDifficultyEnum(array[1]));
			this.DriftDifficulty = ((array.Length <= 2) ? this.GetDifficultyEnum(array[0]) : this.GetDifficultyEnum(array[2]));
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x00050C20 File Offset: 0x0004EE20
		private UserSettings.DIFFICULTY GetDifficultyEnum(string difficulty)
		{
			if (difficulty.Equals("novice"))
			{
				return UserSettings.DIFFICULTY.NOVICE;
			}
			if (difficulty.Equals("easy"))
			{
				return UserSettings.DIFFICULTY.EASY;
			}
			if (difficulty.Equals("medium"))
			{
				return UserSettings.DIFFICULTY.MEDIUM;
			}
			if (difficulty.Equals("hard"))
			{
				return UserSettings.DIFFICULTY.HARD;
			}
			if (difficulty.Equals("expert"))
			{
				return UserSettings.DIFFICULTY.EXPERT;
			}
			global::EB.Debug.LogError("Wrong difficulty string stored in RaceDB. Difficulty string: " + difficulty, new object[0]);
			return UserSettings.DIFFICULTY.MEDIUM;
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x00050CA0 File Offset: 0x0004EEA0
		public int GetRequiredPI()
		{
			return this.requiredPI;
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x00050CA8 File Offset: 0x0004EEA8
		public int GetRequiredSuspensionLevel()
		{
			string text;
			switch (RaceDB.GetClass(this.raceID))
			{
			case MapManager.Class.ONE:
				text = Tuning.Instance.RequiredStorySuspensionClass1;
				break;
			case MapManager.Class.TWO:
				text = Tuning.Instance.RequiredStorySuspensionClass2;
				break;
			case MapManager.Class.THREE:
				text = Tuning.Instance.RequiredStorySuspensionClass3;
				break;
			case MapManager.Class.FOUR:
				text = Tuning.Instance.RequiredStorySuspensionClass4;
				break;
			case MapManager.Class.FIVE:
				text = Tuning.Instance.RequiredStorySuspensionClass5;
				break;
			default:
				global::EB.Debug.LogError("Could not get suspension requirement for race ID {0}", new object[] { this.raceID });
				text = Tuning.Instance.RequiredStorySuspensionClass1;
				break;
			}
			string[] array = text.Split(new char[] { ',' });
			int num = MapManager.Instance.GetRaceIndex(this.raceID);
			num = Mathf.Max(0, num);
			int num2 = -1;
			if (this.raceMode == RaceDB.RACE_MODE.STORY && array.Length > 0)
			{
				if (array.Length > num && array[num] != string.Empty)
				{
					num2 = Convert.ToInt32(array[num]);
				}
				else
				{
					num2 = Convert.ToInt32(array[array.Length - 1]);
				}
			}
			return num2;
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x00050DDC File Offset: 0x0004EFDC
		public void SetAiVehicle(string aiVehicleName)
		{
			if (aiVehicleName.ToLower().StartsWith("class_"))
			{
				this._aiCarType = RaceDB.CAR_TYPE.RANDOM_MATCHING_CLASS;
				this._aiCarClass = (CarClass.CAR_CLASS)((int)Enum.Parse(typeof(CarClass.CAR_CLASS), aiVehicleName.Remove(0, "class_".Length)));
			}
			else if (aiVehicleName.ToLower().Contains("match_player_class"))
			{
				this._aiCarType = RaceDB.CAR_TYPE.RANDOM_MATCHING_PLAYER_CLASS;
			}
			else if (aiVehicleName.ToLower().Contains("random"))
			{
				this._aiCarType = RaceDB.CAR_TYPE.RANDOM;
			}
			else
			{
				this._aiCarType = RaceDB.CAR_TYPE.SPECIFIED;
				this._aiCarPrefabName = CarDB.AddCarNamePrefix(aiVehicleName);
			}
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x00050E8C File Offset: 0x0004F08C
		public void OverrideAICarType(RaceDB.CAR_TYPE newType)
		{
			this._overriddenAICarType = newType;
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x00050E98 File Offset: 0x0004F098
		public void SetPlayerVehicle(string playerVehicleName)
		{
			if (playerVehicleName == null || playerVehicleName.Equals(string.Empty))
			{
				this.playerCarPrefabName = string.Empty;
				this._playerCarType = RaceDB.CAR_TYPE.NONE;
			}
			else if (playerVehicleName.ToLower().StartsWith("class_"))
			{
				this._playerCarType = RaceDB.CAR_TYPE.RANDOM_MATCHING_CLASS;
				this._playerCarClass = (CarClass.CAR_CLASS)((int)Enum.Parse(typeof(CarClass.CAR_CLASS), playerVehicleName.Remove(0, "class_".Length)));
			}
			else if (playerVehicleName.ToLower().Contains("random"))
			{
				this._playerCarType = RaceDB.CAR_TYPE.RANDOM;
			}
			else if (playerVehicleName.ToLower().Contains("manager"))
			{
				this._playerCarType = RaceDB.CAR_TYPE.MANAGER;
			}
			else
			{
				this.playerCarPrefabName = CarDB.AddCarNamePrefix(playerVehicleName);
				this._playerCarType = RaceDB.CAR_TYPE.SPECIFIED;
			}
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x00050F74 File Offset: 0x0004F174
		public override int GetHashCode()
		{
			return this.Hash;
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x00050F7C File Offset: 0x0004F17C
		public override bool Equals(object obj)
		{
			return this.GetHashCode() == obj.GetHashCode();
		}

		// Token: 0x04000C7C RID: 3196
		[NoSerialize]
		public string raceID;

		// Token: 0x04000C7D RID: 3197
		[NoSerialize]
		public string sceneName;

		// Token: 0x04000C7E RID: 3198
		[NoSerialize]
		public string trackCode;

		// Token: 0x04000C7F RID: 3199
		[NoSerialize]
		public string title;

		// Token: 0x04000C80 RID: 3200
		[NoSerialize]
		public string description;

		// Token: 0x04000C81 RID: 3201
		[NoSerialize]
		public string raceIcon;

		// Token: 0x04000C82 RID: 3202
		[global::EB.Serializable(Tag = "hr")]
		public int hardReward;

		// Token: 0x04000C83 RID: 3203
		[global::EB.Serializable(Tag = "hr2")]
		public int hardReward2;

		// Token: 0x04000C84 RID: 3204
		[global::EB.Serializable(Tag = "sr")]
		public int softReward;

		// Token: 0x04000C85 RID: 3205
		[global::EB.Serializable(Tag = "sr2")]
		public int softReward2;

		// Token: 0x04000C86 RID: 3206
		[global::EB.Serializable(Tag = "xp")]
		public int xpReward;

		// Token: 0x04000C87 RID: 3207
		[global::EB.Serializable(Tag = "xp2")]
		public int xpReward2;

		// Token: 0x04000C88 RID: 3208
		[global::EB.Serializable(Tag = "rp")]
		public int respectReward;

		// Token: 0x04000C89 RID: 3209
		[global::EB.Serializable(Tag = "rpen")]
		public int respectPenalty;

		// Token: 0x04000C8A RID: 3210
		[NoSerialize]
		public string heistReward;

		// Token: 0x04000C8B RID: 3211
		[NoSerialize]
		public string heistHardCurrencyReward;

		// Token: 0x04000C8C RID: 3212
		[NoSerialize]
		public string heistRewardTexture;

		// Token: 0x04000C8D RID: 3213
		[NoSerialize]
		public string aiName;

		// Token: 0x04000C8E RID: 3214
		[global::EB.Serializable(Tag = "ait")]
		public float aiTargetTime;

		// Token: 0x04000C8F RID: 3215
		[NoSerialize]
		public string aiVisual;

		// Token: 0x04000C90 RID: 3216
		[global::EB.Serializable(Tag = "hgt")]
		public float[] heistGateTimes;

		// Token: 0x04000C91 RID: 3217
		[NoSerialize]
		public string popupStartRace;

		// Token: 0x04000C92 RID: 3218
		[NoSerialize]
		public string popupEndRace;

		// Token: 0x04000C93 RID: 3219
		[NoSerialize]
		public bool rewardAiCar;

		// Token: 0x04000C94 RID: 3220
		[NoSerialize]
		public string playerCarPrefabName;

		// Token: 0x04000C95 RID: 3221
		[NoSerialize]
		public string playerVisual;

		// Token: 0x04000C96 RID: 3222
		[global::EB.Serializable(Tag = "rpi")]
		public int requiredPI;

		// Token: 0x04000C97 RID: 3223
		[global::EB.Serializable(Tag = "ptt")]
		public float playerTargetTime;

		// Token: 0x04000C98 RID: 3224
		[NoSerialize]
		public RaceDB.RACE_MODE raceMode;

		// Token: 0x04000C99 RID: 3225
		[NoSerialize]
		public MapManager.Class raceClass;

		// Token: 0x04000C9A RID: 3226
		private RaceDB.RACE_TYPE _raceType;

		// Token: 0x04000C9B RID: 3227
		private bool _carClassSpecified;

		// Token: 0x04000C9C RID: 3228
		private CarClass.CAR_CLASS _aiCarClass;

		// Token: 0x04000C9D RID: 3229
		private RaceDB.CAR_TYPE _aiCarType;

		// Token: 0x04000C9E RID: 3230
		private string _aiCarPrefabName;

		// Token: 0x04000C9F RID: 3231
		private RaceDB.CAR_TYPE _overriddenAICarType;

		// Token: 0x04000CA0 RID: 3232
		private RaceDB.CAR_TYPE _playerCarType;

		// Token: 0x04000CA1 RID: 3233
		private CarClass.CAR_CLASS _playerCarClass;

		// Token: 0x04000CA2 RID: 3234
		private UserSettings.DIFFICULTY _launchDifficulty;

		// Token: 0x04000CA3 RID: 3235
		private UserSettings.DIFFICULTY _shiftDifficulty;

		// Token: 0x04000CA4 RID: 3236
		private UserSettings.DIFFICULTY _driftDifficulty;

		// Token: 0x04000CA5 RID: 3237
		private int _hash;
	}
}
