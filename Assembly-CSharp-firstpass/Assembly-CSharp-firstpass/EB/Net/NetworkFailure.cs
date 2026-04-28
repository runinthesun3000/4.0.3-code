using System;

namespace EB.Net
{
	// Token: 0x020000CA RID: 202
	public enum NetworkFailure
	{
		// Token: 0x040003B1 RID: 945
		None,
		// Token: 0x040003B2 RID: 946
		Unknown = -1,
		// Token: 0x040003B3 RID: 947
		BadUrl = -1000,
		// Token: 0x040003B4 RID: 948
		TimedOut = -1001,
		// Token: 0x040003B5 RID: 949
		CannotConnectToHost = -1004,
		// Token: 0x040003B6 RID: 950
		DNSLookupFailed = -1006,
		// Token: 0x040003B7 RID: 951
		BadServerResponse = -1011,
		// Token: 0x040003B8 RID: 952
		SecureConnectionFailed = -1200
	}
}
