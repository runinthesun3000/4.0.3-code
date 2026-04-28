using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200019D RID: 413
	public class NetworkNull : Network
	{
		// Token: 0x06000C5F RID: 3167 RVA: 0x00035FC8 File Offset: 0x000341C8
		public override void Connect(string url, uint connId)
		{
			this._connId = connId;
			base.DispatchConnect();
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x00035FD8 File Offset: 0x000341D8
		public override void Disconnect(bool now)
		{
			base.DispatchDisconnect(string.Empty);
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x00035FE8 File Offset: 0x000341E8
		public override void SendTo(uint playerId, Packet packet)
		{
			if (playerId == 0U)
			{
				if (packet.Channel == Channel.Manager_Reliable)
				{
					string utf8Data = packet.Utf8Data;
					string text = utf8Data;
					int num = utf8Data.IndexOf(':');
					object obj = null;
					if (num >= 0)
					{
						text = utf8Data.Substring(0, num);
						try
						{
							obj = JSON.Parse(utf8Data.Substring(num + 1));
						}
						catch
						{
						}
					}
					this.HandleGameCommand(text, obj);
				}
			}
			else if (playerId == this._connId)
			{
				base.DispatchReceive(playerId, packet);
			}
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x00036084 File Offset: 0x00034284
		public override void Broadcast(Packet packet)
		{
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x00036088 File Offset: 0x00034288
		public override void Update()
		{
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x0003608C File Offset: 0x0003428C
		private Hashtable CreateLocalPlayer()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["uid"] = Hub.Instance.LoginManager.LocalUserId.ToString();
			hashtable["id"] = this._connId;
			return hashtable;
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x000360D8 File Offset: 0x000342D8
		private void HandleGameCommand(string message, object payload)
		{
			switch (message)
			{
			case "hello":
				this.ReturnGameCommand("roster", new ArrayList { this.CreateLocalPlayer() });
				break;
			case "start":
				this.ReturnGameCommand(message, payload);
				break;
			case "ai":
			{
				ArrayList arrayList = new ArrayList();
				arrayList.Add(this.CreateLocalPlayer());
				IEnumerator enumerator = AOT.GetEnumerator(payload);
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					arrayList.Add(obj);
				}
				this.ReturnGameCommand("roster", arrayList);
				break;
			}
			}
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x000361D8 File Offset: 0x000343D8
		private void ReturnGameCommand(string message, object payload)
		{
			string text = message;
			if (payload != null)
			{
				text = text + ":" + JSON.Stringify(payload);
			}
			base.DispatchReceive(0U, new Packet(Channel.Manager_Reliable, text));
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x00036210 File Offset: 0x00034410
		public override NetworkStats Stats
		{
			get
			{
				return default(NetworkStats);
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000C68 RID: 3176 RVA: 0x00036228 File Offset: 0x00034428
		public override bool IsLocal
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000706 RID: 1798
		private uint _connId;
	}
}
