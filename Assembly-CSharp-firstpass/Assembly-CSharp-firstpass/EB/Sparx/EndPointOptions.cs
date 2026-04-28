using System;

namespace EB.Sparx
{
	// Token: 0x020001A3 RID: 419
	public struct EndPointOptions
	{
		// Token: 0x04000721 RID: 1825
		public byte[] Key;

		// Token: 0x04000722 RID: 1826
		public string Protocol;

		// Token: 0x04000723 RID: 1827
		public bool KeepAlive;

		// Token: 0x04000724 RID: 1828
		public string KeepAliveUrl;

		// Token: 0x04000725 RID: 1829
		public int KeepAliveInterval;

		// Token: 0x04000726 RID: 1830
		public int ActivityTimeout;
	}
}
