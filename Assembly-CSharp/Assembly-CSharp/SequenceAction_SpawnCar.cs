using System;
using System.Collections;
using System.IO;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;
using UnityEngine;

// Token: 0x020000FF RID: 255
[MenuItem(Path = "Actions/Spawn Car")]
public class SequenceAction_SpawnCar : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000655 RID: 1621 RVA: 0x000270F4 File Offset: 0x000252F4
	[Entry]
	public void Spawn()
	{
		base.Parent.StartCoroutine(this._Spawn());
	}

	// Token: 0x06000656 RID: 1622 RVA: 0x00027108 File Offset: 0x00025308
	private IEnumerator _Spawn()
	{
		CarDB.Recipe recipe = null;
		global::UnityEngine.Object prefab = null;
		yield return base.Parent.StartCoroutine(this.GetPrefab(SafeAction.Wrap<CarDB.Recipe, GameObject>(base.Parent, delegate(CarDB.Recipe obj, GameObject obj1)
		{
			recipe = obj;
			prefab = obj1;
		})));
		if (prefab == null)
		{
			this.Finished.Invoke();
			yield break;
		}
		if (prefab.name == "NullAICar")
		{
			this.Spawned.Value = (GameObject)prefab;
			this.Finished.Invoke();
			yield break;
		}
		GameObject loc = GameObject.Find(this.locatorTarget);
		if (loc == null)
		{
			loc = new GameObject(this.locatorTarget);
		}
		if (loc != null)
		{
			GameObject spawned = global::UnityEngine.Object.Instantiate(prefab, loc.transform.position + new Vector3(this.X, this.Y, this.Z), loc.transform.rotation) as GameObject;
			spawned.hideFlags = HideFlags.DontSave;
			spawned.transform.parent = loc.transform;
			CarEngine carEngine = spawned.GetComponent<CarEngine>();
			if (!string.IsNullOrEmpty(recipe.PrestigeCar))
			{
				spawned.GetComponent<CarEngineUpgrade>().LoadPrestigeUpgrade(recipe);
			}
			else
			{
				carEngine.SetupEngineUpgrades(recipe, this._useGarageMaterial);
			}
			carEngine.SetEliteModifiers(recipe);
			this.Spawned.Value = spawned;
			CarDB.ENVIRONMENT_TYPE envType = CarDB.ENVIRONMENT_TYPE.GARAGE;
			if (!this._useGarageMaterial)
			{
				RaceDB.RaceData raceData = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
				switch (raceData.RaceType)
				{
				case RaceDB.RACE_TYPE.DRAG:
				case RaceDB.RACE_TYPE.DRIFT:
				case RaceDB.RACE_TYPE.HEIST:
					envType = ((!raceData.trackCode.StartsWith("SRW00")) ? CarDB.ENVIRONMENT_TYPE.CITY : CarDB.ENVIRONMENT_TYPE.AIRPORT);
					break;
				case RaceDB.RACE_TYPE.WAREHOUSE:
					envType = CarDB.ENVIRONMENT_TYPE.WAREHOUSE;
					break;
				case RaceDB.RACE_TYPE.LAP:
				case RaceDB.RACE_TYPE.SPEED_TRAP:
				case RaceDB.RACE_TYPE.DRIFT_LAP:
					envType = CarDB.ENVIRONMENT_TYPE.AIRPORT;
					break;
				}
			}
			if (envType == CarDB.ENVIRONMENT_TYPE.GARAGE)
			{
				carEngine.GetComponent<RevEngineModel>().enabled = false;
			}
			yield return spawned.GetComponent<CarCreator>().BuildVisualUpgrade(recipe, envType, this._playerType == 1);
			if (this._playerType != 1)
			{
				RaceManager.Instance.PlayerCarGameObject = spawned;
				spawned.transform.FindChild("Collider").tag = "Player";
			}
			else
			{
				RevEngineModel engine = spawned.GetComponent<RevEngineModel>();
				if (engine != null)
				{
					engine.isAICar = true;
				}
				RaceManager.Instance.AiCarGameObject = spawned;
				spawned.transform.FindChild("Collider").tag = "AI";
			}
			this.SetDriftPivot(spawned);
			if (envType == CarDB.ENVIRONMENT_TYPE.GARAGE)
			{
				carEngine.TurnFrontWheels(Tuning.Instance.GarageFrontWheelAngle);
			}
			else
			{
				this.RepositionCar(carEngine.gameObject);
			}
		}
		else
		{
			global::EB.Debug.LogError("Cannot find a suitable locator for spawning Object " + prefab.name, new object[0]);
		}
		GameObject model = Util.GetObjectExactMatch(GameObject.Find("LOCATOR_PLAYER"), "Model");
		GameObject col = Util.GetObjectExactMatch(model.transform.root.gameObject, "Collider");
		col.transform.parent = model.transform;
		GameObject playerLocator = GameObject.Find("LOCATOR_PLAYER");
		Animation anims = GameObject.Find("LOCATOR_PLAYER").transform.GetComponent<Animation>();
		if (this._playerType == 1)
		{
			playerLocator = GameObject.Find("LOCATOR_AI");
			anims = GameObject.Find("LOCATOR_AI").transform.GetComponent<Animation>();
			model = Util.GetObjectExactMatch(GameObject.Find("LOCATOR_AI"), "Model");
		}
		GameObject driftPivot = Util.GetObjectExactMatch(playerLocator, "DriftPivot");
		GameObject animNode = new GameObject("AnimNode");
		animNode.transform.parent = driftPivot.transform;
		animNode.transform.localEulerAngles = Vector3.zero;
		animNode.transform.localScale = Vector3.one;
		animNode.transform.localPosition = Vector3.zero;
		model.transform.parent = animNode.transform;
		GameObject wheels = Util.GetObjectExactMatch(playerLocator, "Wheels");
		if (anims != null && model != null && driftPivot != null && wheels != null)
		{
			model.AddComponent<Animation>();
			model.animation.playAutomatically = false;
			animNode.AddComponent<Animation>();
			animNode.animation.playAutomatically = false;
			wheels.AddComponent<Animation>();
			wheels.animation.playAutomatically = false;
			global::EB.Debug.Log("Total Animations To Add: " + anims.GetClipCount(), new object[0]);
			foreach (object obj2 in anims)
			{
				AnimationState state = (AnimationState)obj2;
				global::EB.Debug.Log("Adding animation: " + state.name, new object[0]);
				if (state.name.Contains("wheels"))
				{
					wheels.animation.AddClip(state.clip, state.clip.name);
				}
				else
				{
					animNode.animation.AddClip(state.clip, state.clip.name);
					model.animation.AddClip(state.clip, state.clip.name);
				}
			}
		}
		Setup.Instance.CarLoadComplete();
		this.Finished.Invoke();
		yield break;
	}

	// Token: 0x06000657 RID: 1623 RVA: 0x00027124 File Offset: 0x00025324
	private void RepositionCar(GameObject car)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(car.transform.root.gameObject, "Collider");
		if (objectExactMatch != null)
		{
			car.transform.root.transform.Translate(new Vector3(0f, 0f, -(objectExactMatch.transform.localScale.z - 4.23f) * 0.5f));
		}
	}

	// Token: 0x06000658 RID: 1624 RVA: 0x0002719C File Offset: 0x0002539C
	private void SetDriftPivot(GameObject playerCar)
	{
		GameObject gameObject = new GameObject("DriftPivot");
		gameObject.transform.parent = playerCar.transform;
		gameObject.transform.localEulerAngles = Vector3.zero;
		GameObject objectExactMatch = Util.GetObjectExactMatch(playerCar.gameObject, "Wheel_FL");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(playerCar.gameObject, "Wheel_FR");
		gameObject.transform.position = (objectExactMatch.transform.position + objectExactMatch2.transform.position) * 0.5f;
		Transform transform = playerCar.transform.FindChild("Model");
		transform.transform.parent = gameObject.transform;
		playerCar.transform.root.GetComponentInChildren<CarEngine>().SetDriftPivot();
	}

	// Token: 0x06000659 RID: 1625 RVA: 0x00027260 File Offset: 0x00025460
	private IEnumerator GetPrefab(global::EB.Action<CarDB.Recipe, GameObject> cb)
	{
		CarDB.Recipe recipe = new CarDB.Recipe();
		RaceDB.RaceData raceData = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		if (this._playerType == 1)
		{
			if (raceData.RaceType == RaceDB.RACE_TYPE.HEIST || raceData.RaceType == RaceDB.RACE_TYPE.WAREHOUSE || raceData.RaceType == RaceDB.RACE_TYPE.LAP || raceData.RaceType == RaceDB.RACE_TYPE.SPEED_TRAP)
			{
				GameObject nullAICar = new GameObject("NullAICar");
				cb(recipe, nullAICar);
				yield break;
			}
			RaceManager.Instance.IsOnlineOpponent = false;
			if (raceData.raceMode == RaceDB.RACE_MODE.ONLINE && CarManager.Instance.OnlinePlayerRecord != null && CarManager.Instance.OnlinePlayerRecord.recipe != null)
			{
				recipe = CarManager.Instance.OnlinePlayerRecord.recipe;
				RaceManager.Instance.IsOnlineOpponent = true;
				global::EB.Debug.Log("Found recipe " + recipe.Name + ", prefab path is " + recipe.PrefabPath, new object[0]);
			}
			else if (RaceManager.Instance.AiCarRecipe != null && raceData.AiCarType != RaceDB.CAR_TYPE.PINK_SLIP_MATCHED)
			{
				recipe = RaceManager.Instance.AiCarRecipe;
			}
			else
			{
				switch (raceData.AiCarType)
				{
				case RaceDB.CAR_TYPE.SPECIFIED:
					recipe = CarDB.GetRecipeForQuarterMile(raceData.AiCarPrefabName, raceData.aiTargetTime, raceData.aiTargetTime - 0.1f, raceData.aiTargetTime + 0.1f, -1);
					break;
				case RaceDB.CAR_TYPE.RANDOM_MATCHING_CLASS:
					if (CarDB.TotalVisibleCars(raceData.AiCarClass) > Tuning.Instance.UseRandomPrestigeTotalCar)
					{
						recipe = CarDB.GetRandomRecipeForQuarterMile(raceData.AiCarClass, raceData.aiTargetTime, raceData.aiTargetTime - 0.1f, raceData.aiTargetTime + 0.1f, true);
					}
					else
					{
						recipe = CarDB.GetRandomPrestigeRecipeForQuarterMile(raceData.AiCarClass, raceData.aiTargetTime, raceData.aiTargetTime - 0.1f, raceData.aiTargetTime + 0.1f, true);
					}
					break;
				case RaceDB.CAR_TYPE.RANDOM_MATCHING_PLAYER_CLASS:
				{
					float playerQuarterMileTime = RaceManager.Instance.PlayerCarRecipe.quartermile;
					if (raceData.raceMode == RaceDB.RACE_MODE.DAILY)
					{
						playerQuarterMileTime += Tuning.Instance.DailyRaceAIAddedQMileTime;
					}
					bool includeHeroCars = raceData.raceMode != RaceDB.RACE_MODE.DAILY;
					if (CarDB.TotalVisibleCars(RaceManager.Instance.PlayerCarRecipe.CarClass) > Tuning.Instance.UseRandomPrestigeTotalCar)
					{
						recipe = CarDB.GetRandomRecipeForQuarterMile(RaceManager.Instance.PlayerCarRecipe.CarClass, playerQuarterMileTime, playerQuarterMileTime - 0.1f, playerQuarterMileTime + 0.1f, includeHeroCars);
					}
					else
					{
						recipe = CarDB.GetRandomPrestigeRecipeForQuarterMile(RaceManager.Instance.PlayerCarRecipe.CarClass, playerQuarterMileTime, playerQuarterMileTime - 0.1f, playerQuarterMileTime + 0.1f, includeHeroCars);
					}
					break;
				}
				case RaceDB.CAR_TYPE.RANDOM:
					recipe = CarDB.GetRandomRecipeForQuarterMile(raceData.aiTargetTime, raceData.aiTargetTime - 0.1f, raceData.aiTargetTime + 0.1f);
					break;
				case RaceDB.CAR_TYPE.PINK_SLIP_MATCHED:
				{
					float playerQuarterMileTime = RaceManager.Instance.PlayerCarRecipe.quartermile;
					string pinkSlipMapID = MapManager.GetMapId(raceData.raceClass, RaceDB.RACE_MODE.BOSS_PINK_SLIP, RaceDB.RACE_TYPE.DRAG);
					RaceDB.RaceData pinkSlipRaceData = RaceDB.GetRaceDB(pinkSlipMapID);
					string pinkSlipPrefabName = pinkSlipRaceData.AiCarPrefabName;
					int playerPI = CarStatsDisplayHelper.Instance.GetPIFromRecipe(Profile.Instance.Recipe);
					recipe = CarDB.GetRecipeForQuarterMile(pinkSlipPrefabName, playerQuarterMileTime - 0.5f, playerQuarterMileTime - 0.3f, playerQuarterMileTime - 0.7f, playerPI + 1);
					if (recipe != null && (double)Mathf.Abs(playerQuarterMileTime - recipe.quartermile) <= 0.8 && !RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS())
					{
						RaceManager.Instance.EnableAiDoubleNOS = true;
					}
					break;
				}
				}
				recipe.SetVisualUpgradeFromVUString(this.GetVisualUpgradeString(recipe.Name, raceData.aiVisual));
			}
			if (!DebugSettings.AICarPath.Equals(string.Empty))
			{
				global::EB.Debug.Log("overriding recipe! using " + DebugSettings.AICarPath, new object[0]);
				recipe = CarDB.GetRecipe(DebugSettings.AICarPath);
			}
			RaceManager.Instance.AiCarRecipe = recipe;
			if (raceData.raceMode == RaceDB.RACE_MODE.ONLINE)
			{
				if (RaceManager.Instance.AiCarRecipe.quartermile <= 0f)
				{
					global::EB.Debug.LogError("Online recipe quartermile time is still not set in Spawn Car sequence! Player ID: {0}. Recipe hash:{1}", new object[]
					{
						CarManager.Instance.OnlinePlayerRecord.userId.ToString(),
						RaceManager.Instance.AiCarRecipe.hash.ToString()
					});
					float eBrakeMult = 0f;
					string engineUpgradeString = CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(RaceManager.Instance.AiCarRecipe._engineUpgradeList);
					RaceManager.Instance.AiCarRecipe.quartermile = EngineUpgradeDB.SimulateQuarterMileForEngineUpgradeString(RaceManager.Instance.AiCarRecipe, engineUpgradeString, 0.01f, out eBrakeMult);
				}
				User user = Hub.Instance.UserManager.GetUser(CarManager.Instance.OnlinePlayerRecord.ToHashtable() as Hashtable);
				if (user != null && user.HasName)
				{
					RaceManager.Instance.AiName = user.Name;
				}
			}
			else if (string.IsNullOrEmpty(RaceManager.Instance.AiName))
			{
				RaceManager.Instance.AiName = ((!raceData.aiName.ToLower().Equals("random")) ? raceData.aiName : NameDB.GetRandomNameStringID());
			}
			yield return Assets.LoadAsync(recipe.PrefabPath, typeof(GameObject), delegate(global::UnityEngine.Object obj)
			{
				cb(recipe, obj as GameObject);
			});
		}
		else
		{
			if (raceData == null || raceData.PlayerCarType == RaceDB.CAR_TYPE.NONE || this.ForceSpawnPlayerCarFromProfile)
			{
				recipe = Profile.Instance.Recipe;
			}
			else if (RaceManager.Instance.PlayerCarRecipe != null)
			{
				recipe = RaceManager.Instance.PlayerCarRecipe;
			}
			else
			{
				switch (raceData.PlayerCarType)
				{
				case RaceDB.CAR_TYPE.SPECIFIED:
					recipe = CarDB.GetRecipeForQuarterMile(raceData.playerCarPrefabName, raceData.playerTargetTime, raceData.playerTargetTime - 0.1f, raceData.playerTargetTime + 0.1f, -1);
					goto IL_096A;
				case RaceDB.CAR_TYPE.RANDOM_MATCHING_CLASS:
					recipe = CarDB.GetRandomRecipeForQuarterMile(raceData.PlayerCarClass, raceData.playerTargetTime, raceData.playerTargetTime - 0.1f, raceData.playerTargetTime + 0.1f, true);
					goto IL_096A;
				case RaceDB.CAR_TYPE.RANDOM:
				{
					recipe = CarDB.GetRandomRecipe(true);
					string engineUpgradeString2 = string.Empty;
					foreach (object obj2 in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
					{
						CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj2);
						recipe.SetUpgrade(engineUpgradeCategory, Tuning.Instance.RandomPlayerEngineUpgrade);
						engineUpgradeString2 = engineUpgradeString2 + Tuning.Instance.RandomPlayerEngineUpgrade + ",";
					}
					engineUpgradeString2 = engineUpgradeString2.TrimEnd(new char[] { ',' });
					recipe.quartermile = EngineUpgradeDB.GetEngineUpgradeMetaData(Path.GetFileNameWithoutExtension(recipe.PrefabPath), engineUpgradeString2).quarterMile;
					goto IL_096A;
				}
				}
				global::EB.Debug.LogError("Player Car Type in RaceDB isn't supported: " + raceData.PlayerCarType, new object[0]);
				IL_096A:
				recipe.SetVisualUpgradeFromVUString(this.GetVisualUpgradeString(recipe.Name, raceData.playerVisual));
			}
			RaceManager.Instance.PlayerCarRecipe = recipe;
			yield return Assets.LoadAsync(recipe.PrefabPath, typeof(GameObject), delegate(global::UnityEngine.Object obj)
			{
				cb(recipe, obj as GameObject);
			});
		}
		yield break;
	}

	// Token: 0x0600065A RID: 1626 RVA: 0x0002728C File Offset: 0x0002548C
	private string GetVisualUpgradeString(string carName, string visual)
	{
		if (visual.ToLower().Equals("random"))
		{
			return CarDB.GetRandomVisualUpgradeListForCarName(carName);
		}
		return visual;
	}

	// Token: 0x040005E3 RID: 1507
	[Property]
	public string locatorTarget;

	// Token: 0x040005E4 RID: 1508
	[Property(MapTo = typeof(SequenceAction_SpawnCar.PlayerType))]
	public int _playerType = 1;

	// Token: 0x040005E5 RID: 1509
	[Property]
	public float X;

	// Token: 0x040005E6 RID: 1510
	[Property]
	public float Y;

	// Token: 0x040005E7 RID: 1511
	[Property]
	public float Z;

	// Token: 0x040005E8 RID: 1512
	[Property]
	public bool _useGarageMaterial;

	// Token: 0x040005E9 RID: 1513
	[Property]
	public bool ForceSpawnPlayerCarFromProfile;

	// Token: 0x040005EA RID: 1514
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable Spawned = Variable.Null;

	// Token: 0x040005EB RID: 1515
	[Trigger]
	public Trigger Finished = new Trigger();

	// Token: 0x02000100 RID: 256
	private enum PlayerType
	{
		// Token: 0x040005ED RID: 1517
		LOCAL_PLAYER,
		// Token: 0x040005EE RID: 1518
		AI
	}
}
