using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001F2 RID: 498
public class ObjectivesManager : MonoBehaviour
{
	// Token: 0x06000C5E RID: 3166 RVA: 0x0004A7D0 File Offset: 0x000489D0
	public ObjectivesManager()
	{
		this.Objectives = new List<global::ObjectivesManager.ObjectiveData>();
	}

	// Token: 0x17000201 RID: 513
	// (get) Token: 0x06000C5F RID: 3167 RVA: 0x0004A7FC File Offset: 0x000489FC
	// (set) Token: 0x06000C60 RID: 3168 RVA: 0x0004A804 File Offset: 0x00048A04
	public static global::ObjectivesManager Instance { get; private set; }

	// Token: 0x17000202 RID: 514
	// (get) Token: 0x06000C61 RID: 3169 RVA: 0x0004A80C File Offset: 0x00048A0C
	// (set) Token: 0x06000C62 RID: 3170 RVA: 0x0004A814 File Offset: 0x00048A14
	public List<global::ObjectivesManager.ObjectiveData> Objectives { get; private set; }

	// Token: 0x06000C63 RID: 3171 RVA: 0x0004A820 File Offset: 0x00048A20
	public void LogObjectiveAction(global::ObjectivesManager.ObjectiveRequirementType type, bool checkManufacturer = true, CarDB.Recipe playerCurrentRecipe = null)
	{
		if (this.Objectives != null)
		{
			global::ObjectivesManager.ObjectiveData objectiveData;
			foreach (global::ObjectivesManager.ObjectiveData objectiveData2 in this.Objectives)
			{
				objectiveData = objectiveData2;
				if (objectiveData.RequirementType == type && !objectiveData.Objective.IsComplete)
				{
					CarDB.Recipe recipe = ((playerCurrentRecipe != null) ? playerCurrentRecipe : Profile.Instance.Recipe);
					string manufacturer = objectiveData.Manufacturer;
					string text = CarDB.GetCarMetaData(recipe.hash).logoSpriteName.ToLower();
					if (text.ToLower().Contains("srt"))
					{
						text = "dodge";
					}
					if (!checkManufacturer || !(manufacturer != string.Empty) || text.Contains(manufacturer.ToLower()))
					{
						ObjectiveReport objectiveReport = this._reportList.Find((ObjectiveReport report) => report.Id == objectiveData.Objective.Id);
						if (objectiveReport != null)
						{
							objectiveReport.IncrementCount();
						}
						else
						{
							ObjectiveReport objectiveReport2 = new ObjectiveReport(objectiveData.Category.ToString().ToLower(), objectiveData.Objective.Id, 1);
							this._reportList.Add(objectiveReport2);
						}
					}
				}
			}
		}
	}

	// Token: 0x06000C64 RID: 3172 RVA: 0x0004A9B0 File Offset: 0x00048BB0
	public List<global::ObjectivesManager.ObjectiveData> GetObjectiveProgress()
	{
		List<global::ObjectivesManager.ObjectiveData> list = new List<global::ObjectivesManager.ObjectiveData>();
		foreach (global::ObjectivesManager.ObjectiveData objectiveData in this._shouldDisplayDict.Values)
		{
			if (!objectiveData.Objective.IsComplete)
			{
				list.Add(objectiveData);
			}
		}
		this._shouldDisplayDict.Clear();
		return list;
	}

	// Token: 0x06000C65 RID: 3173 RVA: 0x0004AA40 File Offset: 0x00048C40
	public void Report()
	{
		if (this._reportList.Count > 0)
		{
			ObjectiveReport report;
			foreach (ObjectiveReport objectiveReport in this._reportList)
			{
				report = objectiveReport;
				global::ObjectivesManager.ObjectiveData objectiveData = this.Objectives.Find((global::ObjectivesManager.ObjectiveData objective) => objective.Objective.Id == report.Id);
				objectiveData.Objective.IncrementProgress(1);
				this._shouldDisplayDict[objectiveData.Objective.Id] = objectiveData;
			}
			Hub.Instance.ObjectivesManager.Report(this._reportList, new global::EB.Action<List<ObjectiveItem>>(this.OnObjectivesLoaded));
			this._reportList.Clear();
		}
	}

