using System;
using System.Collections;
using EB;
using EB.Sparx;

// Token: 0x020001D2 RID: 466
public class RaceReportingAPI
{
	// Token: 0x06000B73 RID: 2931 RVA: 0x000459C4 File Offset: 0x00043BC4
	public RaceReportingAPI(EndPoint api)
	{
		this._api = api;
	}

	// Token: 0x06000B74 RID: 2932 RVA: 0x000459DC File Offset: 0x00043BDC
	public void ReportRaceComplete(string id, bool won, bool quit, global::EB.Action<string, Hashtable> cb)
	{
		Request request = this._api.Post("/races/report");
		request.AddData("api", this.RaceReportingAPIVersion);
		request.AddData("id", id);
		request.AddData("won", won);
		request.AddData("quit", quit);
		this._api.Service(request, delegate(Response result)
		{
			if (result.sucessful)
			{
				cb(null, result.hashtable);
			}
			else
			{
				cb(result.localizedError, null);
			}
		});
	}

	// Token: 0x04000B11 RID: 2833
	private readonly int RaceReportingAPIVersion = 1;

	// Token: 0x04000B12 RID: 2834
	private EndPoint _api;
}
