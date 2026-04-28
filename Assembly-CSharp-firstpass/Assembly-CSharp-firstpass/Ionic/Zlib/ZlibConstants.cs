using System;

namespace Ionic.Zlib
{
	// Token: 0x020002EF RID: 751
	public static class ZlibConstants
	{
		// Token: 0x04000F4A RID: 3914
		public const int WindowBitsMax = 15;

		// Token: 0x04000F4B RID: 3915
		public const int WindowBitsDefault = 15;

		// Token: 0x04000F4C RID: 3916
		public const int Z_OK = 0;

		// Token: 0x04000F4D RID: 3917
		public const int Z_STREAM_END = 1;

		// Token: 0x04000F4E RID: 3918
		public const int Z_NEED_DICT = 2;

		// Token: 0x04000F4F RID: 3919
		public const int Z_STREAM_ERROR = -2;

		// Token: 0x04000F50 RID: 3920
		public const int Z_DATA_ERROR = -3;

		// Token: 0x04000F51 RID: 3921
		public const int Z_BUF_ERROR = -5;

		// Token: 0x04000F52 RID: 3922
		public const int WorkingBufferSizeDefault = 16384;

		// Token: 0x04000F53 RID: 3923
		public const int WorkingBufferSizeMin = 1024;
	}
}
