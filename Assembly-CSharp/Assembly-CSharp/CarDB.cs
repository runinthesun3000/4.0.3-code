using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200005F RID: 95
public class CarDB
{
	// Token: 0x060002C5 RID: 709 RVA: 0x00011330 File Offset: 0x0000F530
	static CarDB()
	{
		foreach (object obj in Enum.GetValues(typeof(CarClass.CAR_CLASS)))
		{
			CarClass.CAR_CLASS car_CLASS = (CarClass.CAR_CLASS)((int)obj);
			CarDB._carMetaDataByClass[car_CLASS] = new List<CarDB.CarMetaData>();
		}
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x00011418 File Offset: 0x0000F618
	public static void Initialize()
	{
		CarDB.LoadMetaData();
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x00011420 File Offset: 0x0000F620
	public static void LoadTuningData()
	{
		Memory.Unlock(CarDB._carMetaData);
		Memory.Unlock(CarDB._defaultEngineUpgradeMetaDataDicByHash);
		Memory.Unlock(CarDB._partMetaDataDicByHash);
		Memory.Unlock(CarDB._visualUpgradeMetaDataDicByHash);
		TuningManager tuningManager = Hub.Instance.TuningManager;
		foreach (CarDB.CarMetaData carMetaData in CarDB._carMetaData)
		{
			string text = "cardb." + StringUtil.SafeKey(carMetaData.name);
			tuningManager.Apply(carMetaData, text);
		}
		foreach (CarDB.VisualUpgradeMetaData visualUpgradeMetaData in CarDB._visualUpgradeMetaDataDicByHash.Values)
		{
			string text2 = "upgradedb." + StringUtil.SafeKey(visualUpgradeMetaData.hashName);
			tuningManager.Apply(visualUpgradeMetaData, text2);
		}
		CarManager.Instance.SanitizeRecipes();
		Memory.Lock(CarDB._carMetaData, true);
		Memory.Lock(CarDB._defaultEngineUpgradeMetaDataDicByHash, true);
		Memory.Lock(CarDB._partMetaDataDicByHash, true);
		Memory.Lock(CarDB._visualUpgradeMetaDataDicByHash, true);
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x0001157C File Offset: 0x0000F77C
	public static void LoadMetaData()
	{
		Memory.Unlock(CarDB._carMetaData);
		Memory.Unlock(CarDB._defaultEngineUpgradeMetaDataDicByHash);
		Memory.Unlock(CarDB._partMetaDataDicByHash);
		Memory.Unlock(CarDB._visualUpgradeMetaDataDicByHash);
		string empty = string.Empty;
		TextAsset textAsset = CarDB.LoadTextAsset("Bundles/cars/cardatadb", ref empty);
		object obj = JSON.Parse(empty);
		if (Serialization.Deserialize<List<CarDB.CarMetaData>>(obj, ref CarDB._carMetaData))
		{
			foreach (CarDB.CarMetaData carMetaData in CarDB._carMetaData)
			{
				CarDB._carMetaDataLookup[carMetaData.hash] = carMetaData;
				CarDB._carMetaDataByClass[(CarClass.CAR_CLASS)carMetaData.carClass].Add(carMetaData);
				if (carMetaData.isDefault)
				{
					if (string.IsNullOrEmpty(CarDB._defaultCarPrefabInfo._name))
					{
						CarDB._defaultCarPrefabInfo._name = carMetaData.name;
						CarDB._defaultCarPrefabInfo._carClass = (CarClass.CAR_CLASS)carMetaData.carClass;
						CarDB._defaultCarPrefabInfo._name = carMetaData.name;
					}
					else
					{
						global::EB.Debug.LogWarning("More than one default car! " + CarDB._defaultCarPrefabInfo._name + " and " + carMetaData.name, new object[0]);
					}
					CarDB._defaultCarHash = carMetaData.hash;
				}
				if (carMetaData.isUnlockedByDefault)
				{
					CarDB._startingCarsList.Add(carMetaData.name);
				}
			}
		}
		Assets.Unload(textAsset);
		string empty2 = string.Empty;
		TextAsset textAsset2 = CarDB.LoadTextAsset("Bundles/cars/cardb", ref empty2);
		object obj2 = JSON.Parse(empty2);
		List<CarDB.EngineUpgradeMetaData> list = null;
		if (Serialization.Deserialize<List<CarDB.EngineUpgradeMetaData>>(Dot.Array("eu", obj2, null), ref list))
		{
			foreach (CarDB.EngineUpgradeMetaData engineUpgradeMetaData in list)
			{
				CarDB._defaultEngineUpgradeMetaDataDicByHash[engineUpgradeMetaData.Hash] = engineUpgradeMetaData;
				CarDB._defaultEngineUpgradeMetaDataDicByCat[(CarDB.ENGINE_UPGRADE_CATEGORY)engineUpgradeMetaData.category] = engineUpgradeMetaData;
			}
		}
		List<CarDB.PartMetaData> list2 = null;
		if (Serialization.Deserialize<List<CarDB.PartMetaData>>(Dot.Array("p", obj2, null), ref list2))
		{
			foreach (CarDB.PartMetaData partMetaData in list2)
			{
				CarDB._partMetaDataDicByHash[partMetaData.Hash] = partMetaData;
				if (CarDB.GetPartMetaData(partMetaData.PartCategory) == null)
				{
					CarDB._partMetaDataDicByCat[partMetaData.PartCategory] = new List<CarDB.PartMetaData>();
				}
				CarDB._partMetaDataDicByCat[partMetaData.PartCategory].Add(partMetaData);
			}
		}
		List<CarDB.VisualUpgradeMetaData> list3 = null;
		if (Serialization.Deserialize<List<CarDB.VisualUpgradeMetaData>>(Dot.Array("vu", obj2, null), ref list3))
		{
			foreach (CarDB.VisualUpgradeMetaData visualUpgradeMetaData in list3)
			{
				CarDB._visualUpgradeMetaDataDicByHash[visualUpgradeMetaData.Hash] = visualUpgradeMetaData;
				if (CarDB.GetVisualUpgradeMetaDataList(visualUpgradeMetaData.VisualUpgradeCategory) == null)
				{
					CarDB._visualUpgradeMetaDataDicByCat[visualUpgradeMetaData.VisualUpgradeCategory] = new List<CarDB.VisualUpgradeMetaData>();
				}
				CarDB._visualUpgradeMetaDataDicByCat[visualUpgradeMetaData.VisualUpgradeCategory].Add(visualUpgradeMetaData);
			}
		}
		Memory.Lock(CarDB._carMetaData, true);
		Memory.Lock(CarDB._defaultEngineUpgradeMetaDataDicByHash, true);
		Memory.Lock(CarDB._partMetaDataDicByHash, true);
		Memory.Lock(CarDB._visualUpgradeMetaDataDicByHash, true);
	}

	// Token: 0x060002C9 RID: 713 RVA: 0x00011950 File Offset: 0x0000FB50
	public static TextAsset LoadTextAsset(string assetName, ref string text)
	{
		if (Application.isPlaying)
		{
			TextAsset textAsset = Assets.Load<TextAsset>(assetName);
			text = textAsset.text;
			return textAsset;
		}
		StreamReader streamReader = new StreamReader(Application.dataPath + "/Bundles/cars/" + assetName + ".txt");
		text = streamReader.ReadToEnd();
		streamReader.Close();
		return null;
	}

	// Token: 0x060002CA RID: 714 RVA: 0x000119A4 File Offset: 0x0000FBA4
	public static CarDB.CarMetaData GetCarMetaData(int hash)
	{
		CarDB.CarMetaData carMetaData = null;
		if (CarDB._carMetaDataLookup.TryGetValue(hash, out carMetaData))
		{
			return carMetaData;
		}
		return null;
	}

	// Token: 0x060002CB RID: 715 RVA: 0x000119C8 File Offset: 0x0000FBC8
	public static CarDB.CarMetaData GetCarMetaData(string carName)
	{
		return CarDB.GetCarMetaData(Hash.StringHash(carName));
	}

	// Token: 0x060002CC RID: 716 RVA: 0x000119D8 File Offset: 0x0000FBD8
	public static CarDB.PartMetaData GetPartMetaData(int hash)
	{
		CarDB.PartMetaData partMetaData = null;
		if (CarDB._partMetaDataDicByHash.TryGetValue(hash, out partMetaData))
		{
			return partMetaData;
		}
		return null;
	}

	// Token: 0x060002CD RID: 717 RVA: 0x000119FC File Offset: 0x0000FBFC
	public static List<CarDB.PartMetaData> GetPartMetaData(CarDB.PART_CATEGORY category)
	{
		List<CarDB.PartMetaData> list = null;
		if (CarDB._partMetaDataDicByCat.TryGetValue(category, out list))
		{
			return list;
		}
		return null;
	}

	// Token: 0x060002CE RID: 718 RVA: 0x00011A20 File Offset: 0x0000FC20
	public static List<int> GetVisualUpgradeHashList()
	{
		return new List<int>(CarDB._visualUpgradeMetaDataDicByHash.Keys);
	}

	// Token: 0x060002CF RID: 719 RVA: 0x00011A34 File Offset: 0x0000FC34
	public static CarDB.VisualUpgradeMetaData GetVisualUpgradeMetaData(int hash)
	{
		CarDB.VisualUpgradeMetaData visualUpgradeMetaData = null;
		if (CarDB._visualUpgradeMetaDataDicByHash.TryGetValue(hash, out visualUpgradeMetaData))
		{
			return visualUpgradeMetaData;
		}
		return null;
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x00011A58 File Offset: 0x0000FC58
	public static List<CarDB.VisualUpgradeMetaData> GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY category)
	{
		List<CarDB.VisualUpgradeMetaData> list = null;
		if (CarDB._visualUpgradeMetaDataDicByCat.TryGetValue(category, out list))
		{
			return list;
		}
		return null;
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x00011A7C File Offset: 0x0000FC7C
	public static CarDB.EngineUpgradeMetaData GetEngineUpgradeMetaData(CarDB.ENGINE_UPGRADE_CATEGORY category)
	{
		CarDB.EngineUpgradeMetaData engineUpgradeMetaData = null;
		if (CarDB._defaultEngineUpgradeMetaDataDicByCat.TryGetValue(category, out engineUpgradeMetaData))
		{
			return engineUpgradeMetaData;
		}
		return null;
	}

	// Token: 0x060002D2 RID: 722 RVA: 0x00011AA0 File Offset: 0x0000FCA0
	public static int GetDefaultCarRecipeHash()
	{
		return CarDB._defaultCarHash;
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x00011AA8 File Offset: 0x0000FCA8
	public static List<string> GetAllVisualUpgradeListForCarName(string carName)
	{
		if (RandomVisualUpgrade.RandomVisualUpgradeList.ContainsKey(carName))
		{
			return RandomVisualUpgrade.RandomVisualUpgradeList[carName];
		}
		return null;
	}

	// Token: 0x060002D4 RID: 724 RVA: 0x00011AC8 File Offset: 0x0000FCC8
	public static string GetRandomVisualUpgradeListForCarName(string carName)
	{
		if (RandomVisualUpgrade.RandomVisualUpgradeList.ContainsKey(carName))
		{
			return RandomVisualUpgrade.RandomVisualUpgradeList[carName][global::UnityEngine.Random.Range(0, RandomVisualUpgrade.RandomVisualUpgradeList[carName].Count)];
		}
		return string.Empty;
	}

	// Token: 0x060002D5 RID: 725 RVA: 0x00011B14 File Offset: 0x0000FD14
	public static CarDB.Recipe GetDefaultRecipe()
	{
		return CarDB.GetRecipe(CarDB.GetCarMetaData(CarDB._defaultCarPrefabInfo._name));
	}

	// Token: 0x060002D6 RID: 726 RVA: 0x00011B2C File Offset: 0x0000FD2C
	private static int GetDefaultPartId(CarDB.PART_CATEGORY category)
	{
		if (!CarDB._partMetaDataDicByCat.ContainsKey(category))
		{
			return 0;
		}
		foreach (CarDB.PartMetaData partMetaData in CarDB._partMetaDataDicByCat[category])
		{
			if (partMetaData.isDefault)
			{
				return partMetaData.Hash;
			}
		}
		return 0;
	}

	// Token: 0x060002D7 RID: 727 RVA: 0x00011BBC File Offset: 0x0000FDBC
	private static int GetDefaultEngineUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY category)
	{
		return CarDB._defaultEngineUpgradeMetaDataDicByCat[category].upgradeValue;
	}

	// Token: 0x060002D8 RID: 728 RVA: 0x00011BD0 File Offset: 0x0000FDD0
	public static List<CarDB.CarMetaData> GetCars()
	{
		return CarDB._carMetaData;
	}

	// Token: 0x060002D9 RID: 729 RVA: 0x00011BD8 File Offset: 0x0000FDD8
	public static List<string> GetStartingCars()
	{
		return CarDB._startingCarsList;
	}

	// Token: 0x060002DA RID: 730 RVA: 0x00011BE0 File Offset: 0x0000FDE0
	public static List<CarDB.CarMetaData> GetCarDataForClass(CarClass.CAR_CLASS carClass)
	{
		return CarDB._carMetaDataByClass[carClass];
	}

	// Token: 0x060002DB RID: 731 RVA: 0x00011BF0 File Offset: 0x0000FDF0
	public static CarDB.Recipe GetRecipe(CarDB.CarMetaData carMetaData)
	{
		CarDB.Recipe recipe = new CarDB.Recipe();
		recipe.CarClass = (CarClass.CAR_CLASS)carMetaData.carClass;
		recipe.Name = carMetaData.name;
		for (int i = 0; i < Enum.GetValues(typeof(CarDB.PART_CATEGORY)).Length; i++)
		{
			recipe._partHashList[i] = CarDB.GetDefaultPartId((CarDB.PART_CATEGORY)i);
		}
		recipe.ResetAllEngineUpgrades();
		recipe.SetVisualUpgradeFromVUString(carMetaData.defaultVisualUpgrade);
		EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData = EngineUpgradeDB.GetEngineUpgradeMetaData(recipe.Name, CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(recipe._engineUpgradeList));
		if (engineUpgradeMetaData != null)
		{
			recipe.quartermile = engineUpgradeMetaData.quarterMile;
		}
		return recipe;
	}

	// Token: 0x060002DC RID: 732 RVA: 0x00011C8C File Offset: 0x0000FE8C
	public static int TotalVisibleCars(CarClass.CAR_CLASS carClass)
	{
		int num = 0;
		foreach (CarDB.CarMetaData carMetaData in CarDB._carMetaDataByClass[carClass])
		{
			if (!carMetaData.isHidden)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x060002DD RID: 733 RVA: 0x00011D04 File Offset: 0x0000FF04
	public static CarDB.Recipe GetRandomRecipe(CarClass.CAR_CLASS carClass, float minQM, bool includeHeros = true)
	{
		List<CarDB.CarMetaData> list = new List<CarDB.CarMetaData>();
		foreach (CarDB.CarMetaData carMetaData in CarDB._carMetaDataByClass[carClass])
		{
			if (!carMetaData.isHidden)
			{
				if (includeHeros || !carMetaData.isHero)
				{
					EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData = EngineUpgradeDB.GetEngineUpgradeMetaData(carMetaData.name, CarEngineUpgrade.StockEngineUpgradeIndexString);
					if (engineUpgradeMetaData.quarterMile >= minQM)
					{
						list.Add(carMetaData);
					}
				}
			}
		}
		if (list.Count == 0)
		{
			foreach (CarDB.CarMetaData carMetaData2 in CarDB._carMetaDataByClass[carClass])
			{
				if (carMetaData2.isHidden && carMetaData2.isUsed)
				{
					CarDB.CarMetaData carMetaData3 = CarDB.GetCarMetaData(carMetaData2.unlockName);
					if (!carMetaData3.isHidden)
					{
						EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData2 = EngineUpgradeDB.GetEngineUpgradeMetaData(carMetaData2.name, CarEngineUpgrade.StockEngineUpgradeIndexString);
						if (engineUpgradeMetaData2.quarterMile >= minQM)
						{
							list.Add(carMetaData2);
						}
					}
				}
			}
			if (list.Count == 0)
			{
				global::EB.Debug.LogError("No cars can be found for class: " + carClass, new object[0]);
				foreach (CarDB.CarMetaData carMetaData4 in CarDB._carMetaDataByClass[carClass])
				{
					if (carMetaData4.isUsed)
					{
						CarDB.CarMetaData carMetaData5 = CarDB.GetCarMetaData(carMetaData4.unlockName);
						if (!carMetaData5.isHidden)
						{
							EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData3 = EngineUpgradeDB.GetEngineUpgradeMetaData(carMetaData4.name, CarEngineUpgrade.StockEngineUpgradeIndexString);
							list.Add(carMetaData4);
						}
					}
				}
			}
			if (list.Count == 0)
			{
				global::EB.Debug.LogError("No used cars can be found for class: " + carClass + ", just picking any non-hidden car!", new object[0]);
				foreach (CarDB.CarMetaData carMetaData6 in CarDB._carMetaDataByClass[carClass])
				{
					if (!carMetaData6.isHidden)
					{
						EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData4 = EngineUpgradeDB.GetEngineUpgradeMetaData(carMetaData6.name, CarEngineUpgrade.StockEngineUpgradeIndexString);
						list.Add(carMetaData6);
					}
				}
			}
		}
		int num = global::UnityEngine.Random.Range(0, list.Count);
		return CarDB.GetRecipe(list[num]);
	}

	// Token: 0x060002DE RID: 734 RVA: 0x00011FF0 File Offset: 0x000101F0
	public static CarDB.Recipe GetRandomRecipe(bool includeHeros = true)
	{
		List<CarDB.CarMetaData> list = new List<CarDB.CarMetaData>();
		foreach (CarDB.CarMetaData carMetaData in CarDB._carMetaData)
		{
			if (!carMetaData.isHidden)
			{
				if (includeHeros || !carMetaData.isHero)
				{
					list.Add(carMetaData);
				}
			}
		}
		int num = global::UnityEngine.Random.Range(0, list.Count);
		return CarDB.GetRecipe(list[num]);
	}

	// Token: 0x060002DF RID: 735 RVA: 0x00012098 File Offset: 0x00010298
	public static CarDB.Recipe GetRecipe(string prefabName)
	{
		return CarDB.GetRecipe(CarDB.GetCarMetaData(prefabName));
	}

	// Token: 0x060002E0 RID: 736 RVA: 0x000120A8 File Offset: 0x000102A8
	public static CarDB.Recipe GetRecipeForQuarterMile(string prefabName, float quarterMileTime, float quarterMileTimeMin, float quarterMileTimeMax, int minPI = -1)
	{
		CarDB.Recipe recipe = CarDB.GetRecipe(prefabName);
		return CarDB.AddEngineUpgradeToRecipe(prefabName, quarterMileTime, quarterMileTimeMin, quarterMileTimeMax, recipe, minPI);
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x000120C8 File Offset: 0x000102C8
	public static CarDB.Recipe GetRandomRecipeForQuarterMile(float quarterMileTime, float quarterMileTimeMin, float quarterMileTimeMax)
	{
		CarDB.Recipe randomRecipe = CarDB.GetRandomRecipe(true);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(randomRecipe.PrefabPath);
		return CarDB.AddEngineUpgradeToRecipe(fileNameWithoutExtension, quarterMileTime, quarterMileTimeMin, quarterMileTimeMax, randomRecipe, -1);
	}

	// Token: 0x060002E2 RID: 738 RVA: 0x000120F4 File Offset: 0x000102F4
	public static CarDB.Recipe GetRandomRecipeForQuarterMile(CarClass.CAR_CLASS carClass, float quarterMileTime, float quarterMileTimeMin, float quarterMileTimeMax, bool includeHeros = true)
	{
		CarDB.Recipe randomRecipe = CarDB.GetRandomRecipe(carClass, quarterMileTimeMin, includeHeros);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(randomRecipe.PrefabPath);
		return CarDB.AddEngineUpgradeToRecipe(fileNameWithoutExtension, quarterMileTime, quarterMileTimeMin, quarterMileTimeMax, randomRecipe, -1);
	}

	// Token: 0x060002E3 RID: 739 RVA: 0x00012124 File Offset: 0x00010324
	public static CarDB.Recipe GetRandomPrestigeRecipeForQuarterMile(CarClass.CAR_CLASS carClass, float quarterMileTime, float quarterMileTimeMin, float quarterMileTimeMax, bool includeHeros = true)
	{
		CarDB.Recipe randomRecipe = CarDB.GetRandomRecipe(includeHeros);
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(randomRecipe.hash);
		if (carClass >= (CarClass.CAR_CLASS)carMetaData.prestigeUpgradeList.Count)
		{
			global::EB.Debug.LogWarning(string.Concat(new object[] { "Prestige level ", carClass, " isn't set for ", randomRecipe.Name, ". Using a different random recipe." }), new object[0]);
			return CarDB.GetRandomRecipeForQuarterMile(carClass, quarterMileTime, quarterMileTimeMin, quarterMileTimeMax, true);
		}
		string text = carMetaData.prestigeUpgradeList[(int)carClass];
		randomRecipe.PrestigeCar = text;
		randomRecipe.CarClass = carClass;
		return CarDB.AddEngineUpgradeToRecipe(text, quarterMileTime, quarterMileTimeMin, quarterMileTimeMax, randomRecipe, -1);
	}

	// Token: 0x060002E4 RID: 740 RVA: 0x000121C8 File Offset: 0x000103C8
	private static CarDB.Recipe AddEngineUpgradeToRecipe(string carPrefabName, float quarterMileTime, float quarterMileTimeMin, float quarterMileTimeMax, CarDB.Recipe carRecipe, int minPI = -1)
	{
		EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetadataForQuarterMile = EngineUpgradeDB.GetEngineUpgradeMetadataForQuarterMile(carPrefabName, quarterMileTime, quarterMileTimeMin, quarterMileTimeMax, minPI);
		List<int> engineUpgradeIndexListFromUpgradeString = CarEngineUpgrade.GetEngineUpgradeIndexListFromUpgradeString(engineUpgradeMetadataForQuarterMile.engineUpgradeString);
		for (int i = 0; i < engineUpgradeIndexListFromUpgradeString.Count; i++)
		{
			carRecipe.SetUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)i, engineUpgradeIndexListFromUpgradeString[i]);
		}
		carRecipe.quartermile = engineUpgradeMetadataForQuarterMile.quarterMile;
		return carRecipe;
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x00012224 File Offset: 0x00010424
	public static string GetPrefabPath(string prefabName)
	{
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(prefabName);
		if (carMetaData != null)
		{
			return "Bundles/cars/attributes/" + carMetaData.name;
		}
		return null;
	}

	// Token: 0x060002E6 RID: 742 RVA: 0x00012250 File Offset: 0x00010450
	public static int GetVisualUpgradeHashFromString(string visualUpgradeString, CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory)
	{
		if (visualUpgradeString.Equals(string.Empty))
		{
			return -1;
		}
		string[] array = visualUpgradeString.Split(new char[] { '&' });
		if ((CarDB.VISUAL_UPGRADE_CATEGORY)array.Length <= visualUpgradeCategory)
		{
			return -1;
		}
		return Convert.ToInt32(array[(int)visualUpgradeCategory]);
	}

	// Token: 0x060002E7 RID: 743 RVA: 0x00012294 File Offset: 0x00010494
	public static string TrimCarNamePrefix(string carName)
	{
		if (string.IsNullOrEmpty(carName))
		{
			return carName;
		}
		return carName.Remove(0, "car_attribute_".Length);
	}

	// Token: 0x060002E8 RID: 744 RVA: 0x000122B4 File Offset: 0x000104B4
	public static string AddCarNamePrefix(string carName)
	{
		if (!carName.StartsWith("car_attribute_"))
		{
			return "car_attribute_" + carName;
		}
		return carName;
	}

	// Token: 0x060002E9 RID: 745 RVA: 0x000122D4 File Offset: 0x000104D4
	public static void DebugPrintCarHash()
	{
		foreach (CarDB.CarMetaData carMetaData in CarDB._carMetaData)
		{
			global::EB.Debug.Log(carMetaData.name + " " + carMetaData.hash, new object[0]);
		}
	}

	// Token: 0x060002EA RID: 746 RVA: 0x00012358 File Offset: 0x00010558
	public static void DebugPrintCarRecipes()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		foreach (CarDB.CarMetaData carMetaData in CarDB._carMetaData)
		{
			if (carMetaData.isHidden)
			{
				text = text + CarDB.GetRecipe(carMetaData).ToJson() + "\n";
			}
			else
			{
				text2 = text2 + CarDB.GetRecipe(carMetaData).ToJson() + "\n";
			}
		}
		global::EB.Debug.Log("Non-Hidden Recipes:\n" + text2 + "\n\nHidden Recipes:\n" + text, new object[0]);
	}

	// Token: 0x060002EB RID: 747 RVA: 0x0001241C File Offset: 0x0001061C
	public static void BuildCSCarList(Hashtable eBrakeUpgrades)
	{
		if (!Directory.Exists("../../../../work/sparx-fast/config/parts"))
		{
			Directory.CreateDirectory("../../../../work/sparx-fast/config/parts");
		}
		string fullPath = Path.GetFullPath(Path.Combine("../../../../work/sparx-fast/config/parts", "cars.json"));
		List<Hashtable> list = new List<Hashtable>();
		foreach (CarDB.CarMetaData carMetaData in CarDB._carMetaData)
		{
			CarDB.Recipe recipe = CarDB.GetRecipe(carMetaData);
			if (recipe != null)
			{
				Hashtable hashtable = recipe.ToHashtable();
				hashtable["hash"] = recipe.hash;
				list.Add(hashtable);
			}
		}
		File.WriteAllText(fullPath, JSON.Stringify(new Hashtable
		{
			{ "recipes", list },
			{ "eBrakeUpgrades", eBrakeUpgrades }
		}));
	}

	// Token: 0x060002EC RID: 748 RVA: 0x00012518 File Offset: 0x00010718
	public static Dictionary<string, int> BuildCarClassMapping()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (CarDB.CarMetaData carMetaData in CarDB._carMetaData)
		{
			CarDB.Recipe recipe = CarDB.GetRecipe(carMetaData);
			if (recipe != null)
			{
				dictionary[recipe.Name] = (int)recipe.CarClass;
			}
		}
		return dictionary;
	}

	// Token: 0x060002ED RID: 749 RVA: 0x0001259C File Offset: 0x0001079C
	public static Dictionary<int, string> BuildVUMapping()
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (KeyValuePair<int, CarDB.VisualUpgradeMetaData> keyValuePair in CarDB._visualUpgradeMetaDataDicByHash)
		{
			if (keyValuePair.Key != -1)
			{
				if (keyValuePair.Key != 0)
				{
					dictionary.Add(keyValuePair.Key, keyValuePair.Value.hashName);
				}
			}
		}
		return dictionary;
	}

	// Token: 0x04000224 RID: 548
	public const string CAR_NAME_PREFIX = "car_attribute_";

	// Token: 0x04000225 RID: 549
	private static Dictionary<int, CarDB.PartMetaData> _partMetaDataDicByHash = new Dictionary<int, CarDB.PartMetaData>();

	// Token: 0x04000226 RID: 550
	private static Dictionary<CarDB.PART_CATEGORY, List<CarDB.PartMetaData>> _partMetaDataDicByCat = new Dictionary<CarDB.PART_CATEGORY, List<CarDB.PartMetaData>>();

	// Token: 0x04000227 RID: 551
	private static Dictionary<int, CarDB.VisualUpgradeMetaData> _visualUpgradeMetaDataDicByHash = new Dictionary<int, CarDB.VisualUpgradeMetaData>();

	// Token: 0x04000228 RID: 552
	private static Dictionary<CarDB.VISUAL_UPGRADE_CATEGORY, List<CarDB.VisualUpgradeMetaData>> _visualUpgradeMetaDataDicByCat = new Dictionary<CarDB.VISUAL_UPGRADE_CATEGORY, List<CarDB.VisualUpgradeMetaData>>();

	// Token: 0x04000229 RID: 553
	private static Dictionary<int, CarDB.EngineUpgradeMetaData> _defaultEngineUpgradeMetaDataDicByHash = new Dictionary<int, CarDB.EngineUpgradeMetaData>();

	// Token: 0x0400022A RID: 554
	private static Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, CarDB.EngineUpgradeMetaData> _defaultEngineUpgradeMetaDataDicByCat = new Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, CarDB.EngineUpgradeMetaData>();

	// Token: 0x0400022B RID: 555
	private static int _defaultCarHash;

	// Token: 0x0400022C RID: 556
	private static CarDB.CarPrefabInfo _defaultCarPrefabInfo;

	// Token: 0x0400022D RID: 557
	private static List<CarDB.CarMetaData> _carMetaData = new List<CarDB.CarMetaData>();

	// Token: 0x0400022E RID: 558
	private static Dictionary<int, CarDB.CarMetaData> _carMetaDataLookup = new Dictionary<int, CarDB.CarMetaData>();

	// Token: 0x0400022F RID: 559
	private static Dictionary<CarClass.CAR_CLASS, List<CarDB.CarMetaData>> _carMetaDataByClass = new Dictionary<CarClass.CAR_CLASS, List<CarDB.CarMetaData>>();

	// Token: 0x04000230 RID: 560
	private static List<string> _startingCarsList = new List<string>();

	// Token: 0x02000060 RID: 96
	public enum PART_CATEGORY
	{
		// Token: 0x04000232 RID: 562
		BODY,
		// Token: 0x04000233 RID: 563
		RIM_FRONT,
		// Token: 0x04000234 RID: 564
		RIM_BLUR_FRONT,
		// Token: 0x04000235 RID: 565
		BRAKE_FRONT,
		// Token: 0x04000236 RID: 566
		BRAKE_REAR,
		// Token: 0x04000237 RID: 567
		SPOILER,
		// Token: 0x04000238 RID: 568
		LENS_FLARE_COLLIDER,
		// Token: 0x04000239 RID: 569
		SHADOW,
		// Token: 0x0400023A RID: 570
		UNDERGLOW,
		// Token: 0x0400023B RID: 571
		LICENSE_PLATE,
		// Token: 0x0400023C RID: 572
		TIRE_FRONT,
		// Token: 0x0400023D RID: 573
		TIRE_REAR,
		// Token: 0x0400023E RID: 574
		RIM_REAR,
		// Token: 0x0400023F RID: 575
		RIM_BLUR_REAR
	}

	// Token: 0x02000061 RID: 97
	public enum BODY_PART_SIDE
	{
		// Token: 0x04000241 RID: 577
		FL,
		// Token: 0x04000242 RID: 578
		FR,
		// Token: 0x04000243 RID: 579
		RL,
		// Token: 0x04000244 RID: 580
		RR
	}

	// Token: 0x02000062 RID: 98
	public enum ENGINE_UPGRADE_CATEGORY
	{
		// Token: 0x04000246 RID: 582
		ENGINE,
		// Token: 0x04000247 RID: 583
		INTAKE,
		// Token: 0x04000248 RID: 584
		EXHAUST,
		// Token: 0x04000249 RID: 585
		GEARBOX,
		// Token: 0x0400024A RID: 586
		FLYWHEEL,
		// Token: 0x0400024B RID: 587
		TIRES,
		// Token: 0x0400024C RID: 588
		BODY,
		// Token: 0x0400024D RID: 589
		NITROUS,
		// Token: 0x0400024E RID: 590
		SUSPENSION
	}

	// Token: 0x02000063 RID: 99
	public enum VISUAL_UPGRADE_CATEGORY
	{
		// Token: 0x04000250 RID: 592
		BODY,
		// Token: 0x04000251 RID: 593
		DECAL_BODY,
		// Token: 0x04000252 RID: 594
		DECAL_HOOD,
		// Token: 0x04000253 RID: 595
		VINYL,
		// Token: 0x04000254 RID: 596
		UNDERGLOW,
		// Token: 0x04000255 RID: 597
		SPOILER,
		// Token: 0x04000256 RID: 598
		SPOILER_MATERIAL,
		// Token: 0x04000257 RID: 599
		RIM,
		// Token: 0x04000258 RID: 600
		RIM_MATERIAL,
		// Token: 0x04000259 RID: 601
		RIM_REAR,
		// Token: 0x0400025A RID: 602
		RIM_MATERIAL_REAR
	}

	// Token: 0x02000064 RID: 100
	public enum VISUAL_UPGRADE_DEVICE_TYPE
	{
		// Token: 0x0400025C RID: 604
		ALL,
		// Token: 0x0400025D RID: 605
		SAMSUNG,
		// Token: 0x0400025E RID: 606
		ANDROID,
		// Token: 0x0400025F RID: 607
		APPLE,
		// Token: 0x04000260 RID: 608
		SONY
	}

	// Token: 0x02000065 RID: 101
	public enum ENVIRONMENT_TYPE
	{
		// Token: 0x04000262 RID: 610
		GARAGE,
		// Token: 0x04000263 RID: 611
		CITY,
		// Token: 0x04000264 RID: 612
		WAREHOUSE,
		// Token: 0x04000265 RID: 613
		AIRPORT
	}

	// Token: 0x02000066 RID: 102
	public struct CarPrefabInfo
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060002EE RID: 750 RVA: 0x00012640 File Offset: 0x00010840
		public int hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = Hash.StringHash(this._name);
				}
				return this._hash;
			}
		}

