using System;

namespace EB
{
	// Token: 0x02000098 RID: 152
	public class Uri
	{
		// Token: 0x06000512 RID: 1298 RVA: 0x00018D6C File Offset: 0x00016F6C
		public Uri(string url)
		{
			this.Parse(url);
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00018D88 File Offset: 0x00016F88
		public Uri()
		{
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x00018D9C File Offset: 0x00016F9C
		public string Protocol
		{
			get
			{
				return this.GetComponent(Uri.Component.Protocol, string.Empty);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x00018DAC File Offset: 0x00016FAC
		public string Scheme
		{
			get
			{
				return this.GetComponent(Uri.Component.Protocol, string.Empty);
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x00018DBC File Offset: 0x00016FBC
		public string User
		{
			get
			{
				return this.GetComponent(Uri.Component.User, string.Empty);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x00018DCC File Offset: 0x00016FCC
		public string Password
		{
			get
			{
				return this.GetComponent(Uri.Component.Password, string.Empty);
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x00018DDC File Offset: 0x00016FDC
		public string Host
		{
			get
			{
				return this.GetComponent(Uri.Component.Host, string.Empty);
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x00018DEC File Offset: 0x00016FEC
		public string Query
		{
			get
			{
				return this.GetComponent(Uri.Component.Query, string.Empty);
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x00018DFC File Offset: 0x00016FFC
		public string Path
		{
			get
			{
				return this.GetComponent(Uri.Component.Path, "/");
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x00018E0C File Offset: 0x0001700C
		public int Port
		{
			get
			{
				return int.Parse(this.GetComponent(Uri.Component.Port, this.GetDefaultPort().ToString()));
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x00018E34 File Offset: 0x00017034
		public string HostAndPort
		{
			get
			{
				string text = this.Host;
				if (this.Port != this.GetDefaultPort())
				{
					text = text + ":" + this.Port;
				}
				return text;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x00018E74 File Offset: 0x00017074
		public string PathAndQuery
		{
			get
			{
				string text = this.Path;
				if (!string.IsNullOrEmpty(this.Query))
				{
					text = text + '?' + this.Query;
				}
				return text;
			}
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00018EB0 File Offset: 0x000170B0
		public bool Parse(string url)
		{
			this.SetComponent(Uri.Component.Original, url);
			int num = url.IndexOf(':');
			if (num <= 0)
			{
				return false;
			}
			string text = url.Substring(0, num);
			this.SetComponent(Uri.Component.Protocol, text);
			url = url.Substring(num);
			if (!url.StartsWith("://"))
			{
				return false;
			}
			url = url.Substring(3);
			if (this.Scheme.Equals("file"))
			{
				num = url.IndexOf(":/");
				if (num > 0)
				{
					url = url.Substring(num + 1);
				}
			}
			int num2 = url.IndexOf('/');
			int num3 = url.IndexOf('@');
			if (num3 >= 0 && (num2 < 0 || num2 > num3))
			{
				string text2 = url.Substring(0, num3);
				url = url.Substring(num3 + 1);
				num = text2.IndexOf(':');
				if (num >= 0)
				{
					this.SetComponent(Uri.Component.User, text2.Substring(0, num));
					this.SetComponent(Uri.Component.User, text2.Substring(num + 1));
				}
				else
				{
					this.SetComponent(Uri.Component.User, text2);
				}
			}
			num = url.IndexOfAny(new char[] { '/', '?', ':' });
			if (num < 0)
			{
				this.SetComponent(Uri.Component.Host, url);
			}
			else
			{
				this.SetComponent(Uri.Component.Host, url.Substring(0, num));
				char c = url[num];
				url = url.Substring(num + 1);
				if (c == ':')
				{
					num = url.IndexOfAny(new char[] { '/', '?' });
					string text3 = string.Empty;
					if (num < 0)
					{
						text3 = url;
						url = string.Empty;
					}
					else
					{
						text3 = url.Substring(0, num);
						url = url.Substring(num + 1);
					}
					int num4 = 0;
					if (!int.TryParse(text3, out num4))
					{
						return false;
					}
					this.SetComponent(Uri.Component.Port, num4.ToString());
				}
				num = url.IndexOf('?');
				if (num < 0)
				{
					this.SetComponent(Uri.Component.Path, "/" + url);
				}
				else
				{
					this.SetComponent(Uri.Component.Path, "/" + url.Substring(0, num));
					this.SetComponent(Uri.Component.Query, url.Substring(num + 1));
				}
			}
			return true;
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x000190D4 File Offset: 0x000172D4
		public int GetDefaultPort()
		{
			string protocol = this.Protocol;
			switch (protocol)
			{
			case "http":
			case "ws":
				return 80;
			case "https":
			case "wss":
				return 443;
			case "ssh":
				return 22;
			case "ftp":
				return 21;
			}
			return 0;
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0001918C File Offset: 0x0001738C
		public void Print()
		{
			for (int i = 0; i < this._components.Length; i++)
			{
				Debug.Log("Component {0}:{1}", new object[]
				{
					(Uri.Component)i,
					this._components[i]
				});
			}
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x000191D8 File Offset: 0x000173D8
		public override string ToString()
		{
			string text = this.Protocol + "://";
			if (!string.IsNullOrEmpty(this.User))
			{
				text += this.User;
				if (!string.IsNullOrEmpty(this.Password))
				{
					text = text + ":" + this.Password;
				}
				text += "@";
			}
			text += this.HostAndPort;
			return text + this.PathAndQuery;
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0001925C File Offset: 0x0001745C
		public void SetComponent(Uri.Component c, string value)
		{
			this._components[(int)c] = value;
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00019268 File Offset: 0x00017468
		public string GetComponent(Uri.Component c, string def)
		{
			string text = this._components[(int)c];
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return def;
		}

		// Token: 0x040002CF RID: 719
		private string[] _components = new string[8];

		// Token: 0x02000099 RID: 153
		public enum Component
		{
			// Token: 0x040002D2 RID: 722
			Original,
			// Token: 0x040002D3 RID: 723
			Protocol,
			// Token: 0x040002D4 RID: 724
			User,
			// Token: 0x040002D5 RID: 725
			Password,
			// Token: 0x040002D6 RID: 726
			Host,
			// Token: 0x040002D7 RID: 727
			Port,
			// Token: 0x040002D8 RID: 728
			Path,
			// Token: 0x040002D9 RID: 729
			Query,
			// Token: 0x040002DA RID: 730
			Count
		}
	}
}
