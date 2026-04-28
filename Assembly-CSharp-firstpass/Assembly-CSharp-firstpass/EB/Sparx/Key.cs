using System;

namespace EB.Sparx
{
	// Token: 0x020001A9 RID: 425
	public class Key
	{
		// Token: 0x06000CD5 RID: 3285 RVA: 0x00036F7C File Offset: 0x0003517C
		public Key(string secret)
		{
			this.Value = Crypto.CreateKey(secret);
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x00036F90 File Offset: 0x00035190
		// (set) Token: 0x06000CD7 RID: 3287 RVA: 0x00036F98 File Offset: 0x00035198
		public byte[] Value { get; private set; }
	}
}
