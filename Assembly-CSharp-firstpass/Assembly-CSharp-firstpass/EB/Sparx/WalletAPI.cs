using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200012C RID: 300
	public class WalletAPI
	{
		// Token: 0x06000847 RID: 2119 RVA: 0x000295E4 File Offset: 0x000277E4
		public WalletAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x000295F4 File Offset: 0x000277F4
		public void Fetch(Action<string, Hashtable> callback)
		{
			Coroutines.Run(this._Fetch(callback));
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00029604 File Offset: 0x00027804
		public int Credit(int value, string reason, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("credit", value, reason, callback));
			return next;
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x00029630 File Offset: 0x00027830
		public int Debit(int value, string reason, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("debit", value, reason, callback));
			return next;
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x0002965C File Offset: 0x0002785C
		public void FetchPayouts(string platform, Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/store/payouts");
			request.AddData("platform", platform);
			request.AddData("version", Version.GetVersion());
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

		// Token: 0x0600084C RID: 2124 RVA: 0x000296BC File Offset: 0x000278BC
		public void FetchOfferUrl(string platform, string offerName, Action<string, string> callback)
		{
			Request request = this._api.Get("/store/offerurl");
			request.AddData("offer", offerName);
			request.AddData("platform", platform);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.str);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00029718 File Offset: 0x00027918
		public void VerifyPayout(string platform, Hashtable data, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/store/verify-payout");
			request.AddData("data", data);
			request.AddData("platform", platform);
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

		// Token: 0x0600084E RID: 2126 RVA: 0x00029774 File Offset: 0x00027974
		private IEnumerator _Fetch(Action<string, Hashtable> callback)
		{
			int id = this._next++;
			while (id != this._done)
			{
				yield return 1;
			}
			Request request = this._api.Get("/wallet/balance");
			this._api.Service(request, delegate(Response result)
			{
				this._done++;
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else if (result.error != null && result.error.ToString() == "nsf")
				{
					callback("nsf", null);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
			yield break;
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x000297A0 File Offset: 0x000279A0
		private IEnumerator _Call(string type, int value, string reason, Action<int, string, Hashtable> callback)
		{
			int id = this._next++;
			while (id != this._done)
			{
				yield return 1;
			}
			string nonce = Nonce.Generate();
			Request request = this._api.Post("/wallet/" + type);
			if (value > 0)
			{
				request.AddData("value", value);
			}
			if (!string.IsNullOrEmpty(reason))
			{
				request.AddData("reason", reason);
			}
			request.AddData("nonce", nonce);
			this._api.Service(request, delegate(Response result)
			{
				this._done++;
				if (result.sucessful)
				{
					callback(id, null, result.hashtable);
				}
				else if (result.error != null && result.error.ToString() == "nsf")
				{
					callback(id, "nsf", null);
				}
				else
				{
					callback(id, result.localizedError, null);
				}
			});
			yield break;
		}

		// Token: 0x04000532 RID: 1330
		private EndPoint _api;

		// Token: 0x04000533 RID: 1331
		private int _next;

		// Token: 0x04000534 RID: 1332
		private int _done;
	}
}
