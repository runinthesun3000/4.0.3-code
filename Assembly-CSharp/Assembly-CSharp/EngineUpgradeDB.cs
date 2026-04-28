using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000083 RID: 131
public class EngineUpgradeDB
{
	// Token: 0x060003A9 RID: 937 RVA: 0x00015330 File Offset: 0x00013530
	public static void Initialize()
	{
		Memory.Unlock(EngineUpgradeDB._engineUpgradeMetaDataDicByHash);
		EngineUpgradeDB._engineUpgradeMetaDataDicByHash.Clear();
		EngineUpgradeDB._engineUpgradeMetaDataDicByCarPrefabName.Clear();
		EngineUpgradeDB.LoadMetaData();
		Memory.Lock(EngineUpgradeDB._engineUpgradeMetaDataDicByHash, true);
	}

	// Token: 0x060003AA RID: 938 RVA: 0x0001536C File Offset: 0x0001356C
	public static void LoadMetaData()
	{
		string empty = string.Empty;
		TextAsset textAsset = CarDB.LoadTextAsset("Bundles/cars/engineupgradedb", ref empty);
		object obj = JSON.Parse(empty);
		List<EngineUpgradeDB.EngineUpgradeMetaData> list = null;
		if (Serialization.Deserialize<List<EngineUpgradeDB.EngineUpgradeMetaData>>(Dot.Array("epmt", obj, null), ref list))
		{
			foreach (EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData in list)
			{
				EngineUpgradeDB._engineUpgradeMetaDataDicByHash[engineUpgradeMetaData.Hash] = engineUpgradeMetaData;
				if (EngineUpgradeDB.GetEngineUpgradeMetaDataList(engineUpgradeMetaData.carPrefabName) == null)
				{
					EngineUpgradeDB._engineUpgradeMetaDataDicByCarPrefabName[engineUpgradeMetaData.carPrefabName] = new List<EngineUpgradeDB.EngineUpgradeMetaData>();
				}
				EngineUpgradeDB._engineUpgradeMetaDataDicByCarPrefabName[engineUpgradeMetaData.carPrefabName].Add(engineUpgradeMetaData);
			}
		}
	}

	// Token: 0x060003AB RID: 939 RVA: 0x00015450 File Offset: 0x00013650
	public static EngineUpgradeDB.EngineUpgradeMetaData GetEngineUpgradeMetaData(string carPrefabName, string engineUpgradeString)
	{
		return EngineUpgradeDB.GetEngineUpgradeMetaData(Hash.StringHash(carPrefabName + engineUpgradeString));
	}

	// Token: 0x060003AC RID: 940 RVA: 0x00015464 File Offset: 0x00013664
	public static EngineUpgradeDB.EngineUpgradeMetaData GetEngineUpgradeMetaData(int hash)
	{
		EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData = null;
		if (EngineUpgradeDB._engineUpgradeMetaDataDicByHash.TryGetValue(hash, out engineUpgradeMetaData))
		{
			return engineUpgradeMetaData;
		}
		return null;
	}

	// Token: 0x060003AD RID: 941 RVA: 0x00015488 File Offset: 0x00013688
	public static List<EngineUpgradeDB.EngineUpgradeMetaData> GetEngineUpgradeMetaDataList(string carPrefabName)
	{
		List<EngineUpgradeDB.EngineUpgradeMetaData> list = null;
		if (EngineUpgradeDB._engineUpgradeMetaDataDicByCarPrefabName.TryGetValue(carPrefabName, out list))
		{
			return list;
		}
		return null;
	}

