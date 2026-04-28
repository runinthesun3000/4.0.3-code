using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000196 RID: 406
	public class Game : IDisposable
	{
		// Token: 0x06000C1A RID: 3098 RVA: 0x0003531C File Offset: 0x0003351C
		public Game(GameParams pars)
		{
			this._pars = pars;
			this._network = NetworkFactory.Create(pars.Url);
			this._network.OnConnect += this.OnNetworkConnect;
			this._network.OnError += this.OnNetworkError;
			this._network.OnReceive += this.OnNetworkReceive;
			this._network.OnDisconnect += this.OnNetworkDisconnect;
			Screen.sleepTimeout = -1;
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x000353CC File Offset: 0x000335CC
		public Player LocalPlayer
		{
			get
			{
				return this._local;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000C1C RID: 3100 RVA: 0x000353D4 File Offset: 0x000335D4
		public Player HostPlayer
		{
			get
			{
				return (this._players.Count <= 0) ? null : this._players[0];
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x000353FC File Offset: 0x000335FC
		public List<Player> Players
		{
			get
			{
				return this._players;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000C1E RID: 3102 RVA: 0x00035404 File Offset: 0x00033604
		public Hashtable Attributes
		{
			get
			{
				return this._attributes;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000C1F RID: 3103 RVA: 0x0003540C File Offset: 0x0003360C
		public bool Connected
		{
			get
			{
				return this._sentJoin;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000C20 RID: 3104 RVA: 0x00035414 File Offset: 0x00033614
		public long Id
		{
			get
			{
				return this._pars.GameId;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000C21 RID: 3105 RVA: 0x00035424 File Offset: 0x00033624
		public bool IsHost
		{
			get
			{
				return this._local != null && this._local.IsHost;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000C22 RID: 3106 RVA: 0x00035444 File Offset: 0x00033644
		public bool Started
		{
			get
			{
				return this._started;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000C23 RID: 3107 RVA: 0x0003544C File Offset: 0x0003364C
		public string PrivateKey
		{
			get
			{
				return this._privateKey;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000C24 RID: 3108 RVA: 0x00035454 File Offset: 0x00033654
		public bool IsPrivate
		{
			get
			{
				return !string.IsNullOrEmpty(this._privateKey);
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000C25 RID: 3109 RVA: 0x00035464 File Offset: 0x00033664
		public NetworkStats Stats
		{
			get
			{
				return this._network.Stats;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000C26 RID: 3110 RVA: 0x00035474 File Offset: 0x00033674
		public Network Network
		{
			get
			{
				return this._network;
			}
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x0003547C File Offset: 0x0003367C
		public void Connect()
		{
			this._network.Connect(this._pars.Url, this._pars.ConnId);
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x000354A0 File Offset: 0x000336A0
		public void Update()
		{
			this._network.Update();
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x000354B0 File Offset: 0x000336B0
		public void Disconnect(bool now)
		{
			this._wantDisconnect = true;
			this._network.Disconnect(now);
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x000354C8 File Offset: 0x000336C8
		public void LeaveGame(string message)
		{
			this._disconnectMessage = message;
			this.Disconnect(false);
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x000354D8 File Offset: 0x000336D8
		public void Dispose()
		{
			this._network.Dispose();
			Screen.sleepTimeout = -2;
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x000354EC File Offset: 0x000336EC
		public virtual void Start()
		{
			if (this.IsHost && !this._started && !this._sentStart)
			{
				this._sentStart = true;
				this.SendGameCommand(0U, "start", null);
			}
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x00035524 File Offset: 0x00033724
		public virtual void End()
		{
			if (this.IsHost && this._started && !this._sentEnd)
			{
				this._sentEnd = true;
				this.SendGameCommand(0U, "end", null);
			}
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x0003555C File Offset: 0x0003375C
		public Player GetPlayer(uint playerId)
		{
			foreach (Player player in this._players)
			{
				if (player.PlayerId == playerId)
				{
					return player;
				}
			}
			return null;
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x000355D4 File Offset: 0x000337D4
		public Player GetPlayer(Id userId)
		{
			foreach (Player player in this._players)
			{
				if (player.UserId == userId)
				{
					return player;
				}
			}
			return null;
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x00035650 File Offset: 0x00033850
		public void SetAttributes(Hashtable values)
		{
			if (this.IsHost)
			{
				this.SendGameCommand(0U, "attributes", values);
				foreach (object obj in values)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					this._attributes[dictionaryEntry.Key] = dictionaryEntry.Value;
				}
			}
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x000356E4 File Offset: 0x000338E4
		public void UpdatePlayerAttributes(Hashtable values)
		{
			if (this.LocalPlayer != null)
			{
				Dot.DeepCopy(values, this.LocalPlayer.Attributes);
			}
			this.SendGameCommand(0U, "playerattributes", values);
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x0003571C File Offset: 0x0003391C
		public void SendTo(uint playerId, Channel channel, Buffer data)
		{
			Packet packet = new Packet(channel, data);
			this._network.SendTo(playerId, packet);
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x00035740 File Offset: 0x00033940
		public void Broadcast(Channel channel, Buffer data)
		{
			Packet packet = new Packet(channel, data);
			this._network.Broadcast(packet);
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x00035764 File Offset: 0x00033964
		public void SendGameCommand(uint playerId, string command, object data)
		{
			string text = command;
			if (data != null)
			{
				text = text + ":" + JSON.Stringify(data);
			}
			this._network.SendTo(playerId, new Packet(Channel.Manager_Reliable, text));
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x000357A0 File Offset: 0x000339A0
		public void KickPlayer(uint playerId)
		{
			if (this.IsHost)
			{
				this.SendGameCommand(0U, "kick", playerId);
			}
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x000357C0 File Offset: 0x000339C0
		private void OnReceiveGameCommand(uint playerId, string command, object data)
		{
			Debug.Log("Got game command {0} {1}", new object[] { command, data });
			switch (command)
			{
			case "private":
				this._privateKey = data.ToString();
				break;
			case "attributes":
				if (data is Hashtable)
				{
					Debug.Log("Updating attributes", new object[0]);
					this._attributes = new Hashtable((Hashtable)data);
					if (this._sentJoin)
					{
						this._pars.Listener.OnAttributesUpdated(this);
					}
				}
				break;
			case "roster":
			{
				ArrayList arrayList = (ArrayList)data;
				List<Player> list = new List<Player>();
				List<Player> list2 = new List<Player>();
				List<Player> list3 = new List<Player>();
				foreach (object obj in arrayList)
				{
					Player player = new Player(obj);
					Player player2 = this.GetPlayer(player.PlayerId);
					if (player2 == null)
					{
						list2.Add(player);
					}
					else
					{
						player2.Update(obj);
						player = player2;
					}
					list.Add(player);
				}
				List<Player> players = this._players;
				this._players = list;
				foreach (Player player3 in players)
				{
					if (this.GetPlayer(player3.PlayerId) == null)
					{
						list3.Add(player3);
					}
				}
				for (int i = 0; i < this._players.Count; i++)
				{
					this._players[i].Index = i;
				}
				if (this._sentJoin)
				{
					foreach (Player player4 in list3)
					{
						this._pars.Listener.OnPlayerLeft(this, player4);
					}
					foreach (Player player5 in list2)
					{
						this._pars.Listener.OnPlayerJoined(this, player5);
					}
				}
				else
				{
					this._sentJoin = true;
					this._local = this.GetPlayer(this._pars.ConnId);
					this._pars.Listener.OnJoinedGame(this);
				}
				break;
			}
			case "start":
				this._sentEnd = false;
				this._started = true;
				this._pars.Listener.OnGameStarted(this);
				break;
			case "end":
				this._sentStart = false;
				this._started = false;
				this._pars.Listener.OnGameEnded(this);
				break;
			case "kick":
				this._disconnectMessage = "ID_SPARX_ERROR_GAME_KICKED";
				this.Disconnect(false);
				break;
			}
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x00035BAC File Offset: 0x00033DAC
		private void OnNetworkConnect()
		{
			Debug.Log("Network connected, sending hello", new object[0]);
			this.SendGameCommand(0U, "hello", null);
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x00035BCC File Offset: 0x00033DCC
		private void OnNetworkReceive(uint playerId, Packet packet)
		{
			switch (packet.Channel)
			{
			case Channel.Manager_Reliable:
			case Channel.Manager_Unreliable:
			{
				string text = packet.Utf8Data;
				object obj = null;
				int num = text.IndexOf(':');
				if (num > 0)
				{
					obj = JSON.Parse(text.Substring(num + 1));
					text = text.Substring(0, num);
				}
				this.OnReceiveGameCommand(playerId, text, obj);
				break;
			}
			case Channel.Game_Reliable:
			case Channel.Game_UnReliable:
			{
				Player player = this.GetPlayer(playerId);
				this._pars.Listener.OnReceive(this, player, packet);
				break;
			}
			}
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x00035C5C File Offset: 0x00033E5C
		private void OnNetworkDisconnect(string message)
		{
			Debug.Log("OnNetworkDisconnect: " + message, new object[0]);
			if (!string.IsNullOrEmpty(this._disconnectMessage))
			{
				message = Localizer.GetString(this._disconnectMessage);
			}
			else if (!this._wantDisconnect)
			{
				message = Localizer.GetString("ID_SPARX_ERROR_GAME_LOST_CONNECTION");
			}
			Hub.Instance.GameManager.DestroyGameSoon(message);
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x00035CC8 File Offset: 0x00033EC8
		private void OnNetworkError(string error)
		{
			Debug.LogError("OnNetworkError: " + error, new object[0]);
			Hub.Instance.GameManager.DestroyGameSoon(error);
		}

		// Token: 0x040006E1 RID: 1761
		private readonly GameParams _pars;

		// Token: 0x040006E2 RID: 1762
		private Network _network;

		// Token: 0x040006E3 RID: 1763
		private List<Player> _players = new List<Player>();

		// Token: 0x040006E4 RID: 1764
		private Player _local;

		// Token: 0x040006E5 RID: 1765
		private Hashtable _attributes = new Hashtable();

		// Token: 0x040006E6 RID: 1766
		private bool _sentJoin;

		// Token: 0x040006E7 RID: 1767
		private bool _sentStart;

		// Token: 0x040006E8 RID: 1768
		private bool _sentEnd;

		// Token: 0x040006E9 RID: 1769
		private bool _started;

		// Token: 0x040006EA RID: 1770
		private string _disconnectMessage = string.Empty;

		// Token: 0x040006EB RID: 1771
		private bool _wantDisconnect;

		// Token: 0x040006EC RID: 1772
		private string _privateKey;
	}
}
