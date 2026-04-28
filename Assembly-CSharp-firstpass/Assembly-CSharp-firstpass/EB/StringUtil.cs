using System;

namespace EB
{
	// Token: 0x0200008F RID: 143
	public static class StringUtil
	{
		// Token: 0x060004DE RID: 1246 RVA: 0x000182B0 File Offset: 0x000164B0
		public static string Possesive(string value)
		{
			if (value.EndsWith("s") || value.EndsWith("S"))
			{
				return value + "'";
			}
			return value + "'s";
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x000182F4 File Offset: 0x000164F4
		public static string SafeKey(string src)
		{
			src = src.ToLower();
			int i = 0;
			while (i < src.Length)
			{
				if (Array.IndexOf<char>(StringUtil.valid, src[i]) < 0)
				{
					src = src.Remove(i, 1);
				}
				else
				{
					i++;
				}
			}
			return src;
		}

		// Token: 0x040002B5 RID: 693
		private static char[] valid = "abcdefghijklmnopqrstuvwxyz0123456789/_".ToCharArray();
	}
}
