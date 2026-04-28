using System;

namespace EB.Sparx
{
	// Token: 0x0200019B RID: 411
	public abstract class Network : IDisposable
	{
		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06000C46 RID: 3142 RVA: 0x00035DD8 File Offset: 0x00033FD8
		// (remove) Token: 0x06000C47 RID: 3143 RVA: 0x00035DF4 File Offset: 0x00033FF4
		public event Action OnConnect;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06000C48 RID: 3144 RVA: 0x00035E10 File Offset: 0x00034010
		// (remove) Token: 0x06000C49 RID: 3145 RVA: 0x00035E2C File Offset: 0x0003402C
		public event Action<string> OnDisconnect;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06000C4A RID: 3146 RVA: 0x00035E48 File Offset: 0x00034048
		// (remove) Token: 0x06000C4B RID: 3147 RVA: 0x00035E64 File Offset: 0x00034064
		public event Action<string> OnError;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06000C4C RID: 3148 RVA: 0x00035E80 File Offset: 0x00034080
		// (remove) Token: 0x06000C4D RID: 3149 RVA: 0x00035E9C File Offset: 0x0003409C
		public event Action<uint, Packet> OnReceive;

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000C4E RID: 3150
		public abstract NetworkStats Stats { get; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000C4F RID: 3151
		public abstract bool IsLocal { get; }

		// Token: 0x06000C50 RID: 3152
		public abstract void Connect(string url, uint connId);

		// Token: 0x06000C51 RID: 3153
		public abstract void Disconnect(bool now);

		// Token: 0x06000C52 RID: 3154
		public abstract void SendTo(uint playerId, Packet packet);

		// Token: 0x06000C53 RID: 3155
		public abstract void Broadcast(Packet packet);

		// Token: 0x06000C54 RID: 3156
		public abstract void Update();

		// Token: 0x06000C55 RID: 3157 RVA: 0x00035EB8 File Offset: 0x000340B8
		public virtual void Dispose()
		{
			this.OnConnect = null;
			this.OnDisconnect = null;
			this.OnError = null;
			this.OnReceive = null;
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x00035ED8 File Offset: 0x000340D8
		protected void DispatchConnect()
		{
			if (this.OnConnect != null)
			{
				this.OnConnect();
			}
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x00035EF0 File Offset: 0x000340F0
		protected void DispatchDisconnect(string reason)
		{
			if (this.OnDisconnect != null)
			{
				this.OnDisconnect(reason);
			}
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x00035F0C File Offset: 0x0003410C
		protected void DispatchError(string error)
		{
			if (this.OnError != null)
			{
				this.OnError(error);
			}
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x00035F28 File Offset: 0x00034128
		protected void DispatchReceive(uint playerId, Packet packet)
		{
			if (this.OnReceive != null)
			{
				this.OnReceive(playerId, packet);
			}
		}

		// Token: 0x040006FD RID: 1789
		public const uint HostId = 0U;

		// Token: 0x040006FE RID: 1790
		public const uint BroadcastId = 4294967295U;

		// Token: 0x040006FF RID: 1791
		public const uint NpcId = 10U;

		// Token: 0x04000700 RID: 1792
		public const uint NpcIdLast = 20U;
	}
}
