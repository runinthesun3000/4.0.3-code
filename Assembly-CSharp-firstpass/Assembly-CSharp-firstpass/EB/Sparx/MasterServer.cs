using System;

namespace EB.Sparx
{
	// Token: 0x020001A1 RID: 417
	public class MasterServer
	{
		// Token: 0x06000C82 RID: 3202 RVA: 0x000366D4 File Offset: 0x000348D4
		public MasterServer(object data)
		{
			this.EndPoint = Dot.String("endpoint", data, string.Empty);
			this.Token = Dot.String("token", data, string.Empty);
			this.Name = Dot.String("name", data, string.Empty);
			this.PingPort = Dot.Integer("pingPort", data, 0);
			this.Ping = 0;
			if (!string.IsNullOrEmpty(this.EndPoint))
			{
				this.Hostname = new Uri(this.EndPoint).Host;
			}
			this.Games = new MasterServerGame[0];
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x00036774 File Offset: 0x00034974
		// (set) Token: 0x06000C84 RID: 3204 RVA: 0x0003677C File Offset: 0x0003497C
		public string EndPoint { get; private set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x00036788 File Offset: 0x00034988
		// (set) Token: 0x06000C86 RID: 3206 RVA: 0x00036790 File Offset: 0x00034990
		public string Token { get; private set; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x0003679C File Offset: 0x0003499C
		// (set) Token: 0x06000C88 RID: 3208 RVA: 0x000367A4 File Offset: 0x000349A4
		public string Name { get; private set; }

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000C89 RID: 3209 RVA: 0x000367B0 File Offset: 0x000349B0
		// (set) Token: 0x06000C8A RID: 3210 RVA: 0x000367B8 File Offset: 0x000349B8
		public string Hostname { get; private set; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000C8B RID: 3211 RVA: 0x000367C4 File Offset: 0x000349C4
		// (set) Token: 0x06000C8C RID: 3212 RVA: 0x000367CC File Offset: 0x000349CC
		public int PingPort { get; set; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x000367D8 File Offset: 0x000349D8
		// (set) Token: 0x06000C8E RID: 3214 RVA: 0x000367E0 File Offset: 0x000349E0
		public int Ping { get; set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000C8F RID: 3215 RVA: 0x000367EC File Offset: 0x000349EC
		public bool Down
		{
			get
			{
				return this.Ping < 0;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x000367F8 File Offset: 0x000349F8
		// (set) Token: 0x06000C91 RID: 3217 RVA: 0x00036800 File Offset: 0x00034A00
		public MasterServerGame[] Games { get; set; }

		// Token: 0x06000C92 RID: 3218 RVA: 0x0003680C File Offset: 0x00034A0C
		public EndPoint CreateEndPoint()
		{
			return EndPointFactory.Create(this.EndPoint, new EndPointOptions
			{
				Key = Encoding.GetBytes(this.Token),
				Protocol = "io.sparx.master-client",
				ActivityTimeout = 30000
			});
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x00036858 File Offset: 0x00034A58
		public override bool Equals(object obj)
		{
			if (obj is MasterServer)
			{
				MasterServer masterServer = (MasterServer)obj;
				if (masterServer.EndPoint == this.EndPoint)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x00036890 File Offset: 0x00034A90
		public int CompareTo(MasterServer other)
		{
			if (this.Down != other.Down)
			{
				return (!this.Down) ? (-1) : 1;
			}
			if (this.Ping != other.Ping)
			{
				return (this.Ping >= other.Ping) ? 1 : (-1);
			}
			return 0;
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x000368EC File Offset: 0x00034AEC
		public override int GetHashCode()
		{
			return this.EndPoint.GetHashCode();
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x000368FC File Offset: 0x00034AFC
		public override string ToString()
		{
			return Debug.Format("[MasterServer: EndPoint={0}, Players={1}, Name={2}, Ping={3}]", new object[] { this.EndPoint, this.PlayerCount, this.Name, this.Ping });
		}

		// Token: 0x04000714 RID: 1812
		public int GameCount;

		// Token: 0x04000715 RID: 1813
		public int PlayerCount;
	}
}
