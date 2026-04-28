using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200022B RID: 555
public class CarManager : SubSystem
{
	// Token: 0x17000266 RID: 614
	// (get) Token: 0x06000E8B RID: 3723 RVA: 0x00056548 File Offset: 0x00054748
	public List<CarManager.CarRecord> OwnedCars
	{
		get
		{
			return this._cars;
		}
	}

	// Token: 0x17000267 RID: 615
	// (get) Token: 0x06000E8C RID: 3724 RVA: 0x00056550 File Offset: 0x00054750
	// (set) Token: 0x06000E8D RID: 3725 RVA: 0x00056600 File Offset: 0x00054800
	public CarManager.CarRecord OnlinePlayerRecord
	{
		get
		{
			if (this._onlinePlayerRecord.recipe.quartermile <= 0f)
			{
				float num = 0f;
				string engineUpgradeStringFromUpgradeList = CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(this._onlinePlayerRecord.recipe._engineUpgradeList);
				this._onlinePlayerRecord.recipe.quartermile = EngineUpgradeDB.SimulateQuarterMileForEngineUpgradeString(this._onlinePlayerRecord.recipe, engineUpgradeStringFromUpgradeList, 0.01f, out num);
				global::EB.Debug.LogError("Online Player record has quartermile of 0 in getter for recipie hash {0}, user id {1}", new object[]
				{
					this._onlinePlayerRecord.recipe.hash.ToString(),
					this._onlinePlayerRecord.userId.ToString()
				});
			}
			return this._onlinePlayerRecord;
		}
		set
		{
			if (value.recipe.quartermile <= 0f)
			{
				float num = 0f;
				string engineUpgradeStringFromUpgradeList = CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(value.recipe._engineUpgradeList);
				value.recipe.quartermile = EngineUpgradeDB.SimulateQuarterMileForEngineUpgradeString(value.recipe, engineUpgradeStringFromUpgradeList, 0.01f, out num);
				global::EB.Debug.LogError("Online Player record has quartermile of 0 in setter for recipie hash {0}, user id {1}", new object[]
				{
					this._onlinePlayerRecord.recipe.hash.ToString(),
					this._onlinePlayerRecord.userId.ToString()
				});
			}
			this._onlinePlayerRecord = value;
		}
	}

	// Token: 0x17000268 RID: 616
	// (get) Token: 0x06000E8E RID: 3726 RVA: 0x0005669C File Offset: 0x0005489C
	// (set) Token: 0x06000E8F RID: 3727 RVA: 0x000566A4 File Offset: 0x000548A4
	public static CarManager Instance { get; private set; }

	// Token: 0x06000E90 RID: 3728 RVA: 0x000566AC File Offset: 0x000548AC
	public override void Connect()
	{
		this.OnLoadCars(string.Empty, Dot.Array("cars", base.Hub.LoginManager.LoginData, null));
		base.State = SubSystemState.Connected;
	}

	// Token: 0x06000E91 RID: 3729 RVA: 0x000566E8 File Offset: 0x000548E8
	public override void Disconnect(bool isLogout)
	{
		this._cars.Clear();
	}

	// Token: 0x06000E92 RID: 3730 RVA: 0x000566F8 File Offset: 0x000548F8
	public override void Initialize(Config config)
	{
		CarManager.Instance = this;
	}

