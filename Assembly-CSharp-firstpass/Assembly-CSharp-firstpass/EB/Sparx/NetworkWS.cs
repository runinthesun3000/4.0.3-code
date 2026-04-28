using System;
using EB.Net;

namespace EB.Sparx
{
	// Token: 0x0200019E RID: 414
	public class NetworkWS : Network
	{
		// Token: 0x06000C69 RID: 3177 RVA: 0x0003622C File Offset: 0x0003442C
		public NetworkWS()
		{
			this._deferred = new Deferred(4);
			this._sendBuffer = new Buffer(65536);
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x0003625C File Offset: 0x0003445C
		public override void Dispose()
		{
			this._deferred.Dispose();
			if (this._socket != null)
			{
				this._socket.Dispose();
			}
			base.Dispose();
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x00036288 File Offset: 0x00034488
		public override void Update()
		{
			this._deferred.Dispatch();
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x00036298 File Offset: 0x00034498
		public override void Connect(string url, uint connId)
		{
			Debug.Log("Connecting to " + url, new object[0]);
			byte[] bytes = BitConverter.GetBytes(connId);
			this._socket = new WebSocket();
			this._socket.OnData += this.OnSocketReceive;
			this._socket.OnConnect += this.OnSocketConnect;
			this._socket.OnError += this.OnSocketError;
			this._socket.ConnectAsync(new Uri(url), "io.sparx.game", bytes);
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x0003632C File Offset: 0x0003452C
		public override void Disconnect(bool now)
		{
			if (this._socket != null)
			{
				this._socket.Dispose();
				this._socket = null;
				base.DispatchDisconnect(string.Empty);
			}
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x00036364 File Offset: 0x00034564
		public override void SendTo(uint playerId, Packet packet)
		{
			this._sendBuffer.Reset();
			byte b = (byte)((Channel)15 & packet.Channel);
			if (playerId != 0U)
			{
				b |= 64;
				this._sendBuffer.WriteByte(b);
				this._sendBuffer.WriteUInt32LE(playerId);
			}
			else
			{
				this._sendBuffer.WriteByte(b);
			}
			this._sendBuffer.WriteBuffer(packet.Data);
			this._socket.SendBinary(this._sendBuffer);
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x000363E0 File Offset: 0x000345E0
		public override void Broadcast(Packet packet)
		{
			this._sendBuffer.Reset();
			byte b = (byte)((Channel)15 & packet.Channel);
			b |= 128;
			this._sendBuffer.WriteByte(b);
			this._sendBuffer.WriteBuffer(packet.Data);
			this._socket.SendBinary(this._sendBuffer);
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x0003643C File Offset: 0x0003463C
		private void OnSocketError(string error)
		{
			Debug.LogError("Socket error!: " + error, new object[0]);
			this._deferred.Defer(new Action<string>(base.DispatchError), new object[] { error });
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x00036478 File Offset: 0x00034678
		private void OnSocketConnect()
		{
			Debug.Log("NetworkWS: Connected", new object[0]);
			this._deferred.Defer(new Action(base.DispatchConnect), new object[0]);
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x000364A8 File Offset: 0x000346A8
		private void OnSocketReceive(byte[] data)
		{
			try
			{
				Buffer buffer = new Buffer(data, false);
				byte b = buffer.ReadByte();
				byte b2 = b & 15;
				uint num = 0U;
				if ((b & 64) != 0)
				{
					num = buffer.ReadUInt32LE();
				}
				Buffer buffer2 = buffer.Remaining();
				Packet packet = new Packet((Channel)b2, buffer2);
				this._deferred.Defer(new Action<uint, Packet>(base.DispatchReceive), new object[] { num, packet });
			}
			catch (Exception ex)
			{
				this._deferred.Defer(new Action<string>(base.DispatchError), new object[] { "error occured decoding packet : " + ex.ToString() });
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000C73 RID: 3187 RVA: 0x00036574 File Offset: 0x00034774
		public override NetworkStats Stats
		{
			get
			{
				return default(NetworkStats);
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000C74 RID: 3188 RVA: 0x0003658C File Offset: 0x0003478C
		public override bool IsLocal
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000708 RID: 1800
		private WebSocket _socket;

		// Token: 0x04000709 RID: 1801
		private Deferred _deferred;

		// Token: 0x0400070A RID: 1802
		private Buffer _sendBuffer;

		// Token: 0x0200019F RID: 415
		private enum PacketMask
		{
			// Token: 0x0400070C RID: 1804
			None,
			// Token: 0x0400070D RID: 1805
			Broadcast = 128,
			// Token: 0x0400070E RID: 1806
			Player = 64,
			// Token: 0x0400070F RID: 1807
			Channel = 15
		}
	}
}
