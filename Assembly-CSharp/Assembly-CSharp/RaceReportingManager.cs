using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;

// Token: 0x020001D4 RID: 468
public class RaceReportingManager : SubSystem, Updatable
{
	// Token: 0x06000B78 RID: 2936 RVA: 0x00045A68 File Offset: 0x00043C68
	public RaceReportingManager()
	{
		RaceReportingManager.Instance = this;
	}

	// Token: 0x170001DA RID: 474
	// (get) Token: 0x06000B79 RID: 2937 RVA: 0x00045A98 File Offset: 0x00043C98
	// (set) Token: 0x06000B7A RID: 2938 RVA: 0x00045AA0 File Offset: 0x00043CA0
	public static RaceReportingManager Instance { get; private set; }

	// Token: 0x06000B7B RID: 2939 RVA: 0x00045AA8 File Offset: 0x00043CA8
	public void ReportRaceComplete(string raceId, bool won, bool quit, global::EB.Action<string, Hashtable> cb)
	{
		this._api.ReportRaceComplete(raceId, won, quit, delegate(string error, Hashtable data)
		{
			this.WaitingForClientError = string.Empty;
			this.WaitingForClientData = null;
			this.WaitingForClientComplete = null;
			bool flag = this.OnReportComplete(error, data);
			if (flag)
			{
				cb(error, data);
			}
			else
			{
				this.WaitingForClientError = error;
				this.WaitingForClientData = data;
				this.WaitingForClientComplete = cb;
			}
		});
	}

	// Token: 0x06000B7C RID: 2940 RVA: 0x00045AE4 File Offset: 0x00043CE4
	public void Update()
	{
		if (this.WaitingForClientComplete != null)
		{
			bool flag = true;
			foreach (IRaceReporingClient raceReporingClient in this.ReportingClients)
			{
				if (raceReporingClient != null)
				{
					flag &= raceReporingClient.IsReportingComplete;
				}
			}
			if (flag)
			{
				this.WaitingForClientComplete(this.WaitingForClientError, this.WaitingForClientData);
				this.WaitingForClientError = string.Empty;
				this.WaitingForClientData = null;
				this.WaitingForClientComplete = null;
			}
		}
	}

	// Token: 0x06000B7D RID: 2941 RVA: 0x00045B98 File Offset: 0x00043D98
	private bool OnReportComplete(string error, Hashtable data)
	{
		bool flag = true;
		if (data != null)
		{
			foreach (IRaceReporingClient raceReporingClient in this.ReportingClients)
			{
				if (raceReporingClient != null)
				{
					string dataLookup = raceReporingClient.DataLookup;
					if (!string.IsNullOrEmpty(dataLookup))
					{
						Hashtable hashtable = Dot.Object(dataLookup, data, null);
						if (hashtable != null)
						{
							raceReporingClient.OnReportingData(error, hashtable);
							flag &= raceReporingClient.IsReportingComplete;
						}
					}
				}
			}
		}
		return flag;
	}

	// Token: 0x06000B7E RID: 2942 RVA: 0x00045C3C File Offset: 0x00043E3C
	public void AddReportingClient(IRaceReporingClient client)
	{
		if (client != null)
		{
			this.ReportingClients.Add(client);
		}
	}

	// Token: 0x06000B7F RID: 2943 RVA: 0x00045C50 File Offset: 0x00043E50
	public override void Initialize(Config config)
	{
		this._api = new RaceReportingAPI(base.Hub.ApiEndPoint);
	}

	// Token: 0x170001DB RID: 475
	// (get) Token: 0x06000B80 RID: 2944 RVA: 0x00045C68 File Offset: 0x00043E68
	public bool UpdateOffline
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000B81 RID: 2945 RVA: 0x00045C6C File Offset: 0x00043E6C
	public override void Connect()
	{
		base.State = SubSystemState.Connected;
	}

	// Token: 0x06000B82 RID: 2946 RVA: 0x00045C78 File Offset: 0x00043E78
	public override void Disconnect(bool isLogout)
	{
	}

	// Token: 0x04000B13 RID: 2835
	private List<IRaceReporingClient> ReportingClients = new List<IRaceReporingClient>();

	// Token: 0x04000B14 RID: 2836
	private RaceReportingAPI _api;

	// Token: 0x04000B15 RID: 2837
	private string WaitingForClientError = string.Empty;

	// Token: 0x04000B16 RID: 2838
	private Hashtable WaitingForClientData;

	// Token: 0x04000B17 RID: 2839
	private global::EB.Action<string, Hashtable> WaitingForClientComplete;
}
