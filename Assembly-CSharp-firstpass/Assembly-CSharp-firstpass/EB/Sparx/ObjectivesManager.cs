using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000174 RID: 372
	public class ObjectivesManager : SubSystem, Updatable
	{
		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06000AFD RID: 2813 RVA: 0x000317B8 File Offset: 0x0002F9B8
		// (remove) Token: 0x06000AFE RID: 2814 RVA: 0x000317D4 File Offset: 0x0002F9D4
		public event Action<List<ObjectiveItem>> OnFetchedObjectivesComplete;

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x000317F0 File Offset: 0x0002F9F0
		public List<ObjectiveItem> Objectives
		{
			get
			{
				return this.objectives;
			}
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x000317F8 File Offset: 0x0002F9F8
		public void Sync(Action<List<ObjectiveItem>> cb)
		{
			this._api.FetchObjectives(delegate(string error, Hashtable data)
			{
				this.OnFetchedObjectives(error, data);
				cb(this.objectives);
			});
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x00031830 File Offset: 0x0002FA30
		public void Report(List<ObjectiveReport> updates, Action<List<ObjectiveItem>> cb)
		{
			this._api.ReportObjectives(updates, delegate(string error, Hashtable data)
			{
				this.OnFetchedObjectives(error, data);
				cb(this.objectives);
			});
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x0003186C File Offset: 0x0002FA6C
		public void ResetObjectives()
		{
			this._api.ResetObjectives(delegate(string error, Hashtable data)
			{
				if (!string.IsNullOrEmpty(error))
				{
					Debug.LogError("Could not reset objectives: {0}", new object[] { error });
				}
				else
				{
					this.objectives.Clear();
				}
			});
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x00031888 File Offset: 0x0002FA88
		private void OnFetchedObjectives(string error, Hashtable data)
		{
			this.objectives.Clear();
			if (!string.IsNullOrEmpty(error))
			{
				Debug.LogError("OnFetchedObjectives {0}", new object[] { error });
			}
			if (data != null)
			{
				foreach (object obj in data.Values)
				{
					Hashtable hashtable = (Hashtable)obj;
					ObjectiveItem objectiveItem = new ObjectiveItem(hashtable);
					this.objectives.Add(objectiveItem);
				}
			}
			if (this.OnFetchedObjectivesComplete != null)
			{
				this.OnFetchedObjectivesComplete(this.objectives);
			}
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x00031950 File Offset: 0x0002FB50
		public override void Initialize(Config config)
		{
			this._api = new ObjectivesAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000B05 RID: 2821 RVA: 0x00031968 File Offset: 0x0002FB68
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0003196C File Offset: 0x0002FB6C
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("sobjs", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnFetchedObjectives(null, hashtable);
				base.State = SubSystemState.Connected;
			}
			else
			{
				this.Sync(delegate(List<ObjectiveItem> objectives)
				{
					base.State = SubSystemState.Connected;
				});
			}
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x000319C4 File Offset: 0x0002FBC4
		public void Update()
		{
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x000319C8 File Offset: 0x0002FBC8
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x04000667 RID: 1639
		private List<ObjectiveItem> objectives = new List<ObjectiveItem>();

		// Token: 0x04000668 RID: 1640
		private ObjectivesAPI _api;
	}
}
