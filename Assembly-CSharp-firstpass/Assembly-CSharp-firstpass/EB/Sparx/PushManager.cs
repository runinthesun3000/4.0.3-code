using System;
using System.Collections;
using EB.Net;

namespace EB.Sparx
{
	// Token: 0x02000176 RID: 374
	public class PushManager : SubSystem, Updatable
	{
		// Token: 0x06000B0D RID: 2829 RVA: 0x00031A28 File Offset: 0x0002FC28
		public override void Initialize(Config config)
		{
			this._api = new PushAPI(base.Hub.ApiEndPoint);
			this._deffered = new Deferred(4);
			this._url = null;
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000B0E RID: 2830 RVA: 0x00031A54 File Offset: 0x0002FC54
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x00031A58 File Offset: 0x0002FC58
		public override void Connect()
		{
			base.State = SubSystemState.Connecting;
			Hashtable hashtable = Dot.Object("push", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnGetPushToken(null, hashtable);
			}
			else
			{
				this._api.GetPushToken(new Action<string, Hashtable>(this.OnGetPushToken));
			}
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x00031AB4 File Offset: 0x0002FCB4
		public void Update()
		{
			this._deffered.Dispatch();
			if (!this._gotToken)
			{
				string androidToken = OtherLevelsSDK.androidToken;
				if (!string.IsNullOrEmpty(androidToken))
				{
					if (OtherLevelsPlugin.Instance != null)
					{
						OtherLevelsPlugin.Instance.deviceToken = androidToken;
					}
					this._gotToken = true;
				}
			}
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x00031B0C File Offset: 0x0002FD0C
		private void OnSentApplePushToken(string error)
		{
			if (!string.IsNullOrEmpty(error))
			{
				Debug.Log("failed to send push token  " + error, new object[0]);
			}
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x00031B30 File Offset: 0x0002FD30
		public override void Disconnect(bool isLogout)
		{
			base.State = SubSystemState.Disconnected;
			if (this._socket != null)
			{
				this._socket.Dispose();
				this._socket = null;
			}
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x00031B64 File Offset: 0x0002FD64
		public override void Dispose()
		{
			if (this._socket != null)
			{
				this._socket.Dispose();
			}
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x00031B7C File Offset: 0x0002FD7C
		private void SetupSocket()
		{
			if (this._socket != null)
			{
				this._socket.Dispose();
			}
			this._socket = new WebSocket();
			this._socket.OnConnect += this.OnConnect;
			this._socket.OnError += this.OnError;
			this._socket.OnMessage += this.OnMessage;
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x00031BF0 File Offset: 0x0002FDF0
		private void OnConnect()
		{
			this._deffered.Defer(new Action(delegate
			{
				if (this.OnConnected != null)
				{
					this.OnConnected();
				}
			}), new object[0]);
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x00031C10 File Offset: 0x0002FE10
		public void SimpleRPC(string type, Hashtable args)
		{
			ArrayList arrayList = new ArrayList();
			arrayList.Add(type);
			if (args != null)
			{
				arrayList.Add(args);
			}
			string text = JSON.Stringify(arrayList);
			if (this._socket != null)
			{
				this._socket.SendUTF8(text);
			}
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x00031C58 File Offset: 0x0002FE58
		private void HandleMessage(string data)
		{
			try
			{
				object obj = JSON.Parse(data);
				string text = Dot.String("component", obj, string.Empty);
				string text2 = Dot.String("message", obj, string.Empty);
				object obj2 = Dot.Find("payload", obj);
				Manager manager = base.Hub.GetManager(text);
				if (manager != null)
				{
					manager.Async(text2, obj2);
				}
				else
				{
					Debug.LogError("Failed to find manager: " + text, new object[0]);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to parse async notification " + ex, new object[0]);
			}
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x00031D14 File Offset: 0x0002FF14
		private void OnMessage(string data)
		{
			this._deffered.Defer(new Action(delegate
			{
				this.HandleMessage(data);
			}), new object[0]);
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x00031D54 File Offset: 0x0002FF54
		private void OnError(string error)
		{
			this._deffered.Defer(new Action(delegate
			{
				Debug.Log("Lost connect to push server: " + error, new object[0]);
				if (this.OnDisconnected != null)
				{
					this.OnDisconnected();
				}
				Coroutines.SetTimeout(delegate
				{
					this.ConnectWebsocket();
				}, 1000);
			}), new object[0]);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00031D94 File Offset: 0x0002FF94
		private void ConnectWebsocket()
		{
			if (base.State != SubSystemState.Connected)
			{
				return;
			}
			if (this._socket == null)
			{
				this.SetupSocket();
			}
			if (this._socket.State < WebSocketState.Connecting)
			{
				this._socket.ConnectAsync(this._url, Hub.Instance.Config.PushManagerConfig.Protocol, null);
			}
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x00031DF8 File Offset: 0x0002FFF8
		private void OnGetPushToken(string error, Hashtable result)
		{
			string text = Dot.String("websocket", result, string.Empty);
			if (!string.IsNullOrEmpty(text))
			{
				this._url = new Uri(text);
				base.State = SubSystemState.Connected;
				this.ConnectWebsocket();
			}
			else
			{
				base.State = SubSystemState.Error;
			}
		}

		// Token: 0x0400066B RID: 1643
		public Action OnDisconnected;

		// Token: 0x0400066C RID: 1644
		public Action OnConnected;

		// Token: 0x0400066D RID: 1645
		private PushAPI _api;

		// Token: 0x0400066E RID: 1646
		private WebSocket _socket;

		// Token: 0x0400066F RID: 1647
		private Deferred _deffered;

		// Token: 0x04000670 RID: 1648
		private Uri _url;

		// Token: 0x04000671 RID: 1649
		private bool _gotToken;
	}
}
