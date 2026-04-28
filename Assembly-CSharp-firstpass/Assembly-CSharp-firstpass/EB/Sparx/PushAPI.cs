using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200012A RID: 298
	public class PushAPI
	{
		// Token: 0x06000841 RID: 2113 RVA: 0x00029450 File Offset: 0x00027650
		public PushAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x00029460 File Offset: 0x00027660
		public void GetPushToken(Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/push/token");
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

		// Token: 0x06000843 RID: 2115 RVA: 0x000294A4 File Offset: 0x000276A4
		public void SetApplePushToken(string token, Action<string> callback)
		{
			Request request = this._api.Post("/push/apple");
			request.AddData("token", token);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null);
				}
				else
				{
					callback(result.localizedError);
				}
			});
		}

		// Token: 0x0400052F RID: 1327
		private EndPoint _api;
	}
}