	// Token: 0x06000C66 RID: 3174 RVA: 0x0004AB24 File Offset: 0x00048D24
	public void ResyncObjectives(global::EB.Action<List<global::ObjectivesManager.ObjectiveData>> cb)
	{
		Hub.Instance.ObjectivesManager.Sync(delegate(List<ObjectiveItem> objectives)
		{
			this.OnObjectivesLoaded(objectives);
			foreach (global::ObjectivesManager.ObjectiveData objectiveData in this.Objectives)
			{
				if (objectiveData.Objective.IsComplete)
				{
					objectiveData.Rewarded = true;
				}
			}
			if (cb != null)
			{
				cb(this.Objectives);
			}
		});
	}

	// Token: 0x06000C67 RID: 3175 RVA: 0x0004AB60 File Offset: 0x00048D60
	public int NewObjectiveCount()
	{
		int num = 0;
		if (this.Objectives != null)
		{
			foreach (global::ObjectivesManager.ObjectiveData objectiveData in this.Objectives)
			{
				if (objectiveData.Objective.IsNew)
				{
					num++;
				}
			}
		}
		return num;
	}

	// Token: 0x06000C68 RID: 3176 RVA: 0x0004ABE4 File Offset: 0x00048DE4
	public int GetCompletedCount()
	{
		int num = 0;
		foreach (global::ObjectivesManager.ObjectiveData objectiveData in this.Objectives)
		{
			if (objectiveData.Objective.IsComplete)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06000C69 RID: 3177 RVA: 0x0004AC5C File Offset: 0x00048E5C
	public bool AnyObjectiveComplete(bool checkRewarded)
	{
		foreach (global::ObjectivesManager.ObjectiveData objectiveData in this.Objectives)
		{
			if (objectiveData.Objective.IsComplete && ((checkRewarded && !objectiveData.Rewarded) || !checkRewarded))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000C6A RID: 3178 RVA: 0x0004ACEC File Offset: 0x00048EEC
	public bool AllObjectivesComplete()
	{
		foreach (global::ObjectivesManager.ObjectiveData objectiveData in this.Objectives)
		{
			if (!objectiveData.Objective.IsComplete)
			{
				return false;
			}
		}
		return this.Objectives.Count > 0;
	}

	// Token: 0x17000203 RID: 515
	// (get) Token: 0x06000C6B RID: 3179 RVA: 0x0004AD7C File Offset: 0x00048F7C
	// (set) Token: 0x06000C6C RID: 3180 RVA: 0x0004AD84 File Offset: 0x00048F84
	public bool ShouldShowObjectiveScreen { get; private set; }

	// Token: 0x06000C6D RID: 3181 RVA: 0x0004AD90 File Offset: 0x00048F90
	public void ShowingObjectivesScreen()
	{
		this.ShouldShowObjectiveScreen = false;
	}

	// Token: 0x06000C6E RID: 3182 RVA: 0x0004AD9C File Offset: 0x00048F9C
	public void ResetObjectives()
	{
		Hub.Instance.ObjectivesManager.ResetObjectives();
		this.ResyncObjectives(null);
	}

	// Token: 0x06000C6F RID: 3183 RVA: 0x0004ADB4 File Offset: 0x00048FB4
	private void OnObjectivesLoaded(List<ObjectiveItem> objectives)
	{
		this.Objectives.Clear();
		foreach (ObjectiveItem objectiveItem in objectives)
		{
			if (objectiveItem.IsValid)
			{
				this.Objectives.Add(new global::ObjectivesManager.ObjectiveData(objectiveItem));
			}
		}
		this.Objectives.Sort(delegate(global::ObjectivesManager.ObjectiveData x, global::ObjectivesManager.ObjectiveData y)
		{
			if (x.Category < y.Category)
			{
				return -1;
			}
			if (x.Category > y.Category)
			{
				return 1;
			}
			return 0;
		});
		this.ShouldShowObjectiveScreen = true;
	}

	// Token: 0x06000C70 RID: 3184 RVA: 0x0004AE64 File Offset: 0x00049064
	private void Awake()
	{
		global::ObjectivesManager.Instance = this;
	}

	// Token: 0x06000C71 RID: 3185 RVA: 0x0004AE6C File Offset: 0x0004906C
	public void Initialize()
	{
		this.OnObjectivesLoaded(Hub.Instance.ObjectivesManager.Objectives);
		Hub.Instance.ObjectivesManager.OnFetchedObjectivesComplete += this.OnObjectivesLoaded;
	}

	// Token: 0x04000B8E RID: 2958
	public const int MAX_DAILY_GOALS = 3;

	// Token: 0x04000B8F RID: 2959
	private List<ObjectiveReport> _reportList = new List<ObjectiveReport>();

	// Token: 0x04000B90 RID: 2960
	private Dictionary<string, global::ObjectivesManager.ObjectiveData> _shouldDisplayDict = new Dictionary<string, global::ObjectivesManager.ObjectiveData>();

	// Token: 0x020001F3 RID: 499
	public class ObjectiveData
	{
		// Token: 0x06000C73 RID: 3187 RVA: 0x0004AEE0 File Offset: 0x000490E0
		public ObjectiveData(ObjectiveItem item)
		{
			this.LastProgressShown = 0;
			this.Objective = item;
			this.Category = this.GetCategoryFromString(item.Category);
			this.Rewarded = item.Rewarded;
			this.RequirementType = this.GetTypeFromString(item.ObjectiveType);
			this.Manufacturer = string.Empty;
			if (item.Data != null)
			{
				foreach (object obj in item.Data)
				{
					Hashtable hashtable = (Hashtable)obj;
					this.Manufacturer = Dot.String("manufacture", hashtable, string.Empty);
					if (this.Manufacturer.ToLower().Equals("chevy"))
					{
						this.Manufacturer = "chevrolet";
					}
				}
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000C74 RID: 3188 RVA: 0x0004AFE0 File Offset: 0x000491E0
		// (set) Token: 0x06000C75 RID: 3189 RVA: 0x0004AFE8 File Offset: 0x000491E8
		public int LastProgressShown { get; private set; }

		// Token: 0x06000C76 RID: 3190 RVA: 0x0004AFF4 File Offset: 0x000491F4
		public void UpdateLastProgressShown()
		{
			this.LastProgressShown = this.Objective.Current;
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x0004B008 File Offset: 0x00049208
		// (set) Token: 0x06000C78 RID: 3192 RVA: 0x0004B010 File Offset: 0x00049210
		public ObjectiveItem Objective { get; private set; }

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000C79 RID: 3193 RVA: 0x0004B01C File Offset: 0x0004921C
		// (set) Token: 0x06000C7A RID: 3194 RVA: 0x0004B024 File Offset: 0x00049224
		public global::ObjectivesManager.ObjectiveCategory Category { get; private set; }

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x0004B030 File Offset: 0x00049230
		// (set) Token: 0x06000C7C RID: 3196 RVA: 0x0004B038 File Offset: 0x00049238
		public bool Rewarded { get; set; }

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x0004B044 File Offset: 0x00049244
		// (set) Token: 0x06000C7E RID: 3198 RVA: 0x0004B04C File Offset: 0x0004924C
		public global::ObjectivesManager.ObjectiveRequirementType RequirementType { get; private set; }

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x0004B058 File Offset: 0x00049258
		// (set) Token: 0x06000C80 RID: 3200 RVA: 0x0004B060 File Offset: 0x00049260
		public string Manufacturer { get; private set; }

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x0004B06C File Offset: 0x0004926C
		public RedeemerItem Reward
		{
			get
			{
				RedeemerItem redeemerItem;
				if (this.Objective.Rewards.Length > 0)
				{
					redeemerItem = this.Objective.Rewards[0];
				}
				else
				{
					redeemerItem = new RedeemerItem(null);
				}
				return redeemerItem;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000C82 RID: 3202 RVA: 0x0004B0AC File Offset: 0x000492AC
		// (set) Token: 0x06000C83 RID: 3203 RVA: 0x0004B130 File Offset: 0x00049330
		public string Name
		{
			get
			{
				if (!string.IsNullOrEmpty(this.Objective.Name))
				{
					return this.Objective.Name;
				}
				switch (this.RequirementType)
				{
				case global::ObjectivesManager.ObjectiveRequirementType.RACE_WON:
					return "ID_UI_DAILY_GOALS_WINS_TITLE";
				case global::ObjectivesManager.ObjectiveRequirementType.PERFECT_SHIFT:
					return "ID_UI_DAILY_GOALS_SHIFTS_TITLE";
				case global::ObjectivesManager.ObjectiveRequirementType.PERFECT_DRIFT:
					return "ID_UI_DAILY_GOALS_DRIFTS_TITLE";
				case global::ObjectivesManager.ObjectiveRequirementType.PERFECT_LAUNCH:
					return "ID_UI_DAILY_GOALS_LAUNCH_TITLE";
				case global::ObjectivesManager.ObjectiveRequirementType.PERFORMANCE_UPGRADE:
					return "ID_UI_DAILY_GOALS_PU_TITLE";
				case global::ObjectivesManager.ObjectiveRequirementType.VISUAL_UPGRADE:
					return "ID_UI_DAILY_GOALS_VU_TITLE";
				default:
					return string.Empty;
				}
			}
			private set
			{
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000C84 RID: 3204 RVA: 0x0004B134 File Offset: 0x00049334
		// (set) Token: 0x06000C85 RID: 3205 RVA: 0x0004B2B0 File Offset: 0x000494B0
		public string Description
		{
			get
			{
				if (!string.IsNullOrEmpty(this.Objective.Description))
				{
					return this.Objective.Description;
				}
				switch (this.RequirementType)
				{
				case global::ObjectivesManager.ObjectiveRequirementType.RACE_WON:
					return (!(this.Manufacturer == string.Empty)) ? Localizer.Format("ID_UI_DAILY_GOALS_MANU_WINS", new object[]
					{
						this.Objective.Target,
						this.Manufacturer
					}) : Localizer.Format("ID_UI_DAILY_GOALS_WINS", new object[] { this.Objective.Target });
				case global::ObjectivesManager.ObjectiveRequirementType.PERFECT_SHIFT:
					return Localizer.Format("ID_UI_DAILY_GOALS_SHIFTS", new object[] { this.Objective.Target });
				case global::ObjectivesManager.ObjectiveRequirementType.PERFECT_DRIFT:
					return Localizer.Format("ID_UI_DAILY_GOALS_DRIFTS", new object[] { this.Objective.Target });
				case global::ObjectivesManager.ObjectiveRequirementType.PERFECT_LAUNCH:
					return Localizer.Format("ID_UI_DAILY_GOALS_LAUNCH", new object[] { this.Objective.Target });
				case global::ObjectivesManager.ObjectiveRequirementType.PERFORMANCE_UPGRADE:
					return Localizer.Format("ID_UI_DAILY_GOALS_PU", new object[] { this.Objective.Target });
				case global::ObjectivesManager.ObjectiveRequirementType.VISUAL_UPGRADE:
					return Localizer.Format("ID_UI_DAILY_GOALS_VU", new object[] { this.Objective.Target });
				default:
					return string.Empty;
				}
			}
			private set
			{
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000C86 RID: 3206 RVA: 0x0004B2B4 File Offset: 0x000494B4
		public string RewardTexture
		{
			get
			{
				return Hub.Instance.RedeemerManager.GetTextureName(this.Reward);
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x0004B2CC File Offset: 0x000494CC
		public Color RewardColor
		{
			get
			{
				return Hub.Instance.RedeemerManager.GetQuantityTextColour(this.Reward);
			}
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x0004B2E4 File Offset: 0x000494E4
		private global::ObjectivesManager.ObjectiveRequirementType GetTypeFromString(string type)
		{
			switch (type)
			{
			case "rw":
				return global::ObjectivesManager.ObjectiveRequirementType.RACE_WON;
			case "ps":
				return global::ObjectivesManager.ObjectiveRequirementType.PERFECT_SHIFT;
			case "pd":
				return global::ObjectivesManager.ObjectiveRequirementType.PERFECT_DRIFT;
			case "pl":
				return global::ObjectivesManager.ObjectiveRequirementType.PERFECT_LAUNCH;
			case "pu":
				return global::ObjectivesManager.ObjectiveRequirementType.PERFORMANCE_UPGRADE;
			case "vu":
				return global::ObjectivesManager.ObjectiveRequirementType.VISUAL_UPGRADE;
			}
			global::EB.Debug.LogError("No objective type defined for string " + type, new object[0]);
			return global::ObjectivesManager.ObjectiveRequirementType.RACE_WON;
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x0004B3B0 File Offset: 0x000495B0
		private global::ObjectivesManager.ObjectiveCategory GetCategoryFromString(string cat)
		{
			switch (cat)
			{
			case "car":
				return global::ObjectivesManager.ObjectiveCategory.CAR;
			case "mid":
				return global::ObjectivesManager.ObjectiveCategory.MID;
			case "long":
				return global::ObjectivesManager.ObjectiveCategory.LONG;
			}
			global::EB.Debug.LogError("Unknown objective category {0}", new object[] { cat });
			return global::ObjectivesManager.ObjectiveCategory.CAR;
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x0004B444 File Offset: 0x00049644
		public string GetManufacturerLogoName()
		{
			if (this.Manufacturer != string.Empty)
			{
				string text = this.Manufacturer.ToLower();
				string text2 = text;
				switch (text2)
				{
				case "acura":
					return "CarBrand_Acura";
				case "bmw":
					return "CarBrand_BMW";
				case "dodge":
					return "CarBrand_Dodge";
				case "srt":
					return "CarBrand_SRT";
				case "ford":
					return "CarBrand_Ford";
				case "honda":
					return "CarBrand_Honda";
				case "pontiac":
					return "CarBrand_Pontiac";
				case "chevrolet":
					return "CarBrand_Chevrolet";
				}
			}
			return string.Empty;
		}
	}

	// Token: 0x020001F4 RID: 500
	public enum ObjectiveCategory
	{
		// Token: 0x04000B9F RID: 2975
		CAR,
		// Token: 0x04000BA0 RID: 2976
		MID,
		// Token: 0x04000BA1 RID: 2977
		LONG
	}

	// Token: 0x020001F5 RID: 501
	public enum ObjectiveRequirementType
	{
		// Token: 0x04000BA3 RID: 2979
		RACE_WON,
		// Token: 0x04000BA4 RID: 2980
		PERFECT_SHIFT,
		// Token: 0x04000BA5 RID: 2981
		PERFECT_DRIFT,
		// Token: 0x04000BA6 RID: 2982
		PERFECT_LAUNCH,
		// Token: 0x04000BA7 RID: 2983
		PERFORMANCE_UPGRADE,
		// Token: 0x04000BA8 RID: 2984
		VISUAL_UPGRADE,
		// Token: 0x04000BA9 RID: 2985
		NUM
	}
}
