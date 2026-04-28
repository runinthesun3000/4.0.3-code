using System;

namespace EB.Net
{
	// Token: 0x020000D7 RID: 215
	public enum WebSocketOpCode
	{
		// Token: 0x0400040C RID: 1036
		Continuation,
		// Token: 0x0400040D RID: 1037
		Text,
		// Token: 0x0400040E RID: 1038
		Binary,
		// Token: 0x0400040F RID: 1039
		Close = 8,
		// Token: 0x04000410 RID: 1040
		Ping,
		// Token: 0x04000411 RID: 1041
		Pong,
		// Token: 0x04000412 RID: 1042
		Control = 8
	}
}
