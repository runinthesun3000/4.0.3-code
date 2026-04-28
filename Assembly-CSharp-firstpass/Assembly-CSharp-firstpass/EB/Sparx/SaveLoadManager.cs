using System;
using System.Collections;
using System.Collections.Generic;
using EB.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000181 RID: 385
	public class SaveLoadManager : SubSystem, Updatable
	{
		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x000327D0 File Offset: 0x000309D0
		public bool UpdateOffline
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000B62 RID: 2914 RVA: 0x000327D4 File Offset: 0x000309D4
		public Id LoadedId
		{
			get
			{
				if (this._loadedId != null)
				{
					return this._loadedId;
				}
				return base.Hub.LoginManager.LocalUserId;
			}
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0003280C File Offset: 0x00030A0C
		public void Register(ISaveLoadInterface obj)
		{
			this.Unregister(obj);
			this._saveMap.Add(obj);
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x00032824 File Offset: 0x00030A24
		public void Unregister(ISaveLoadInterface obj)
		{
			this._saveMap.Remove(obj);
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x00032834 File Offset: 0x00030A34
		public void Update()
		{
			if (this.IsSaving || this.IsLoading)
			{
				return;
			}
			if (this._saves.Count > 0)
			{
				this._saveDelay -= Time.deltaTime;
				if (this._saveDelay > 0f)
				{
					return;
				}
				Id localUserId = base.Hub.LoginManager.LocalUserId;
				if (localUserId == this._loadedId)
				{
					base.StartCoroutine(this.DoSave(this._saves.Dequeue()));
					return;
				}
				Debug.LogError("Cant save because we havent loaded yet!", new object[0]);
			}
			if (this._doLoad)
			{
				this._doLoad = false;
				base.StartCoroutine(this.DoLoad(this._loadId ?? base.Hub.LoginManager.LocalUserId));
				return;
			}
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x00032914 File Offset: 0x00030B14
		public Coroutine Save(params ISaveLoadInterface[] saveLoad)
		{
			return this._SaveInternal(saveLoad);
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x00032920 File Offset: 0x00030B20
		public void Load(Id userId, bool ignoreLoginData = false)
		{
			this._doLoad = true;
			this._ignoreLoginData = ignoreLoginData;
			this._loadId = userId;
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x00032938 File Offset: 0x00030B38
		public override void Async(string message, object options)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (SaveLoadManager.<>f__switch$map8 == null)
				{
					SaveLoadManager.<>f__switch$map8 = new Dictionary<string, int>(2)
					{
						{ "save", 0 },
						{ "load", 1 }
					};
				}
				int num;
				if (SaveLoadManager.<>f__switch$map8.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						this.Save(null);
						return;
					}
					if (num == 1)
					{
						this.Load(base.Hub.LoginManager.LocalUserId, true);
						return;
					}
				}
			}
			Debug.LogError(string.Concat(new object[] { "SaveLoadManager > Unknown Async Message: ", message, " -> ", options }), new object[0]);
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x00032A04 File Offset: 0x00030C04
		public Coroutine LoadSingle(Id userId, ISaveLoadInterface loader)
		{
			return base.StartCoroutine(this.DoLoadSingle(userId, loader));
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x00032A14 File Offset: 0x00030C14
		public Coroutine _SaveInternal(ISaveLoadInterface[] saveLoad)
		{
			if (saveLoad == null || saveLoad.Length == 0)
			{
				Debug.Log("Full Save Requested", new object[0]);
				saveLoad = this._saveMap.ToArray();
			}
			SaveLoadManager.SaveInfo saveInfo;
			if (this._saves.Count > 0)
			{
				saveInfo = this._saves.Peek();
			}
			else
			{
				saveInfo = new SaveLoadManager.SaveInfo();
				saveInfo.id = this._nextSaveId++;
				this._saves.Enqueue(saveInfo);
			}
			this._saveDelay = this._config.SaveDelay;
			saveInfo.Add(saveLoad);
			return this.Wait(saveInfo.id);
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x00032AC0 File Offset: 0x00030CC0
		public Coroutine Wait(int saveId)
		{
			return base.StartCoroutine(this.DoWait(saveId));
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x00032AD0 File Offset: 0x00030CD0
		private IEnumerator DoWait(int saveId)
		{
			while (this._doneSaveId < saveId)
			{
				yield return this._waiter;
			}
			yield break;
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x00032AFC File Offset: 0x00030CFC
		private IEnumerator DoLoadSingle(Id userId, ISaveLoadInterface loader)
		{
			bool complete = false;
			base.Hub.DataManager.Load(userId, loader.Key, delegate(string err, Data result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					base.Hub.FatalError(err ?? "Failed to load data");
					complete = true;
					return;
				}
			}, this._ignoreLoginData);
			while (!complete)
			{
				yield return 1;
			}
			Data data = base.Hub.DataManager.GetData(userId);
			object obj = data.data[loader.Key];
			Hashtable value = obj as Hashtable;
			if (value == null)
			{
				value = new Hashtable();
			}
			yield return base.StartCoroutine(loader.Load(userId, value));
			yield return base.StartCoroutine(loader.PostLoad(userId));
			this._ignoreLoginData = false;
			yield break;
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x00032B34 File Offset: 0x00030D34
		private IEnumerator DoSave(SaveLoadManager.SaveInfo info)
		{
			this.IsSaving = true;
			Debug.Log("Do Save: " + info, new object[0]);
			Id userId = base.Hub.LoginManager.LocalUserId;
			Hashtable master = new Hashtable();
			for (int i = 0; i < info.interfaces.Count; i++)
			{
				ISaveLoadInterface saveLoad = info.interfaces[i];
				Hashtable data = new Hashtable();
				yield return base.StartCoroutine(saveLoad.Save(userId, data));
				master[saveLoad.Key] = data;
			}
			master["version"] = SaveLoadManager.Version.ToString();
			master["platform"] = Application.platform.ToString();
			bool complete = false;
			base.Hub.DataManager.Save(userId, master, delegate(string error)
			{
				if (!string.IsNullOrEmpty(error))
				{
					base.Hub.FatalError(error);
				}
				complete = true;
			});
			while (!complete)
			{
				yield return 1;
			}
			this.IsSaving = false;
			this._doneSaveId++;
			yield break;
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x00032B60 File Offset: 0x00030D60
		public Coroutine DebugClear()
		{
			return base.StartCoroutine(this.DoDebugClear());
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x00032B70 File Offset: 0x00030D70
		private IEnumerator DoDebugClear()
		{
			Hashtable tmp = new Hashtable();
			foreach (ISaveLoadInterface saveload in this._saveMap)
			{
				tmp[saveload.Key] = new Hashtable();
			}
			tmp["version"] = 0;
			bool complete = false;
			base.Hub.DataManager.Save(base.Hub.LoginManager.LocalUserId, tmp, delegate(string obj)
			{
				complete = true;
			});
			while (!complete)
			{
				yield return 1;
			}
			yield break;
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x00032B8C File Offset: 0x00030D8C
		private int GetVersion(IDictionary data)
		{
			if (data == null)
			{
				return 0;
			}
			object obj = data["version"];
			if (obj != null)
			{
				int num = 0;
				if (int.TryParse(obj.ToString(), out num))
				{
					return num;
				}
			}
			return SaveLoadManager.Version;
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x00032BD0 File Offset: 0x00030DD0
		private IEnumerator DoLoad(Id userId)
		{
			this.IsLoading = true;
			bool complete = false;
			base.Hub.DataManager.Load(userId, string.Empty, delegate(string err, Data res)
			{
				if (!string.IsNullOrEmpty(err))
				{
					base.Hub.FatalError(err);
				}
				complete = true;
			}, this._ignoreLoginData);
			while (!complete)
			{
				yield return 1;
			}
			this._loadedId = userId;
			IDictionary master = base.Hub.DataManager.GetData(userId).data;
			if (this.GetVersion(master) != SaveLoadManager.Version)
			{
				Debug.Log("Version Mismatch, defaulting data!!", new object[0]);
				master = new Hashtable();
			}
			for (int i = 0; i < this._saveMap.Count; i++)
			{
				ISaveLoadInterface saveLoad = this._saveMap[i];
				object obj = master[saveLoad.Key];
				Hashtable data = obj as Hashtable;
				if (data == null)
				{
					data = new Hashtable();
				}
				yield return base.StartCoroutine(saveLoad.Load(userId, data));
			}
			for (int j = 0; j < this._saveMap.Count; j++)
			{
				ISaveLoadInterface saveLoad2 = this._saveMap[j];
				yield return base.StartCoroutine(saveLoad2.PostLoad(userId));
			}
			if (userId == base.Hub.LoginManager.LocalUserId)
			{
				Hashtable saveData = new Hashtable();
				for (int k = 0; k < this._saveMap.Count; k++)
				{
					ISaveLoadInterface saveLoad3 = this._saveMap[k];
					if (saveLoad3.PostLoadSaveRequired)
					{
						Debug.LogWarning("PostLoadSave: " + saveLoad3.Key, new object[0]);
						Hashtable data2 = new Hashtable();
						yield return base.StartCoroutine(saveLoad3.Save(userId, data2));
						saveData[saveLoad3.Key] = data2;
					}
				}
				if (saveData.Count > 0)
				{
					Debug.Log("Handling post load save", new object[0]);
					complete = false;
					base.Hub.DataManager.Save(userId, saveData, delegate(string error)
					{
						complete = true;
					});
					while (!complete)
					{
						yield return 1;
					}
				}
				base.State = SubSystemState.Connected;
			}
			this.IsLoading = false;
			SaveLoadManager.IsReady = true;
			this._ignoreLoginData = false;
			yield break;
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x00032BFC File Offset: 0x00030DFC
		public override void Connect()
		{
			base.State = SubSystemState.Connecting;
			this.Load(base.Hub.LoginManager.LocalUserId, false);
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x00032C28 File Offset: 0x00030E28
		public override void Initialize(Config config)
		{
			this._config = config.SaveLoadConfig;
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x00032C38 File Offset: 0x00030E38
		public override void Disconnect(bool isLogout)
		{
			base.State = SubSystemState.Disconnected;
			this._loadedId = Id.Null;
			this._saves.Clear();
		}

		// Token: 0x04000685 RID: 1669
		private const string kVersionKey = "version";

		// Token: 0x04000686 RID: 1670
		public static int Version = 1;

		// Token: 0x04000687 RID: 1671
		private List<ISaveLoadInterface> _saveMap = new List<ISaveLoadInterface>();

		// Token: 0x04000688 RID: 1672
		private SaveLoadManagerConfig _config;

		// Token: 0x04000689 RID: 1673
		private bool _doLoad;

		// Token: 0x0400068A RID: 1674
		private bool _ignoreLoginData;

		// Token: 0x0400068B RID: 1675
		private Id _loadId = Id.Null;

		// Token: 0x0400068C RID: 1676
		private Id _loadedId;

		// Token: 0x0400068D RID: 1677
		private float _saveDelay;

		// Token: 0x0400068E RID: 1678
		public bool IsLoading;

		// Token: 0x0400068F RID: 1679
		public bool IsSaving;

		// Token: 0x04000690 RID: 1680
		public bool IsError;

		// Token: 0x04000691 RID: 1681
		public static bool IsReady;

		// Token: 0x04000692 RID: 1682
		private EB.Collections.Queue<SaveLoadManager.SaveInfo> _saves = new EB.Collections.Queue<SaveLoadManager.SaveInfo>();

		// Token: 0x04000693 RID: 1683
		private int _nextSaveId = 1;

		// Token: 0x04000694 RID: 1684
		private int _doneSaveId;

		// Token: 0x04000695 RID: 1685
		private WaitForFixedUpdate _waiter = new WaitForFixedUpdate();

		// Token: 0x02000182 RID: 386
		private class SaveInfo
		{
			// Token: 0x06000B77 RID: 2935 RVA: 0x00032C6C File Offset: 0x00030E6C
			public void Add(ISaveLoadInterface[] other)
			{
				foreach (ISaveLoadInterface saveLoadInterface in other)
				{
					if (!this.interfaces.Contains(saveLoadInterface))
					{
						this.interfaces.Add(saveLoadInterface);
					}
				}
			}

			// Token: 0x06000B78 RID: 2936 RVA: 0x00032CB0 File Offset: 0x00030EB0
			public override string ToString()
			{
				string text = string.Empty;
				for (int i = 0; i < this.interfaces.Count; i++)
				{
					text = text + this.interfaces[i].Key + ",";
				}
				return text;
			}

			// Token: 0x04000697 RID: 1687
			public int id;

			// Token: 0x04000698 RID: 1688
			public List<ISaveLoadInterface> interfaces = new List<ISaveLoadInterface>();
		}
	}
}
