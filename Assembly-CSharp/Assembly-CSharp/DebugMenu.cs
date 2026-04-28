using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using EB;
using EB.Sequence.Runtime;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200009B RID: 155
public class DebugMenu : MonoBehaviour
{
	// Token: 0x170000EA RID: 234
	// (get) Token: 0x060004CD RID: 1229 RVA: 0x0001A9D8 File Offset: 0x00018BD8
	// (set) Token: 0x060004CE RID: 1230 RVA: 0x0001A9E0 File Offset: 0x00018BE0
	public static bool Show { get; set; }

	// Token: 0x060004CF RID: 1231 RVA: 0x0001A9E8 File Offset: 0x00018BE8
	private void Start()
	{
		Input.multiTouchEnabled = true;
	}

	// Token: 0x060004D0 RID: 1232 RVA: 0x0001A9F0 File Offset: 0x00018BF0
	private void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x060004D1 RID: 1233 RVA: 0x0001AA00 File Offset: 0x00018C00
	private void SetDebugMode(DebugMenu.DebugMenuMode mode)
	{
		this.mCurrentMode = mode;
		this.scrollPos.x = 0f;
		this.scrollPos.y = 0f;
	}

	// Token: 0x060004D2 RID: 1234 RVA: 0x0001AA2C File Offset: 0x00018C2C
	public void OnGUI()
	{
		if (!DebugSettings.EnableDebugMenu && !DebugSettings.EnableDemoDebugMenu)
		{
			return;
		}
		this._buttonSize = 35f;
		if (Misc.IsRetina())
		{
			this._buttonSize = 70f;
		}
		this._yOffset = 20f;
		if (Application.isEditor)
		{
			this._yOffset = 75f;
		}
		else if (Misc.IsRetina())
		{
			this._yOffset = 40f;
		}
		global::UnityEngine.Event current = global::UnityEngine.Event.current;
		if ((Application.isEditor || Application.isWebPlayer) && global::UnityEngine.Event.current.type == EventType.KeyUp)
		{
			KeyCode keyCode = current.keyCode;
			if (keyCode == KeyCode.Backslash)
			{
				DebugMenu.Show = !DebugMenu.Show;
				global::UnityEngine.Event.current.Use();
				this.ToggleBlockingUI(DebugMenu.Show);
			}
		}
		if (DebugMenu.Show)
		{
			if (DebugSettings.EnableDemoDebugMenu && !DebugSettings.EnableDebugMenu)
			{
				GUI.Window(9999, new Rect((float)Screen.width * 0.25f, this._yOffset, (float)Screen.width * 0.5f, (float)Screen.height * 0.8f), new GUI.WindowFunction(this.DemoWindow), "Console");
			}
			else
			{
				GUI.Window(9999, new Rect((float)Screen.width * 0.25f, this._yOffset, (float)Screen.width * 0.5f, (float)Screen.height * 0.8f), new GUI.WindowFunction(this.Window), "Console");
			}
		}
	}

	// Token: 0x060004D3 RID: 1235 RVA: 0x0001ABC8 File Offset: 0x00018DC8
	private void ToggleBlockingUI(bool show)
	{
		if (ScreenManager.Instance == null)
		{
			return;
		}
		GameObject gameObject = ScreenManager.Instance.FindScreen("BlockingUI", true);
		if (show)
		{
			Vector3 localPosition = gameObject.transform.localPosition;
			localPosition.z = -300f;
			gameObject.transform.localPosition = localPosition;
		}
		NGUITools.SetActive(gameObject, DebugMenu.Show);
	}

	// Token: 0x060004D4 RID: 1236 RVA: 0x0001AC2C File Offset: 0x00018E2C
	private void Update()
	{
		if (!Application.isEditor && Input.touchCount >= 4 && !this._waiting)
		{
			DebugMenu.Show = !DebugMenu.Show;
			this._waiting = true;
			base.Invoke("StopWaiting", 1f);
		}
	}

	// Token: 0x060004D5 RID: 1237 RVA: 0x0001AC80 File Offset: 0x00018E80
	private void StopWaiting()
	{
		this._waiting = false;
	}

