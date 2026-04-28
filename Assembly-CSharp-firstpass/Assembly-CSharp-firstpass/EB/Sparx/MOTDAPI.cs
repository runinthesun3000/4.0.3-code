using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000128 RID: 296
	public class MOTDAPI
	{
		// Token: 0x0600083B RID: 2107 RVA: 0x000291F4 File Offset: 0x000273F4
		public MOTDAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x0002920C File Offset: 0x0002740C
		public void FetchStatus(bool templates, Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/motd/status");
			request.AddData("api", this.MOTDAPIVersion);
			request.AddData("templates", templates);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x0400052B RID: 1323
		private readonly int MOTDAPIVersion = 1;

		// Token: 0x0400052C RID: 1324
		private EndPoint _api;
	}
}
