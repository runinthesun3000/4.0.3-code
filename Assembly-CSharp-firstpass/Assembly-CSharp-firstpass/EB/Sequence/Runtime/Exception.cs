using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000105 RID: 261
	public class Exception : Exception
	{
		// Token: 0x0600078D RID: 1933 RVA: 0x00025E38 File Offset: 0x00024038
		public Exception(Node node, string message)
			: base(message)
		{
			this.Node = node;
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x00025E48 File Offset: 0x00024048
		// (set) Token: 0x0600078F RID: 1935 RVA: 0x00025E50 File Offset: 0x00024050
		public Node Node { get; set; }
	}
}
