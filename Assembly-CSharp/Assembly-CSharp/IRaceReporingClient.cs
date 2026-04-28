using System;
using System.Collections;

// Token: 0x020001D3 RID: 467
public interface IRaceReporingClient
{
	// Token: 0x170001D8 RID: 472
	// (get) Token: 0x06000B75 RID: 2933
	string DataLookup { get; }

	// Token: 0x06000B76 RID: 2934
	void OnReportingData(string error, Hashtable data);

	// Token: 0x170001D9 RID: 473
	// (get) Token: 0x06000B77 RID: 2935
	bool IsReportingComplete { get; }
}
