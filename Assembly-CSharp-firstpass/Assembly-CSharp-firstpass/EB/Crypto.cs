using System;

namespace EB
{
	// Token: 0x0200005E RID: 94
	public static class Crypto
	{
		// Token: 0x060003B2 RID: 946 RVA: 0x0001165C File Offset: 0x0000F85C
		public static byte[] CreateKey(string str)
		{
			return Encoding.GetBytes(str);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00011664 File Offset: 0x0000F864
		public static byte[] RandomBytes(int length)
		{
			Random random = new Random(Time.Now);
			byte[] array = new byte[length];
			random.NextBytes(array);
			return array;
		}
	}
}
