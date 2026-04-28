using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000129 RID: 297
	public class ObjectivesAPI
	{
		// Token: 0x0600083D RID: 2109 RVA: 0x00029278 File Offset: 0x00027478
		public ObjectivesAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x00029290 File Offset: 0x00027490
		public void FetchObjectives(Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/objectives/fetch");
			request.AddData("api", this.ObjectivesAPIVersion);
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

		// Token: 0x0600083F RID: 2111 RVA: 0x000292EC File Offset: 0x000274EC
		public void ReportObjectives(List<ObjectiveReport> updates, Action<string, Hashtable> callback)
		{
			Hashtable hashtable = new Hashtable();
			foreach (ObjectiveReport objectiveReport in updates)
			{
				if (objectiveReport.IsValid)
				{
					Hashtable hashtable2 = new Hashtable();
					hashtable2["_id"] = objectiveReport.Id;
					hashtable2["n"] = objectiveReport.Increment;
					hashtable[objectiveReport.Category] = hashtable2;
				}
			}
			Request request = this._api.Post("/objectives/report");
			request.AddData("api", this.ObjectivesAPIVersion);
			request.AddData("updates", hashtable);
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

		// Token: 0x06000840 RID: 2112 RVA: 0x000293F4 File Offset: 0x000275F4
		public void ResetObjectives(Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/objectives/reset");
			request.AddData("api", this.ObjectivesAPIVersion);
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

		// Token: 0x0400052D RID: 1325
		private readonly int ObjectivesAPIVersion = 1;

		// Token: 0x0400052E RID: 1326
		private EndPoint _api;
	}
}
