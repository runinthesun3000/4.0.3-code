using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000121 RID: 289
	public class GachaAPI
	{
		// Token: 0x06000804 RID: 2052 RVA: 0x00027DF0 File Offset: 0x00025FF0
		public GachaAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x00027E08 File Offset: 0x00026008
		public void FetchSets(string[] groups, Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/gacha/getSet");
			request.numRetries = 3;
			request.AddData("groups", string.Join(",", groups));
			request.AddData("api", this.GachaAPIVersion);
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

		// Token: 0x06000806 RID: 2054 RVA: 0x00027E80 File Offset: 0x00026080
		public void PickFromBox(string group, string version, string set, string box, string payment, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/gacha/pick");
			request.AddData("group", group);
			request.AddData("api", this.GachaAPIVersion);
			request.AddData("version", version);
			request.AddData("set", set);
			request.AddData("box", box);
			request.AddData("payment", payment);
			request.AddData("nonce", Nonce.Generate());
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					Debug.Log("PickFromBox Error: {0}", new object[] { result.localizedError });
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x00027F2C File Offset: 0x0002612C
		public void SyncTokens(Action<string, ArrayList> callback)
		{
			Request request = this._api.Get("/gacha/getTokens");
			request.AddData("api", this.GachaAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.arrayList);
				}
				else
				{
					Debug.Log("SyncTokens Error: {0}", new object[] { result.localizedError });
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x00027F88 File Offset: 0x00026188
		public void GetLiveHash(Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/gacha/getTimestamp");
			request.AddData("api", this.GachaAPIVersion);
			request.numRetries = 3;
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					Debug.Log("Timestamp Error: {0}", new object[] { result.localizedError });
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x0400051B RID: 1307
		private readonly int GachaAPIVersion = 5;

		// Token: 0x0400051C RID: 1308
		private EndPoint _api;
	}
}