	// Token: 0x060003AE RID: 942 RVA: 0x000154AC File Offset: 0x000136AC
	public static EngineUpgradeDB.EngineUpgradeMetaData GetEngineUpgradeMetadataForQuarterMile(string carPrefabName, float quarterMileTime, float quarterMileTimeMin, float quarterMileTimeMax, int minPI = -1)
	{
		EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData;
		for (;;)
		{
			engineUpgradeMetaData = EngineUpgradeDB.GetEngineUpgradeForQuarterMile(carPrefabName, quarterMileTime, quarterMileTimeMin, quarterMileTimeMax);
			if (engineUpgradeMetaData != null)
			{
				break;
			}
			quarterMileTimeMin -= 0.1f;
			quarterMileTimeMax += 0.1f;
			if (quarterMileTimeMin < -20f)
			{
				goto Block_1;
			}
		}
		goto IL_0054;
		Block_1:
		global::EB.Debug.LogError("Error finding the engine upgrade for the given quarter mile. Please make sure quarterMile is calculated for " + carPrefabName, new object[0]);
		IL_0054:
		if (minPI > -1)
		{
			CarDB.Recipe recipe = CarDB.GetRecipe(carPrefabName);
			List<int> engineUpgradeIndexListFromUpgradeString = CarEngineUpgrade.GetEngineUpgradeIndexListFromUpgradeString(engineUpgradeMetaData.engineUpgradeString);
			for (int i = 0; i < engineUpgradeIndexListFromUpgradeString.Count; i++)
			{
				recipe.SetUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)i, engineUpgradeIndexListFromUpgradeString[i]);
			}
			int pifromRecipe = CarStatsDisplayHelper.Instance.GetPIFromRecipe(recipe);
			if (pifromRecipe < minPI)
			{
				engineUpgradeMetaData = EngineUpgradeDB.GetEngineUpgradeForPI(carPrefabName, minPI);
			}
		}
		return engineUpgradeMetaData;
	}

	// Token: 0x060003AF RID: 943 RVA: 0x00015570 File Offset: 0x00013770
	private static EngineUpgradeDB.EngineUpgradeMetaData GetEngineUpgradeForQuarterMile(string carPrefabName, float quarterMileTime, float quarterMileTimeMin, float quarterMileTimeMax)
	{
		List<EngineUpgradeDB.EngineUpgradeMetaData> engineUpgradeMetaDataList = EngineUpgradeDB.GetEngineUpgradeMetaDataList(carPrefabName);
		if (engineUpgradeMetaDataList == null)
		{
			return null;
		}
		EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData = null;
		foreach (EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData2 in engineUpgradeMetaDataList)
		{
			if (engineUpgradeMetaData2.quarterMile >= quarterMileTimeMin && engineUpgradeMetaData2.quarterMile <= quarterMileTimeMax && (engineUpgradeMetaData == null || Mathf.Abs(engineUpgradeMetaData2.quarterMile - quarterMileTime) < Mathf.Abs(engineUpgradeMetaData.quarterMile - quarterMileTime)))
			{
				engineUpgradeMetaData = engineUpgradeMetaData2;
			}
		}
		return engineUpgradeMetaData;
	}

	// Token: 0x060003B0 RID: 944 RVA: 0x0001561C File Offset: 0x0001381C
	private static EngineUpgradeDB.EngineUpgradeMetaData GetEngineUpgradeForPI(string carPrefabName, int minPI)
	{
		List<EngineUpgradeDB.EngineUpgradeMetaData> engineUpgradeMetaDataList = EngineUpgradeDB.GetEngineUpgradeMetaDataList(carPrefabName);
		if (engineUpgradeMetaDataList == null)
		{
			return null;
		}
		int num = 0;
		int num2 = 0;
		EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData = null;
		EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData2 = null;
		CarDB.Recipe recipe = CarDB.GetRecipe(carPrefabName);
		foreach (EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData3 in engineUpgradeMetaDataList)
		{
			if (num < minPI)
			{
				List<int> engineUpgradeIndexListFromUpgradeString = CarEngineUpgrade.GetEngineUpgradeIndexListFromUpgradeString(engineUpgradeMetaData3.engineUpgradeString);
				for (int i = 0; i < engineUpgradeIndexListFromUpgradeString.Count; i++)
				{
					recipe.SetUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)i, engineUpgradeIndexListFromUpgradeString[i]);
				}
				num = CarStatsDisplayHelper.Instance.GetPIFromRecipe(recipe);
				if (num > num2)
				{
					num2 = num;
					engineUpgradeMetaData = engineUpgradeMetaData3;
				}
				if (num >= minPI)
				{
					engineUpgradeMetaData2 = engineUpgradeMetaData3;
					break;
				}
			}
		}
		if (engineUpgradeMetaData2 == null)
		{
			engineUpgradeMetaData2 = engineUpgradeMetaData;
		}
		return engineUpgradeMetaData2;
	}

	// Token: 0x060003B1 RID: 945 RVA: 0x00015714 File Offset: 0x00013914
	public static float SimulateQuarterMileForEngineUpgradeString(CarDB.Recipe carRecipe, string engineUpgradeIndexString, float timeIncrement, out float eBrakeMultiplier)
	{
		string text = ((!string.IsNullOrEmpty(carRecipe.PrestigeCar)) ? carRecipe.PrestigeCarPrefabPath : carRecipe.PrefabPath);
		if (!string.IsNullOrEmpty(carRecipe.PrestigeCar) && string.IsNullOrEmpty(carRecipe.PrestigeCarPrefabPath))
		{
			global::EB.Debug.LogError("prestige car prefab path for " + carRecipe.PrestigeCar + " is bad!", new object[0]);
			text = carRecipe.PrefabPath;
		}
		global::UnityEngine.Object @object = Assets.Load(text);
		GameObject gameObject = global::UnityEngine.Object.Instantiate(@object) as GameObject;
		CarEngine component = gameObject.GetComponent<CarEngine>();
		CarEngineUpgrade component2 = gameObject.GetComponent<CarEngineUpgrade>();
		if (RaceWarsManager.Instance != null && carRecipe.IsCurrentlyElite())
		{
			float num = Tuning.Instance.EliteCarTransmissionUpgradePct[(int)carRecipe.CarClass];
			component.CarGear.UpgradeTransmissionEfficiency(num);
			carRecipe.EliteTransmissionApplied = num;
		}
		else if (carRecipe.IsEliteCar() && !carRecipe.IsCurrentlyElite())
		{
			component.CarGear.UpgradeTransmissionEfficiency(1f);
			carRecipe.EliteTransmissionApplied = 1f;
		}
		eBrakeMultiplier = component2.GetEBrakeMultiplier(engineUpgradeIndexString);
		CarData component3 = gameObject.GetComponent<CarData>();
		if (component3.IsPrestige)
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate(Resources.Load("Misc/SimulationSampleModel"), Vector3.zero, Quaternion.identity) as GameObject;
			gameObject2.transform.parent = gameObject.transform;
			gameObject2.name = "Model";
		}
		component.Initialize();
		component.ToggleEngineOn(true);
		AiDragDriver aiDragDriver = gameObject.AddComponent(typeof(AiDragDriver)) as AiDragDriver;
		aiDragDriver.Initialize();
		aiDragDriver.UseNOS = false;
		gameObject.GetComponentInChildren<CarTorque>().Initialize();
		component2.UpgradeCar(engineUpgradeIndexString, component, null);
		float quarterMileTime = EngineUpgradeDB.GetQuarterMileTime(gameObject, component, aiDragDriver, timeIncrement, true);
		global::EB.Debug.Log(string.Concat(new object[] { text, " Quarter Mile Time: ", quarterMileTime, " ---- Upgrade String: ", engineUpgradeIndexString }), new object[0]);
		global::UnityEngine.Object.Destroy(gameObject);
		return quarterMileTime;
	}

	// Token: 0x060003B2 RID: 946 RVA: 0x0001591C File Offset: 0x00013B1C
	public static float GetQuarterMileTime(GameObject prefabParentObject, CarEngine carEngine, AiDragDriver aiDragDriver, float timeIncrement, bool useNOS)
	{
		return EngineUpgradeDB.GetRaceTime(prefabParentObject, carEngine, aiDragDriver, timeIncrement, useNOS, 402.336f);
	}

	// Token: 0x060003B3 RID: 947 RVA: 0x00015930 File Offset: 0x00013B30
	public static float GetHalfMileTime(GameObject prefabParentObject, CarEngine carEngine, AiDragDriver aiDragDriver, float timeIncrement, bool useNOS)
	{
		return EngineUpgradeDB.GetRaceTime(prefabParentObject, carEngine, aiDragDriver, timeIncrement, useNOS, 804.672f);
	}

	// Token: 0x060003B4 RID: 948 RVA: 0x00015944 File Offset: 0x00013B44
	public static float GetRaceTime(GameObject prefabParentObject, CarEngine carEngine, AiDragDriver aiDragDriver, float timeIncrement, bool useNOS, float distance)
	{
		bool flag = false;
		prefabParentObject.transform.position = Vector3.zero;
		carEngine.CarNOS.SetAsAi();
		carEngine.DebugResetCarPosition();
		carEngine.StartRace(2f, carEngine.PerfectShiftRPM);
		float num = 0f;
		while (carEngine.GetForwardMagnitude(prefabParentObject.transform.position) <= distance)
		{
			aiDragDriver.ShiftIfNeeded();
			carEngine.UpdateEngine(timeIncrement);
			carEngine.CarNOS.UpdateNOS(timeIncrement);
			if (useNOS && !flag && carEngine.Gear == 2)
			{
				carEngine.CarNOS.Initialize(true);
				carEngine.CarNOS.SetAsAi();
				flag = true;
				carEngine.ApplyNOS();
			}
			num += timeIncrement;
		}
		prefabParentObject.transform.position = Vector3.zero;
		return num;
	}

	// Token: 0x04000339 RID: 825
	public const string ENGINE_UPGRADE_METADATA_TAG = "epmt";

	// Token: 0x0400033A RID: 826
	private static Dictionary<int, EngineUpgradeDB.EngineUpgradeMetaData> _engineUpgradeMetaDataDicByHash = new Dictionary<int, EngineUpgradeDB.EngineUpgradeMetaData>();

	// Token: 0x0400033B RID: 827
	private static Dictionary<string, List<EngineUpgradeDB.EngineUpgradeMetaData>> _engineUpgradeMetaDataDicByCarPrefabName = new Dictionary<string, List<EngineUpgradeDB.EngineUpgradeMetaData>>();

	// Token: 0x02000084 RID: 132
	[global::EB.Serializable]
	public class EngineUpgradeMetaData
	{
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x00015A1C File Offset: 0x00013C1C
		public int Hash
		{
			get
			{
				return global::EB.Hash.StringHash(this.carPrefabName + this.engineUpgradeString);
			}
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00015A34 File Offset: 0x00013C34
		public override int GetHashCode()
		{
			return this.Hash;
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00015A3C File Offset: 0x00013C3C
		public void SetEngineUpgradeString(Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, float> engineUpgradeList)
		{
			this.engineUpgradeString = string.Empty;
			int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
			for (int i = 0; i < length; i++)
			{
				this.engineUpgradeString = this.engineUpgradeString + engineUpgradeList[(CarDB.ENGINE_UPGRADE_CATEGORY)i] + ",";
			}
			this.engineUpgradeString = this.engineUpgradeString.TrimEnd(new char[] { ',' });
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00015ABC File Offset: 0x00013CBC
		public override bool Equals(object obj)
		{
			return this.GetHashCode() == obj.GetHashCode();
		}

		// Token: 0x0400033C RID: 828
		[global::EB.Serializable(Tag = "cpn")]
		public string carPrefabName;

		// Token: 0x0400033D RID: 829
		[global::EB.Serializable(Tag = "eus")]
		public string engineUpgradeString;

		// Token: 0x0400033E RID: 830
		[global::EB.Serializable(Tag = "qm")]
		public float quarterMile;
	}
}