	// Token: 0x06000E93 RID: 3731 RVA: 0x00056700 File Offset: 0x00054900
	private void OnLoadCars(string err, ArrayList cars)
	{
		if (cars != null)
		{
			this._cars.Clear();
			List<CarManager.CarRecord> list = new List<CarManager.CarRecord>();
			foreach (object obj in cars)
			{
				CarManager.CarRecord carRecord = new CarManager.CarRecord(obj);
				this._cars.Add(carRecord);
				if (carRecord.recipe.IsFullyUpgraded())
				{
					string text = carRecord.recipe.Name;
					if (!string.IsNullOrEmpty(carRecord.recipe.PrestigeCar))
					{
						text = carRecord.recipe.PrestigeCar;
					}
					float quarterMile = EngineUpgradeDB.GetEngineUpgradeMetaData(text, CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(carRecord.recipe._engineUpgradeList)).quarterMile;
					if (carRecord.recipe.quartermile != quarterMile)
					{
						global::EB.Debug.Log(string.Concat(new object[]
						{
							"Quarter miles do not match: saved QM = ",
							carRecord.recipe.quartermile,
							"; new QM = ",
							quarterMile
						}), new object[0]);
						carRecord.recipe.quartermile = quarterMile;
						this.SaveCar(carRecord, null);
					}
				}
			}
			this.UpdateEliteTuningData();
			Profile.Instance.FixupDefaultCar();
		}
	}

	// Token: 0x06000E94 RID: 3732 RVA: 0x00056864 File Offset: 0x00054A64
	public Coroutine SaveCar(CarManager.CarRecord record, global::EB.Action<bool> onComplete)
	{
		global::EB.Debug.LogWarning("SaveCar " + record.recipe.Name, new object[0]);
		record.userId = base.Hub.LoginManager.LocalUserId;
		Request request = base.Hub.ApiEndPoint.Post("/cars/save");
		request.AddData("car", record.ToHashtable());
		return base.Hub.ApiEndPoint.ServiceCoroutine(request, delegate(Response resp)
		{
			if (resp.sucessful)
			{
				record.carId = Dot.String("_id", resp.hashtable, record.carId);
				this.AddOrUpdateCarInternal(record);
				AchievementManager.AddPurchasedCar(record);
				ScreenManager.Instance.BroadcastMessage("OnRecipeChange", record.recipe, SendMessageOptions.DontRequireReceiver);
				if (onComplete != null)
				{
					onComplete(true);
				}
			}
			else
			{
				if (onComplete != null)
				{
					onComplete(false);
				}
				this.FatalError(resp.localizedError);
			}
		});
	}

