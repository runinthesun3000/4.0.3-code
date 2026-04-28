using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000152 RID: 338
	public class GachaManager : SubSystem, Updatable
	{
		// Token: 0x060009B4 RID: 2484 RVA: 0x0002D9C0 File Offset: 0x0002BBC0
		public int GetTokenCount(string box)
		{
			int num = 0;
			if (!this._tokens.TryGetValue(box, out num))
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x0002D9E8 File Offset: 0x0002BBE8
		public GachaSet GetGachaSet(string name)
		{
			GachaSet gachaSet = null;
			if (!this._sets.TryGetValue(name, out gachaSet))
			{
				gachaSet = null;
			}
			return gachaSet;
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x0002DA10 File Offset: 0x0002BC10
		public void PickFromBox(string group, string setName, string box, string payment, Action<string, GachaPickResult> onComplete)
		{
			GachaSet gachaSet = null;
			if (this._sets.TryGetValue(group, out gachaSet))
			{
				if (gachaSet.Name != setName)
				{
					gachaSet = null;
				}
			}
			else
			{
				gachaSet = null;
			}
			if (gachaSet != null)
			{
				this._api.PickFromBox(group, gachaSet.Version, gachaSet.Name, box, payment, delegate(string error, Hashtable data)
				{
					if (data != null)
					{
						GachaPickResult gachaPickResult = new GachaPickResult(data);
						if (gachaPickResult.Items.Length > 0)
						{
							if (payment == "token")
							{
								int num = Dot.Integer("balance", data, -1);
								if (num != -1)
								{
									this._tokens[box] = num;
								}
							}
							onComplete(null, gachaPickResult);
						}
						else
						{
							string text2 = ((error == null) ? string.Format("Couldn't afford the Gacha Spin {0}-{1}", box, payment) : error);
							Debug.LogError(text2, new object[0]);
							onComplete(text2, null);
						}
					}
					else
					{
						Debug.LogError("Server responded with error to Gacha Pick: '{0}'", new object[] { error });
						onComplete(error, null);
					}
				});
			}
			else
			{
				string text = string.Format("Requested a pick on an unknown set: {0}", setName);
				Debug.LogError(text, new object[0]);
				onComplete(text, null);
			}
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x0002DAD0 File Offset: 0x0002BCD0
		public void Sync(Action<Dictionary<string, int>> onComplete)
		{
			this._api.SyncTokens(delegate(string error, ArrayList data)
			{
				this.OnSyncTokens(error, data);
				if (onComplete != null)
				{
					onComplete(this._tokens);
				}
			});
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x0002DB08 File Offset: 0x0002BD08
		public override void Initialize(Config config)
		{
			this._config = config.GachaConfig;
			this._api = new GachaAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060009B9 RID: 2489 RVA: 0x0002DB38 File Offset: 0x0002BD38
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x0002DB3C File Offset: 0x0002BD3C
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("gacha", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				Hashtable hashtable2 = Dot.Object("sets", hashtable, null);
				if (hashtable2 != null)
				{
					this.OnFetchSets(null, hashtable2);
				}
				else
				{
					this._api.FetchSets(this._config.Groups, new Action<string, Hashtable>(this.OnFetchSets));
				}
				ArrayList arrayList = Dot.Array("tokens", hashtable, null);
				if (arrayList != null)
				{
					this.OnSyncTokens(null, arrayList);
				}
				else
				{
					this.Sync(null);
				}
			}
			else
			{
				this.Sync(delegate(Dictionary<string, int> tokens)
				{
				});
				this._api.FetchSets(this._config.Groups, new Action<string, Hashtable>(this.OnFetchSets));
			}
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x0002DC20 File Offset: 0x0002BE20
		public void Update()
		{
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x0002DC24 File Offset: 0x0002BE24
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x0002DC28 File Offset: 0x0002BE28
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (GachaManager.<>f__switch$map5 == null)
				{
					GachaManager.<>f__switch$map5 = new Dictionary<string, int>(1) { { "sync", 0 } };
				}
				int num;
				if (GachaManager.<>f__switch$map5.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						this.Sync(null);
					}
				}
			}
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x0002DC94 File Offset: 0x0002BE94
		private void OnSyncTokens(string error, ArrayList data)
		{
			if (data != null)
			{
				foreach (object obj in data)
				{
					Hashtable hashtable = (Hashtable)obj;
					string text = Dot.String("token", hashtable, string.Empty);
					int num = Dot.Integer("count", hashtable, 0);
					if (text.Length > 0)
					{
						this._tokens[text] = num;
					}
				}
				this._initialTokensComplete = true;
				if (base.State == SubSystemState.Connecting && this._initialTokensComplete && this._setsComplete)
				{
					base.State = SubSystemState.Connected;
				}
			}
			else
			{
				Debug.LogError("Problem getting tokens in Sync. Error:{0}", new object[] { error });
			}
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x0002DD80 File Offset: 0x0002BF80
		private void OnFetchSets(string error, Hashtable data)
		{
			if (string.IsNullOrEmpty(error))
			{
				if (data != null)
				{
					foreach (string text in this._config.Groups)
					{
						Hashtable hashtable = data[text] as Hashtable;
						if (hashtable != null)
						{
							GachaSet gachaSet = new GachaSet(hashtable);
							if (gachaSet.IsValid)
							{
								this._sets[text] = gachaSet;
							}
							else
							{
								Debug.LogError("GachaManager.OnSetFetch Group {0} was inproperly formatted from the server", new object[] { text });
								base.State = SubSystemState.Error;
							}
						}
					}
				}
				this._setsComplete = true;
			}
			else
			{
				Debug.LogError("GachaManager.OnFetchSets got Error:{0}", new object[] { error });
				base.State = SubSystemState.Error;
			}
			if (base.State == SubSystemState.Connecting && this._initialTokensComplete && this._setsComplete)
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x040005C8 RID: 1480
		private GachaConfig _config = new GachaConfig();

		// Token: 0x040005C9 RID: 1481
		private GachaAPI _api;

		// Token: 0x040005CA RID: 1482
		private Dictionary<string, GachaSet> _sets = new Dictionary<string, GachaSet>();

		// Token: 0x040005CB RID: 1483
		private bool _initialTokensComplete;

		// Token: 0x040005CC RID: 1484
		private bool _setsComplete;

		// Token: 0x040005CD RID: 1485
		private Dictionary<string, int> _tokens = new Dictionary<string, int>();
	}
}
