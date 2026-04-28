using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200011F RID: 287
	public class DataAPI
	{
		// Token: 0x060007FB RID: 2043 RVA: 0x00027B78 File Offset: 0x00025D78
		public DataAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x00027B88 File Offset: 0x00025D88
		public void Load(Id userId, string key, Action<string, Hashtable> callback)
		{
			Request request = this._api.Get(string.Format("/ds/{0}/{1}", userId, key));
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
					return;
				}
				callback(result.localizedError, null);
			});
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x00027BD4 File Offset: 0x00025DD4
		public void Save(Id userId, Hashtable data, Action<string> callback)
		{
			Request request = this._api.Post(string.Format("/ds/{0}", userId));
			request.AddData("data", data);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null);
					return;
				}
				callback(result.localizedError);
			});
		}

		// Token: 0x04000518 RID: 1304
		private EndPoint _api;
	}
}
