using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using EB;
using EB.Net;
using EB.Sequence;
using EB.Sparx;
using GooglePlayGames;
using UnityEngine;

// Token: 0x02000229 RID: 553
public class Setup : MonoBehaviour
{
	// Token: 0x1700025F RID: 607
	// (get) Token: 0x06000E62 RID: 3682 RVA: 0x00055A30 File Offset: 0x00053C30
	// (set) Token: 0x06000E63 RID: 3683 RVA: 0x00055A38 File Offset: 0x00053C38
	public static Setup Instance { get; set; }

	// Token: 0x17000260 RID: 608
	// (get) Token: 0x06000E64 RID: 3684 RVA: 0x00055A40 File Offset: 0x00053C40
	public global::InventoryListener InventoryListener
	{
		get
		{
			return this._inventoryListener;
		}
	}

	// Token: 0x17000261 RID: 609
	// (get) Token: 0x06000E65 RID: 3685 RVA: 0x00055A48 File Offset: 0x00053C48
	// (set) Token: 0x06000E66 RID: 3686 RVA: 0x00055A50 File Offset: 0x00053C50
	public global::WalletListener WalletListener { get; private set; }

	// Token: 0x17000262 RID: 610
	// (get) Token: 0x06000E67 RID: 3687 RVA: 0x00055A5C File Offset: 0x00053C5C
	public bool RestartRace
	{
		get
		{
			return this._restartRace;
		}
	}

	// Token: 0x17000263 RID: 611
	// (get) Token: 0x06000E68 RID: 3688 RVA: 0x00055A64 File Offset: 0x00053C64
	// (set) Token: 0x06000E69 RID: 3689 RVA: 0x00055A6C File Offset: 0x00053C6C
	public IntroVideoUI.INTRO_VIDEO_STATUS IntroVideoStatus
	{
		get
		{
			return this._introVideoStatus;
		}
		set
		{
			this._introVideoStatus = value;
		}
	}

	// Token: 0x17000264 RID: 612
	// (get) Token: 0x06000E6A RID: 3690 RVA: 0x00055A78 File Offset: 0x00053C78
	// (set) Token: 0x06000E6B RID: 3691 RVA: 0x00055A80 File Offset: 0x00053C80
	public bool FirstLoadingScreenDisplayed
	{
		get
		{
			return this._firstLoadingScreenDisplayed;
		}
		set
		{
			this._firstLoadingScreenDisplayed = value;
		}
	}

	// Token: 0x17000265 RID: 613
	// (get) Token: 0x06000E6C RID: 3692 RVA: 0x00055A8C File Offset: 0x00053C8C
	// (set) Token: 0x06000E6D RID: 3693 RVA: 0x00055A94 File Offset: 0x00053C94
	public bool LoadMainSceneOnLogin { get; set; }

	// Token: 0x06000E6E RID: 3694 RVA: 0x00055AA0 File Offset: 0x00053CA0
	private void Awake()
	{
		Setup.Instance = this;
		base.gameObject.AddComponent<EBGamepad>();
		global::EB.Debug.Log("**********************************", new object[0]);
		global::EB.Debug.Log("Model " + SystemInfo.deviceModel, new object[0]);
		global::EB.Debug.Log("CPU " + SystemInfo.processorType, new object[0]);
		global::EB.Debug.Log("GPU " + SystemInfo.graphicsDeviceName, new object[0]);
		global::EB.Debug.Log("**********************************", new object[0]);
		this.didShowCrash = false;
		string text = global::EB.Version.GetCountryCode().ToLower();
		Options.defaultUnit = ((!text.Equals("us") && !text.Equals("uk")) ? 0 : 1);
		this._nextScreenStack = new List<string>();
		this._nextScreenStack.Add("HomeUI");
		this._nextScreenStack.Add("GarageUI");
		this._loading = false;
		this.LoadMainSceneOnLogin = true;
	}

	// Token: 0x06000E6F RID: 3695 RVA: 0x00055BA4 File Offset: 0x00053DA4
	private void LoadTracking()
	{
		string text = "Tracking_android";
		GameObject gameObject = Assets.Load<GameObject>(text);
		if (gameObject)
		{
			global::UnityEngine.Object.DontDestroyOnLoad(global::UnityEngine.Object.Instantiate(gameObject));
		}
	}

