using System;

namespace tar_cs
{
	// Token: 0x020002CA RID: 714
	public interface IArchiveDataWriter
	{
		// Token: 0x06001433 RID: 5171
		int Write(byte[] buffer, int count);

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06001434 RID: 5172
		bool CanWrite { get; }
	}
}
