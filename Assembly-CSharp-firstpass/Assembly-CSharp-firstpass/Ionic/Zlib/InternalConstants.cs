using System;

namespace Ionic.Zlib
{
	// Token: 0x020002E8 RID: 744
	internal static class InternalConstants
	{
		// Token: 0x04000F0B RID: 3851
		internal static readonly int MAX_BITS = 15;

		// Token: 0x04000F0C RID: 3852
		internal static readonly int BL_CODES = 19;

		// Token: 0x04000F0D RID: 3853
		internal static readonly int D_CODES = 30;

		// Token: 0x04000F0E RID: 3854
		internal static readonly int LITERALS = 256;

		// Token: 0x04000F0F RID: 3855
		internal static readonly int LENGTH_CODES = 29;

		// Token: 0x04000F10 RID: 3856
		internal static readonly int L_CODES = InternalConstants.LITERALS + 1 + InternalConstants.LENGTH_CODES;

		// Token: 0x04000F11 RID: 3857
		internal static readonly int MAX_BL_BITS = 7;

		// Token: 0x04000F12 RID: 3858
		internal static readonly int REP_3_6 = 16;

		// Token: 0x04000F13 RID: 3859
		internal static readonly int REPZ_3_10 = 17;

		// Token: 0x04000F14 RID: 3860
		internal static readonly int REPZ_11_138 = 18;
	}
}