	// Token: 0x06000E70 RID: 3696 RVA: 0x00055BDC File Offset: 0x00053DDC
	public void OnLoggedIn()
	{
		Profile.Instance.Language = Setup.Locale;
		if (this._inventoryListener != null)
		{
			this._inventoryListener.CheckInventory();
		}
		if (this.fastGachaManager != null)
		{
			this.fastGachaManager.Initialize();
		}
		RaceWarsManager.Instance.Initialize();
		CarTokenManager.Instance.Initialize();
		global::ObjectivesManager.Instance.Initialize();
		global::MOTDManager.Initialize();
		RaceReportingManager.Instance.AddReportingClient(FlashSaleManager.Instance);
		RaceReportingManager.Instance.AddReportingClient(TournamentManager.Instance);
		RaceReportingManager.Instance.AddReportingClient(Profile.Instance);
		Hub.Instance.RedeemerManager.AddRedeemerTranslator(new GachaRedeemerTranslator());
		Hub.Instance.RedeemerManager.AddRedeemerTranslator(new InventoryRedeemerTranslator());
		Hub.Instance.RedeemerManager.AddRedeemerTranslator(new CurrencyRedeemerTranslator());
		Hub.Instance.RedeemerManager.AddRedeemerTranslator(new CarRedeemerTranslator());
		if (this.LoadMainSceneOnLogin)
		{
			this.LoadMainScene();
		}
		RenderQualitySettings.Instance.ReloadEnvironmentSettings();
	}

	// Token: 0x06000E71 RID: 3697 RVA: 0x00055CEC File Offset: 0x00053EEC
	public void LoadTuningData()
	{
		Tuning instance = Tuning.Instance;
		instance.LoadTuningData();
		CarDB.LoadTuningData();
		RaceDB.LoadTuningData();
		Profile.Instance.UpdateTuningData();
		CarManager.Instance.UpdateTuningData();
		OtherLevelsPlugin.Instance.InitSettings("126", Tuning.Instance.OtherLevelsChannel, Tuning.Instance.OtherLevelsAuth);
		if (Tuning.Instance.OtherLevelsEnabled)
		{
			OtherLevelsPlugin.enabledInTuning = true;
		}
	}

	// Token: 0x06000E72 RID: 3698 RVA: 0x00055D5C File Offset: 0x00053F5C
	public static void LoadCertificates()
	{
		foreach (TextAsset textAsset in Assets.LoadAll("Crypto/Certs", typeof(TextAsset)))
		{
			string[] array2 = textAsset.text.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
			List<byte> list = new List<byte>();
			foreach (string text in array2)
			{
				if (!text.StartsWith("-----"))
				{
					foreach (byte b in Encoding.FromBase64String(text.Trim()))
					{
						list.Add(b);
					}
				}
			}
			TcpClientBouncy.AddCertificate(list.ToArray());
			Assets.Unload(textAsset);
		}
	}

	// Token: 0x06000E73 RID: 3699 RVA: 0x00055E40 File Offset: 0x00054040
	private void ShowGameCenterError(string error)
	{
		ScreenManager.Instance.ShowError(error, delegate(PopupScript.CALLBACK_BUTTON obj)
		{
			Application.Quit();
		});
	}

