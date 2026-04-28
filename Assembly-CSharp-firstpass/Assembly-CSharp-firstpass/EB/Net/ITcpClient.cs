using System;

namespace EB.Net
{
	// Token: 0x020000CB RID: 203
	public interface ITcpClient
	{
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600063C RID: 1596
		NetworkFailure Error { get; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600063D RID: 1597
		// (set) Token: 0x0600063E RID: 1598
		int ReadTimeout { get; set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600063F RID: 1599
		// (set) Token: 0x06000640 RID: 1600
		int WriteTimeout { get; set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000641 RID: 1601
		DateTime LastTime { get; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000642 RID: 1602
		bool Connected { get; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000643 RID: 1603
		bool DataAvailable { get; }

		// Token: 0x06000644 RID: 1604
		bool Connect(string host, int port, int connectTimeout);

		// Token: 0x06000645 RID: 1605
		void Close();

		// Token: 0x06000646 RID: 1606
		int Read(byte[] buffer, int index, int count);

		// Token: 0x06000647 RID: 1607
		void Write(byte[] buffer, int index, int count);
	}
}
