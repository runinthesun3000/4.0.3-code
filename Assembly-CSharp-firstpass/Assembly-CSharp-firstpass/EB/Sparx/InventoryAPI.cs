using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000124 RID: 292
	public class InventoryAPI
	{
		// Token: 0x06000819 RID: 2073 RVA: 0x00028548 File Offset: 0x00026748
		public InventoryAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x00028558 File Offset: 0x00026758
		public int Sync(Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Sync(callback));
			return next;
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x0002857C File Offset: 0x0002677C
		public int Add(Hashtable items, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("add", items, -1, callback));
			return next;
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x000285A8 File Offset: 0x000267A8
		public int Use(Hashtable items, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("use", items, -1, callback));
			return next;
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x000285D4 File Offset: 0x000267D4
		public int Purchase(Hashtable items, int cost, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("purchase", items, cost, callback));
			return next;
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00028600 File Offset: 0x00026800
		public bool IsDone(int id)
		{
			return id < this._done;
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x0002860C File Offset: 0x0002680C
		public Coroutine Wait(int id)
		{
			return Coroutines.Run(this._Wait(id));
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x0002861C File Offset: 0x0002681C
		private IEnumerator _Wait(int id)
		{
			while (!this.IsDone(id))
			{
				yield return 1;
			}
			yield break;
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00028648 File Offset: 0x00026848
		private IEnumerator _Sync(Action<int, string, Hashtable> callback)
		{
			int id = this._next++;
			while (id != this._done)
			{
				yield return 1;
			}
			Request request = this._api.Get("/inventory");
			this._api.Service(request, delegate(Response result)
			{
				this._done++;
				if (result.sucessful)
				{
					callback(result.id, null, result.hashtable);
				}
				else
				{
					callback(result.id, result.localizedError, null);
				}
			});
			yield break;
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x00028674 File Offset: 0x00026874
		private IEnumerator _Call(string type, Hashtable items, int cost, Action<int, string, Hashtable> callback)
		{
			int id = this._next++;
			while (id != this._done)
			{
				yield return 1;
			}
			string nonce = Nonce.Generate();
			Request request = this._api.Post("/inventory/" + type);
			if (cost >= 0)
			{
				request.AddData("cost", cost);
			}
			if (items != null)
			{
				request.AddData("items", items);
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

		// Token: 0x04000520 RID: 1312
		private EndPoint _api;

		// Token: 0x04000521 RID: 1313
		private int _next;

		// Token: 0x04000522 RID: 1314
		private int _done;
	}
}
