using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000157 RID: 343
	public class GameManager : SubSystem, Updatable
	{
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060009E2 RID: 2530 RVA: 0x0002E4DC File Offset: 0x0002C6DC
		// (set) Token: 0x060009E3 RID: 2531 RVA: 0x0002E4E4 File Offset: 0x0002C6E4
		public MasterServer[] MasterServers { get; private set; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060009E4 RID: 2532 RVA: 0x0002E4F0 File Offset: 0x0002C6F0
		public MasterServer BestMasterServer
		{
			get
			{
				if (this.MasterServers.Length > 0)
				{
					return this.MasterServers[0];
				}
				return null;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060009E5 RID: 2533 RVA: 0x0002E50C File Offset: 0x0002C70C
		// (set) Token: 0x060009E6 RID: 2534 RVA: 0x0002E514 File Offset: 0x0002C714
		public Game Game { get; private set; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060009E7 RID: 2535 RVA: 0x0002E520 File Offset: 0x0002C720
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x0002E524 File Offset: 0x0002C724
		public override void Initialize(Config config)
		{
			this._config = config.GameManagerConfig;
			this._api = new GameManagerAPI(base.Hub.ApiEndPoint);
			this.MasterServers = new MasterServer[0];
			NetworkFactory.Register("null", typeof(NetworkNull));
			NetworkFactory.Register("ws", typeof(NetworkWS));
			NetworkFactory.Register("wss", typeof(NetworkWS));
			BugReport.OnBugReport += this.OnCrash;
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x0002E5AC File Offset: 0x0002C7AC
		public override void Connect()
		{
			base.State = SubSystemState.Connecting;
			ArrayList arrayList = Dot.Array("master", base.Hub.LoginManager.LoginData, null);
			if (arrayList != null)
			{
				this.OnGetMasterServers(null, this._api.ParseMasterServers(arrayList));
			}
			else
			{
				this.RefreshMasterServerList();
			}
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x0002E600 File Offset: 0x0002C800
		public void Update()
		{
			if (this.Game != null)
			{
				this.Game.Update();
				if (this._config.Listener != null)
				{
					this._config.Listener.OnUpdate(this.Game);
				}
			}
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x0002E64C File Offset: 0x0002C84C
		public override void Disconnect(bool isLogout)
		{
			if (!isLogout && this.Game != null && this.Game.Network.IsLocal)
			{
				return;
			}
			this.DestroyGameInternal(string.Empty);
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x0002E68C File Offset: 0x0002C88C
		private void OnCrash()
		{
			if (this.Game != null)
			{
				this.Game.Disconnect(true);
			}
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x0002E6A8 File Offset: 0x0002C8A8
		public override void Dispose()
		{
			this._api.Dispose();
			if (this.Game != null)
			{
				this.Game.Dispose();
			}
			base.Dispose();
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x0002E6DC File Offset: 0x0002C8DC
		public MasterServer GetMasterServer(string name)
		{
			foreach (MasterServer masterServer in this.MasterServers)
			{
				if (masterServer.Name == name)
				{
					return masterServer;
				}
			}
			return null;
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x0002E71C File Offset: 0x0002C91C
		public void ListGames(MasterServer server, Hashtable attributes, Action complete)
		{
			this._api.ListGames(server, attributes, delegate(string err, MasterServerGame[] games)
			{
				if (string.IsNullOrEmpty(err))
				{
					server.Games = games;
				}
				if (complete != null)
				{
					complete();
				}
			});
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x0002E75C File Offset: 0x0002C95C
		public void FindGame(GameManager.FindGameParams pars)
		{
			new GameManager.WalkServers(this.MasterServers, new Action<string, object>(this.OnJoinGameResult), delegate(GameManager.WalkServers walk)
			{
				pars.PlayerAttributes["ping"] = walk.Server.Ping;
				this._api.FindGame(walk.Server, pars.SearchAttributes, pars.PlayerAttributes, new Action<string, object>(walk.OnResult));
			});
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x0002E7A4 File Offset: 0x0002C9A4
		public void FindOrCreateGame(GameManager.FindOrCreateGameParams pars)
		{
			new GameManager.WalkServers(this.MasterServers, new Action<string, object>(this.OnJoinGameResult), delegate(GameManager.WalkServers walk)
			{
				pars.PlayerAttributes["ping"] = walk.Server.Ping;
				this._api.FindOrCreateGame(walk.Server, pars.SearchAttributes, pars.MaxPlayers, pars.ResetAttributes, pars.PlayerAttributes, new Action<string, object>(walk.OnResult));
			});
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x0002E7EC File Offset: 0x0002C9EC
		public void DestroyGameSoon(string err)
		{
			Coroutines.NextFrame(delegate
			{
				this.DestroyGameInternal(err);
			});
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x0002E820 File Offset: 0x0002CA20
		private void DestroyGameInternal(string error)
		{
			if (this.Game != null)
			{
				this._config.Listener.OnLeaveGame(this.Game, error);
				this.Game.Dispose();
				this.Game = null;
			}
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x0002E864 File Offset: 0x0002CA64
		public void LeaveGame()
		{
			if (this.Game != null)
			{
				this.Game.Disconnect(false);
			}
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x0002E880 File Offset: 0x0002CA80
		public void RefreshMasterServerList()
		{
			this._api.GetMasterServers(new Action<string, MasterServer[]>(this.OnGetMasterServers));
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x0002E89C File Offset: 0x0002CA9C
		public Game CreateLocalGame(GameManager.LocalCreateGameParams pars)
		{
			this.OnJoinGameResult(string.Empty, new Hashtable
			{
				{ "connId", 1 },
				{ "gameId", 1 },
				{ "url", "null://locahost" }
			});
			this.Game.SetAttributes(pars.Attributes);
			this.Game.SetAttributes(pars.CampaignAttributes);
			this.Game.HostPlayer.Update(new Hashtable { { "attributes", pars.PlayerAttributes } });
			if (pars.AIPlayers != null)
			{
				this.Game.SendGameCommand(0U, "ai", pars.AIPlayers);
			}
			return this.Game;
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x0002E964 File Offset: 0x0002CB64
		public void CreateOrJoinPrivateGame(string key, GameManager.CreateGameParams pars)
		{
			this._api.FindPrivateGame(key, delegate(string error, Hashtable game)
			{
				if (!string.IsNullOrEmpty(error))
				{
					this._config.Listener.OnJoinGameFailed(error);
					return;
				}
				long num = Dot.Long("gameId", game, 0L);
				string text = Dot.String("master", game, string.Empty);
				if (num <= 0L)
				{
					new GameManager.WalkServers(this.MasterServers, new Action<string, object>(this.OnJoinGameResult), delegate(GameManager.WalkServers walk)
					{
						pars.PlayerAttributes["ping"] = walk.Server.Ping;
						this._api.ResetServer(walk.Server, pars.MaxPlayers, pars.Attributes, pars.PlayerAttributes, key, new Action<string, object>(walk.OnResult));
					});
					return;
				}
				MasterServer masterServer = this.GetMasterServer(text);
				if (masterServer == null)
				{
					this._config.Listener.OnJoinGameFailed(Localizer.GetString("ID_SPARX_ERROR_MASTER_SERVER_UNKNOWN"));
					return;
				}
				this._api.JoinGame(masterServer, num, pars.PlayerAttributes, new Action<string, object>(this.OnJoinGameResult));
			});
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x0002E9AC File Offset: 0x0002CBAC
		public void CreateGame(MasterServer server, GameManager.CreateGameParams pars)
		{
			new GameManager.WalkServers(this.MasterServers, new Action<string, object>(this.OnJoinGameResult), delegate(GameManager.WalkServers obj)
			{
				this._api.ResetServer(obj.Server, pars.MaxPlayers, pars.Attributes, pars.PlayerAttributes, null, new Action<string, object>(obj.OnResult));
			});
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x0002E9F4 File Offset: 0x0002CBF4
		public void JoinGame(MasterServer server, GameManager.JoinGameParams pars)
		{
			this._api.JoinGame(server, pars.GameId, pars.PlayerAttributes, new Action<string, object>(this.OnJoinGameResult));
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x0002EA28 File Offset: 0x0002CC28
		private void OnJoinGameResult(string err, object result)
		{
			long num = Dot.Long("gameId", result, 0L);
			if (!string.IsNullOrEmpty(err) || num == 0L)
			{
				Debug.LogError("Join game (" + num.ToString() + ") failed: " + err, new object[0]);
				if (!Localizer.GetString(err, out err))
				{
					err = Localizer.GetString("ID_SPARX_ERROR_JOIN_GAME");
				}
				this._config.Listener.OnJoinGameFailed(err);
				return;
			}
			Debug.Log("Connecting to game", new object[0]);
			this.Game = new Game(new GameParams(result)
			{
				Listener = this._config.Listener
			});
			this.Game.Connect();
			this._api.DisconnectEndPoints();
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x0002EAEC File Offset: 0x0002CCEC
		private void OnGetMasterServers(string error, MasterServer[] list)
		{
			if (!string.IsNullOrEmpty(error) || list.Length == 0)
			{
				Debug.LogError("Failed to get master server list!", new object[0]);
				base.FatalError(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"));
				return;
			}
			base.State = SubSystemState.Connected;
			if (this._config.PingEnabled)
			{
				this.MasterServers = list;
				this._pingsRemaining = this.MasterServers.Length;
				foreach (MasterServer masterServer in this.MasterServers)
				{
					this._api.PingMasterServer(masterServer, new Action<string, MasterServer>(this.OnPingResult));
				}
			}
			else
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x0002EB9C File Offset: 0x0002CD9C
		private void OnPingResult(string error, MasterServer server)
		{
			Debug.Log("Ping Result: " + server, new object[0]);
			this._pingsRemaining--;
			if (this._pingsRemaining == 0)
			{
				Debug.Log("Ping complete", new object[0]);
				Array.Sort<MasterServer>(this.MasterServers, (MasterServer m1, MasterServer m2) => m1.CompareTo(m2));
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x0002EC18 File Offset: 0x0002CE18
		private void OnListGames(string error, MasterServerGame[] result)
		{
			Debug.Log("OnListGames {0}, {1}", new object[] { error, result });
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x0002EC34 File Offset: 0x0002CE34
		public override void OnEnteredBackground()
		{
			if (this.Game != null && !this.Game.Network.IsLocal)
			{
				Debug.LogError("Entered Background, disconnecting game", new object[0]);
				this.Game.Disconnect(true);
			}
		}

		// Token: 0x040005DF RID: 1503
		private GameManagerAPI _api;

		// Token: 0x040005E0 RID: 1504
		private GameManagerConfig _config;

		// Token: 0x040005E1 RID: 1505
		private int _pingsRemaining;

		// Token: 0x02000158 RID: 344
		public struct CreateGameParams
		{
			// Token: 0x040005E5 RID: 1509
			public int MaxPlayers;

			// Token: 0x040005E6 RID: 1510
			public Hashtable Attributes;

			// Token: 0x040005E7 RID: 1511
			public Hashtable PlayerAttributes;
		}

		// Token: 0x02000159 RID: 345
		public struct LocalCreateGameParams
		{
			// Token: 0x06000A00 RID: 2560 RVA: 0x0002EC8C File Offset: 0x0002CE8C
			public void AddAIPlayer(Hashtable attributes)
			{
				if (this.AIPlayers == null)
				{
					this.AIPlayers = new ArrayList();
				}
				Hashtable hashtable = new Hashtable();
				hashtable["uid"] = Hub.Instance.LoginManager.LocalUserId;
				hashtable["id"] = (long)this.AIPlayers.Count + 10L;
				hashtable["attributes"] = attributes;
				this.AIPlayers.Add(hashtable);
			}

			// Token: 0x040005E8 RID: 1512
			public Hashtable Attributes;

			// Token: 0x040005E9 RID: 1513
			public Hashtable PlayerAttributes;

			// Token: 0x040005EA RID: 1514
			public ArrayList AIPlayers;

			// Token: 0x040005EB RID: 1515
			public Hashtable CampaignAttributes;
		}

		// Token: 0x0200015A RID: 346
		public struct JoinGameParams
		{
			// Token: 0x040005EC RID: 1516
			public long GameId;

			// Token: 0x040005ED RID: 1517
			public Hashtable PlayerAttributes;
		}

		// Token: 0x0200015B RID: 347
		public struct FindGameParams
		{
			// Token: 0x040005EE RID: 1518
			public Hashtable SearchAttributes;

			// Token: 0x040005EF RID: 1519
			public Hashtable PlayerAttributes;
		}

		// Token: 0x0200015C RID: 348
		public struct FindOrCreateGameParams
		{
			// Token: 0x040005F0 RID: 1520
			public int MaxPlayers;

			// Token: 0x040005F1 RID: 1521
			public Hashtable SearchAttributes;

			// Token: 0x040005F2 RID: 1522
			public Hashtable ResetAttributes;

			// Token: 0x040005F3 RID: 1523
			public Hashtable PlayerAttributes;
		}

		// Token: 0x0200015D RID: 349
		private class WalkServers
		{
			// Token: 0x06000A01 RID: 2561 RVA: 0x0002ED08 File Offset: 0x0002CF08
			public WalkServers(MasterServer[] servers, Action<string, object> onDone, Action<GameManager.WalkServers> onNext)
			{
				this._onDone = onDone;
				this._onNext = onNext;
				this._servers = servers;
				this._index = 0;
				this.Next(string.Empty);
			}

			// Token: 0x17000105 RID: 261
			// (get) Token: 0x06000A02 RID: 2562 RVA: 0x0002ED38 File Offset: 0x0002CF38
			public MasterServer Server
			{
				get
				{
					return this._servers[this._index];
				}
			}

			// Token: 0x06000A03 RID: 2563 RVA: 0x0002ED48 File Offset: 0x0002CF48
			public void OnResult(string err, object result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					this._index++;
					this.Next(err);
				}
				else
				{
					this._onDone(err, result);
				}
			}

			// Token: 0x06000A04 RID: 2564 RVA: 0x0002ED88 File Offset: 0x0002CF88
			private void Next(string err)
			{
				if (this._index < this._servers.Length)
				{
					this._onNext(this);
				}
				else
				{
					if (string.IsNullOrEmpty(err))
					{
						err = "ID_SPARX_ERROR_NOFREEGAMES";
					}
					this._onDone(err, null);
				}
			}

			// Token: 0x040005F4 RID: 1524
			private Action<string, object> _onDone;

			// Token: 0x040005F5 RID: 1525
			private Action<GameManager.WalkServers> _onNext;

			// Token: 0x040005F6 RID: 1526
			private MasterServer[] _servers;

			// Token: 0x040005F7 RID: 1527
			private int _index;
		}
	}
}