	// Token: 0x060004D6 RID: 1238 RVA: 0x0001AC8C File Offset: 0x00018E8C
	private void Draw_Main()
	{
		GUILayout.Label("LocalUserName: " + ((!Hub.Instance.LoginManager.LocalUser.HasName) ? "no name" : Hub.Instance.LoginManager.LocalUser.Name), new GUILayoutOption[0]);
		GUILayout.Label("LocalUserID: " + Hub.Instance.LoginManager.LocalUser.Id, new GUILayoutOption[0]);
		if (!string.IsNullOrEmpty(global::EB.Version.GetBuildInfo()))
		{
			GUILayout.Label("BuildInfo:" + global::EB.Version.GetBuildInfo(), new GUILayoutOption[0]);
		}
		if (GUILayout.Button("Quit", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Application.Quit();
		}
		this._targetFps = this.IntField(this._targetFps, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
		if (GUILayout.Button("Force target Fps: " + this._targetFps, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Application.targetFrameRate = this._targetFps;
			QualitySettings.vSyncCount = 0;
		}
		if (GUILayout.Button("FPS Toggle", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DebugSettings.FpsOn = !DebugSettings.FpsOn;
		}
		if (GUILayout.Button("Simulate Disconnect", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }) && Hub.Instance.LoginManager.State == SubSystemState.Connected)
		{
			Hub.Instance.FatalError("Debug Disconnect");
		}
		if (GUILayout.Button("Underground Series Prototype", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DebugMenu.Show = false;
			this.ToggleBlockingUI(false);
			UndergroundSeriesManager.Instance.Show = true;
		}
		if (GUILayout.Button("Enable Double NOS", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			RaceManager.Instance.EnableDoubleNOS = true;
		}
		if (GUILayout.Button("Disable Double NOS", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			RaceManager.Instance.EnableDoubleNOS = false;
		}
		if (GUILayout.Button("Enable AI Double NOS", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			RaceManager.Instance.EnableAiDoubleNOS = true;
		}
		if (GUILayout.Button("Disable AI Double NOS", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			RaceManager.Instance.EnableAiDoubleNOS = false;
		}
		if (GUILayout.Button("Run Current Pink Slip Race", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			this.RunPinkSlipRace();
		}
		foreach (object obj in Enum.GetValues(typeof(DebugMenu.DebugMenuMode)))
		{
			DebugMenu.DebugMenuMode debugMenuMode = (DebugMenu.DebugMenuMode)((int)obj);
			if (debugMenuMode != DebugMenu.DebugMenuMode.Main && GUILayout.Button(debugMenuMode.ToString(), new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				this.SetDebugMode(debugMenuMode);
			}
		}
	}

	// Token: 0x060004D7 RID: 1239 RVA: 0x0001AFF8 File Offset: 0x000191F8
	private IEnumerator TakeCarScreenshots()
	{
		GameObject _playerCarLocator = GameObject.Find("LOCATOR_PLAYER");
		GameObject _playerCar = _playerCarLocator.GetComponentInChildren<CarEngine>().gameObject;
		CarCreator _carCreator = _playerCar.GetComponent<CarCreator>();
		foreach (CarDB.CarMetaData md in CarDB.GetCars())
		{
			global::UnityEngine.Object car = Assets.Load(CarDB.GetPrefabPath(md.name));
			global::UnityEngine.Object.Destroy(_playerCar);
			_playerCar = (GameObject)global::UnityEngine.Object.Instantiate(car, _playerCarLocator.transform.position, _playerCarLocator.transform.rotation);
			_playerCar.transform.parent = _playerCarLocator.transform;
			foreach (MonoBehaviour mb in _playerCar.GetComponents<MonoBehaviour>())
			{
				mb.enabled = false;
			}
			foreach (MonoBehaviour mb2 in _playerCar.GetComponentsInChildren<MonoBehaviour>())
			{
				mb2.enabled = false;
			}
			foreach (Renderer r in _playerCar.GetComponentsInChildren<Renderer>())
			{
				if (r.name.Contains("blur"))
				{
					r.enabled = false;
				}
			}
			LightProbeAnchor.Instance.AssignLightProbes(_playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE);
			LightProbeAnchor.Instance.UpdateLightProbes(_playerCar);
			global::UnityEngine.Object.Destroy(GameObject.Find("Headlight"));
			string fileName = md.name + ".jpg";
			yield return base.StartCoroutine(this.TakeCarThumbnail(fileName));
		}
		yield break;
	}

	// Token: 0x060004D8 RID: 1240 RVA: 0x0001B014 File Offset: 0x00019214
	private int IntField(int value, params GUILayoutOption[] options)
	{
		string text = GUILayout.TextField(value.ToString(), options);
		int num;
		if (int.TryParse(text, out num))
		{
			return num;
		}
		return value;
	}

	// Token: 0x060004D9 RID: 1241 RVA: 0x0001B040 File Offset: 0x00019240
	private void Draw_DailyRewards()
	{
		if (GUILayout.Button("Show Daily Reward", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			ScreenManager.Instance.OpenPopup("DailyRewardUI", true);
		}
	}

	// Token: 0x060004DA RID: 1242 RVA: 0x0001B084 File Offset: 0x00019284
	private void Draw_GameCenterChallenges()
	{
		if (GUILayout.Button("Display GC Challenges (ios7)", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Hub.Instance.GameCenterManager.DisplayGcChallengeUI();
		}
		if (GUILayout.Button("Issue AchievementChallenge (ios7)", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Hub.Instance.GameCenterManager.StartAchievementChallengeFlow("ACH_OWN_BMW", "debug achievement test message", null);
		}
		if (GUILayout.Button("Issue ScoreChallenge (ios7)", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Hub.Instance.GameCenterManager.StartScoreChallengeFlow(2, 1000, "debug score test message", null);
		}
		if (GUILayout.Button("Get Receieved Challenges", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			GameCenterChallengeManager.Instance.RefreshReceivedChallenges();
		}
		if (GUILayout.Button("Open ActiveChallengesUI", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			ScreenManager.Instance.OpenPopup("GameCenterChallengeActiveChallengesUI", true);
		}
	}

	// Token: 0x060004DB RID: 1243 RVA: 0x0001B1A0 File Offset: 0x000193A0
	private void Draw_Gacha()
	{
		global::InventoryListener inventoryListener = Setup.Instance.InventoryListener;
		if (inventoryListener != null)
		{
			if (ScreenManager.Instance != null)
			{
				GameObject screen = ScreenManager.Instance.GetScreen("CarDetailsUI");
				if (screen != null)
				{
					CarDetailsUI component = screen.GetComponent<CarDetailsUI>();
					if (component != null)
					{
						string carViewed = component.GetCarViewed();
						if (GUILayout.Button("Give Me This Car (" + carViewed + ")", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
						{
							EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData = EngineUpgradeDB.GetEngineUpgradeMetaData(carViewed, CarEngineUpgrade.StockEngineUpgradeIndexString);
							if (engineUpgradeMetaData != null)
							{
								CarDB.Recipe recipe = CarDB.GetRecipe(carViewed);
								CarManager.CarRecord carRecord = new CarManager.CarRecord();
								recipe.quartermile = engineUpgradeMetaData.quarterMile;
								carRecord.recipe = recipe;
								global::EB.Debug.Log("DebugMenu > AwardCar > carName: " + carViewed, new object[0]);
								ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
								CarManager.Instance.SaveCar(carRecord, delegate(bool success)
								{
									ScreenManager.Instance.HideBlockingOperationUI();
								});
							}
						}
					}
				}
			}
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			GUILayout.FlexibleSpace();
			if (GUILayout.Button("Add Gacha 0 token", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				Hub.Instance.InventoryManager.AddItem("gs_0", 1);
			}
			if (GUILayout.Button("Add Gacha 1 token", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				Hub.Instance.InventoryManager.AddItem("gs_1", 1);
			}
			if (GUILayout.Button("Add Gacha 2 token", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				Hub.Instance.InventoryManager.AddItem("gs_2", 1);
			}
			if (GUILayout.Button("Add Gacha 3 token", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				Hub.Instance.InventoryManager.AddItem("gs_3", 1);
			}
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			if (GUILayout.Button("Test Giving Car Server Side", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				Hub instance = Hub.Instance;
				Request request = instance.ApiEndPoint.Get("/gacha/testGiveCar");
				instance.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
				{
					global::EB.Debug.Log("Got a server response - successful? " + response.sucessful, new object[0]);
				}));
			}
			if (GUILayout.Button("Test Pulling Gacha Tables", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				Hub instance2 = Hub.Instance;
				Request request2 = instance2.ApiEndPoint.Get("/gacha/getTables");
				instance2.ApiEndPoint.Service(request2, SafeAction.Wrap<Response>(this, delegate(Response response)
				{
					global::EB.Debug.Log("Got a server response - successful? " + response.sucessful, new object[0]);
					foreach (object obj in response.arrayList)
					{
						Hashtable hashtable = (Hashtable)obj;
						int num = Dot.Integer("gachaTableID", hashtable, -1);
						int num2 = Dot.Integer("softCost", hashtable, -1);
						int num3 = Dot.Integer("hardCost", hashtable, -1);
						int num4 = Dot.Integer("multiplier", hashtable, -1);
						global::EB.Debug.Log(string.Concat(new object[] { "Table ", num, " s:", num2, " h:", num3, " m:", num4 }), new object[0]);
					}
				}));
			}
			if (GUILayout.Button("Test Probability Picking", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				Hub instance3 = Hub.Instance;
				Request request3 = instance3.ApiEndPoint.Get("/gacha/testProb");
				instance3.ApiEndPoint.Service(request3, SafeAction.Wrap<Response>(this, delegate(Response response)
				{
					global::EB.Debug.Log("Got a server response - successful? " + response.sucessful, new object[0]);
				}));
			}
			if (GUILayout.Button("Test Gacha", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				Hub hub = Hub.Instance;
				Request request4 = hub.ApiEndPoint.Get("/gacha/pick");
				request4.AddData("gachaTableID", 0);
				hub.ApiEndPoint.Service(request4, SafeAction.Wrap<Response>(this, delegate(Response response)
				{
					global::EB.Debug.Log("Got a server response - successful? " + response.sucessful, new object[0]);
					string text = Dot.String("type", response.hashtable, "none");
					int num5 = Dot.Integer("count", response.hashtable, 0);
					global::EB.Debug.Log(string.Concat(new object[] { "> Awarded item was: ", text, " x", num5 }), new object[0]);
					if (text == "fuel")
					{
						Profile.Instance.AddEnergy(num5);
					}
					if (text == "sc")
					{
						Profile.Instance.AddSoftCurrency(num5);
						hub.InventoryManager.UseItem(text, num5);
					}
					Hub.Instance.InventoryManager.Sync();
				}));
			}
			GUILayout.Label("Car Tokens: " + inventoryListener.NumCarTokens, new GUILayoutOption[0]);
			GUILayout.Label("Free Performance Upgrades: " + inventoryListener.NumFreePerformanceUpgrades, new GUILayoutOption[0]);
			GUILayout.Label("Free Visual Upgrades: " + inventoryListener.NumFreeVisualUpgrades, new GUILayoutOption[0]);
			GUILayout.Label("Addition Count:", new GUILayoutOption[0]);
			this._gachaValue = this.IntField(this._gachaValue, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
			if (GUILayout.Button("Add Car Tokens", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				Hub.Instance.InventoryManager.AddItem("ct", this._gachaValue);
			}
			if (GUILayout.Button("Add Performance Upgrades", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				Hub.Instance.InventoryManager.AddItem("pu", this._gachaValue);
			}
			if (GUILayout.Button("Add Visual Upgrades", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				Hub.Instance.InventoryManager.AddItem("vu", this._gachaValue);
			}
		}
	}

	// Token: 0x060004DC RID: 1244 RVA: 0x0001B6EC File Offset: 0x000198EC
	private void Draw_Currency()
	{
		GUILayout.Label("Value", new GUILayoutOption[0]);
		this._money = this.IntField(this._money, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
		GUILayout.Label("Soft Currency: " + Profile.Instance.SoftCurrency, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
		GUILayout.Label("Hard Currency: " + Profile.Instance.HardCurrency, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
		if (GUILayout.Button("Add Hard Currency", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Hub.Instance.WalletManager.Credit(this._money, "debug");
		}
		if (GUILayout.Button("Rmv Hard Currency", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Hub.Instance.WalletManager.Debit(this._money, "debug");
		}
		if (GUILayout.Button("Zero Hard Currency", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Hub.Instance.WalletManager.Debit(Hub.Instance.WalletManager.Balance, "debug");
		}
		if (GUILayout.Button("Add Soft Currency", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.AddSoftCurrency(this._money);
		}
		if (GUILayout.Button("Rmv Soft Currency", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			global::EB.Debug.Log("DebitSoftCurrency: " + this._money, new object[0]);
			base.StartCoroutine(Profile.Instance.DebitSoftCurrency(this._money, "debug", -1, null));
		}
		if (GUILayout.Button("Zero Soft Currency", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			base.StartCoroutine(Profile.Instance.DebitSoftCurrency(Profile.Instance.SoftCurrency, "debug", -1, null));
		}
		if (GUILayout.Button("Cache Soft Currency", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.CacheSoftCurrency("debug", this._money);
			Profile.Instance.Save();
		}
		if (GUILayout.Button("TrialPay", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			string text = "TrialPay_Android";
			Hub.Instance.WalletManager.GetOfferUrl(text, delegate(string err, string url)
			{
				Application.OpenURL(url);
			});
		}
	}

	// Token: 0x060004DD RID: 1245 RVA: 0x0001B9C8 File Offset: 0x00019BC8
	private void Draw_Hud()
	{
		if (GUILayout.Button("Toggle Engine Info : " + DebugSettings.HudEngineInfo, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DebugSettings.HudEngineInfo = !DebugSettings.HudEngineInfo;
			GameHud gameHud = global::UnityEngine.Object.FindObjectOfType(typeof(GameHud)) as GameHud;
			if (gameHud != null)
			{
				gameHud.ToggleEngineInfo(DebugSettings.HudEngineInfo);
			}
		}
		if (GUILayout.Button("Toggle Gear Shift Btn : " + DebugSettings.HudGearShiftDownBtn, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DebugSettings.HudGearShiftDownBtn = !DebugSettings.HudGearShiftDownBtn;
			GameHud gameHud2 = global::UnityEngine.Object.FindObjectOfType(typeof(GameHud)) as GameHud;
			if (gameHud2 != null)
			{
				gameHud2.ToggleShiftBtns(DebugSettings.HudGearShiftDownBtn);
			}
		}
		if (GUILayout.Button("Toggle Apply Pitch Btn : " + DebugSettings.HudApplyPitchBtn, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DebugSettings.HudApplyPitchBtn = !DebugSettings.HudApplyPitchBtn;
			GameHud gameHud3 = global::UnityEngine.Object.FindObjectOfType(typeof(GameHud)) as GameHud;
			if (gameHud3 != null)
			{
				gameHud3.TogglePitchBtns(DebugSettings.HudApplyPitchBtn);
			}
		}
		if (GUILayout.Button("Toggle Turn Btn : " + DebugSettings.HudTurnBtn, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DebugSettings.HudTurnBtn = !DebugSettings.HudTurnBtn;
			GameHud gameHud4 = global::UnityEngine.Object.FindObjectOfType(typeof(GameHud)) as GameHud;
			if (gameHud4 != null)
			{
				gameHud4.ToggleTurnBtns(DebugSettings.HudTurnBtn);
			}
		}
		if (GUILayout.Button("Show Lens Flares : " + DebugSettings.ShowLensFlares, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DebugSettings.ShowLensFlares = !DebugSettings.ShowLensFlares;
			foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("LensFlare"))
			{
				gameObject.renderer.enabled = DebugSettings.ShowLensFlares;
			}
		}
	}

	// Token: 0x060004DE RID: 1246 RVA: 0x0001BC00 File Offset: 0x00019E00
	private void Draw_Tutorials()
	{
		if (GUILayout.Button("Tutorial Info Toggle", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DebugSettings.ShowCurrentTutorial = !DebugSettings.ShowCurrentTutorial;
		}
		if (GUILayout.Button("Set Tutorial Not Started", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.LastCompletedTutorialId = 0;
		}
		if (GUILayout.Button("Set All Tutorials Completed", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.LastCompletedTutorialId = 17;
		}
		for (int i = 0; i < 17; i++)
		{
			if (GUILayout.Button("Set Tutorial " + i + " Completed", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				Profile.Instance.LastCompletedTutorialId = i;
				global::EB.Debug.Log("Finished Tutorial " + i, new object[0]);
			}
		}
	}

	// Token: 0x060004DF RID: 1247 RVA: 0x0001BD08 File Offset: 0x00019F08
	private void Draw_Race()
	{
		if (GUILayout.Button("Race Info Toggle", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DebugRaceInfo.Show = !DebugRaceInfo.Show;
		}
		if (GUILayout.Button("Add AI Driver to Player Car and Drive", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DebugSettings.GateTimeString = string.Empty;
			DebugSettings.InSimulation = true;
			GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
			if (gameObject == null)
			{
				return;
			}
			CarEngine componentInChildren = gameObject.GetComponentInChildren<CarEngine>();
			if (componentInChildren == null)
			{
				return;
			}
			GameHud gameHud = global::UnityEngine.Object.FindObjectOfType(typeof(GameHud)) as GameHud;
			if (gameHud == null)
			{
				return;
			}
			componentInChildren.gameObject.AddComponent<AiDragDriver>();
			global::EB.Sequence.Runtime.Event.Activate(null, "OnStartRace", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x060004E0 RID: 1248 RVA: 0x0001BDE8 File Offset: 0x00019FE8
	private void Draw_ChooseRace()
	{
		foreach (string text in RaceDB._RaceIDList)
		{
			if (GUILayout.Button(text, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				Profile.Instance.CurrentRaceId = text;
				if (MapUI.Instance != null)
				{
					MapUI.Instance.UpdateRaceInfo(RaceDB.GetRaceDB(text));
				}
			}
		}
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x0001BE90 File Offset: 0x0001A090
	private void Draw_CompleteRace()
	{
		foreach (string text in RaceDB._RaceIDList)
		{
			if (GUILayout.Button(text, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				Profile.Instance.AddRaceWon(text);
				Profile.Instance.CurrentRaceId = text;
				if (RaceDB.GetRaceMode(text) == RaceDB.RACE_MODE.DAILY)
				{
					DailyRaceManager.Instance.RaceComplete(text, true);
					if (DailyRaceManager.Instance.TodaysRacesComplete())
					{
						DailyRaceManager.Instance.IncrementConsecutiveDays();
					}
				}
			}
		}
	}

	// Token: 0x060004E2 RID: 1250 RVA: 0x0001BF54 File Offset: 0x0001A154
	private void Draw_Levels()
	{
		string[] levels = Setup.Instance._levels;
		foreach (string text in levels)
		{
			if (GUILayout.Button(text, new GUILayoutOption[]
			{
				GUILayout.MinWidth(100f),
				GUILayout.MinHeight(this._buttonSize)
			}) && text != "1_boot")
			{
				DebugMenu.Show = !DebugMenu.Show;
				Assets.LoadLevel(text);
			}
		}
	}

	// Token: 0x060004E3 RID: 1251 RVA: 0x0001BFD8 File Offset: 0x0001A1D8
	private void Draw_AICar()
	{
		foreach (CarDB.CarMetaData carMetaData in CarDB.GetCars())
		{
			bool flag = carMetaData.name.Equals(DebugSettings.AICarPath);
			string text = string.Empty;
			if (flag)
			{
				text = "****************";
			}
			if (GUILayout.Button(text + Path.GetFileNameWithoutExtension(carMetaData.name) + text, new GUILayoutOption[0]))
			{
				if (flag)
				{
					DebugSettings.AICarPath = string.Empty;
				}
				else
				{
					DebugSettings.AICarPath = carMetaData.name;
				}
			}
		}
	}

	// Token: 0x060004E4 RID: 1252 RVA: 0x0001C09C File Offset: 0x0001A29C
	private void Draw_Unlocks()
	{
		if (GUILayout.Button("Unlock All", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			List<CarDB.CarMetaData> cars = CarDB.GetCars();
			foreach (CarDB.CarMetaData carMetaData in cars)
			{
				UnlocksManager.Instance.Unlock(carMetaData.name);
			}
			UnlocksManager.UnlockAll();
			foreach (object obj in Enum.GetValues(typeof(MapManager.Class)))
			{
				MapManager.Class @class = (MapManager.Class)((int)obj);
				string text = MapManager.GetClassPrefix(@class) + "_story_09";
				Profile.Instance.AddRaceWon(text);
			}
		}
		if (DebugMenu.debugUnlock)
		{
			if (GUILayout.Button("Hide all hidden visual upgrades and cars", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				DebugMenu.debugUnlock = false;
			}
		}
		else if (GUILayout.Button("Unlock all hidden visual upgrades and cars", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DebugMenu.debugUnlock = true;
		}
		foreach (object obj2 in Enum.GetValues(typeof(CarClass.CAR_CLASS)))
		{
			CarClass.CAR_CLASS car_CLASS = (CarClass.CAR_CLASS)((int)obj2);
			if (GUILayout.Button("Unlock Class " + car_CLASS.ToString(), new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				List<CarDB.CarMetaData> carDataForClass = CarDB.GetCarDataForClass(car_CLASS);
				foreach (CarDB.CarMetaData carMetaData2 in carDataForClass)
				{
					UnlocksManager.Instance.Unlock(carMetaData2.name);
				}
				foreach (object obj3 in Enum.GetValues(typeof(CarClass.CAR_CLASS)))
				{
					CarClass.CAR_CLASS car_CLASS2 = (CarClass.CAR_CLASS)((int)obj3);
					string text2 = MapManager.GetClassPrefix(MapManager.GetRaceClassFromCarClass(car_CLASS2)) + "_story_09";
					Profile.Instance.AddRaceWon(text2);
					if (car_CLASS2 == car_CLASS)
					{
						break;
					}
				}
			}
		}
		GUILayout.Label("Unlocked Tiers:", new GUILayoutOption[0]);
		foreach (object obj4 in Enum.GetValues(typeof(CarClass.CAR_CLASS)))
		{
			CarClass.CAR_CLASS car_CLASS3 = (CarClass.CAR_CLASS)((int)obj4);
			GUILayout.Label("Class " + car_CLASS3.ToString(), new GUILayoutOption[0]);
			List<CarDB.CarMetaData> carDataForClass2 = CarDB.GetCarDataForClass(car_CLASS3);
			foreach (CarDB.CarMetaData carMetaData3 in carDataForClass2)
			{
				if (!UnlocksManager.Instance.IsUnlocked(carMetaData3.name) && GUILayout.Button("Unlock " + carMetaData3.name, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
				{
					UnlocksManager.Instance.Unlock(carMetaData3.name);
				}
			}
		}
	}

	// Token: 0x060004E5 RID: 1253 RVA: 0x0001C500 File Offset: 0x0001A700
	public static void DeletePlayerPrefs()
	{
		PlayerPrefs.DeleteKey("udid");
		PlayerPrefs.DeleteKey("Language");
		PlayerPrefs.DeleteKey("Sound");
		PlayerPrefs.DeleteKey("IsFullScreen");
		PlayerPrefs.DeleteKey("IsAudioMuted");
		PlayerPrefs.DeleteKey("IsMusicMuted");
		PlayerPrefs.DeleteKey("user");
		PlayerPrefs.DeleteKey("guestlogin");
		PlayerPrefs.DeleteKey("credentials");
		PlayerPrefs.DeleteKey("facebooklogin");
	}

	// Token: 0x060004E6 RID: 1254 RVA: 0x0001C574 File Offset: 0x0001A774
	private void Draw_DailyGoals()
	{
		if (GUILayout.Button("SHOW GOAL PROGRESS PANEL", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			GameObject gameObject = GameObject.Find("GoalProgressPanelUI");
			if (gameObject != null)
			{
				gameObject.GetComponent<GoalProgressPanel>().ShowProgress();
			}
		}
		GUILayout.Label("Current Daily Goals:", new GUILayoutOption[0]);
		foreach (global::ObjectivesManager.ObjectiveData objectiveData in global::ObjectivesManager.Instance.Objectives)
		{
			GUILayout.Label(objectiveData.Name, new GUILayoutOption[0]);
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			GUILayout.Label("Current Progress: ", new GUILayoutOption[0]);
			GUILayout.Label(objectiveData.Objective.Current + " / " + objectiveData.Objective.Target, new GUILayoutOption[0]);
			GUILayout.EndHorizontal();
			if (GUILayout.Button("Report 1 Progress", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				global::ObjectivesManager.Instance.LogObjectiveAction(objectiveData.RequirementType, false, null);
				global::ObjectivesManager.Instance.Report();
			}
		}
		if (GUILayout.Button("RESET ALL OBJECTIVES", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			global::ObjectivesManager.Instance.ResetObjectives();
		}
	}

	// Token: 0x060004E7 RID: 1255 RVA: 0x0001C700 File Offset: 0x0001A900
	private void Draw_Profile()
	{
		GUILayout.Label("User id: " + Hub.Instance.LoginManager.LocalUserId.ToString(), new GUILayoutOption[0]);
		if (GUILayout.Button("Delete User Profile", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DebugMenu.DeletePlayerPrefs();
			string[] files = Directory.GetFiles(Application.persistentDataPath, "CarThumb_*");
			foreach (string text in files)
			{
				global::EB.Debug.Log("Deleting " + text, new object[0]);
				File.Delete(text);
			}
			Device.NewUniqueIdentifier();
			PlayerPrefs.Save();
		}
		if (GUILayout.Button("Toggle Player Stats", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DebugStatInfo.Show = !DebugStatInfo.Show;
		}
		GUILayout.Label("Value", new GUILayoutOption[0]);
		this._xp = this.IntField(this._xp, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
		if (GUILayout.Button("Add XP", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.AddXP(this._xp);
		}
		if (GUILayout.Button("Clear XP", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.ClearXP();
		}
		if (GUILayout.Button("Ivan", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			int level = Profile.Instance.Level;
			Tuning.LevelInfo[] levels = Tuning.Instance.Levels;
			if (level < levels.Length)
			{
				int xp = levels[level].XP;
				int num = xp - Profile.Instance.XP;
				Profile.Instance.AddXP(num - 1);
			}
		}
		if (GUILayout.Button("Add Respect", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.AddRespectPoints(this._xp);
		}
		if (GUILayout.Button("Clear Respect", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.ClearRespectPoints();
		}
		GUILayout.Label(string.Format("Energy: {0} of {1} units\nTime to full energy: {2} seconds\n", Profile.Instance.Energy, Profile.Instance.EnergyMax, Profile.Instance.TimeToFullEnergy), new GUILayoutOption[0]);
		if (GUILayout.Button("Unlock Energy", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			UnlocksManager.Instance.Unlock("fuel");
		}
		if (GUILayout.Button("Full Energy", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.RefillEnergy();
		}
		if (GUILayout.Button("Use Energy", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.UseEnergy(1, "debug");
		}
		if (GUILayout.Button("Zero Energy", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.RemoveEnergyDebug(Profile.Instance.Energy);
		}
		if (GUILayout.Button("Upgrade Energy Cap", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.UpgradeEnergyCap();
		}
		if (GUILayout.Button("Downgrade Energy Cap", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.DowngradeEnergyCap();
		}
		GUILayout.Label(string.Format("OnlineFuel: {0} of {1} units\nTime to full battery: {2} seconds\n", Profile.Instance.OnlineFuel, Profile.Instance.OnlineFuelMax, Profile.Instance.TimeToFullOnlineFuel), new GUILayoutOption[0]);
		if (GUILayout.Button("Full OnlineFuel", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.RefillOnlineFuel();
		}
		if (GUILayout.Button("Use OnlineFuel", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.UseOnlineFuel(1, "debug");
		}
		if (GUILayout.Button("Zero OnlineFuel", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.RemoveOnlineFuelDebug(Profile.Instance.OnlineFuel);
		}
		if (GUILayout.Button("Upgrade OnlineFuel Cap", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.UpgradeOnlineFuelCap();
		}
		if (GUILayout.Button("Downgrade OnlineFuel Cap", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.DowngradeOnlineFuelCap();
		}
		foreach (object obj in Enum.GetValues(typeof(Profile.DLC_TYPE)))
		{
			Profile.DLC_TYPE dlc_TYPE = (Profile.DLC_TYPE)((int)obj);
			if (GUILayout.Button(string.Concat(new object[]
			{
				"Add ",
				dlc_TYPE.ToString(),
				" - Item Owned: ",
				Profile.DlcItemOwned(dlc_TYPE)
			}), new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }) && !Profile.DlcItemOwned(dlc_TYPE))
			{
				Profile.AddDlcItem(dlc_TYPE);
			}
			if (GUILayout.Button("Remove " + dlc_TYPE.ToString(), new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				Profile.UseDlcItem(dlc_TYPE);
			}
		}
		if (GUILayout.Button("Reset Local Notifications", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			LocalNotificationManager.Instance.Reset();
		}
		if (GUILayout.Button("Add Car Token to Inventory", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Hub.Instance.InventoryManager.AddItem("car_attribute_bmw_m3_e30", 1);
			Hub.Instance.InventoryManager.Sync();
		}
		if (GUILayout.Button("Add Car Token to Inventory without sync", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Hub.Instance.InventoryManager.AddItem("car_attribute_bmw_m3_e30", 1);
		}
		if (GUILayout.Button("Clear Story Car", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.DebugClearStoryCar();
		}
		if (GUILayout.Button("Display Screen Stack", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			ScreenManager.Instance.DebugStacks();
		}
		if (GUILayout.Button("Add Jerry Can to Inventory", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Hub.Instance.InventoryManager.AddItem("jcan", 1);
			Hub.Instance.InventoryManager.Sync();
		}
		if (GUILayout.Button("Use Jerry Can from Inventory", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Hub.Instance.InventoryManager.UseItem("jcan", 1);
			Hub.Instance.InventoryManager.Sync();
		}
		if (GUILayout.Button("Add a ReFill to Inventory", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Hub.Instance.InventoryManager.AddItem("refill", 1);
			Hub.Instance.InventoryManager.Sync();
		}
		if (GUILayout.Button("Use ReFill from Inventory", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Hub.Instance.InventoryManager.UseItem("refill", 1);
			Hub.Instance.InventoryManager.Sync();
		}
	}

	// Token: 0x060004E8 RID: 1256 RVA: 0x0001CF20 File Offset: 0x0001B120
	private void Draw_EngineUpgrade()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject == null)
		{
			return;
		}
		CarEngineUpgrade componentInChildren = gameObject.GetComponentInChildren<CarEngineUpgrade>();
		if (componentInChildren == null)
		{
			return;
		}
		CarDB.Recipe recipe = Profile.Instance.Recipe;
		GUILayout.Label("Recipe car attribute: " + recipe.Name, new GUILayoutOption[0]);
		GUILayout.Label("Recipe prestige prefab: " + recipe.PrestigeCar, new GUILayoutOption[0]);
		int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
		for (int i = 0; i < length; i++)
		{
			int num = recipe.GetUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)i);
			if (GUILayout.Button(((CarDB.ENGINE_UPGRADE_CATEGORY)i).ToString() + " : " + num, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				num++;
				if (num >= componentInChildren.TotalUpgrades((CarDB.ENGINE_UPGRADE_CATEGORY)i))
				{
					num = -1;
				}
				recipe.SetUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)i, num);
				AchievementManager.AddPurchasedEngineUpgrade();
				componentInChildren.gameObject.GetComponent<CarEngine>().SetupEngineUpgrades(recipe, false);
				Profile.Instance.SaveActiveRecipe(recipe, SafeAction.Wrap<bool>(this, delegate(bool success)
				{
				}));
			}
		}
		if (GUILayout.Button("**FULLY UPGRADE ALL**", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			for (int j = 0; j < length; j++)
			{
				recipe.SetUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)j, 4);
				AchievementManager.AddPurchasedEngineUpgrade();
				componentInChildren.gameObject.GetComponent<CarEngine>().SetupEngineUpgrades(recipe, false);
				Profile.Instance.SaveActiveRecipe(recipe, SafeAction.Wrap<bool>(this, delegate(bool success)
				{
				}));
			}
		}
		if (GUILayout.Button("Upgrade All To Level 4", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			for (int k = 0; k < length; k++)
			{
				recipe.SetUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)k, 3);
				AchievementManager.AddPurchasedEngineUpgrade();
				componentInChildren.gameObject.GetComponent<CarEngine>().SetupEngineUpgrades(recipe, false);
				Profile.Instance.SaveActiveRecipe(recipe, SafeAction.Wrap<bool>(this, delegate(bool success)
				{
				}));
			}
		}
		if (GUILayout.Button("Upgrade All To Level 3", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			for (int l = 0; l < length; l++)
			{
				recipe.SetUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)l, 2);
				AchievementManager.AddPurchasedEngineUpgrade();
				componentInChildren.gameObject.GetComponent<CarEngine>().SetupEngineUpgrades(recipe, false);
				Profile.Instance.SaveActiveRecipe(recipe, SafeAction.Wrap<bool>(this, delegate(bool success)
				{
				}));
			}
		}
		if (GUILayout.Button("Upgrade All To Level 2", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			for (int m = 0; m < length; m++)
			{
				recipe.SetUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)m, 1);
				AchievementManager.AddPurchasedEngineUpgrade();
				componentInChildren.gameObject.GetComponent<CarEngine>().SetupEngineUpgrades(recipe, false);
				Profile.Instance.SaveActiveRecipe(recipe, SafeAction.Wrap<bool>(this, delegate(bool success)
				{
				}));
			}
		}
		if (GUILayout.Button("Upgrade All To Level 1", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			for (int n = 0; n < length; n++)
			{
				recipe.SetUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)n, 0);
				AchievementManager.AddPurchasedEngineUpgrade();
				componentInChildren.gameObject.GetComponent<CarEngine>().SetupEngineUpgrades(recipe, false);
				Profile.Instance.SaveActiveRecipe(recipe, SafeAction.Wrap<bool>(this, delegate(bool success)
				{
				}));
			}
		}
		if (GUILayout.Button("Reset All Upgrades", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.Recipe.ResetAllEngineUpgrades();
			Profile.Instance.SaveActiveRecipe(recipe, SafeAction.Wrap<bool>(this, delegate(bool success)
			{
			}));
		}
		if (GUILayout.Button("Reset Prestige and All Upgrades", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.Recipe.PrestigeCar = string.Empty;
			Profile.Instance.Recipe.CarClass = (CarClass.CAR_CLASS)CarDB.GetCarMetaData(Profile.Instance.Recipe.hash).carClass;
			Profile.Instance.Recipe.ResetAllEngineUpgrades();
			Profile.Instance.SaveActiveRecipe(recipe, SafeAction.Wrap<bool>(this, delegate(bool success)
			{
			}));
		}
		if (GUILayout.Button("Downgrade Current Car Class", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			CarManager.CarRecord car = CarManager.Instance.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.Recipe.hash);
			CarManager.Instance.TestDowngradeCar(car);
		}
	}

	// Token: 0x060004E9 RID: 1257 RVA: 0x0001D464 File Offset: 0x0001B664
	private void Draw_Rendering()
	{
		if (GUILayout.Button((!SnowManager.Instance.DoHoliday) ? "Enable Christmas" : "Disable Christmas", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			SnowManager.Instance.DoHoliday = !SnowManager.Instance.DoHoliday;
			RenderQualitySettings.Instance.ReloadEnvironmentSettings();
		}
		bool flag = RenderQualitySettings.Instance.PackUVs();
		if (GUILayout.Button((!flag) ? "Pack UVs" : "Don't Pack UVS", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			RenderQualitySettings.Instance.SetPackUVs(!flag);
		}
		foreach (object obj in Enum.GetValues(typeof(RenderQualitySettings.EBG_PLATFORM_OVERRIDE)))
		{
			RenderQualitySettings.EBG_PLATFORM_OVERRIDE ebg_PLATFORM_OVERRIDE = (RenderQualitySettings.EBG_PLATFORM_OVERRIDE)((int)obj);
			if (GUILayout.Button(ebg_PLATFORM_OVERRIDE.ToString(), new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				RenderQualitySettings.Instance.PlatformOverride = ebg_PLATFORM_OVERRIDE;
				RenderQualitySettings.Instance.ReloadEnvironmentSettings();
			}
		}
	}

	// Token: 0x060004EA RID: 1258 RVA: 0x0001D5BC File Offset: 0x0001B7BC
	private void Draw_Tournaments()
	{
		if (GUILayout.Button("Open Web View", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			ScreenManager.OpenWebView(ScreenManager.PageType.TournamentInfo, false);
		}
		if (GUILayout.Button("Open Web Popup", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DebugMenu.Show = false;
			ScreenManager.Instance.OpenPopup("WebViewPopupUI", true);
		}
		GUILayout.Space(30f);
		bool flag = TournamentManager.Instance.Latest != null && TournamentManager.Instance.Latest.IsActive();
		bool flag2 = TournamentManager.Instance.Latest != null && TournamentManager.Instance.Latest.isTestTrackEvent;
		if (TournamentManager.Instance.Latest != null)
		{
			GUILayout.Label("Tournament running: " + flag.ToString(), new GUILayoutOption[0]);
			GUILayout.Label("Tournament Name: " + TournamentManager.Instance.Latest.name, new GUILayoutOption[0]);
			GUILayout.Label("Local User Score: " + TournamentManager.Instance.Latest.score, new GUILayoutOption[0]);
			if (TournamentManager.Instance.Latest.rank > 0)
			{
				GUILayout.Label("Local User Rank: " + TournamentManager.Instance.Latest.rank, new GUILayoutOption[0]);
			}
		}
		if (!flag2 && GUILayout.Button("Force testTrackEvent", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			TournamentManager.Instance.Latest.isTestTrackEvent = true;
		}
		float num = ((!flag2) ? 0.5f : 1f);
		Color color = new Color(0.8f, 0.8f, 0.8f, num);
		Color color2 = new Color(0.5f, 1f, 0.5f, num);
		Color color3 = new Color(1f, 1f, 1f, num);
		List<CarManager.CarRecord> ownedCars = CarManager.Instance.OwnedCars;
		GUI.color = color3;
		GUILayout.Label("Owned Cars (" + ownedCars.Count + ")", new GUILayoutOption[0]);
		TournamentCarUseTracker instance = TournamentCarUseTracker.Instance;
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUI.color = color3;
		GUILayout.Label("Car Type", new GUILayoutOption[]
		{
			GUILayout.MinWidth(175f),
			GUILayout.MaxWidth(175f)
		});
		GUI.color = color;
		GUILayout.Label("Car ID", new GUILayoutOption[0]);
		if (instance != null)
		{
			GUI.color = color2;
			GUILayout.Label("Progress", new GUILayoutOption[]
			{
				GUILayout.MinWidth(30f),
				GUILayout.MaxWidth(30f)
			});
			GUI.color = color3;
			GUILayout.Label("Add", new GUILayoutOption[]
			{
				GUILayout.MinWidth(45f),
				GUILayout.MaxWidth(45f)
			});
		}
		GUILayout.EndHorizontal();
		foreach (CarManager.CarRecord carRecord in ownedCars)
		{
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			GUI.color = color3;
			GUILayout.Label(carRecord.recipe.Name.Replace("car_attribute_", string.Empty), new GUILayoutOption[]
			{
				GUILayout.MinWidth(175f),
				GUILayout.MaxWidth(175f)
			});
			GUI.color = color;
			GUILayout.Label(carRecord.carId, new GUILayoutOption[0]);
			if (instance != null)
			{
				int carProgress = instance.GetCarProgress(carRecord.carId);
				GUI.color = color2;
				GUILayout.Label(carProgress.ToString(), new GUILayoutOption[]
				{
					GUILayout.MinWidth(30f),
					GUILayout.MaxWidth(30f)
				});
				GUI.color = color3;
				if (flag && GUILayout.Button("+", new GUILayoutOption[]
				{
					GUILayout.MinWidth(45f),
					GUILayout.MaxWidth(45f),
					GUILayout.MinHeight(this._buttonSize)
				}))
				{
					instance.SetCarProgress(carRecord.carId, carProgress + 1);
				}
			}
			GUILayout.EndHorizontal();
		}
		GUI.color = Color.white;
	}

	// Token: 0x060004EB RID: 1259 RVA: 0x0001DA44 File Offset: 0x0001BC44
	private void Draw_Gamepad()
	{
		if (GUILayout.Button("Show ControlsUI", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			if (EBGamepad.Instance.GamepadType == EBGamepad.GAMEPAD_TYPE.KEYBOARD)
			{
				ScreenManager.Instance.OpenPopup("KeyboardControlsUI", true);
			}
			else
			{
				ScreenManager.Instance.OpenPopup("ControlsUI", true);
			}
		}
		if (GUILayout.Button("Toggle Gamepad Info - Info Visible: " + EBGamepad.Instance.ShowDebugInfo, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			EBGamepad.Instance.ShowDebugInfo = !EBGamepad.Instance.ShowDebugInfo;
		}
		if (Application.platform == RuntimePlatform.OSXEditor && GUILayout.Button("Toggle Keyboard as gamepad - GamepadType: " + EBGamepad.Instance.GamepadType, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			if (EBGamepad.Instance.GamepadType == EBGamepad.GAMEPAD_TYPE.KEYBOARD)
			{
				EBGamepad.Instance.ToggleKeyboardGamepadType(false);
			}
			else
			{
				EBGamepad.Instance.ToggleKeyboardGamepadType(true);
			}
		}
	}

	// Token: 0x060004EC RID: 1260 RVA: 0x0001DB68 File Offset: 0x0001BD68
	private void Draw_RaceWars()
	{
		Hub instance = Hub.Instance;
		Hashtable hashtable = Dot.Object("racewars", instance.LoginManager.LoginData, null);
		Hashtable hashtable2 = Dot.Object("myRacewarInfo", instance.LoginManager.LoginData, null);
		Hashtable hashtable3 = new Hashtable();
		hashtable3["level"] = Profile.Instance.Level;
		hashtable3["name"] = Hub.Instance.LoginManager.LocalUser.Name;
		hashtable3["tutorial"] = !TutorialManager.Instance.IsTutorialCompleted();
		hashtable3["totalXp"] = Profile.Instance.XP;
		hashtable3["totalCoins"] = Profile.Instance.SoftCurrency;
		if (hashtable != null)
		{
			bool flag = Dot.Bool("ended", hashtable, true);
			string text = global::EB.Time.FromPosixTime(Dot.Integer("starts", hashtable, 0)).ToString();
			string text2 = global::EB.Time.FromPosixTime(Dot.Integer("ends", hashtable, 0)).ToString();
			if (flag)
			{
				GUILayout.Label("State - Ended", new GUILayoutOption[0]);
			}
			else
			{
				GUILayout.Label("State - Running", new GUILayoutOption[0]);
			}
			GUILayout.Label("Start Time: " + text, new GUILayoutOption[0]);
			GUILayout.Label("End Time: " + text2, new GUILayoutOption[0]);
		}
		else
		{
			GUILayout.Label("There is no race war event running", new GUILayoutOption[0]);
		}
		if (hashtable2 != null)
		{
			GUILayout.Label("Your Info", new GUILayoutOption[0]);
			GUILayout.Label("Best Streak: " + Dot.Integer("bestStreak", hashtable2, 0), new GUILayoutOption[0]);
			GUILayout.Label("Current Streak: " + Dot.Integer("currentStreak", hashtable2, 0), new GUILayoutOption[0]);
			GUILayout.Label("Current Rank: " + Dot.Integer("rank", hashtable2, 0), new GUILayoutOption[0]);
			GUILayout.Label("Current Score: " + Dot.Integer("score", hashtable2, 0), new GUILayoutOption[0]);
			Hashtable hashtable4 = Dot.Object("nextpm", hashtable2, new Hashtable());
			Hashtable hashtable5 = Dot.Object("nextsm", hashtable2, new Hashtable());
			GUILayout.Label("Next Point MileStone: " + Dot.Integer("point", hashtable4, 0), new GUILayoutOption[0]);
			GUILayout.Label("Next Streak MileStone: " + Dot.Integer("streak", hashtable5, 0), new GUILayoutOption[0]);
		}
		else
		{
			GUILayout.Label("You have no race war info", new GUILayoutOption[0]);
		}
		if (GUILayout.Button("Get an Opponent", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Request request = instance.ApiEndPoint.Get("/racewars/getOpponent");
			instance.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
			{
				global::EB.Debug.Log("Got a server response - GetOpponent " + response.sucessful, new object[0]);
			}));
		}
		if (GUILayout.Button("Report a Win", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			if (!hashtable3.ContainsKey("recipe"))
			{
				hashtable3["recipe"] = Profile.Instance.Recipe.ToHashtable();
			}
			Request request2 = instance.ApiEndPoint.Post("/racewars/report");
			request2.AddData("api", RaceWarsManager.ApiVersion);
			request2.AddData("win", true);
			request2.AddData("score", 102);
			request2.AddData("player", hashtable3);
			request2.AddData("nonce", Nonce.Generate());
			instance.ApiEndPoint.Service(request2, SafeAction.Wrap<Response>(this, delegate(Response response)
			{
				global::EB.Debug.Log("Got a server response - ReportWin " + response.sucessful, new object[0]);
				if (response.sucessful)
				{
					Hashtable hashtable6 = response.hashtable;
					int num2 = Dot.Integer("streak", hashtable6, 0);
					int num3 = Dot.Integer("s", hashtable6, 0);
					global::EB.Debug.LogError("My new streak = " + num2, new object[0]);
					global::EB.Debug.LogError("My points = " + num3, new object[0]);
				}
			}));
		}
		if (GUILayout.Button("Report a Loss", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			if (!hashtable3.ContainsKey("recipe"))
			{
				hashtable3["recipe"] = Profile.Instance.Recipe.ToHashtable();
			}
			Request request3 = instance.ApiEndPoint.Post("/racewars/report");
			request3.AddData("api", RaceWarsManager.ApiVersion);
			request3.AddData("win", false);
			request3.AddData("score", 1);
			request3.AddData("player", hashtable3);
			request3.AddData("nonce", Nonce.Generate());
			instance.ApiEndPoint.Service(request3, SafeAction.Wrap<Response>(this, delegate(Response response)
			{
				global::EB.Debug.Log("Got a server response - ReportLoss " + response.sucessful, new object[0]);
				if (response.sucessful)
				{
					Hashtable hashtable7 = response.hashtable;
					int num4 = Dot.Integer("streak", hashtable7, 0);
					global::EB.Debug.LogError("My new streak = " + num4, new object[0]);
				}
			}));
		}
		GUILayout.Label("EventPoint Reward", new GUILayoutOption[0]);
		int num = 100;
		num = this.IntField(num, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
		RaceWarsManager.Instance.RWChallengeInfo.eventPointReward = num;
		if (GUILayout.Button("Report a Win through manager", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			RaceWarsManager.Instance.ReportResult(true);
		}
		if (GUILayout.Button("Report a Loss through manager", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			RaceWarsManager.Instance.ReportResult(false);
		}
		if (GUILayout.Button("Report a Time Out through manager", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			RaceWarsManager.Instance.ReportTimeOut();
		}
		foreach (object obj in Enum.GetValues(typeof(CarClass.CAR_CLASS)))
		{
			CarClass.CAR_CLASS car_CLASS = (CarClass.CAR_CLASS)((int)obj);
			if (GUILayout.Button("Get Opponents for Class " + car_CLASS.ToString(), new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				base.StartCoroutine(RaceWarsManager.Instance.GetOpponentsForRace(MapManager.GetMapId(MapManager.GetRaceClassFromCarClass(car_CLASS), RaceDB.RACE_MODE.RACE_WARS, RaceDB.RACE_TYPE.DRAG)));
			}
		}
		if (GUILayout.Button("Open Challenge Popup", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			ScreenManager.Instance.OpenScreen("RaceWarsChallengePopupUI", true);
		}
		if (GUILayout.Button("Open Results Screen", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			ScreenManager.Instance.OpenScreen("RaceWarsResultsUI", true);
		}
		if (GUILayout.Button("Make Car Elite for Current Event", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			CarDB.Recipe recipe = Profile.Instance.Recipe;
			string text3 = ((RaceWarsManager.Instance.EventID == null || !RaceWarsManager.Instance.RaceWarsOn) ? string.Empty : RaceWarsManager.Instance.EventID);
			recipe.TournamentID = text3;
			recipe._visualUpgradeHashList[1] = 0;
			recipe._visualUpgradeHashList[2] = 0;
			recipe._visualUpgradeHashList[3] = 1903376227;
			recipe._visualUpgradeHashList[0] = 2129742007;
			GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
			GameObject gameObject2 = gameObject.GetComponentInChildren<CarEngine>().gameObject;
			CarCreator component = gameObject2.GetComponent<CarCreator>();
			component.BuildVisualUpgrade(recipe, gameObject2, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
		}
		if (GUILayout.Button("Remove Car Elite Status", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			CarDB.Recipe recipe2 = Profile.Instance.Recipe;
			recipe2.TournamentID = string.Empty;
		}
		if (GUILayout.Button("Add Elite Car License", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			int count = Hub.Instance.InventoryManager.GetCount(global::InventoryListener.EliteCarLicenseName);
			if (count < 5)
			{
				Hub.Instance.InventoryManager.AddItem(global::InventoryListener.EliteCarLicenseName, 1);
			}
		}
		if (GUILayout.Button("Remove Elite Car License", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			int count2 = Hub.Instance.InventoryManager.GetCount(global::InventoryListener.EliteCarLicenseName);
			if (count2 > 0)
			{
				Hub.Instance.InventoryManager.UseItem(global::InventoryListener.EliteCarLicenseName, 1);
			}
		}
		if (GUILayout.Button("SetTrack", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			RaceWarsManager.Instance.SetNextRacewarsTrack();
		}
	}

	// Token: 0x060004ED RID: 1261 RVA: 0x0001E438 File Offset: 0x0001C638
	private void Draw_OnlineRaces()
	{
		if (GUILayout.Button("Force Show Streak End UI", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			if (OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() == 0)
			{
				OnlineRaceManager.Instance.AddOnlineRaceStreak(MapManager.Class.ONE);
			}
			OnlineRaceManager.Instance.OnlineExpiryTime = global::EB.Time.Now;
		}
		foreach (object obj in Enum.GetValues(typeof(MapManager.Class)))
		{
			MapManager.Class @class = (MapManager.Class)((int)obj);
			if (@class != MapManager.Class.ZERO && @class != MapManager.Class.SPECIAL && GUILayout.Button(string.Concat(new object[]
			{
				"Add tier ",
				@class.ToString(),
				" streak - Current streak: ",
				OnlineRaceManager.Instance.GetOnlineRaceStreak(@class)
			}), new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				OnlineRaceManager.Instance.AddOnlineRaceStreak(@class);
			}
		}
		if (GUILayout.Button("Reset Streaks", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			OnlineRaceManager.Instance.ResetStreaks();
		}
		GUILayout.Label("Best Streak - Current: " + StatManager.Instance.GetStat(StatManager.STAT_TYPE.ONLINE_RACE_BEST_STREAK), new GUILayoutOption[0]);
		this._personalBestStreak = this.IntField(this._personalBestStreak, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
		if (GUILayout.Button("Set Best Streak", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			StatManager.Instance.SetStat(StatManager.STAT_TYPE.ONLINE_RACE_BEST_STREAK, (float)this._personalBestStreak);
		}
		GUILayout.Label("Car Tier (0 indexed)", new GUILayoutOption[0]);
		this._carClass = this.IntField(this._carClass, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
		if (GUILayout.Button("Find online car for tier " + this._carClass, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
			OnlineRaceManager.Instance.FindCar((CarClass.CAR_CLASS)this._carClass, delegate(CarManager.CarRecord selectedRecord)
			{
				if (selectedRecord == null)
				{
					global::EB.Debug.Log("Nothing could be found matching qMileTime", new object[0]);
				}
				else
				{
					global::EB.Debug.Log(string.Concat(new object[]
					{
						"Car found for user: ",
						selectedRecord.userId,
						" --- Car: ",
						selectedRecord.recipe.Name,
						" ---Qmile: ",
						selectedRecord.recipe.quartermile
					}), new object[0]);
				}
				ScreenManager.Instance.HideBlockingOperationUI();
			});
		}
		if (GUILayout.Button("Reset Time", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			OnlineRaceManager.Instance.ResetAll();
		}
		GUILayout.Label("Away Time (s)", new GUILayoutOption[0]);
		this._awayTime = this.IntField(this._awayTime, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
		if (GUILayout.Button("Debug Print While Away Results", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			OnlineRaceManager.Instance.DebugPrintAwayRaceResults(this._awayTime);
		}
		GUILayout.Label("Expiry Time (s) - Expires in " + Localizer.FormatTime(Mathf.Clamp(OnlineRaceManager.Instance.OnlineExpiryTime - global::EB.Time.Now, 0, OnlineRaceManager.Instance.OnlineExpiryTime - global::EB.Time.Now), true), new GUILayoutOption[0]);
		this._expiryTime = this.IntField(this._expiryTime, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
		if (GUILayout.Button("Set Expiry Time", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			OnlineRaceManager.Instance.OnlineExpiryTime = global::EB.Time.Now + this._expiryTime;
		}
		string text = "Tunables:\n";
		string text2 = text;
		text = string.Concat(new object[]
		{
			text2,
			"OnlineRaceTotalTime: ",
			Tuning.Instance.OnlineRaceTotalTime,
			"\n"
		});
		text2 = text;
		text = string.Concat(new object[]
		{
			text2,
			"OnlineRaceTierStreakCap: ",
			Tuning.Instance.OnlineRaceTierStreakCap,
			"\n"
		});
		text2 = text;
		text = string.Concat(new object[]
		{
			text2,
			"OnlineRaceMinAwayTime: ",
			Tuning.Instance.OnlineRaceMinAwayTime,
			"\n"
		});
		text2 = text;
		text = string.Concat(new object[]
		{
			text2,
			"OnlineRaceMaxAwayTime: ",
			Tuning.Instance.OnlineRaceMaxAwayTime,
			"\n"
		});
		text2 = text;
		text = string.Concat(new object[]
		{
			text2,
			"OnlineRaceAvgAwayRaces: ",
			Tuning.Instance.OnlineRaceAvgAwayRaces,
			"\n"
		});
		text2 = text;
		text = string.Concat(new object[]
		{
			text2,
			"OnlineRaceQMileTotalMatch: ",
			Tuning.Instance.OnlineRaceQMileTotalMatch,
			"\n"
		});
		text2 = text;
		text = string.Concat(new object[]
		{
			text2,
			"OnlineRaceWinRespectReward: ",
			Tuning.Instance.OnlineRaceWinRespectReward,
			"\n"
		});
		text2 = text;
		text = string.Concat(new object[]
		{
			text2,
			"OnlineRaceWinCurrencyReward: ",
			Tuning.Instance.OnlineRaceWinCurrencyReward,
			"\n"
		});
		text2 = text;
		text = string.Concat(new object[]
		{
			text2,
			"OnlineRaceLoseRespectReward: ",
			Tuning.Instance.OnlineRaceLoseRespectReward,
			"\n"
		});
		text2 = text;
		text = string.Concat(new object[]
		{
			text2,
			"OnlineRaceLoseCurrencyReward: ",
			Tuning.Instance.OnlineRaceLoseCurrencyReward,
			"\n"
		});
		text2 = text;
		text = string.Concat(new object[]
		{
			text2,
			"OnlineRaceQMileRangeVariance: ",
			Tuning.Instance.OnlineRaceQMileRangeVariance,
			"\n"
		});
		text2 = text;
		text = string.Concat(new object[]
		{
			text2,
			"OnlineRaceMultiplierIncPerWin: ",
			Tuning.Instance.OnlineRaceMultiplierIncPerWin,
			"\n"
		});
		text2 = text;
		text = string.Concat(new object[]
		{
			text2,
			"OnlineRaceMultiplierMax: ",
			Tuning.Instance.OnlineRaceMultiplierMax,
			"\n"
		});
		text2 = text;
		text = string.Concat(new object[]
		{
			text2,
			"OnlineRaceStreakContinue: ",
			Tuning.Instance.GetOnlineRaceStreakContinueCost(OnlineRaceManager.Instance.GetOnlineRaceTotalStreak()),
			"\n"
		});
		GUILayout.Label(text, new GUILayoutOption[0]);
	}

	// Token: 0x060004EE RID: 1262 RVA: 0x0001EB0C File Offset: 0x0001CD0C
	private void Draw_UserGuide()
	{
		if (GUILayout.Button("Toggle Enable UserGuide: " + Tuning.Instance.UserGuideEnabled, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Tuning.Instance.UserGuideEnabled = !Tuning.Instance.UserGuideEnabled;
		}
		if (GUILayout.Button("Set UserGuideTotalLossOnRestart to 1 - Current Value: " + Tuning.Instance.UserGuideTotalLossOnRestart, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Tuning.Instance.UserGuideTotalLossOnRestart = 1;
		}
		if (GUILayout.Button("Set UserGuideTotalLossOnNext to 1 - Current Value: " + Tuning.Instance.UserGuideTotalLossOnNext, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Tuning.Instance.UserGuideTotalLossOnNext = 1;
		}
		if (GUILayout.Button("Set UserGuideTotalWonOnNext to 1 - Current Value: " + Tuning.Instance.UserGuideTotalWonOnNext, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Tuning.Instance.UserGuideTotalWonOnNext = 1;
		}
		string text = string.Empty;
		foreach (CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY in Tuning.Instance.UserGuideDragUpgradeParts)
		{
			text = text + " " + engine_UPGRADE_CATEGORY.ToString() + ",";
		}
		text = text.TrimEnd(new char[] { ',' });
		GUILayout.Label("UserGuideDragUpgradeParts: " + text, new GUILayoutOption[0]);
		text = string.Empty;
		foreach (CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY2 in Tuning.Instance.UserGuideDriftUpgradeParts)
		{
			text = text + " " + engine_UPGRADE_CATEGORY2.ToString() + ",";
		}
		text = text.TrimEnd(new char[] { ',' });
		GUILayout.Label("UserGuideDriftUpgradeParts: " + text, new GUILayoutOption[0]);
		text = string.Empty;
		foreach (CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY3 in Tuning.Instance.UserGuideOveralPartPriorityOrder)
		{
			text = text + " " + engine_UPGRADE_CATEGORY3.ToString() + ",";
		}
		text = text.TrimEnd(new char[] { ',' });
		GUILayout.Label("UserGuideOveralPartPriorityOrder: " + text, new GUILayoutOption[0]);
	}

	// Token: 0x060004EF RID: 1263 RVA: 0x0001ED88 File Offset: 0x0001CF88
	private void Draw_DailyRace()
	{
		GUILayout.Label("Consecutive Days: " + DailyRaceManager.Instance.ConsecutiveDays, new GUILayoutOption[0]);
		if (GUILayout.Button("Reset Completion of today's races", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DailyRaceManager.Instance.ResetRaces();
		}
		GUILayout.Label("Consecutive Days", new GUILayoutOption[0]);
		this._consecutiveDays = this.IntField(this._consecutiveDays, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
		if (GUILayout.Button("Set Consecutive Days", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DailyRaceManager.Instance.DebugSetConsecutiveDays(this._consecutiveDays);
		}
		if (GUILayout.Button("Check Day", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DailyRaceManager.Instance.CheckRaces();
			DailyRaceManager.Instance.CheckConsecutiveDaysProgress();
		}
	}

	// Token: 0x060004F0 RID: 1264 RVA: 0x0001EE88 File Offset: 0x0001D088
	private void Draw_DemoMenu()
	{
		if (GUILayout.Button("Reload with Tutorial Completed", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Profile.Instance.LastCompletedTutorialId = 17;
			if (CarManager.Instance.OwnedCars.Count == 0)
			{
				CarManager.CarRecord record2 = new CarManager.CarRecord();
				CarDB.Recipe newRecipe2 = CarDB.GetRecipe("car_attribute_honda_civic_euro2012");
				newRecipe2.quartermile = EngineUpgradeDB.GetEngineUpgradeMetaData("car_attribute_honda_civic_euro2012", CarEngineUpgrade.StockEngineUpgradeIndexString).quarterMile;
				record2.recipe = newRecipe2;
				CarManager.Instance.SaveCar(record2, SafeAction.Wrap<bool>(this, delegate(bool success)
				{
					Profile.Instance.SetActiveRecipe(newRecipe2.hash, record2.carId);
				}));
				Profile.Instance.CurrentRaceId = "e_drag_ladder_01";
			}
			DebugMenu.Show = false;
			this.ToggleBlockingUI(false);
			Setup.Instance.LoadMainScene();
		}
		if (GUILayout.Button("Unlock All with Tutorial Completed", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			List<CarDB.CarMetaData> cars = CarDB.GetCars();
			foreach (CarDB.CarMetaData carMetaData in cars)
			{
				UnlocksManager.Instance.Unlock(carMetaData.name);
			}
			UnlocksManager.UnlockAll();
			Profile.Instance.AddRaceWon("e_story_09");
			Profile.Instance.AddRaceWon("d_story_09");
			Profile.Instance.AddRaceWon("c_story_09");
			Profile.Instance.AddRaceWon("b_story_09");
			Profile.Instance.AddRaceWon("a_story_09");
			Profile.Instance.Save();
			Profile.Instance.LastCompletedTutorialId = 17;
			if (CarManager.Instance.OwnedCars.Count == 0)
			{
				CarManager.CarRecord record = new CarManager.CarRecord();
				CarDB.Recipe newRecipe = CarDB.GetRecipe("car_attribute_honda_civic_euro2012");
				newRecipe.quartermile = EngineUpgradeDB.GetEngineUpgradeMetaData("car_attribute_honda_civic_euro2012", CarEngineUpgrade.StockEngineUpgradeIndexString).quarterMile;
				record.recipe = newRecipe;
				CarManager.Instance.SaveCar(record, SafeAction.Wrap<bool>(this, delegate(bool success)
				{
					Profile.Instance.SetActiveRecipe(newRecipe.hash, record.carId);
				}));
				Profile.Instance.CurrentRaceId = "e_drag_ladder_01";
			}
			DebugMenu.Show = false;
			this.ToggleBlockingUI(false);
			Setup.Instance.LoadMainScene();
		}
		if (GUILayout.Button("Reload with New UDID and Tutorial Not Started", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DebugMenu.DeletePlayerPrefs();
			string[] files = Directory.GetFiles(Application.persistentDataPath, "CarThumb_*");
			foreach (string text in files)
			{
				global::EB.Debug.Log("Deleting " + text, new object[0]);
				File.Delete(text);
			}
			Device.NewUniqueIdentifier();
			Profile.Instance.LastCompletedTutorialId = 0;
			PlayerPrefs.Save();
			DebugMenu.Show = false;
			this.ToggleBlockingUI(false);
			Setup.Instance.LoadMainScene();
		}
		if (GUILayout.Button("Unlock all with Cash and Coins", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			List<CarDB.CarMetaData> cars2 = CarDB.GetCars();
			foreach (CarDB.CarMetaData carMetaData2 in cars2)
			{
				UnlocksManager.Instance.Unlock(carMetaData2.name);
			}
			UnlocksManager.UnlockAll();
			Profile.Instance.AddRaceWon("e_story_09");
			Profile.Instance.AddRaceWon("d_story_09");
			Profile.Instance.AddRaceWon("c_story_09");
			Profile.Instance.AddRaceWon("b_story_09");
			Profile.Instance.AddRaceWon("a_story_09");
			Hub.Instance.WalletManager.Credit(50000, "debug");
			Profile.Instance.AddSoftCurrency(1000000);
			Profile.Instance.Save();
			DebugMenu.Show = false;
			this.ToggleBlockingUI(false);
		}
		foreach (object obj in Enum.GetValues(typeof(RaceDB.RACE_TYPE)))
		{
			RaceDB.RACE_TYPE race_TYPE = (RaceDB.RACE_TYPE)((int)obj);
			if (race_TYPE != RaceDB.RACE_TYPE.WAREHOUSE && race_TYPE != RaceDB.RACE_TYPE.LAP && race_TYPE != RaceDB.RACE_TYPE.SPEED_TRAP)
			{
				if (GUILayout.Button("Jump To " + race_TYPE.ToString() + " Race", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
				{
					DebugSettings.DemoRaceType = (int)race_TYPE;
					DebugMenu.Show = false;
					this.ToggleBlockingUI(false);
					Setup.Instance.introDone = true;
					Setup.Instance.LoadMainScene();
				}
			}
		}
	}

	// Token: 0x060004F1 RID: 1265 RVA: 0x0001F3C8 File Offset: 0x0001D5C8
	private void Draw_TrialPay()
	{
		if (GUILayout.Button("Toggle Enable TrialPay", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Tuning.Instance.EnableTrialPay = !Tuning.Instance.EnableTrialPay;
		}
		this._trialPayTime = this.IntField(this._trialPayTime, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
		if (GUILayout.Button("Set TrialPay Show Time (how long after account first signed in, in seconds)", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Tuning.Instance.TrialPayTime = this._trialPayTime;
		}
	}

	// Token: 0x060004F2 RID: 1266 RVA: 0x0001F468 File Offset: 0x0001D668
	private void Draw_PremiumAccount()
	{
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label("Premium Accounts Enabled:", new GUILayoutOption[0]);
		GUI.color = ((!Tuning.Instance.PremiumAccountOn) ? Color.red : Color.green);
		GUILayout.Label(Tuning.Instance.PremiumAccountOn.ToString(), new GUILayoutOption[0]);
		GUI.color = Color.white;
		if (GUILayout.Button("Toggle", new GUILayoutOption[0]))
		{
			Tuning.Instance.PremiumAccountOn = !Tuning.Instance.PremiumAccountOn;
		}
		GUILayout.EndHorizontal();
		GUILayout.Label("AccountStatus: " + PremiumAccountManager.Instance.GetAccountStatus().ToString(), new GUILayoutOption[0]);
		int timeRemaining = PremiumAccountManager.Instance.GetTimeRemaining();
		if (timeRemaining > 0)
		{
			GUILayout.Label("Time Remaining: " + Localizer.FormatTime(timeRemaining, true), new GUILayoutOption[0]);
		}
		GUILayout.Label("Number of times purchased: " + PremiumAccountManager.Instance.GetPurchaseCount(), new GUILayoutOption[0]);
		if (GUILayout.Button("Open PremiumAccountUI", new GUILayoutOption[0]))
		{
			ScreenManager.Instance.OpenPopup("PremiumAccountUI", true);
		}
		if (GUILayout.Button("Buy Membership", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			PremiumAccountManager.Instance.BuyMembership(null);
		}
		if (GUILayout.Button("Reset Membership", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			PremiumAccountManager.Instance.ResetMembership();
		}
		if (GUILayout.Button("Set Offer Time", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Hub.Instance.InventoryManager.UseItem("premium_account", timeRemaining);
		}
		GUILayout.Space(35f);
		if (GUILayout.Button("Force 25% off sale on All Cars", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			foreach (CarDB.CarMetaData carMetaData in CarDB.GetCars())
			{
				carMetaData.hardCostSale = Mathf.RoundToInt((float)carMetaData.hardCost * 0.75f);
				carMetaData.softCostSale = Mathf.RoundToInt((float)carMetaData.softCost * 0.75f);
			}
		}
		if (GUILayout.Button("Force No Sale on All Cars", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			foreach (CarDB.CarMetaData carMetaData2 in CarDB.GetCars())
			{
				carMetaData2.softCostSale = 0;
				carMetaData2.hardCostSale = 0;
			}
		}
		GUILayout.Space(35f);
		if (GUILayout.Button("Force Member Discount of 10%", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Tuning.Instance.PremiumAccountDiscount = 0.1f;
		}
		if (GUILayout.Button("Force No Member Discount", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			Tuning.Instance.PremiumAccountDiscount = 0f;
		}
	}

	// Token: 0x060004F3 RID: 1267 RVA: 0x0001F7DC File Offset: 0x0001D9DC
	private void Draw_TestTrack()
	{
		if (GUILayout.Button("Reset all owned cars", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			List<CarManager.CarRecord> ownedCars = CarManager.Instance.OwnedCars;
			foreach (CarManager.CarRecord carRecord in ownedCars)
			{
				TournamentCarUseTracker.Instance.SetCarProgress(carRecord.carId, 0);
			}
		}
		if (GUILayout.Button("Set all owned cars to last race", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			List<CarManager.CarRecord> ownedCars2 = CarManager.Instance.OwnedCars;
			foreach (CarManager.CarRecord carRecord2 in ownedCars2)
			{
				TournamentCarUseTracker.Instance.SetCarProgress(carRecord2.carId, 5);
			}
		}
	}

	// Token: 0x060004F4 RID: 1268 RVA: 0x0001F904 File Offset: 0x0001DB04
	private void RunPinkSlipRace()
	{
		CarManager.CarRecord car = CarManager.Instance.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
		string text;
		switch (car.recipe.CarClass)
		{
		case CarClass.CAR_CLASS.TWO:
			text = "d_boss_pink_slip_01";
			goto IL_0094;
		case CarClass.CAR_CLASS.THREE:
			text = "c_boss_pink_slip_01";
			goto IL_0094;
		case CarClass.CAR_CLASS.FOUR:
			text = "b_boss_pink_slip_01";
			goto IL_0094;
		case CarClass.CAR_CLASS.FIVE:
			text = "a_boss_pink_slip_01";
			goto IL_0094;
		case CarClass.CAR_CLASS.SIX:
			text = "a_boss_pink_slip_02";
			goto IL_0094;
		}
		text = "e_boss_pink_slip_01";
		IL_0094:
		Profile.Instance.CurrentRaceId = text;
		Profile.Instance.CurrentMapId = MapManager.GetMapId(MapManager.GetClass(text), RaceDB.GetRaceMode(text), RaceDB.RACE_TYPE.DRAG);
		ScreenManager.Instance.ClearPersistentScreens();
		ScreenManager.Instance.CloseAllScreens();
		global::EB.Sequence.Runtime.Event.Activate(null, "OnRaceTrackLoading", typeof(SequenceEvent_GameEvent));
		Profile.Instance.Save();
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(text);
		raceDB.OverrideAICarType(RaceDB.CAR_TYPE.PINK_SLIP_MATCHED);
	}

	// Token: 0x060004F5 RID: 1269 RVA: 0x0001FA10 File Offset: 0x0001DC10
	private void Window(int id)
	{
		GUIStyle guistyle = new GUIStyle(GUI.skin.verticalScrollbar);
		if (!Application.isEditor)
		{
			guistyle.padding = new RectOffset((int)this._buttonSize / 3, 0, 0, 0);
			guistyle.fixedWidth = this._buttonSize;
			guistyle.stretchWidth = true;
		}
		this.scrollPos = GUILayout.BeginScrollView(this.scrollPos, GUI.skin.horizontalScrollbar, guistyle, null);
		if (GUILayout.Button("Close", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DebugMenu.Show = false;
			this.ToggleBlockingUI(false);
		}
		if (this.mCurrentMode != DebugMenu.DebugMenuMode.Main && GUILayout.Button("Back", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			this.SetDebugMode(DebugMenu.DebugMenuMode.Main);
		}
		GUILayout.Space(10f);
		try
		{
			BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod;
			base.GetType().InvokeMember("Draw_" + this.mCurrentMode, bindingFlags, null, this, null);
		}
		catch (global::System.Exception ex)
		{
		}
		GUILayout.Space(10f);
		GUILayout.EndScrollView();
	}

	// Token: 0x060004F6 RID: 1270 RVA: 0x0001FB50 File Offset: 0x0001DD50
	private void DemoWindow(int id)
	{
		this.scrollPos = GUILayout.BeginScrollView(this.scrollPos, new GUILayoutOption[0]);
		if (GUILayout.Button("Close", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			DebugMenu.Show = false;
			this.ToggleBlockingUI(false);
		}
		this.SetDebugMode(DebugMenu.DebugMenuMode.DemoMenu);
		GUILayout.Space(10f);
		try
		{
			BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod;
			base.GetType().InvokeMember("Draw_" + this.mCurrentMode, bindingFlags, null, this, null);
		}
		catch
		{
		}
		GUILayout.Space(10f);
		GUILayout.EndScrollView();
	}

	// Token: 0x060004F7 RID: 1271 RVA: 0x0001FC18 File Offset: 0x0001DE18
	private IEnumerator TakeCarThumbnail(string fileName)
	{
		yield return new WaitForFixedUpdate();
		this.DoTakeCarThumbnailScreenShot(fileName);
		yield break;
	}

	// Token: 0x060004F8 RID: 1272 RVA: 0x0001FC44 File Offset: 0x0001DE44
	private void DoTakeCarThumbnailScreenShot(string fileName)
	{
		Camera camera = GameObject.Find("UICarScreenShotCam").camera;
		int resultsWidth = Tuning.Instance.ResultsWidth;
		int resultsHeight = Tuning.Instance.ResultsHeight;
		int num = resultsWidth * 2;
		int num2 = resultsHeight * 2;
		RenderTexture temporary = RenderTexture.GetTemporary(num, num2, 32, RenderTextureFormat.ARGB32);
		camera.targetTexture = temporary;
		camera.Render();
		camera.targetTexture = null;
		Texture2D texture2D = global::EB.TextureUtils.FromRenderTexture(temporary, false, true);
		texture2D.filterMode = FilterMode.Bilinear;
		texture2D.wrapMode = TextureWrapMode.Clamp;
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture temporary2 = RenderTexture.GetTemporary(resultsWidth, resultsHeight, 0, RenderTextureFormat.ARGB32);
		Graphics.Blit(texture2D, temporary2);
		byte[] array = global::EB.TextureUtils.ToJPG(temporary2, 100f);
		RenderTexture.ReleaseTemporary(temporary2);
		this.SaveCarThumbnail(fileName, array);
	}

	// Token: 0x060004F9 RID: 1273 RVA: 0x0001FCF8 File Offset: 0x0001DEF8
	private bool SaveCarThumbnail(string fileName, byte[] bytes)
	{
		if (!NGUITools.fileAccess)
		{
			return false;
		}
		string text = Application.dataPath + "/Bundles/UITextures/Thumbnails/" + fileName;
		if (bytes == null)
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			return true;
		}
		FileStream fileStream = null;
		try
		{
			fileStream = File.Create(text);
		}
		catch (global::System.Exception ex)
		{
			NGUIDebug.Log(ex.Message);
			return false;
		}
		fileStream.Write(bytes, 0, bytes.Length);
		fileStream.Close();
		return true;
	}

	// Token: 0x0400043B RID: 1083
	private const float hiResButtonSize = 70f;

	// Token: 0x0400043C RID: 1084
	private const float loResButtonSize = 35f;

	// Token: 0x0400043D RID: 1085
	private const float editorOffset = 75f;

	// Token: 0x0400043E RID: 1086
	private const float deviceRetinaOffset = 40f;

	// Token: 0x0400043F RID: 1087
	private const float deviceOffset = 20f;

	// Token: 0x04000440 RID: 1088
	private Vector2 scrollPos = default(Vector2);

	// Token: 0x04000441 RID: 1089
	private bool _waiting;

	// Token: 0x04000442 RID: 1090
	private bool _slow;

	// Token: 0x04000443 RID: 1091
	private float _buttonSize;

	// Token: 0x04000444 RID: 1092
	private float _yOffset;

	// Token: 0x04000445 RID: 1093
	private int _money = 5000;

	// Token: 0x04000446 RID: 1094
	private int _xp = 500;

	// Token: 0x04000447 RID: 1095
	private int _consecutiveDays;

	// Token: 0x04000448 RID: 1096
	private int _gachaValue = 10;

	// Token: 0x04000449 RID: 1097
	private int _trialPayTime = 60;

	// Token: 0x0400044A RID: 1098
	private int _carClass;

	// Token: 0x0400044B RID: 1099
	private int _awayTime = 36000;

	// Token: 0x0400044C RID: 1100
	private int _expiryTime;

	// Token: 0x0400044D RID: 1101
	private int _personalBestStreak = 1;

	// Token: 0x0400044E RID: 1102
	private int _dailyGoalRequirement = 1;

	// Token: 0x0400044F RID: 1103
	private int _dailyGoalSelection;

	// Token: 0x04000450 RID: 1104
	private int _dailyGoalRewardSelection;

	// Token: 0x04000451 RID: 1105
	private int _dailyGoalRewardQty = 1;

	// Token: 0x04000452 RID: 1106
	private int _dailyGoalManufacturerSelection = 8;

	// Token: 0x04000453 RID: 1107
	public static bool debugUnlock;

	// Token: 0x04000454 RID: 1108
	private int _targetFps = 30;

	// Token: 0x04000455 RID: 1109
	private DebugMenu.DebugMenuMode mCurrentMode = DebugMenu.DebugMenuMode.Main;

	// Token: 0x0200009C RID: 156
	private enum DebugMenuMode
	{
		// Token: 0x04000469 RID: 1129
		DailyRewards,
		// Token: 0x0400046A RID: 1130
		Main,
		// Token: 0x0400046B RID: 1131
		Levels,
		// Token: 0x0400046C RID: 1132
		RaceWars,
		// Token: 0x0400046D RID: 1133
		Hud,
		// Token: 0x0400046E RID: 1134
		EngineUpgrade,
		// Token: 0x0400046F RID: 1135
		AICar,
		// Token: 0x04000470 RID: 1136
		Currency,
		// Token: 0x04000471 RID: 1137
		Profile,
		// Token: 0x04000472 RID: 1138
		Gacha,
		// Token: 0x04000473 RID: 1139
		Unlocks,
		// Token: 0x04000474 RID: 1140
		DailyGoals,
		// Token: 0x04000475 RID: 1141
		Race,
		// Token: 0x04000476 RID: 1142
		ChooseRace,
		// Token: 0x04000477 RID: 1143
		CompleteRace,
		// Token: 0x04000478 RID: 1144
		Tutorials,
		// Token: 0x04000479 RID: 1145
		DemoMenu,
		// Token: 0x0400047A RID: 1146
		DailyRace,
		// Token: 0x0400047B RID: 1147
		Rendering,
		// Token: 0x0400047C RID: 1148
		Tournaments,
		// Token: 0x0400047D RID: 1149
		OnlineRaces,
		// Token: 0x0400047E RID: 1150
		UserGuide,
		// Token: 0x0400047F RID: 1151
		GameCenterChallenges,
		// Token: 0x04000480 RID: 1152
		TrialPay,
		// Token: 0x04000481 RID: 1153
		Gamepad,
		// Token: 0x04000482 RID: 1154
		PremiumAccount,
		// Token: 0x04000483 RID: 1155
		TestTrack
	}
}
