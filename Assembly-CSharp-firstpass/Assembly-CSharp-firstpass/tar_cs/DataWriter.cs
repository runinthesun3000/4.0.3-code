using System;
using System.IO;

namespace tar_cs
{
	// Token: 0x020002C9 RID: 713
	internal class DataWriter : IArchiveDataWriter
	{
		// Token: 0x06001430 RID: 5168 RVA: 0x00060E54 File Offset: 0x0005F054
		public DataWriter(Stream data, long dataSizeInBytes)
		{
			this.size = dataSizeInBytes;
			this.remainingBytes = this.size;
			this.stream = data;
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x00060E80 File Offset: 0x0005F080
		public int Write(byte[] buffer, int count)
		{
			if (this.remainingBytes == 0L)
			{
				this.canWrite = false;
				return -1;
			}
			int num;
			if (this.remainingBytes - (long)count < 0L)
			{
				num = (int)this.remainingBytes;
			}
			else
			{
				num = count;
			}
			this.stream.Write(buffer, 0, num);
			this.remainingBytes -= (long)num;
			return num;
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06001432 RID: 5170 RVA: 0x00060EE0 File Offset: 0x0005F0E0
		public bool CanWrite
		{
			get
			{
				return this.canWrite;
			}
		}

		// Token: 0x04000DE9 RID: 3561
		private readonly long size;

		// Token: 0x04000DEA RID: 3562
		private long remainingBytes;

		// Token: 0x04000DEB RID: 3563
		private bool canWrite = true;

		// Token: 0x04000DEC RID: 3564
		private readonly Stream stream;
	}
}
