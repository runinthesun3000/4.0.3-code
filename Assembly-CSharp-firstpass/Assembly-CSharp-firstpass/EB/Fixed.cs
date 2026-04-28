using System;

namespace EB
{
	// Token: 0x0200006A RID: 106
	public static class Fixed
	{
		// Token: 0x060003F9 RID: 1017 RVA: 0x00012C48 File Offset: 0x00010E48
		public static short ToFixed16(float value, int bits)
		{
			int num = 1 << bits;
			return (short)(value * (float)num);
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00012C64 File Offset: 0x00010E64
		public static float FromFixed16(short value, int bits)
		{
			int num = 1 << bits;
			return (float)value / (float)num;
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00012C80 File Offset: 0x00010E80
		public static byte ToFixed8(float value, int bits)
		{
			int num = 1 << bits;
			return (byte)(value * (float)num);
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00012C9C File Offset: 0x00010E9C
		public static float FromFixed8(byte value, int bits)
		{
			int num = 1 << bits;
			return (float)value / (float)num;
		}
	}
}
