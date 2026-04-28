using System;
using System.IO;
using System.Text;

namespace Ionic.Zlib
{
	// Token: 0x020002E7 RID: 743
	internal class SharedUtils
	{
		// Token: 0x06001547 RID: 5447 RVA: 0x00069C78 File Offset: 0x00067E78
		public static int URShift(int number, int bits)
		{
			return (int)((uint)number >> bits);
		}

		// Token: 0x06001548 RID: 5448 RVA: 0x00069C80 File Offset: 0x00067E80
		public static int ReadInput(TextReader sourceTextReader, byte[] target, int start, int count)
		{
			if (target.Length == 0)
			{
				return 0;
			}
			char[] array = new char[target.Length];
			int num = sourceTextReader.Read(array, start, count);
			if (num == 0)
			{
				return -1;
			}
			for (int i = start; i < start + num; i++)
			{
				target[i] = (byte)array[i];
			}
			return num;
		}

		// Token: 0x06001549 RID: 5449 RVA: 0x00069CD0 File Offset: 0x00067ED0
		internal static byte[] ToByteArray(string sourceString)
		{
			return Encoding.UTF8.GetBytes(sourceString);
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x00069CE0 File Offset: 0x00067EE0
		internal static char[] ToCharArray(byte[] byteArray)
		{
			return Encoding.UTF8.GetChars(byteArray);
		}
	}
}
