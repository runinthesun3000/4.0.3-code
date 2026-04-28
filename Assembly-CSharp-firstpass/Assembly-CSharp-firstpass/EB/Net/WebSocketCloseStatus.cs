using System;

namespace EB.Net
{
	// Token: 0x020000D5 RID: 213
	public enum WebSocketCloseStatus
	{
		// Token: 0x040003FB RID: 1019
		NormalClosure = 1000,
		// Token: 0x040003FC RID: 1020
		EndpointUnavailable,
		// Token: 0x040003FD RID: 1021
		ProtocolError,
		// Token: 0x040003FE RID: 1022
		InvalidMessageType,
		// Token: 0x040003FF RID: 1023
		Empty = 0,
		// Token: 0x04000400 RID: 1024
		InvalidPayloadData = 1007,
		// Token: 0x04000401 RID: 1025
		PolicyViolation,
		// Token: 0x04000402 RID: 1026
		MessageTooBig = 1004,
		// Token: 0x04000403 RID: 1027
		MandatoryExtension = 1010,
		// Token: 0x04000404 RID: 1028
		InternalServerError
	}
}