		// Token: 0x04000266 RID: 614
		public string _name;

		// Token: 0x04000267 RID: 615
		public string _prestigeCar;

		// Token: 0x04000268 RID: 616
		public string _tournamentID;

		// Token: 0x04000269 RID: 617
		public float _eliteLTransmissionApplied;

		// Token: 0x0400026A RID: 618
		public CarClass.CAR_CLASS _carClass;

		// Token: 0x0400026B RID: 619
		private int _hash;
	}

	// Token: 0x02000067 RID: 103
	[global::EB.Serializable(Tag = "carmd")]
	public class CarMetaData
	{
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x0001269C File Offset: 0x0001089C
		// (set) Token: 0x060002F1 RID: 753 RVA: 0x000126EC File Offset: 0x000108EC
		public string friendlyName
		{
			get
			{
				string text = "ID_UI_CAR_NAME_STANDARD";
				if (this.isUsed)
				{
					text = "ID_UI_CAR_NAME_USED";
				}
				else if (this.isFurious)
				{
					text = "ID_UI_CAR_NAME_FURIOUS";
				}
				return Localizer.Format(text, new object[] { this._friendlyName });
			}
			set
			{
				this._friendlyName = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x000126F8 File Offset: 0x000108F8
		public int carTokenBuyPrice
		{
			get
			{
				return CarTokenManager.Instance.GetCarTokenInfo(this.name).buyPrice;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x00012710 File Offset: 0x00010910
		public int carTokenSellValue
		{
			get
			{
				return CarTokenManager.Instance.GetCarTokenInfo(this.name).sellValue;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x00012728 File Offset: 0x00010928
		public int carTokenOnSalePrice
		{
			get
			{
				return CarTokenManager.Instance.GetCarTokenInfo(this.name).onSalePrice;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x00012740 File Offset: 0x00010940
		public int carTokenSaleExpiryTime
		{
			get
			{
				return CarTokenManager.Instance.GetCarTokenInfo(this.name).saleTimeRemaining;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x00012758 File Offset: 0x00010958
		// (set) Token: 0x060002F7 RID: 759 RVA: 0x0001280C File Offset: 0x00010A0C
		public List<CarDB.VISUAL_UPGRADE_CATEGORY> nonCustomizableVUpgradeList
		{
			get
			{
				if ((this._nonCustomizableVUpgradeList != null && this._nonCustomizableVUpgradeList.Count > 0) || string.IsNullOrEmpty(this.nonCustomizableVUpgrades))
				{
					return this._nonCustomizableVUpgradeList;
				}
				string[] array = this.nonCustomizableVUpgrades.Split(new char[] { '&' });
				foreach (string text in array)
				{
					int num = 0;
					if (int.TryParse(text, out num))
					{
						this._nonCustomizableVUpgradeList.Add((CarDB.VISUAL_UPGRADE_CATEGORY)num);
					}
					else
					{
						global::EB.Debug.LogError("Bad nonCustomizableVUpgrades string for " + this.name, new object[0]);
					}
				}
				return this._nonCustomizableVUpgradeList;
			}
			set
			{
				this.nonCustomizableVUpgrades = string.Empty;
				foreach (CarDB.VISUAL_UPGRADE_CATEGORY visual_UPGRADE_CATEGORY in value)
				{
					string text = this.nonCustomizableVUpgrades;
					int num = (int)visual_UPGRADE_CATEGORY;
					this.nonCustomizableVUpgrades = text + num.ToString() + "&";
				}
				this.nonCustomizableVUpgrades = this.nonCustomizableVUpgrades.TrimEnd(new char[] { '&' });
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x000128AC File Offset: 0x00010AAC
		// (set) Token: 0x060002F9 RID: 761 RVA: 0x0001293C File Offset: 0x00010B3C
		public List<int> nonCustomizableVUpgradeHashList
		{
			get
			{
				if ((this._nonCustomizableVUpgradeHashList != null && this._nonCustomizableVUpgradeHashList.Count > 0) || string.IsNullOrEmpty(this.nonCustomizableVUpgradeHashes))
				{
					return this._nonCustomizableVUpgradeHashList;
				}
				string[] array = this.nonCustomizableVUpgradeHashes.Split(new char[] { '&' });
				foreach (string text in array)
				{
					int num = 0;
					int.TryParse(text, out num);
					this._nonCustomizableVUpgradeHashList.Add(num);
				}
				return this._nonCustomizableVUpgradeHashList;
			}
			set
			{
				this.nonCustomizableVUpgradeHashes = string.Empty;
				foreach (int num in value)
				{
					this.nonCustomizableVUpgradeHashes = this.nonCustomizableVUpgradeHashes + num.ToString() + '&';
				}
				this.nonCustomizableVUpgradeHashes = this.nonCustomizableVUpgradeHashes.TrimEnd(new char[] { '&' });
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060002FA RID: 762 RVA: 0x000129DC File Offset: 0x00010BDC
		// (set) Token: 0x060002FB RID: 763 RVA: 0x00012A6C File Offset: 0x00010C6C
		public List<string> prestigeUpgradeList
		{
			get
			{
				if ((this._prestigeUpgrade != null && this._prestigeUpgrade.Count > 0) || string.IsNullOrEmpty(this.prestigeUpgrade))
				{
					return this._prestigeUpgrade;
				}
				string[] array = this.prestigeUpgrade.Split(new char[] { '&' });
				foreach (string text in array)
				{
					this._prestigeUpgrade.Add("car_attribute_prestige_" + text);
				}
				return this._prestigeUpgrade;
			}
			set
			{
				this.prestigeUpgrade = string.Empty;
				foreach (string text in value)
				{
					if (!string.IsNullOrEmpty(text))
					{
						this.prestigeUpgrade += text.Substring("car_attribute_prestige_".Length);
					}
					this.prestigeUpgrade += "&";
				}
				this.prestigeUpgrade = this.prestigeUpgrade.TrimEnd(new char[] { '&' });
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060002FC RID: 764 RVA: 0x00012B30 File Offset: 0x00010D30
		public int hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = Hash.StringHash(this.name);
				}
				return this._hash;
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00012B60 File Offset: 0x00010D60
		public bool HasNoCost()
		{
			return this.carTokenBuyPrice <= 0 && this.hardCost <= 0 && this.softCost <= 0 && !this.isHero;
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00012BA0 File Offset: 0x00010DA0
		public bool IsGachaOnly()
		{
			bool flag = this.HasNoCost();
			if (flag)
			{
				List<string> rewardCars = FastGachaManager.Instance.GetRewardCars("base");
				if (!rewardCars.Contains(this.name))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400026C RID: 620
		[global::EB.Serializable(Tag = "n")]
		public string name;

		// Token: 0x0400026D RID: 621
		[global::EB.Serializable(Tag = "fn")]
		public string _friendlyName;

		// Token: 0x0400026E RID: 622
		[global::EB.Serializable(Tag = "l")]
		public string logoSpriteName;

		// Token: 0x0400026F RID: 623
		[global::EB.Serializable(Tag = "sc")]
		public int softCost;

		// Token: 0x04000270 RID: 624
		[global::EB.Serializable(Tag = "scs")]
		public int softCostSale;

		// Token: 0x04000271 RID: 625
		[global::EB.Serializable(Tag = "hc")]
		public int hardCost;

		// Token: 0x04000272 RID: 626
		[global::EB.Serializable(Tag = "hcs")]
		public int hardCostSale;

		// Token: 0x04000273 RID: 627
		[global::EB.Serializable(Tag = "c")]
		public int carClass;

		// Token: 0x04000274 RID: 628
		[global::EB.Serializable(Tag = "e")]
		public int engineType;

		// Token: 0x04000275 RID: 629
		[global::EB.Serializable(Tag = "id")]
		public bool isDefault;

		// Token: 0x04000276 RID: 630
		[global::EB.Serializable(Tag = "iu")]
		public bool isUnlockedByDefault;

		// Token: 0x04000277 RID: 631
		[global::EB.Serializable(Tag = "un")]
		public string unlockName;

		// Token: 0x04000278 RID: 632
		[global::EB.Serializable(Tag = "up")]
		public string unlockPrereq;

		// Token: 0x04000279 RID: 633
		[global::EB.Serializable(Tag = "ih")]
		public bool isHidden;

		// Token: 0x0400027A RID: 634
		[global::EB.Serializable(Tag = "shf")]
		public bool ShowHeroFlag;

		// Token: 0x0400027B RID: 635
		[global::EB.Serializable(Tag = "sp")]
		public int sortPriority;

		// Token: 0x0400027C RID: 636
		[global::EB.Serializable(Tag = "dvu")]
		public string defaultVisualUpgrade;

		// Token: 0x0400027D RID: 637
		[global::EB.Serializable(Tag = "ipc")]
		public bool isPrestige;

		// Token: 0x0400027E RID: 638
		[global::EB.Serializable(Tag = "ncvu")]
		public string nonCustomizableVUpgrades;

		// Token: 0x0400027F RID: 639
		[global::EB.Serializable(Tag = "ncvuh")]
		public string nonCustomizableVUpgradeHashes;

		// Token: 0x04000280 RID: 640
		public bool isLegendary;

		// Token: 0x04000281 RID: 641
		public bool isHero;

		// Token: 0x04000282 RID: 642
		[global::EB.Serializable(Tag = "used")]
		public bool isUsed;

		// Token: 0x04000283 RID: 643
		[global::EB.Serializable(Tag = "furious")]
		public bool isFurious;

		// Token: 0x04000284 RID: 644
		private List<CarDB.VISUAL_UPGRADE_CATEGORY> _nonCustomizableVUpgradeList = new List<CarDB.VISUAL_UPGRADE_CATEGORY>();

		// Token: 0x04000285 RID: 645
		private List<int> _nonCustomizableVUpgradeHashList = new List<int>();

		// Token: 0x04000286 RID: 646
		[global::EB.Serializable(Tag = "pru")]
		public string prestigeUpgrade;

		// Token: 0x04000287 RID: 647
		private List<string> _prestigeUpgrade = new List<string>();

		// Token: 0x04000288 RID: 648
		private int _hash;
	}

	// Token: 0x02000068 RID: 104
	[global::EB.Serializable]
	public class PartMetaData
	{
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000300 RID: 768 RVA: 0x00012BE8 File Offset: 0x00010DE8
		public int Hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = global::EB.Hash.StringHash(this.partName);
				}
				return this._hash;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000301 RID: 769 RVA: 0x00012C18 File Offset: 0x00010E18
		public CarDB.PART_CATEGORY PartCategory
		{
			get
			{
				return (CarDB.PART_CATEGORY)this.partCategory;
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00012C20 File Offset: 0x00010E20
		public override int GetHashCode()
		{
			return this.Hash;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00012C28 File Offset: 0x00010E28
		public override bool Equals(object obj)
		{
			return this.GetHashCode() == obj.GetHashCode();
		}

		// Token: 0x04000289 RID: 649
		[global::EB.Serializable(Tag = "pc")]
		public int partCategory;

		// Token: 0x0400028A RID: 650
		[global::EB.Serializable(Tag = "pn")]
		public string partName;

		// Token: 0x0400028B RID: 651
		[global::EB.Serializable(Tag = "isd")]
		public bool isDefault;

		// Token: 0x0400028C RID: 652
		private int _hash;
	}

	// Token: 0x02000069 RID: 105
	[global::EB.Serializable]
	public class EngineUpgradeMetaData
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000305 RID: 773 RVA: 0x00012C40 File Offset: 0x00010E40
		public int Hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = global::EB.Hash.StringHash(((CarDB.ENGINE_UPGRADE_CATEGORY)this.category).ToString());
				}
				return this._hash;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000306 RID: 774 RVA: 0x00012C7C File Offset: 0x00010E7C
		public CarDB.ENGINE_UPGRADE_CATEGORY UpgradeCategory
		{
			get
			{
				return (CarDB.ENGINE_UPGRADE_CATEGORY)this.category;
			}
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00012C84 File Offset: 0x00010E84
		public override int GetHashCode()
		{
			return this.Hash;
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00012C8C File Offset: 0x00010E8C
		public override bool Equals(object obj)
		{
			return this.GetHashCode() == obj.GetHashCode();
		}

		// Token: 0x0400028D RID: 653
		[global::EB.Serializable(Tag = "un")]
		public int category;

		// Token: 0x0400028E RID: 654
		[global::EB.Serializable(Tag = "uv")]
		public int upgradeValue;

		// Token: 0x0400028F RID: 655
		private int _hash;
	}

	// Token: 0x0200006A RID: 106
	[global::EB.Serializable(Tag = "upgrademd")]
	public class VisualUpgradeMetaData
	{
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00012CA4 File Offset: 0x00010EA4
		public string hashName
		{
			get
			{
				return this.visualUpgradeName + this.visualUpgradeCategory.ToString();
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600030B RID: 779 RVA: 0x00012CBC File Offset: 0x00010EBC
		public int Hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = global::EB.Hash.StringHash(this.hashName);
				}
				return this._hash;
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00012CEC File Offset: 0x00010EEC
		public override int GetHashCode()
		{
			return this.Hash;
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00012CF4 File Offset: 0x00010EF4
		public CarDB.VISUAL_UPGRADE_CATEGORY VisualUpgradeCategory
		{
			get
			{
				return (CarDB.VISUAL_UPGRADE_CATEGORY)this.visualUpgradeCategory;
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00012CFC File Offset: 0x00010EFC
		public override bool Equals(object obj)
		{
			return this.GetHashCode() == obj.GetHashCode();
		}

		// Token: 0x04000290 RID: 656
		[global::EB.Serializable(Tag = "vuc")]
		public int visualUpgradeCategory;

		// Token: 0x04000291 RID: 657
		[global::EB.Serializable(Tag = "vun")]
		public string visualUpgradeName;

		// Token: 0x04000292 RID: 658
		[global::EB.Serializable(Tag = "vupp")]
		public string visualUpgradePrefabPath;

		// Token: 0x04000293 RID: 659
		[global::EB.Serializable(Tag = "vuuin")]
		public string visualUpgradeUIName;

		// Token: 0x04000294 RID: 660
		[global::EB.Serializable(Tag = "vuhc")]
		public float visualUpgradeHardCurrency;

		// Token: 0x04000295 RID: 661
		[global::EB.Serializable(Tag = "vuhcs")]
		public float visualUpgradeHardCurrencySale;

		// Token: 0x04000296 RID: 662
		[global::EB.Serializable(Tag = "vusc")]
		public float visualUpgradeSoftCurrency;

		// Token: 0x04000297 RID: 663
		[global::EB.Serializable(Tag = "vuscs")]
		public float visualUpgradeSoftCurrencySale;

		// Token: 0x04000298 RID: 664
		[global::EB.Serializable(Tag = "vuuiin")]
		public string visualUpgradeUIIconName;

		// Token: 0x04000299 RID: 665
		[global::EB.Serializable(Tag = "vuuiinl")]
		public string visualUpgradeUIIconNameLarge;

		// Token: 0x0400029A RID: 666
		[global::EB.Serializable(Tag = "vul")]
		public bool visualUpgradeLocked;

		// Token: 0x0400029B RID: 667
		[global::EB.Serializable(Tag = "vuscsb")]
		public float visualUpgradeSoftCurrencyStyleBonus;

		// Token: 0x0400029C RID: 668
		[global::EB.Serializable(Tag = "vuoem")]
		public bool visualUpgradeOEM;

		// Token: 0x0400029D RID: 669
		[global::EB.Serializable(Tag = "vuuiso")]
		public int visualUpgradeUIScreenOrder;

		// Token: 0x0400029E RID: 670
		[global::EB.Serializable(Tag = "vudt")]
		public int visualUpgradeDeviceType;

		// Token: 0x0400029F RID: 671
		[global::EB.Serializable(Tag = "vuh")]
		public bool visualUpgradeHidden;

		// Token: 0x040002A0 RID: 672
		[global::EB.Serializable(Tag = "cust")]
		public bool visualUpgradeCustomizable;

		// Token: 0x040002A1 RID: 673
		[global::EB.Serializable(Tag = "new")]
		public bool visualUpgradeNew;

		// Token: 0x040002A2 RID: 674
		[global::EB.Serializable(Tag = "mat")]
		public int visualUpgradeDefaultMaterialHash;

		// Token: 0x040002A3 RID: 675
		private int _hash;
	}

	// Token: 0x0200006B RID: 107
	public class Recipe
	{
		// Token: 0x0600030F RID: 783 RVA: 0x00012D0C File Offset: 0x00010F0C
		public Recipe()
		{
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00012D9C File Offset: 0x00010F9C
		public Recipe(string data)
			: this(JSON.Parse(data) as Hashtable)
		{
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00012DB0 File Offset: 0x00010FB0
		public Recipe(Hashtable obj)
		{
			this.CarClass = (CarClass.CAR_CLASS)Dot.Integer("c", obj, 0);
			this.Name = CarDB.AddCarNamePrefix(Dot.String("n", obj, string.Empty));
			this.TournamentID = Dot.String("tid", obj, string.Empty);
			int num = Dot.Integer("dc", obj, -1);
			this.DemotedCarClass = (CarClass.CAR_CLASS)((num != -1) ? num : ((int)this.CarClass));
			string text = Dot.String("pc", obj, string.Empty);
			if (!string.IsNullOrEmpty(text))
			{
				this.PrestigeCar = CarDB.AddCarNamePrefix(Dot.String("pc", obj, string.Empty));
			}
			this._partHashList = Util.GetIntArray(Dot.Array("p", obj, null));
			int length = Enum.GetValues(typeof(CarDB.PART_CATEGORY)).Length;
			if (this._partHashList.Length < length)
			{
				int[] array = new int[length];
				Array.Copy(this._partHashList, array, Mathf.Min(array.Length, this._partHashList.Length));
				this._partHashList = array;
			}
			this._visualUpgradeHashList = Util.GetIntArray(Dot.Array("vu", obj, null));
			int length2 = Enum.GetValues(typeof(CarDB.VISUAL_UPGRADE_CATEGORY)).Length;
			if (this._visualUpgradeHashList.Length < length2)
			{
				int[] array2 = new int[length2];
				for (int i = 0; i < length2; i++)
				{
					array2[i] = -1;
				}
				Array.Copy(this._visualUpgradeHashList, array2, Mathf.Min(array2.Length, this._visualUpgradeHashList.Length));
				this._visualUpgradeHashList = array2;
			}
			this._engineUpgradeList = Util.GetIntArray(Dot.Array("eu", obj, null));
			int length3 = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
			if (this._engineUpgradeList.Length < length3)
			{
				int[] array3 = new int[length3];
				Array.Copy(this._engineUpgradeList, array3, Mathf.Min(array3.Length, this._engineUpgradeList.Length));
				this._engineUpgradeList = array3;
			}
			this._upgradeTimesList = Util.GetIntArray(Dot.Array("ut", obj, null));
			if (this._upgradeTimesList.Length < length3)
			{
				int[] array4 = new int[length3];
				Array.Copy(this._upgradeTimesList, array4, Mathf.Min(array4.Length, this._upgradeTimesList.Length));
				this._upgradeTimesList = array4;
			}
			this.quartermile = Dot.Single("q", obj, 0f);
			this.EliteTransmissionApplied = Dot.Single("et", obj, 1f);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x000130B8 File Offset: 0x000112B8
		public void savingUpgrades(global::EB.Action<bool> cb)
		{
			if (Hub.Instance.State != HubState.Connected)
			{
				if (cb != null)
				{
					cb(false);
				}
				return;
			}
			if (ScreenManager.Instance.GetPopup("ItemDeliveredUI") != null)
			{
				if (cb != null)
				{
					cb(false);
				}
				return;
			}
			if (ScreenManager.Instance.GetScreen("VisualUpgradeUI") != null)
			{
				if (cb != null)
				{
					cb(false);
				}
				return;
			}
			if (ScreenManager.Instance.IsLoadingScreenOn())
			{
				if (cb != null)
				{
					cb(false);
				}
				return;
			}
			GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
			bool flag = PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountInstantDelivery;
			if (gameObject != null)
			{
				CarEngineUpgrade componentInChildren = gameObject.GetComponentInChildren<CarEngineUpgrade>();
				Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, int> items = new Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, int>();
				if (componentInChildren != null)
				{
					for (int i = 0; i < this._upgradeTimesList.Length; i++)
					{
						if (this._upgradeTimesList[i] != 0 && (global::EB.Time.Now >= this._upgradeTimesList[i] || flag) && !this._deliveringItem && !ScreenManager.Instance.PopupOpen)
						{
							this._deliveringItem = true;
							int num = Profile.Instance.Recipe._engineUpgradeList[i];
							int num2 = Mathf.Min(num + 1, componentInChildren.TotalUpgrades((CarDB.ENGINE_UPGRADE_CATEGORY)i) - 1);
							if (num > -1 && num != num2)
							{
								CarEngineUpgrade.UpgradeAttributes upgradeAttributes = componentInChildren.GetUpgradeDetails((CarDB.ENGINE_UPGRADE_CATEGORY)i, num) as CarEngineUpgrade.UpgradeAttributes;
								upgradeAttributes._HasBeenDelivered = true;
								this.SetUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)i, num2);
								items.Add((CarDB.ENGINE_UPGRADE_CATEGORY)i, num2 + 1);
								global::ObjectivesManager.Instance.LogObjectiveAction(global::ObjectivesManager.ObjectiveRequirementType.PERFORMANCE_UPGRADE, false, null);
								global::ObjectivesManager.Instance.Report();
								this._upgradeTimesList[i] = 0;
							}
						}
					}
					if (this._deliveringItem)
					{
						Profile.Instance.SaveActiveRecipe(this, delegate(bool success)
						{
							GameObject gameObject2 = ScreenManager.Instance.FindScreen("ItemDeliveredPanelUI", false);
							if (gameObject2 != null)
							{
								foreach (KeyValuePair<CarDB.ENGINE_UPGRADE_CATEGORY, int> keyValuePair in items)
								{
									global::EB.Debug.Log("Received save recipe callback, delivering: " + keyValuePair.Key.ToString(), new object[0]);
								}
								ItemDeliveredPanelUI component = gameObject2.GetComponent<ItemDeliveredPanelUI>();
								component.OnDeliverItems(items);
								cb(success);
							}
							else
							{
								cb(false);
							}
							this._deliveringItem = false;
						});
					}
				}
			}
			if (cb != null)
			{
				cb(false);
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000313 RID: 787 RVA: 0x00013328 File Offset: 0x00011528
		// (set) Token: 0x06000314 RID: 788 RVA: 0x00013338 File Offset: 0x00011538
		public string Name
		{
			get
			{
				return this._carPrefabInfo._name;
			}
			set
			{
				this._carPrefabInfo._name = value;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000315 RID: 789 RVA: 0x00013348 File Offset: 0x00011548
		// (set) Token: 0x06000316 RID: 790 RVA: 0x00013358 File Offset: 0x00011558
		public string PrestigeCar
		{
			get
			{
				return this._carPrefabInfo._prestigeCar;
			}
			set
			{
				this._carPrefabInfo._prestigeCar = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000317 RID: 791 RVA: 0x00013368 File Offset: 0x00011568
		// (set) Token: 0x06000318 RID: 792 RVA: 0x00013378 File Offset: 0x00011578
		public string TournamentID
		{
			get
			{
				return this._carPrefabInfo._tournamentID;
			}
			set
			{
				this._carPrefabInfo._tournamentID = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000319 RID: 793 RVA: 0x00013388 File Offset: 0x00011588
		public int CurrentEliteLicense
		{
			get
			{
				return Hub.Instance.InventoryManager.GetCount(global::InventoryListener.EliteCarLicenseName);
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600031A RID: 794 RVA: 0x000133A0 File Offset: 0x000115A0
		public int RequiredEliteLicenses
		{
			get
			{
				int carClass = (int)this.CarClass;
				if (carClass >= 0 && Tuning.Instance.EliteRequiredLicensesPerClass.Length > carClass)
				{
					int num = Tuning.Instance.EliteRequiredLicensesPerClass[carClass];
					return Mathf.Min(num, 5);
				}
				global::EB.Debug.LogError("Could not get license requirement for car class " + this.CarClass, new object[0]);
				return 5;
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00013404 File Offset: 0x00011604
		public bool EliteLicenseComplete()
		{
			return this.CurrentEliteLicense >= this.RequiredEliteLicenses;
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600031C RID: 796 RVA: 0x00013418 File Offset: 0x00011618
		// (set) Token: 0x0600031D RID: 797 RVA: 0x00013428 File Offset: 0x00011628
		public float EliteTransmissionApplied
		{
			get
			{
				return this._carPrefabInfo._eliteLTransmissionApplied;
			}
			set
			{
				this._carPrefabInfo._eliteLTransmissionApplied = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600031E RID: 798 RVA: 0x00013438 File Offset: 0x00011638
		public string PrestigeCarPrefabPath
		{
			get
			{
				return CarDB.GetPrefabPath(this.PrestigeCar);
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600031F RID: 799 RVA: 0x00013448 File Offset: 0x00011648
		public int hash
		{
			get
			{
				return this._carPrefabInfo.hash;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000320 RID: 800 RVA: 0x00013458 File Offset: 0x00011658
		public string PrefabPath
		{
			get
			{
				return CarDB.GetPrefabPath(this.Name);
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000321 RID: 801 RVA: 0x00013468 File Offset: 0x00011668
		// (set) Token: 0x06000322 RID: 802 RVA: 0x00013478 File Offset: 0x00011678
		public CarClass.CAR_CLASS CarClass
		{
			get
			{
				return this._carPrefabInfo._carClass;
			}
			set
			{
				this._carPrefabInfo._carClass = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000323 RID: 803 RVA: 0x00013488 File Offset: 0x00011688
		// (set) Token: 0x06000324 RID: 804 RVA: 0x00013490 File Offset: 0x00011690
		public CarClass.CAR_CLASS DemotedCarClass
		{
			get
			{
				return this._demotedClass;
			}
			set
			{
				this._demotedClass = value;
			}
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0001349C File Offset: 0x0001169C
		public bool IsEliteCar()
		{
			return this.TournamentID != null && this.TournamentID != string.Empty;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x000134BC File Offset: 0x000116BC
		public bool IsCurrentlyElite()
		{
			string text = ((!(RaceWarsManager.Instance != null) || !RaceWarsManager.Instance.RaceWarsOn) ? string.Empty : RaceWarsManager.Instance.EventID);
			return this.TournamentID != null && !(this.TournamentID == string.Empty) && !(text == string.Empty) && text == this.TournamentID;
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0001353C File Offset: 0x0001173C
		public bool IsFullyUpgraded()
		{
			foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
			{
				CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
				if (this.GetUpgrade(engine_UPGRADE_CATEGORY) < 4)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000328 RID: 808 RVA: 0x000135C4 File Offset: 0x000117C4
		public string GetEliteStatusString()
		{
			if (this.IsCurrentlyElite())
			{
				return "elite";
			}
			if (this.IsEliteCar())
			{
				return "former_elite";
			}
			return "standard";
		}

		// Token: 0x06000329 RID: 809 RVA: 0x000135F0 File Offset: 0x000117F0
		public override bool Equals(object obj)
		{
			if (obj is CarDB.Recipe)
			{
				CarDB.Recipe recipe = (CarDB.Recipe)obj;
				return this.ToJson() == recipe.ToJson();
			}
			return false;
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00013624 File Offset: 0x00011824
		private int[] Copy(int[] src)
		{
			int[] array = new int[src.Length];
			for (int i = 0; i < src.Length; i++)
			{
				array[i] = src[i];
			}
			return array;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00013658 File Offset: 0x00011858
		public Hashtable ToHashtable()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["c"] = (int)this.CarClass;
			hashtable["pc"] = CarDB.TrimCarNamePrefix(this.PrestigeCar);
			hashtable["n"] = CarDB.TrimCarNamePrefix(this.Name);
			hashtable["p"] = this.Copy(this._partHashList);
			hashtable["vu"] = this.Copy(this._visualUpgradeHashList);
			hashtable["eu"] = this.Copy(this._engineUpgradeList);
			hashtable["q"] = this.quartermile;
			hashtable["ut"] = this.Copy(this._upgradeTimesList);
			hashtable["tid"] = this.TournamentID;
			hashtable["et"] = this.EliteTransmissionApplied;
			hashtable["dc"] = (int)((this.DemotedCarClass != this.CarClass) ? this.DemotedCarClass : ((CarClass.CAR_CLASS)(-1)));
			return hashtable;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00013774 File Offset: 0x00011974
		public string ToJson()
		{
			return JSON.Stringify(this.ToHashtable());
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00013784 File Offset: 0x00011984
		public void SetPart(CarDB.PartMetaData info)
		{
			this._partHashList[info.partCategory] = info.Hash;
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0001379C File Offset: 0x0001199C
		public int GetPart(CarDB.PART_CATEGORY category)
		{
			return this._partHashList[(int)category];
		}

		// Token: 0x0600032F RID: 815 RVA: 0x000137A8 File Offset: 0x000119A8
		public bool ValidateRecipe()
		{
			if (CarDB.GetPrefabPath(this.Name) == null)
			{
				global::EB.Debug.LogWarning("No Prefab path for " + this.Name, new object[0]);
				return false;
			}
			if (this._engineUpgradeList.Length != Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length)
			{
				global::EB.Debug.LogWarning("EngineUpgradeList length is " + this._engineUpgradeList.Length, new object[0]);
				return false;
			}
			return true;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00013828 File Offset: 0x00011A28
		public void SanitizeRecipe()
		{
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(this.hash);
			for (int i = 0; i < this._visualUpgradeHashList.Length; i++)
			{
				int num = this._visualUpgradeHashList[i];
				if (carMetaData.nonCustomizableVUpgradeHashList.Contains(num))
				{
					this._visualUpgradeHashList[i] = -1;
				}
			}
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00013880 File Offset: 0x00011A80
		public string GetVisualUpgradeString()
		{
			string text = string.Empty;
			foreach (object obj in Enum.GetValues(typeof(CarDB.VISUAL_UPGRADE_CATEGORY)))
			{
				CarDB.VISUAL_UPGRADE_CATEGORY visual_UPGRADE_CATEGORY = (CarDB.VISUAL_UPGRADE_CATEGORY)((int)obj);
				text = text + this._visualUpgradeHashList[(int)visual_UPGRADE_CATEGORY] + "&";
			}
			return text.TrimEnd(new char[] { '&' });
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00013924 File Offset: 0x00011B24
		public void SetVisualUpgradeFromVUString(string visualUpgradeString)
		{
			if (visualUpgradeString.Equals(string.Empty))
			{
				return;
			}
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(this.hash);
			string[] array = visualUpgradeString.Split(new char[] { '&' });
			for (int i = 0; i < array.Length; i++)
			{
				int num = Convert.ToInt32(array[i]);
				if (!carMetaData.nonCustomizableVUpgradeHashList.Contains(num))
				{
					this._visualUpgradeHashList[i] = num;
				}
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0001399C File Offset: 0x00011B9C
		public void SetVisualUpgrade(CarDB.VisualUpgradeMetaData info)
		{
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(this.hash);
			if (carMetaData == null)
			{
				global::EB.Debug.LogError("metadata is null!", new object[0]);
			}
			if (info == null)
			{
				global::EB.Debug.LogError("visual upgrade metadata is null, why???", new object[0]);
			}
			if (carMetaData.nonCustomizableVUpgradeHashList.Contains(info.Hash))
			{
				this._visualUpgradeHashList[info.visualUpgradeCategory] = -1;
				return;
			}
			this._visualUpgradeHashList[info.visualUpgradeCategory] = info.Hash;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00013A1C File Offset: 0x00011C1C
		public void RemoveVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY category)
		{
			this._visualUpgradeHashList[(int)category] = -1;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00013A28 File Offset: 0x00011C28
		public int GetVisualUpgradeHash(CarDB.VISUAL_UPGRADE_CATEGORY category)
		{
			return this._visualUpgradeHashList[(int)category];
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00013A34 File Offset: 0x00011C34
		public void ResetAllEngineUpgrades()
		{
			for (int i = 0; i < Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length; i++)
			{
				this._engineUpgradeList[i] = CarDB.GetDefaultEngineUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)i);
			}
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00013A74 File Offset: 0x00011C74
		public void SetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgrade)
		{
			this._engineUpgradeList[(int)category] = upgrade;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00013A80 File Offset: 0x00011C80
		public int GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY category)
		{
			return this._engineUpgradeList[(int)category];
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00013A8C File Offset: 0x00011C8C
		public CarDB.Recipe Clone()
		{
			CarDB.Recipe recipe = new CarDB.Recipe();
			recipe.CopyFrom(this);
			return recipe;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00013AA8 File Offset: 0x00011CA8
		public static string GetResourceAssetPath(string path)
		{
			if (DebugSettings.UseBundles)
			{
				path = path.Remove(0, "Assets/Resources/Bundles/".Length);
			}
			else
			{
				path = path.Remove(0, "Assets/Resources/".Length);
			}
			return path.Remove(path.IndexOf(".prefab"));
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00013AFC File Offset: 0x00011CFC
		public void CopyFrom(CarDB.Recipe src)
		{
			Array.Copy(src._partHashList, this._partHashList, this._partHashList.Length);
			Array.Copy(src._visualUpgradeHashList, this._visualUpgradeHashList, this._visualUpgradeHashList.Length);
			Array.Copy(src._engineUpgradeList, this._engineUpgradeList, this._engineUpgradeList.Length);
			this._carPrefabInfo = src._carPrefabInfo;
		}

		// Token: 0x040002A4 RID: 676
		public const int ELITE_CAR_MAX_LICENSES = 5;

		// Token: 0x040002A5 RID: 677
		public const string CAR_PART_TAG = "p";

		// Token: 0x040002A6 RID: 678
		public const string CAR_VISUAL_UPGRADE_TAG = "vu";

		// Token: 0x040002A7 RID: 679
		public const string CAR_PREFAB_NAME_TAG = "n";

		// Token: 0x040002A8 RID: 680
		public const string CAR_ENGINE_UPGRADE_TAG = "eu";

		// Token: 0x040002A9 RID: 681
		public const string CAR_CLASS_TAG = "c";

		// Token: 0x040002AA RID: 682
		public const string CAR_DEFAULT_VISUAL_UPGRADE_TAG = "dvu";

		// Token: 0x040002AB RID: 683
		public const string CAR_QUARTER_MILE_TIME_TAG = "q";

		// Token: 0x040002AC RID: 684
		public const string CAR_UPGRADETIME_TAG = "ut";

		// Token: 0x040002AD RID: 685
		public const string CAR_PRESTIGE_CAR_TAG = "pc";

		// Token: 0x040002AE RID: 686
		public const string CAR_TOURNAMENT_ID_TAG = "tid";

		// Token: 0x040002AF RID: 687
		public const string CAR_ELITE_TRANSMISSION_TAG = "et";

		// Token: 0x040002B0 RID: 688
		public const string DEMOTED_CAR_CLASS_TAG = "dc";

		// Token: 0x040002B1 RID: 689
		public const int NO_VISUAL_UPGRADE = -1;

		// Token: 0x040002B2 RID: 690
		public const int UNINITIALIZED_VISUAL_UPGRADE = 0;

		// Token: 0x040002B3 RID: 691
		public int[] _partHashList = new int[Enum.GetValues(typeof(CarDB.PART_CATEGORY)).Length];

		// Token: 0x040002B4 RID: 692
		public int[] _visualUpgradeHashList = new int[Enum.GetValues(typeof(CarDB.VISUAL_UPGRADE_CATEGORY)).Length];

		// Token: 0x040002B5 RID: 693
		public int[] _engineUpgradeList = new int[Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length];

		// Token: 0x040002B6 RID: 694
		public int[] _upgradeTimesList = new int[Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length];

		// Token: 0x040002B7 RID: 695
		public float quartermile;

		// Token: 0x040002B8 RID: 696
		private CarClass.CAR_CLASS _demotedClass;

		// Token: 0x040002B9 RID: 697
		private CarDB.CarPrefabInfo _carPrefabInfo;

		// Token: 0x040002BA RID: 698
		private bool _deliveringItem;
	}
}
