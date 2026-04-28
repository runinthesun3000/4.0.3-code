using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000148 RID: 328
	public class DataManager : Manager
	{
		// Token: 0x06000957 RID: 2391 RVA: 0x0002C698 File Offset: 0x0002A898
		public override void Initialize(Config config)
		{
			this._api = new DataAPI(base.Hub.ApiEndPoint);
			this._data = new Dictionary<Id, Data>();
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0002C6BC File Offset: 0x0002A8BC
		public void ClearOfflineData()
		{
			SecurePrefs.DeleteKey(new string[] { "offline-data" });
			this._data.Clear();
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x0002C6DC File Offset: 0x0002A8DC
		public Data GetData(Id userId)
		{
			Data data;
			if (!this._data.TryGetValue(userId, out data))
			{
				data = new Data(userId);
				this._data.Add(userId, data);
			}
			return data;
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0002C714 File Offset: 0x0002A914
		public void Load(Id userId, string key, Action<string, Data> callback, bool ignoreLoginData)
		{
			if (userId == Id.Offline)
			{
				callback(null, this.GetData(userId));
				return;
			}
			Data data = this.GetData(userId);
			if (userId == base.Hub.LoginManager.LocalUserId && !ignoreLoginData)
			{
				Hashtable hashtable = Dot.Object("ds", base.Hub.LoginManager.LoginData, null);
				if (hashtable != null)
				{
					data.StoreResult(hashtable, true);
					callback(null, data);
					return;
				}
			}
			this._api.Load(userId, key, delegate(string error, Hashtable result)
			{
				if (!string.IsNullOrEmpty(error))
				{
					callback(error, data);
					return;
				}
				bool flag = string.IsNullOrEmpty(key);
				data.StoreResult(result, flag);
				callback(null, data);
			});
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0002C7E8 File Offset: 0x0002A9E8
		public void Save(Id userId, Hashtable obj, Action<string> callback)
		{
			Data data = this.GetData(userId);
			Hashtable hashtable = data.Delta(obj);
			if (hashtable.Count == 0)
			{
				Debug.Log("Nothing to save", new object[0]);
				callback(null);
				return;
			}
			data.StoreResult(obj, false);
			data.Save("offline-data");
			if (base.Hub.State != HubState.Idle && userId != Id.Offline)
			{
				this._api.Save(userId, hashtable, callback);
			}
			else
			{
				callback(string.Empty);
			}
		}

		// Token: 0x040005A0 RID: 1440
		public const string kOfflineDataKey = "offline-data";

		// Token: 0x040005A1 RID: 1441
		private DataAPI _api;

		// Token: 0x040005A2 RID: 1442
		private Dictionary<Id, Data> _data;
	}
}