	// Token: 0x06000E74 RID: 3700 RVA: 0x00055E78 File Offset: 0x00054078
	private void SetupSparx()
	{
		Setup.LoadCertificates();
		Config config = new Config();
		config.ApiEndpoint = Setup.ApiEndPoint;
		config.ApiKey = new Key("/N(6%;$@J#9+p}w/sopYzV*cD+3R_jk0f/]^0`KKw`^q;Dwe-EvUOOIV%?A3xuQm");
		config.Locale = ((Setup.Locale != Language.Unknown) ? Setup.Locale : global::EB.Version.GetDefaultLanguageFromLanguageCode());
		config.LoadLocalizer = false;
		this.loginListener = base.gameObject.AddComponent<global::LoginListener>();
		config.SaveLoadConfig.SaveDelay = 1f;
		config.LoginConfig.Listener = this.loginListener;
		this.WalletListener = base.gameObject.AddComponent<global::WalletListener>();
		config.WalletConfig.Listener = this.WalletListener;
		config.LoginConfig.LoginManagerType = typeof(LoginManagerKabam);
		config.LoginConfig.RequireName = false;
		config.GameManagerConfig.Enabled = false;
		this._inventoryListener = base.gameObject.AddComponent<global::InventoryListener>();
		config.InventoryConfig.Listener = this._inventoryListener;
		config.GameCenterConfig.LeaderboardPrefix = "FF_LEADERBOARD_";
		config.GameCenterConfig.AchievementPrefix = "ACH_";
		config.FacebookConfig.Scope = new string[] { "email, publish_stream" };
		config.GameComponents.Add(typeof(CarManager));
		config.GameComponents.Add(typeof(RaceReportingManager));
		config.GameComponents.Add(typeof(FlashSaleManager));
		config.WalletConfig.IAPPublicKey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAtNxlanMbtucmtn1tkDPDbiZjMv8T0hzaoKMQ31mUFUi4FVKybl3ha6n/kycyi7dUQkZPaRzZ9PT65YB9PiscLU28pqCtY0HO95EUXWlNEkZNWH54L/38k3G8kr/C7A7VaALhzEgUn3YsjhEXBB3z2gtOauQKXs6+A7n52r1+xegkIFpfkvTN4lk4Yk1ISask9pycnTf8T62EjTyUUuYvr6pcQWH+sjJzfXCAAgOd/mOsavvm3pOVmxmaXWvQ11kG8G6YVnRZLv1KPtbmGBVEjZCB4Nm4B7atdfwfI0eljprxCiwL1bhTon5qgCVmwtnOM7Y56Xb9ogahHQxEYocRowIDAQAB";
		config.WalletConfig.ReceiptPersistance = Profile.Instance;
		config.AppiraterConfig.AppId = "619375712";
		config.AppiraterConfig.UsesUntilPrompt = 10;
		config.AppiraterConfig.DaysUntilPrompt = 3.0;
		config.AppiraterConfig.SignificantEventsUntilPrompt = -1;
		config.AppiraterConfig.TimeBeforeReminding = 3.0;
		config.AppiraterConfig.Listener = new global::AppiraterListener();
		config.AppiraterConfig.CanPromptOnUse = true;
		config.AppiraterConfig.CanPromptOnLaunched = false;
		config.AppiraterConfig.CanPromptOnEvent = false;
		config.AppiraterConfig.Title = "ID_UI_APPIRATER_TITLE";
		config.AppiraterConfig.Message = "ID_UI_APPIRATER_MESSAGE";
		config.AppiraterConfig.RateButton = "ID_UI_APPIRATER_RATE";
		config.AppiraterConfig.CancelButton = "ID_UI_APPIRATER_CANCEL";
		config.AppiraterConfig.RemindButton = "ID_UI_APPIRATER_REMIND";
		config.GameComponents.Add(typeof(TournamentManager));
		config.GameComponents.Add(typeof(MessengerManager));
		config.GachaConfig.Groups = FastGachaManager.Groups;
		config.AppPauseListener = ScreenManager.Instance;
		Hub.Create(config);
		this.fastGachaManager = base.gameObject.AddComponent<FastGachaManager>();
		if (Setup.NoStats)
		{
			global::EB.Debug.Log("excluding stats", new object[0]);
			Hub.Instance.ApiEndPoint.AddData("nostats", "1");
		}
	}

