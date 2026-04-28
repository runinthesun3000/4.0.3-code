using System;
using System.Collections.Generic;

namespace GooglePlayGames.OurUtils
{
	// Token: 0x02000019 RID: 25
	public class Misc
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x000032F0 File Offset: 0x000014F0
		public static bool BuffersAreIdentical(byte[] a, byte[] b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (a.Length != b.Length)
			{
				return false;
			}
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i] != b[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00003344 File Offset: 0x00001544
		public static void CopyList<T>(List<T> destList, List<T> sourceList)
		{
			destList.Clear();
			foreach (T t in sourceList)
			{
				destList.Add(t);
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x000033AC File Offset: 0x000015AC
		public static byte[] GetSubsetBytes(byte[] array, int offset, int length)
		{
			if (offset == 0 && length == array.Length)
			{
				return array;
			}
			byte[] array2 = new byte[length];
			Array.Copy(array, offset, array2, 0, length);
			return array2;
		}
	}
}
