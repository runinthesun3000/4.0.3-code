using System;
using EB.Sparx;

namespace EB.IAP
{
	// Token: 0x020000C1 RID: 193
	public class Transaction
	{
		// Token: 0x0400039F RID: 927
		public string transactionId = string.Empty;

		// Token: 0x040003A0 RID: 928
		public string productId = string.Empty;

		// Token: 0x040003A1 RID: 929
		public string payload = string.Empty;

		// Token: 0x040003A2 RID: 930
		public string signature = string.Empty;

		// Token: 0x040003A3 RID: 931
		public string platform = Device.MobilePlatform;
	}
}
