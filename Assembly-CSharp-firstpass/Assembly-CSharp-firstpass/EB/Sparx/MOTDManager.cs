using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200016F RID: 367
	public class MOTDManager : SubSystem, Updatable
	{
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000AB1 RID: 2737 RVA: 0x000310D0 File Offset: 0x0002F2D0
		public bool IsActive
		{
			get
			{
				return this._status.Active;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000AB2 RID: 2738 RVA: 0x000310E0 File Offset: 0x0002F2E0
		public string Url
		{
			get
			{
				string text = this._status.Url;
				if (!this._config.UseSecureEndpoint)
				{
					text = text.Replace("https://", "http://");
				}
				return text;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x0003111C File Offset: 0x0002F31C
		public List<MOTDTemplate> Templates
		{
			get
			{
				return this._status.Templates;
			}
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0003112C File Offset: 0x0002F32C
		public void Sync(Action<bool, string> cb)
		{
			this._api.FetchStatus(this._config.TemplatesWithStatus, delegate(string error, Hashtable data)
			{
				this.OnFetchStatus(error, data);
				cb(this.IsActive, this.Url);
			});
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00031170 File Offset: 0x0002F370
		private void OnFetchStatus(string error, Hashtable data)
		{
			this._status = new MOTDStatus(data);
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x00031180 File Offset: 0x0002F380
		public override void Initialize(Config config)
		{
			this._config = config.MOTDConfig;
			this._api = new MOTDAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x000311B0 File Offset: 0x0002F3B0
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x000311B4 File Offset: 0x0002F3B4
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("motd", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnFetchStatus(null, hashtable);
				base.State = SubSystemState.Connected;
			}
			else
			{
				this.Sync(delegate(bool active, string url)
				{
					base.State = SubSystemState.Connected;
				});
			}
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x0003120C File Offset: 0x0002F40C
		public void Update()
		{
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00031210 File Offset: 0x0002F410
		public override void Disconnect(bool isLogout)
		{
			this._status = new MOTDStatus(null);
		}

		// Token: 0x0400064F RID: 1615
		private MOTDConfig _config;

		// Token: 0x04000650 RID: 1616
		private MOTDAPI _api;

		// Token: 0x04000651 RID: 1617
		private MOTDStatus _status = new MOTDStatus(null);
	}
}