	// Token: 0x06000E95 RID: 3733 RVA: 0x00056918 File Offset: 0x00054B18
	public Coroutine FindCars(float minQMile, float maxQMile, CarClass.CAR_CLASS carClass, int number, Action<CarClass.CAR_CLASS, float, float, List<CarManager.CarRecord>, List<User>> callback)
	{
		Request request = base.Hub.ApiEndPoint.Get("/cars/find");
		request.AddData("min", minQMile);
		request.AddData("max", maxQMile);
		request.AddData("num", number);
		request.AddData("class", (int)carClass);
		return base.Hub.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				Hashtable hashtable = res.hashtable;
				List<CarManager.CarRecord> list = new List<CarManager.CarRecord>();
				foreach (object obj in (hashtable["cars"] as ArrayList))
				{
					list.Add(new CarManager.CarRecord(obj));
				}
				List<User> list2 = new List<User>();
				foreach (object obj2 in (hashtable["users"] as ArrayList))
				{
					Hashtable hashtable2 = obj2 as Hashtable;
					list2.Add(Hub.Instance.UserManager.GetUser(hashtable2));
				}
				callback(carClass, minQMile, maxQMile, list, list2);
			}
			else
			{
				this.FatalError(res.localizedError);
			}
		});
	}

	// Token: 0x06000E96 RID: 3734 RVA: 0x000569D8 File Offset: 0x00054BD8
	public Coroutine FindOpponents(RaceWarsManager.ChallengeInfo challengeInfo, int number, Action<RaceWarsManager.ChallengeInfo, List<CarManager.CarRecord>, List<User>> callback)
	{
		Request request = base.Hub.ApiEndPoint.Get("/racewars/getOpponent");
		int num = Convert.ToInt32(challengeInfo.carClass);
		request.AddData("class", num);
		request.AddData("id", RaceWarsManager.Instance.EventID);
		return base.Hub.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				ArrayList arrayList = Dot.Array("opponents", res.hashtable, new ArrayList());
				List<CarManager.CarRecord> list = new List<CarManager.CarRecord>();
				List<User> list2 = new List<User>();
				challengeInfo.currOpponents = new List<RaceWarsManager.RaceWarsOpponent>();
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = Dot.Object("car", obj, new Hashtable());
						CarManager.CarRecord carRecord = new CarManager.CarRecord(hashtable);
						if (!carRecord.recipe.ValidateRecipe())
						{
							global::EB.Debug.LogError("Invalid recipe! Creating a random one. Bad recipe is:  " + carRecord.recipe.ToJson(), new object[0]);
							carRecord.recipe = CarDB.GetRandomRecipeForQuarterMile(challengeInfo.carClass, (challengeInfo.minQMileTime + challengeInfo.maxQMileTime) / 2f, challengeInfo.minQMileTime, challengeInfo.maxQMileTime, true);
						}
						RaceWarsManager.RaceWarsOpponent raceWarsOpponent = new RaceWarsManager.RaceWarsOpponent(hashtable);
						challengeInfo.currOpponents.Add(raceWarsOpponent);
						RaceWarsManager.Instance.CurrentOpponent = raceWarsOpponent;
						list.Add(carRecord);
						Hashtable hashtable2 = Dot.Object("user", obj, new Hashtable());
						list2.Add(Hub.Instance.UserManager.GetUser(hashtable2));
					}
				}
				callback(challengeInfo, list, list2);
			}
			else
			{
				this.FatalError(res.localizedError);
			}
		});
	}

	// Token: 0x06000E97 RID: 3735 RVA: 0x00056A70 File Offset: 0x00054C70
	public Coroutine RefreshCars()
	{
		Request request = base.Hub.ApiEndPoint.Get("/cars");
		return base.Hub.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				this.OnLoadCars(string.Empty, res.arrayList);
				CarManager.CarRecord carRecord = this.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
				if (carRecord != null)
				{
					ScreenManager.Instance.BroadcastMessage("OnRecipeChange", carRecord.recipe, SendMessageOptions.DontRequireReceiver);
				}
				else
				{
					carRecord = this.GetFirstCar();
					if (carRecord != null)
					{
						Profile.Instance.SetActiveRecipe(carRecord.recipe.hash, carRecord.carId);
					}
				}
			}
			else
			{
				base.FatalError(res.localizedError);
			}
		});
	}

	// Token: 0x06000E98 RID: 3736 RVA: 0x00056AB0 File Offset: 0x00054CB0
	public Coroutine VisualUpgrade(string upgradeString, int price, string desc, int xp, global::EB.Action<bool> onComplete)
	{
		Request request = base.Hub.ApiEndPoint.Post("/carupgrades/visualUpgrade");
		request.AddData("price", price);
		request.AddData("payment", "hc");
		request.AddData("desc", desc);
		request.AddData("xp", xp);
		request.AddData("item", upgradeString);
		request.AddData("nonce", Nonce.Generate());
		return base.Hub.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				Hashtable hashtable = Dot.Object("xp", res.hashtable, null);
				if (hashtable != null)
				{
					int num = Dot.Integer("oldXp", hashtable, 0);
					int num2 = Dot.Integer("newXp", hashtable, 0);
					global::EB.Debug.Log("original xp is " + num, new object[0]);
					global::EB.Debug.Log("new xp is " + num2, new object[0]);
					Profile.Instance.UpdateXP(num, num2);
				}
			}
			onComplete(res.sucessful);
		});
	}

	// Token: 0x06000E99 RID: 3737 RVA: 0x00056B5C File Offset: 0x00054D5C
	public Coroutine PartUpgrade(CarManager.CarRecord record, int category, int index, int price, string desc, int xp, global::EB.Action<bool> onComplete)
	{
		Request request = base.Hub.ApiEndPoint.Post("/carupgrades/partUpgrade");
		request.AddData("price", price);
		request.AddData("payment", "hc");
		request.AddData("id", record.carId);
		request.AddData("desc", desc);
		request.AddData("uc", category);
		request.AddData("ui", index);
		request.AddData("xp", xp);
		request.AddData("nonce", Nonce.Generate());
		return base.Hub.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				Hashtable hashtable = Dot.Object("car", res.hashtable, new Hashtable());
				CarManager.CarRecord carRecord = new CarManager.CarRecord(hashtable);
				Hashtable hashtable2 = Dot.Object("xp", res.hashtable, null);
				if (hashtable2 != null)
				{
					int num = Dot.Integer("oldXp", hashtable2, 0);
					int num2 = Dot.Integer("newXp", hashtable2, 0);
					global::EB.Debug.Log("original xp is " + num, new object[0]);
					global::EB.Debug.Log("new xp is " + num2, new object[0]);
					Profile.Instance.UpdateXP(num, num2);
				}
				CarDB.Recipe recipe = carRecord.recipe;
				string engineUpgradeStringFromUpgradeList = CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(recipe._engineUpgradeList);
				float num3 = 0f;
				recipe.quartermile = EngineUpgradeDB.SimulateQuarterMileForEngineUpgradeString(recipe, engineUpgradeStringFromUpgradeList, 0.01f, out num3);
				CarManager.CarRecord car = this.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
				if (car == null)
				{
					global::EB.Debug.LogError("No car record! Did you buy this car?!?", new object[0]);
					if (onComplete != null)
					{
						onComplete(false);
					}
					return;
				}
				car.recipe = recipe;
				car.quartermile = recipe.quartermile;
				car.eBrakeMultiplier = num3;
				this.SaveCar(car, delegate(bool success)
				{
					if (onComplete != null)
					{
						onComplete(success);
					}
				});
			}
			else
			{
				global::EB.Debug.Log("error upgrading part!", new object[0]);
				if (onComplete != null)
				{
					onComplete(false);
				}
			}
		});
	}

	// Token: 0x06000E9A RID: 3738 RVA: 0x00056C38 File Offset: 0x00054E38
	public Coroutine PrestigeCar(CarManager.CarRecord record, string prestigePrefabName, int carClass, Profile.CURRENCY_TYPE payment, int price, int xp, global::EB.Action<bool> onComplete)
	{
		string text = ((payment != Profile.CURRENCY_TYPE.SOFT) ? "hc" : "sc");
		Request request = base.Hub.ApiEndPoint.Post("/carupgrades/prestigeCar");
		request.AddData("price", price);
		request.AddData("payment", text);
		request.AddData("id", record.carId);
		request.AddData("pc", prestigePrefabName);
		request.AddData("c", carClass);
		request.AddData("xp", xp);
		request.AddData("nonce", Nonce.Generate());
		return base.Hub.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				Hashtable hashtable = Dot.Object("car", res.hashtable, new Hashtable());
				CarManager.CarRecord carRecord = new CarManager.CarRecord(hashtable);
				Hashtable hashtable2 = Dot.Object("xp", res.hashtable, null);
				GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
				if (gameObject != null)
				{
					CarEngineUpgrade componentInChildren = gameObject.GetComponentInChildren<CarEngineUpgrade>();
					componentInChildren.PrestigeUpgradedCar(componentInChildren.gameObject, prestigePrefabName, (CarClass.CAR_CLASS)carClass);
				}
				if (hashtable2 != null)
				{
					int num = Dot.Integer("oldXp", hashtable2, 0);
					int num2 = Dot.Integer("newXp", hashtable2, 0);
					global::EB.Debug.Log("original xp is " + num, new object[0]);
					global::EB.Debug.Log("new xp is " + num2, new object[0]);
					Profile.Instance.UpdateXP(num, num2);
				}
				CarDB.Recipe recipe = carRecord.recipe;
				string engineUpgradeStringFromUpgradeList = CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(recipe._engineUpgradeList);
				float num3 = 0f;
				recipe.quartermile = EngineUpgradeDB.SimulateQuarterMileForEngineUpgradeString(recipe, engineUpgradeStringFromUpgradeList, 0.01f, out num3);
				CarManager.CarRecord car = this.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
				if (car == null)
				{
					global::EB.Debug.LogError("No car record! Did you buy this car?!?", new object[0]);
					if (onComplete != null)
					{
						onComplete(false);
					}
					return;
				}
				car.recipe = recipe;
				car.quartermile = recipe.quartermile;
				car.eBrakeMultiplier = num3;
				this.SaveCar(car, delegate(bool success)
				{
					if (onComplete != null)
					{
						onComplete(success);
					}
				});
			}
			else
			{
				global::EB.Debug.Log("error promoting car!", new object[0]);
				onComplete(false);
			}
		});
	}

	// Token: 0x06000E9B RID: 3739 RVA: 0x00056D2C File Offset: 0x00054F2C
	public override void Async(string message, object payload)
	{
		string text = message.ToLower();
		if (text != null)
		{
			if (CarManager.<>f__switch$mapB == null)
			{
				CarManager.<>f__switch$mapB = new Dictionary<string, int>(2)
				{
					{ "refresh", 0 },
					{ "add", 1 }
				};
			}
			int num;
			if (CarManager.<>f__switch$mapB.TryGetValue(text, out num))
			{
				if (num != 0)
				{
					if (num == 1)
					{
						this._cars.Add(new CarManager.CarRecord(payload));
					}
				}
				else
				{
					this.RefreshCars();
				}
			}
		}
	}

	// Token: 0x06000E9C RID: 3740 RVA: 0x00056DBC File Offset: 0x00054FBC
	private void AddOrUpdateCarInternal(CarManager.CarRecord record)
	{
		for (int i = 0; i < this._cars.Count; i++)
		{
			CarManager.CarRecord carRecord = this._cars[i];
			if (carRecord.carId == record.carId)
			{
				this._cars[i] = record;
				return;
			}
		}
		this._cars.Add(record);
	}

	// Token: 0x06000E9D RID: 3741 RVA: 0x00056E24 File Offset: 0x00055024
	private void DebugPrintCarRecords()
	{
		global::EB.Debug.Log("DebugPrint car records:", new object[0]);
		foreach (CarManager.CarRecord carRecord in this._cars)
		{
			global::EB.Debug.Log(carRecord.ToJson(), new object[0]);
		}
	}

	// Token: 0x06000E9E RID: 3742 RVA: 0x00056EA4 File Offset: 0x000550A4
	public CarManager.CarRecord GetCar(string carId, int carHash = 0)
	{
		if (!string.IsNullOrEmpty(carId))
		{
			foreach (CarManager.CarRecord carRecord in this._cars)
			{
				if ((carRecord.recipe.hash == carHash || carHash == 0) && carRecord.carId.Equals(carId))
				{
					return carRecord;
				}
			}
		}
		return null;
	}

	// Token: 0x06000E9F RID: 3743 RVA: 0x00056F40 File Offset: 0x00055140
	public CarManager.CarRecord GetFirstCar()
	{
		CarManager.CarRecord carRecord = null;
		if (this._cars != null && this._cars.Count > 0)
		{
			carRecord = this._cars[0];
		}
		return carRecord;
	}

	// Token: 0x06000EA0 RID: 3744 RVA: 0x00056F7C File Offset: 0x0005517C
	public List<CarManager.CarRecord> GetCars(int hash)
	{
		List<CarManager.CarRecord> list = new List<CarManager.CarRecord>();
		foreach (CarManager.CarRecord carRecord in this._cars)
		{
			if (carRecord.recipe.hash == hash)
			{
				list.Add(carRecord);
			}
		}
		return list;
	}

	// Token: 0x06000EA1 RID: 3745 RVA: 0x00056FFC File Offset: 0x000551FC
	public List<CarManager.CarRecord> GetCars(int hash, CarClass.CAR_CLASS carClass)
	{
		List<CarManager.CarRecord> list = new List<CarManager.CarRecord>();
		List<CarManager.CarRecord> cars = this.GetCars(hash);
		foreach (CarManager.CarRecord carRecord in cars)
		{
			if (carRecord.recipe.CarClass == carClass)
			{
				list.Add(carRecord);
			}
		}
		return list;
	}

	// Token: 0x06000EA2 RID: 3746 RVA: 0x00057080 File Offset: 0x00055280
	public void UpdateTuningData()
	{
	}

	// Token: 0x06000EA3 RID: 3747 RVA: 0x00057084 File Offset: 0x00055284
	public void UpdateEliteTuningData()
	{
		foreach (CarManager.CarRecord carRecord in this._cars)
		{
			if (carRecord.recipe.IsCurrentlyElite())
			{
				CarClass.CAR_CLASS carClass = carRecord.recipe.CarClass;
				float num = Tuning.Instance.EliteCarTransmissionUpgradePct[(int)carClass];
				if (carRecord.recipe.EliteTransmissionApplied != num)
				{
					this.SaveCarData(carRecord);
				}
			}
			else if (carRecord.recipe.IsEliteCar() && !carRecord.recipe.IsCurrentlyElite() && carRecord.recipe.EliteTransmissionApplied != 1f)
			{
				this.SaveCarData(carRecord);
			}
		}
	}

	// Token: 0x06000EA4 RID: 3748 RVA: 0x00057168 File Offset: 0x00055368
	private void SaveCarData(CarManager.CarRecord record)
	{
		string engineUpgradeStringFromUpgradeList = CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(record.recipe._engineUpgradeList);
		float num = 0f;
		float num2 = EngineUpgradeDB.SimulateQuarterMileForEngineUpgradeString(record.recipe, engineUpgradeStringFromUpgradeList, 0.01f, out num);
		if (Mathf.Abs(num2 - record.recipe.quartermile) > 1E-05f || num != record.eBrakeMultiplier)
		{
			record.eBrakeMultiplier = num;
			record.recipe.quartermile = num2;
			CarManager.Instance.SaveCar(record, null);
		}
	}

	// Token: 0x06000EA5 RID: 3749 RVA: 0x000571F0 File Offset: 0x000553F0
	private void DowngradeCarToPlayerClass(CarManager.CarRecord record, int overrideClass = -1)
	{
		int num = (int)((overrideClass <= -1) ? Profile.Instance.GetHighestUnlockedClass() : ((MapManager.Class)overrideClass));
		if (num < (int)record.recipe.CarClass)
		{
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(record.recipe.hash);
			if (carMetaData.prestigeUpgradeList.Count >= num && carMetaData.prestigeUpgradeList[num] != null && !carMetaData.prestigeUpgradeList[num].EndsWith("_"))
			{
				if (CarDB.GetPrefabPath(carMetaData.prestigeUpgradeList[num]) == null)
				{
					global::EB.Debug.LogError("Attempt to load prefab " + carMetaData.prestigeUpgradeList[num] + " which does not currently exist", new object[0]);
					return;
				}
				if (Enum.IsDefined(typeof(CarClass.CAR_CLASS), num))
				{
					record.recipe.DemotedCarClass = (CarClass.CAR_CLASS)num;
				}
				else
				{
					record.recipe.DemotedCarClass = CarClass.CAR_CLASS.ONE;
				}
				record.recipe.PrestigeCar = carMetaData.prestigeUpgradeList[num];
				CarClass.CAR_CLASS demotedCarClass = record.recipe.DemotedCarClass;
				GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
				if (gameObject != null)
				{
					CarEngineUpgrade componentInChildren = gameObject.GetComponentInChildren<CarEngineUpgrade>();
					componentInChildren.PrestigeUpgradeCar(carMetaData.prestigeUpgradeList[(int)demotedCarClass], demotedCarClass, delegate(bool success)
					{
					});
					record.recipe.DemotedCarClass = demotedCarClass;
				}
			}
			else
			{
				global::EB.Debug.LogError("Attempt to downgrade car to class " + (CarClass.CAR_CLASS)num + " which does not have a prefab assigned", new object[0]);
			}
		}
	}

	// Token: 0x06000EA6 RID: 3750 RVA: 0x00057390 File Offset: 0x00055590
	public void TestDowngradeCar(CarManager.CarRecord record)
	{
		int highestUnlockedClass = (int)Profile.Instance.GetHighestUnlockedClass();
		this.DowngradeCarToPlayerClass(record, record.recipe.CarClass - CarClass.CAR_CLASS.TWO);
	}

	// Token: 0x06000EA7 RID: 3751 RVA: 0x000573BC File Offset: 0x000555BC
	public void SanitizeRecipes()
	{
		foreach (CarManager.CarRecord carRecord in this._cars)
		{
			carRecord.recipe.SanitizeRecipe();
		}
	}

	// Token: 0x06000EA8 RID: 3752 RVA: 0x00057428 File Offset: 0x00055628
	public List<CarManager.CarRecord> OwnedCarsInClass(CarClass.CAR_CLASS targetClass)
	{
		if (!Enum.IsDefined(typeof(CarClass.CAR_CLASS), targetClass))
		{
			global::EB.Debug.Log("Requested car class : " + targetClass + "does not exist.", new object[0]);
			return null;
		}
		List<CarManager.CarRecord> list = new List<CarManager.CarRecord>();
		foreach (CarManager.CarRecord carRecord in this.OwnedCars)
		{
			if (carRecord.recipe.CarClass == targetClass)
			{
				list.Add(carRecord);
			}
		}
		return list;
	}

	// Token: 0x04000DAB RID: 3499
	private List<CarManager.CarRecord> _cars = new List<CarManager.CarRecord>();

	// Token: 0x04000DAC RID: 3500
	private CarManager.CarRecord _onlinePlayerRecord;

	// Token: 0x0200022C RID: 556
	public class CarRecord
	{
		// Token: 0x06000EAB RID: 3755 RVA: 0x00057588 File Offset: 0x00055788
		public CarRecord()
		{
			this.userId = Hub.Instance.LoginManager.LocalUserId;
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x000575D4 File Offset: 0x000557D4
		public CarRecord(object obj)
		{
			this.userId = new Id(Dot.Find("uid", obj));
			this.recipe = new CarDB.Recipe(Dot.Object("r", obj, new Hashtable()));
			this.quartermile = Dot.Single("q", obj, 0f);
			this.eBrakeMultiplier = Dot.Single("e", obj, 0f);
			this.carId = Dot.String("_id", obj, string.Empty);
			global::EB.Debug.LogWarning(string.Concat(new object[]
			{
				"Deserializing CarRecord: userId = ",
				this.userId.ToString(),
				", recipe = ",
				this.recipe.ToJson(),
				", quartermile = ",
				this.quartermile,
				", carId = ",
				this.carId
			}), new object[0]);
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x000576E4 File Offset: 0x000558E4
		public CarRecord(CarManager.CarRecord rec)
		{
			this.userId = rec.userId;
			this.recipe = rec.recipe.Clone();
			this.quartermile = rec.quartermile;
			this.eBrakeMultiplier = rec.eBrakeMultiplier;
			this.carId = rec.carId;
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x0005775C File Offset: 0x0005595C
		public object ToHashtable()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["uid"] = this.userId.ToString();
			hashtable["r"] = this.recipe.ToHashtable();
			hashtable["q"] = this.quartermile;
			hashtable["e"] = this.eBrakeMultiplier;
			if (!string.IsNullOrEmpty(this.carId))
			{
				hashtable["_id"] = this.carId;
			}
			return hashtable;
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x000577EC File Offset: 0x000559EC
		public string ToJson()
		{
			return JSON.Stringify(this.ToHashtable());
		}

		// Token: 0x04000DB0 RID: 3504
		public Id userId = Id.Null;

		// Token: 0x04000DB1 RID: 3505
		public CarDB.Recipe recipe = new CarDB.Recipe();

		// Token: 0x04000DB2 RID: 3506
		public float quartermile;

		// Token: 0x04000DB3 RID: 3507
		public float eBrakeMultiplier;

		// Token: 0x04000DB4 RID: 3508
		public string carId = string.Empty;
	}
}