	// Token: 0x06000E75 RID: 3701 RVA: 0x00056174 File Offset: 0x00054374
	private IEnumerator Start()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		base.gameObject.AddComponent<OtherLevelsPlugin>();
		base.gameObject.AddComponent<CurrencyManager>();
		base.gameObject.AddComponent<Profile>();
		base.gameObject.AddComponent<OpenXManager>();
		Language lang = global::EB.Version.GetDefaultLanguageFromLanguageCode();
		AndroidJavaClass unityPlayerClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		if (unityPlayerClass != null)
		{
			AndroidJavaObject currentActivity = unityPlayerClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (currentActivity != null && !currentActivity.Call<bool>("IsDalvik", new object[0]))
			{
				Localizer.Clear();
				Localizer.LoadAllFromResources(lang, true);
				this.ShowGameCenterError("ID_UI_ERROR_DALVIK");
				yield break;
			}
		}
		this.SetupSparx();
		PlayGamesPlatform.Activate();
		bool required = false;
		required = global::EB.Version.GetChangeList() > 0;
		Localizer.Clear();
		Localizer.LoadAllFromResources(lang, true);
		yield return new WaitForFixedUpdate();
		int prev = Screen.sleepTimeout;
		Screen.sleepTimeout = -1;
		GameObject loading = ScreenManager.Instance.OpenPopup("DownloadingUI", false);
		for (;;)
		{
			ObbManager contentManager = new ObbManager(500000000m);
			contentManager.ProgessCallback = delegate(string s)
			{
				UIUtils.SetLabelContents(loading, "Label", s);
			};
			yield return contentManager.Check();
			if (contentManager.IsMounted || !required)
			{
				break;
			}
			string error = "ID_SPARX_CONTENT_FAILED";
			if (!string.IsNullOrEmpty(contentManager.Error))
			{
				error = contentManager.Error;
			}
			bool retry = false;
			ScreenManager.Instance.ShowConfirmation("ID_UI_ERROR_TITLE", error, true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				retry = true;
			});
			while (!retry)
			{
				yield return 1;
			}
		}
		UIUtils.SetLabelContents(loading, "Label", "ID_UI_LOADING");
		global::EB.Debug.LogWarning("Load Times *** 1: " + global::UnityEngine.Time.timeSinceLevelLoad, new object[0]);
		bool success = false;
		yield return Assets.LoadPacks(true, delegate(bool s)
		{
			success = s;
		});
		if (!success)
		{
			UIUtils.SetLabelContents(loading, "Label", "ID_SPARX_CONTENT_FAILED_EXTRACT");
			while (!success)
			{
				yield return 1;
			}
		}
		global::EB.Debug.LogWarning("Load Times *** 2: " + global::UnityEngine.Time.timeSinceLevelLoad, new object[0]);
		this.LoadTracking();
		Utils.Initialize(new Assembly[]
		{
			typeof(global::EB.Sequence.Component).Assembly,
			typeof(Sequence).Assembly
		});
		object obj = "Scenes {0}";
		object[] array = new object[2];
		array[0] = this._levels;
		global::EB.Debug.Log(obj, array);
		this._isReady = true;
		CarDB.Initialize();
		EngineUpgradeDB.Initialize();
		TrackDB.Initialize();
		RaceDB.Initialize(this._raceDB);
		yield return Assets.LoadAsync("Tuning", typeof(GameObject), delegate(global::UnityEngine.Object asset)
		{
			global::UnityEngine.Object @object = global::UnityEngine.Object.Instantiate(asset);
			global::UnityEngine.Object.DontDestroyOnLoad(@object);
		});
		base.gameObject.AddComponent<StatManager>();
		base.gameObject.AddComponent<UnlocksManager>();
		base.gameObject.AddComponent<CarStatsDisplayHelper>();
		base.gameObject.AddComponent<SequenceVariableManager>();
		base.gameObject.AddComponent<PhotoManager>();
		base.gameObject.AddComponent<TexturePoolManager>();
		base.gameObject.AddComponent<MoviePlayer>().enabled = false;
		base.gameObject.AddComponent<TutorialManager>();
		base.gameObject.AddComponent<RaceManager>();
		base.gameObject.AddComponent<DailyRaceManager>();
		base.gameObject.AddComponent<AchievementManager>();
		base.gameObject.AddComponent<LocalNotificationManager>();
		base.gameObject.AddComponent<UserGuideManager>();
		base.gameObject.AddComponent<OnlineRaceManager>();
		base.gameObject.AddComponent<GameCenterChallengeManager>();
		base.gameObject.AddComponent<TournamentCarUseTracker>();
		base.gameObject.AddComponent<PremiumAccountManager>();
		base.gameObject.AddComponent<RaceWarsManager>();
		base.gameObject.AddComponent<TournamentCarUseTracker>();
		base.gameObject.AddComponent<CarTokenManager>();
		base.gameObject.AddComponent<global::ObjectivesManager>();
		base.gameObject.AddComponent<UndergroundSeriesManager>();
		base.gameObject.AddComponent<DailyRewardManager>();
		base.gameObject.AddComponent<SaleManager>();
		base.gameObject.AddComponent<PopupSequenceManager>();
		new GameObject("WebViewCallbacks", new Type[] { typeof(WebViewCallbacks) });
		RenderQualitySettings rqs = RenderQualitySettings.Instance;
		while (!rqs.IsInitialized())
		{
			yield return null;
		}
		TextureCompositeManager.Create();
		SnowManager.Instance.Init();
		List<string> startingUnlocks = CarDB.GetStartingCars();
		TextAsset textAsset = Assets.Load<TextAsset>("DefaultUnlocks");
		if (textAsset != null)
		{
			string unlocksText = textAsset.text;
			object jsonObj = JSON.Parse(unlocksText);
			ArrayList unlocks = Dot.Array("default_unlocks", jsonObj, null);
			foreach (object unlock in unlocks)
			{
				startingUnlocks.Add(unlock.ToString());
			}
		}
		foreach (string item in startingUnlocks)
		{
			UnlocksManager.Instance.UnlockDefault(item);
		}
		if (Setup.ForceSelectLanguage)
		{
			lang = ((Setup.Locale == Language.Unknown) ? global::EB.Version.GetDefaultLanguageFromLanguageCode() : Setup.Locale);
			Localizer.Clear();
		}
		Setup.Locale = lang;
		Localizer.LoadAllFromResources(lang, true);
		NameDB.Initialize();
		LoadingTipDB.Initialize();
		ScreenManager.Instance.ClosePopup("DownloadingUI");
		global::EB.Debug.LogWarning("Load Times *** 3: " + global::UnityEngine.Time.timeSinceLevelLoad, new object[0]);
		this.Login(false);
		if (EBGamepad.TheGamepadType() == EBGamepad.GAMEPAD_TYPE.NONE)
		{
			Screen.sleepTimeout = prev;
		}
		yield break;
	}

	// Token: 0x06000E76 RID: 3702 RVA: 0x00056190 File Offset: 0x00054390
	private void OnFacebookAuthorize(string err)
	{
		if (!string.IsNullOrEmpty(err))
		{
			global::EB.Debug.LogWarning("OnFacebookAuthorize: " + err, new object[0]);
			return;
		}
		Hub.Instance.FacebookManager.State = SubSystemState.Connecting;
		Hub.Instance.FacebookManager.Connect();
	}

	// Token: 0x06000E77 RID: 3703 RVA: 0x000561E0 File Offset: 0x000543E0
	public void LoadMainScene()
	{
		if (!this._loading)
		{
			base.StartCoroutine("LoadAsync");
		}
	}

	// Token: 0x06000E78 RID: 3704 RVA: 0x000561FC File Offset: 0x000543FC
	private IEnumerator LoadAsync()
	{
		this._loading = true;
		global::UnityEngine.Time.timeScale = 1f;
		this.DestroyAllSequences();
		if (this.introDone || TutorialManager.Instance.IsTutorialInGarage())
		{
			ScreenManager.Instance.DisplayLoadingScreen(true, "LoadingMainScene");
		}
		ScreenManager.Instance.CloseAllScreens();
		yield return new WaitForEndOfFrame();
		Assets.FlushAllAndUnload();
		yield return new WaitForEndOfFrame();
		yield return Assets.ForceLoadLevel(this.bootToThisScene);
		yield return new WaitForEndOfFrame();
		this.InstantiateMasterSequence();
		AudioControl.IsSlowDevice = RenderQualitySettings.IsSlowDevice();
		yield break;
	}

	// Token: 0x06000E79 RID: 3705 RVA: 0x00056218 File Offset: 0x00054418
	public void CarLoadComplete()
	{
		ScreenManager.Instance.DisplayLoadingScreen(false, "LoadingMainScene");
		this._loading = false;
	}

	// Token: 0x06000E7A RID: 3706 RVA: 0x00056234 File Offset: 0x00054434
	public void DestroyAllSequences()
	{
		GameObject gameObject = GameObject.Find("Sequences");
		if (gameObject != null)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
	}

	// Token: 0x06000E7B RID: 3707 RVA: 0x00056260 File Offset: 0x00054460
	private void InstantiateMasterSequence()
	{
		GameObject gameObject = new GameObject("Sequences");
		global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
		GameObject gameObject2 = (GameObject)global::UnityEngine.Object.Instantiate(Assets.Load("Prefab_Sequences/sequence_master"));
		gameObject2.transform.parent = gameObject.transform;
	}

	// Token: 0x06000E7C RID: 3708 RVA: 0x000562A4 File Offset: 0x000544A4
	public void ReturnToFrontendScreen()
	{
		ScreenManager instance = ScreenManager.Instance;
		instance.CloseAllScreens();
		foreach (string text in this._nextScreenStack)
		{
			global::EB.Debug.Log("Opening Screen " + text, new object[0]);
			instance.OpenScreen(text, false);
		}
	}

	// Token: 0x06000E7D RID: 3709 RVA: 0x00056330 File Offset: 0x00054530
	public void Login(bool silent)
	{
		this.loginListener.Login(silent);
	}

	// Token: 0x06000E7E RID: 3710 RVA: 0x00056340 File Offset: 0x00054540
	public void Logout()
	{
		this.loginListener.Logout();
	}

	// Token: 0x06000E7F RID: 3711 RVA: 0x00056350 File Offset: 0x00054550
	public void Restart()
	{
		this._restartRace = true;
		this.LoadMainScene();
	}

	// Token: 0x06000E80 RID: 3712 RVA: 0x00056360 File Offset: 0x00054560
	public void Restarted()
	{
		this._restartRace = false;
	}

	// Token: 0x06000E81 RID: 3713 RVA: 0x0005636C File Offset: 0x0005456C
	private void Update()
	{
		if (BugReport.DidCrash && !this.didShowCrash)
		{
			this.didShowCrash = true;
			ScreenManager.Instance.ShowError("ID_SPARX_ERROR_UNKNOWN", delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				Application.Quit();
			});
		}
		if (Device.MobilePlatform == "amazonapp" && !this.IsRecognizedAmazonDevice())
		{
			if (Input.deviceOrientation == DeviceOrientation.LandscapeLeft)
			{
				Screen.orientation = ScreenOrientation.LandscapeRight;
			}
			else if (Input.deviceOrientation == DeviceOrientation.LandscapeRight)
			{
				Screen.orientation = ScreenOrientation.LandscapeLeft;
			}
		}
	}

	// Token: 0x06000E82 RID: 3714 RVA: 0x00056408 File Offset: 0x00054608
	private bool IsRecognizedAmazonDevice()
	{
		string deviceModel = SystemInfo.deviceModel;
		if (deviceModel != null)
		{
			if (Setup.<>f__switch$mapA == null)
			{
				Setup.<>f__switch$mapA = new Dictionary<string, int>(9)
				{
					{ "Amazon KFAPWA", 0 },
					{ "Amazon KFAPWI", 0 },
					{ "Amazon KFTHWA", 0 },
					{ "Amazon KFTHWI", 0 },
					{ "Amazon KFSOWI", 0 },
					{ "Amazon KFJWA", 0 },
					{ "Amazon KFJWI", 0 },
					{ "Amazon KFTT", 0 },
					{ "Amazon KFOT", 0 }
				};
			}
			int num;
			if (Setup.<>f__switch$mapA.TryGetValue(deviceModel, out num))
			{
				if (num == 0)
				{
					return true;
				}
			}
		}
		return SystemInfo.deviceModel.Contains("Kindle Fire");
	}

	// Token: 0x04000D91 RID: 3473
	private const string ProdEndPoint = "https://ff6.sparxcdn.net";

	// Token: 0x04000D92 RID: 3474
	private const string MASTER_SEQUENCE = "sequence_master";

	// Token: 0x04000D93 RID: 3475
	public string[] _levels = new string[0];

	// Token: 0x04000D94 RID: 3476
	public bool _isReady;

	// Token: 0x04000D95 RID: 3477
	public List<string> _nextScreenStack;

	// Token: 0x04000D96 RID: 3478
	public string _raceDB;

	// Token: 0x04000D97 RID: 3479
	public static string ApiEndPoint = "https://ff6.sparxcdn.net";

	// Token: 0x04000D98 RID: 3480
	public static Language Locale;

	// Token: 0x04000D99 RID: 3481
	public static bool ForceSelectLanguage;

	// Token: 0x04000D9A RID: 3482
	public string bootToThisScene = "garage_clean";

	// Token: 0x04000D9B RID: 3483
	public global::LoginListener loginListener;

	// Token: 0x04000D9C RID: 3484
	public FastGachaManager fastGachaManager;

	// Token: 0x04000D9D RID: 3485
	public bool introDone;

	// Token: 0x04000D9E RID: 3486
	public static bool NoStats;

	// Token: 0x04000D9F RID: 3487
	private bool _firstLoadingScreenDisplayed;

	// Token: 0x04000DA0 RID: 3488
	private IntroVideoUI.INTRO_VIDEO_STATUS _introVideoStatus;

	// Token: 0x04000DA1 RID: 3489
	private bool _restartRace;

	// Token: 0x04000DA2 RID: 3490
	private bool didShowCrash;

	// Token: 0x04000DA3 RID: 3491
	private bool _loading;

	// Token: 0x04000DA4 RID: 3492
	private global::InventoryListener _inventoryListener;
}
