using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000130 RID: 304
	public class Hub : MonoBehaviour
	{
		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06000853 RID: 2131 RVA: 0x00029904 File Offset: 0x00027B04
		// (remove) Token: 0x06000854 RID: 2132 RVA: 0x00029920 File Offset: 0x00027B20
		public event Action OnUpdate;

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x0002993C File Offset: 0x00027B3C
		// (set) Token: 0x06000856 RID: 2134 RVA: 0x00029944 File Offset: 0x00027B44
		public static Hub Instance { get; private set; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x0002994C File Offset: 0x00027B4C
		// (set) Token: 0x06000858 RID: 2136 RVA: 0x00029954 File Offset: 0x00027B54
		public Config Config { get; private set; }

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x00029960 File Offset: 0x00027B60
		// (set) Token: 0x0600085A RID: 2138 RVA: 0x00029968 File Offset: 0x00027B68
		public HubState State { get; private set; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x00029974 File Offset: 0x00027B74
		// (set) Token: 0x0600085C RID: 2140 RVA: 0x0002997C File Offset: 0x00027B7C
		public EndPoint ApiEndPoint { get; private set; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x00029988 File Offset: 0x00027B88
		// (set) Token: 0x0600085E RID: 2142 RVA: 0x00029990 File Offset: 0x00027B90
		public LoginManager LoginManager { get; private set; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x0002999C File Offset: 0x00027B9C
		// (set) Token: 0x06000860 RID: 2144 RVA: 0x000299A4 File Offset: 0x00027BA4
		public UserManager UserManager { get; private set; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x000299B0 File Offset: 0x00027BB0
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x000299B8 File Offset: 0x00027BB8
		public GameManager GameManager { get; private set; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x000299C4 File Offset: 0x00027BC4
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x000299CC File Offset: 0x00027BCC
		public DataManager DataManager { get; private set; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x000299D8 File Offset: 0x00027BD8
		// (set) Token: 0x06000866 RID: 2150 RVA: 0x000299E0 File Offset: 0x00027BE0
		public SaveLoadManager SaveLoadManager { get; private set; }

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x000299EC File Offset: 0x00027BEC
		// (set) Token: 0x06000868 RID: 2152 RVA: 0x000299F4 File Offset: 0x00027BF4
		public PushManager PushManager { get; private set; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x00029A00 File Offset: 0x00027C00
		// (set) Token: 0x0600086A RID: 2154 RVA: 0x00029A08 File Offset: 0x00027C08
		public InventoryManager InventoryManager { get; private set; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x00029A14 File Offset: 0x00027C14
		// (set) Token: 0x0600086C RID: 2156 RVA: 0x00029A1C File Offset: 0x00027C1C
		public WalletManager WalletManager { get; private set; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x00029A28 File Offset: 0x00027C28
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x00029A30 File Offset: 0x00027C30
		public GameCenterManager GameCenterManager { get; private set; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x00029A3C File Offset: 0x00027C3C
		// (set) Token: 0x06000870 RID: 2160 RVA: 0x00029A44 File Offset: 0x00027C44
		public TelemetryManager TelemetryManager { get; private set; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x00029A50 File Offset: 0x00027C50
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x00029A58 File Offset: 0x00027C58
		public LeaderboardManager LeaderboardManager { get; private set; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x00029A64 File Offset: 0x00027C64
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x00029A6C File Offset: 0x00027C6C
		public TuningManager TuningManager { get; private set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x00029A78 File Offset: 0x00027C78
		// (set) Token: 0x06000876 RID: 2166 RVA: 0x00029A80 File Offset: 0x00027C80
		public FacebookManager FacebookManager { get; private set; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x00029A8C File Offset: 0x00027C8C
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x00029A94 File Offset: 0x00027C94
		public AppiraterManager AppiraterManager { get; private set; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x00029AA0 File Offset: 0x00027CA0
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x00029AA8 File Offset: 0x00027CA8
		public GachaManager GachaManager { get; private set; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x00029AB4 File Offset: 0x00027CB4
		// (set) Token: 0x0600087C RID: 2172 RVA: 0x00029ABC File Offset: 0x00027CBC
		public ObjectivesManager ObjectivesManager { get; private set; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x00029AC8 File Offset: 0x00027CC8
		// (set) Token: 0x0600087E RID: 2174 RVA: 0x00029AD0 File Offset: 0x00027CD0
		public MOTDManager MOTDManager { get; private set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600087F RID: 2175 RVA: 0x00029ADC File Offset: 0x00027CDC
		// (set) Token: 0x06000880 RID: 2176 RVA: 0x00029AE4 File Offset: 0x00027CE4
		public SodaManager SodaManager { get; private set; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x00029AF0 File Offset: 0x00027CF0
		// (set) Token: 0x06000882 RID: 2178 RVA: 0x00029AF8 File Offset: 0x00027CF8
		public LoginRewardsManager LoginRewardsManager { get; private set; }

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000883 RID: 2179 RVA: 0x00029B04 File Offset: 0x00027D04
		// (set) Token: 0x06000884 RID: 2180 RVA: 0x00029B0C File Offset: 0x00027D0C
		public RedeemerManager RedeemerManager { get; private set; }

		// Token: 0x06000885 RID: 2181 RVA: 0x00029B18 File Offset: 0x00027D18
		public static Hub Create(Config config)
		{
			if (Hub.Instance != null)
			{
				throw new ApplicationException("Sparx is already initialized");
			}
			new GameObject("sparxhub", new Type[] { config.HubType });
			Hub.Instance.Initialize(config);
			return Hub.Instance;
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x00029B6C File Offset: 0x00027D6C
		private void Initialize(Config config)
		{
			this.Config = config;
			BugReport.Init(config.ApiEndpoint + "/bugs");
			if (config.LoadLocalizer)
			{
				Localizer.LoadStrings(this.Config.Locale, "sparx");
			}
			TextAsset textAsset = Assets.Load<TextAsset>("profanity");
			if (textAsset != null)
			{
				ProfanityFilter.Init(textAsset.text);
			}
			EndPointOptions endPointOptions = new EndPointOptions
			{
				Key = config.ApiKey.Value
			};
			if (config.ApiKeepAlive > 0)
			{
				endPointOptions.KeepAlive = true;
				endPointOptions.KeepAliveUrl = "/util/ping";
				endPointOptions.KeepAliveInterval = config.ApiKeepAlive;
			}
			this.ApiEndPoint = EndPointFactory.Create(config.ApiEndpoint, endPointOptions);
			Memory.OnBreach += delegate
			{
				this.FatalError("ID_SPARX_ERROR_UNKNOWN");
			};
			this.InitializeComponents();
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00029C4C File Offset: 0x00027E4C
		protected virtual void InitializeComponents()
		{
			this.TuningManager = this.AddManager<TuningManager>();
			this.TelemetryManager = this.AddManager<TelemetryManager>();
			this.UserManager = this.AddManager<UserManager>();
			this.LoginManager = this.AddManager<LoginManager>(this.Config.LoginConfig.LoginManagerType);
			this.DataManager = this.AddManager<DataManager>();
			this.SaveLoadManager = this.AddManager<SaveLoadManager>();
			this.WalletManager = this.AddManager<WalletManager>();
			this.LeaderboardManager = this.AddManager<LeaderboardManager>();
			this.FacebookManager = this.AddManager<FacebookManager>();
			this.AppiraterManager = this.AddManager<AppiraterManager>();
			this.GachaManager = this.AddManager<GachaManager>();
			this.ObjectivesManager = this.AddManager<ObjectivesManager>();
			this.MOTDManager = this.AddManager<MOTDManager>();
			this.SodaManager = this.AddManager<SodaManager>();
			this.LoginRewardsManager = this.AddManager<LoginRewardsManager>();
			this.RedeemerManager = this.AddManager<RedeemerManager>();
			if (this.Config.GameCenterConfig.Enabled)
			{
				this.GameCenterManager = this.AddManager<GameCenterManager>();
			}
			if (this.Config.GameManagerConfig.Enabled)
			{
				this.GameManager = this.AddManager<GameManager>();
			}
			if (this.Config.UsePush)
			{
				this.PushManager = this.AddManager<PushManager>();
			}
			if (this.Config.InventoryConfig.Enabled)
			{
				this.InventoryManager = this.AddManager<InventoryManager>();
			}
			foreach (Type type in this.Config.GameComponents)
			{
				this.AddManager<Manager>(type);
			}
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x00029E08 File Offset: 0x00028008
		protected T AddManager<T>() where T : Manager, new()
		{
			return this.AddManager<T>(typeof(T));
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x00029E1C File Offset: 0x0002801C
		protected T AddManager<T>(Type type) where T : Manager
		{
			T t = (T)((object)Activator.CreateInstance(type));
			t.Initialize(this.Config);
			this.AddManager(t);
			return t;
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x00029E58 File Offset: 0x00028058
		public Manager GetManager(string name)
		{
			string text = "EB.Sparx." + name;
			foreach (Manager manager in this._managers)
			{
				string name2 = manager.GetType().Name;
				if (name2 == name || name2 == text)
				{
					return manager;
				}
			}
			return null;
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x00029EF4 File Offset: 0x000280F4
		public Manager GetManager(Type type)
		{
			foreach (Manager manager in this._managers)
			{
				if (manager.GetType() == type || manager.GetType().IsSubclassOf(type))
				{
					return manager;
				}
			}
			return null;
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x00029F7C File Offset: 0x0002817C
		public T GetManager<T>() where T : Manager
		{
			return (T)((object)this.GetManager(typeof(T)));
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x00029F94 File Offset: 0x00028194
		private void AddManager(Manager manager)
		{
			this._managers.Add(manager);
			if (manager is SubSystem)
			{
				this._subsystems.Add((SubSystem)manager);
			}
			if (manager is Updatable)
			{
				this._update.Add((Updatable)manager);
			}
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x00029FE8 File Offset: 0x000281E8
		private void OnDestroy()
		{
			this.ApiEndPoint.Dispose();
			foreach (Manager manager in this._managers)
			{
				manager.Dispose();
			}
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x0002A058 File Offset: 0x00028258
		private void OnLoginStateChanged(LoginState state)
		{
			if (state == LoginState.LoggedIn)
			{
				this.SubSystemConnect();
			}
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0002A080 File Offset: 0x00028280
		public void FatalError(string error)
		{
			Debug.LogError("Sparx Fatal Error: " + error, new object[0]);
			bool flag = this.State == HubState.Connected;
			this.State = HubState.Idle;
			if (this.Config.LoginConfig.Listener != null)
			{
				if (flag)
				{
					this.Config.LoginConfig.Listener.OnDisconnected(error);
				}
				else
				{
					bool isSilentLoginFlow = this.LoginManager.IsSilentLoginFlow;
					this.Config.LoginConfig.Listener.OnLoginFailed(error, isSilentLoginFlow, true);
				}
				this.Config.LoginConfig.Listener.EnableInput(true);
			}
			this.SubSystemDisconnect(false);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x0002A12C File Offset: 0x0002832C
		public void Disconnect(bool isLogout)
		{
			this.State = HubState.Idle;
			if (this.Config.LoginConfig.Listener != null)
			{
				this.Config.LoginConfig.Listener.OnDisconnected(string.Empty);
			}
			this.SubSystemDisconnect(isLogout);
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0002A178 File Offset: 0x00028378
		private void SubSystemConnect()
		{
			Debug.Log("SparxHub: SubSystemConnect", new object[0]);
			this.Config.LoginConfig.Listener.EnableInput(false);
			this.State = HubState.Connecting;
			foreach (SubSystem subSystem in this._subsystems)
			{
				subSystem.State = SubSystemState.Connecting;
				subSystem.Connect();
			}
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0002A214 File Offset: 0x00028414
		private void SubSystemConnecting()
		{
			bool flag = true;
			foreach (SubSystem subSystem in this._subsystems)
			{
				switch (subSystem.State)
				{
				case SubSystemState.Disconnected:
				case SubSystemState.Connecting:
					flag = false;
					break;
				case SubSystemState.Error:
					this.FatalError(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"));
					return;
				}
			}
			if (flag)
			{
				Debug.Log("SparxHub: SubSystemConnected", new object[0]);
				this.State = HubState.Connected;
				this.ApiEndPoint.StartKeepAlive();
				if (this.Config.LoginConfig.Listener != null)
				{
					this.Config.LoginConfig.Listener.OnLoggedIn();
				}
				foreach (Manager manager in this._managers)
				{
					manager.OnLoggedIn();
				}
				this.Config.LoginConfig.Listener.EnableInput(true);
			}
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0002A378 File Offset: 0x00028578
		private void SubSystemUpdate()
		{
			bool flag = this.State != HubState.Idle;
			foreach (Updatable updatable in this._update)
			{
				if (updatable.UpdateOffline || flag)
				{
					updatable.Update();
				}
			}
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0002A3FC File Offset: 0x000285FC
		private void SubSystemDisconnect(bool isLogout)
		{
			Debug.Log("SparxHub: SubSystemDisconnect", new object[0]);
			foreach (SubSystem subSystem in this._subsystems)
			{
				subSystem.Disconnect(isLogout);
				subSystem.State = SubSystemState.Disconnected;
			}
			this.ApiEndPoint.StopKeepAlive();
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0002A484 File Offset: 0x00028684
		private void Update()
		{
			this.SubSystemUpdate();
			HubState state = this.State;
			if (state == HubState.Connecting)
			{
				this.SubSystemConnecting();
			}
			if (this.OnUpdate != null)
			{
				this.OnUpdate();
			}
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x0002A4CC File Offset: 0x000286CC
		private void Awake()
		{
			Hub.Instance = this;
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x0002A4E0 File Offset: 0x000286E0
		private void OnApplicationPause(bool pause)
		{
			if (this.Config.BackgroundOnPause && pause)
			{
				foreach (Manager manager in this._managers)
				{
					manager.OnEnteredBackground();
				}
				this._wasLoggedIn = this.State == HubState.Connected;
				this._enteredBackground = Time.Now;
				this.ApiEndPoint.StopKeepAlive();
			}
			else if (this.Config.BackgroundOnPause && !pause)
			{
				foreach (Manager manager2 in this._managers)
				{
					manager2.OnEnteredForeground();
				}
				if (this._enteredBackground == 0)
				{
					return;
				}
				int num = Time.Since(this._enteredBackground);
				Debug.Log("since: " + num, new object[0]);
				Debug.Log("reachability: " + Application.internetReachability, new object[0]);
				Debug.Log("_wasLoggedIn:" + this._wasLoggedIn, new object[0]);
				if (this._wasLoggedIn)
				{
					Request request = this.ApiEndPoint.Post("/util/ping");
					if (this.Config.AppPauseListener != null)
					{
						this.Config.AppPauseListener.OnWaitingForPing();
					}
					this.ApiEndPoint.Service(request, delegate(Response r)
					{
						if (r.sucessful)
						{
							Debug.Log("ping is ok!", new object[0]);
							this.ApiEndPoint.StartKeepAlive();
						}
						else
						{
							Debug.Log("Relogin", new object[0]);
							this.Disconnect(false);
							this.LoginManager.Login(false);
						}
						if (this.Config.AppPauseListener != null)
						{
							this.Config.AppPauseListener.OnPingReceived();
						}
					});
				}
				this._enteredBackground = 0;
			}
		}

		// Token: 0x0400054F RID: 1359
		private List<Manager> _managers = new List<Manager>();

		// Token: 0x04000550 RID: 1360
		private List<SubSystem> _subsystems = new List<SubSystem>();

		// Token: 0x04000551 RID: 1361
		private List<Updatable> _update = new List<Updatable>();

		// Token: 0x04000552 RID: 1362
		private bool _wasLoggedIn;

		// Token: 0x04000553 RID: 1363
		private int _enteredBackground;
	}
}
