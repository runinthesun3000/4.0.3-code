using System;

namespace EB
{
	// Token: 0x0200006C RID: 108
	public static class Hash
	{
		// Token: 0x06000405 RID: 1029 RVA: 0x00012DF4 File Offset: 0x00010FF4
		public static long FNV64(byte[] data, long init)
		{
			ulong num = (ulong)init;
			foreach (byte b in data)
			{
				num *= Hash.HASH_PRIME_64;
				num ^= (ulong)b;
			}
			return (long)num;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00012E2C File Offset: 0x0001102C
		public static int StringHash(string data)
		{
			return Hash.FNV32(data);
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00012E34 File Offset: 0x00011034
		public static int FNV32(string data)
		{
			return Hash.FNV32(data, (int)Hash.HASH_INIT_32);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00012E44 File Offset: 0x00011044
		public static int FNV32(string data, int init)
		{
			return Hash.FNV32(Encoding.GetBytes(data), init);
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00012E54 File Offset: 0x00011054
		public static int FNV32(byte[] data, int init)
		{
			return Hash.FNV32(data, 0, data.Length, init);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00012E64 File Offset: 0x00011064
		public static int FNV32(byte[] data, int offset, int count, int init)
		{
			uint num = (uint)init;
			for (int i = 0; i < count; i++)
			{
				num *= Hash.HASH_PRIME_32;
				num ^= (uint)data[i + offset];
			}
			return (int)num;
		}

		// Token: 0x0400020F RID: 527
		public static ulong HASH_PRIME_64 = 1099511628211UL;

		// Token: 0x04000210 RID: 528
		public static ulong HASH_INIT_64 = 14695981039346656037UL;

		// Token: 0x04000211 RID: 529
		public static uint HASH_PRIME_32 = 16777619U;

		// Token: 0x04000212 RID: 530
		public static uint HASH_INIT_32 = 2166136261U;
	}
}
