using System;
using System.Text;

namespace EB
{
	// Token: 0x02000066 RID: 102
	public static class Encoding
	{
		// Token: 0x060003D4 RID: 980 RVA: 0x00012380 File Offset: 0x00010580
		public static byte[] GetBytes(string str)
		{
			return Encoding._encoding.GetBytes(str ?? string.Empty);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0001239C File Offset: 0x0001059C
		public static string GetString(byte[] bytes)
		{
			return Encoding._encoding.GetString(bytes);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x000123AC File Offset: 0x000105AC
		public static string GetString(Buffer buffer)
		{
			ArraySegment<byte> arraySegment = buffer.ToArraySegment(true);
			return Encoding.GetString(arraySegment.Array, arraySegment.Offset, arraySegment.Count);
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x000123DC File Offset: 0x000105DC
		public static string GetString(byte[] bytes, int offset, int count)
		{
			return Encoding._encoding.GetString(bytes, offset, count);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x000123EC File Offset: 0x000105EC
		public static string ToBase64String(byte[] bytes)
		{
			return Convert.ToBase64String(bytes);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x000123F4 File Offset: 0x000105F4
		public static byte[] FromBase64String(string base64)
		{
			return Convert.FromBase64String(base64);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x000123FC File Offset: 0x000105FC
		public static string ToBase64Url(byte[] data)
		{
			string text = Convert.ToBase64String(data);
			text = text.Replace("=", string.Empty);
			text = text.Replace("+", "-");
			return text.Replace("/", "_");
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00012444 File Offset: 0x00010644
		public static string ToBase64Url(string data)
		{
			return Encoding.ToBase64Url(Encoding.GetBytes(data));
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00012454 File Offset: 0x00010654
		public static byte[] BytesFromBase64Url(string base64Url)
		{
			string text = base64Url.Replace("-", "+");
			text = text.Replace("_", "/");
			while (text.Length % 4 != 0)
			{
				text += '=';
			}
			return Convert.FromBase64String(text);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x000124AC File Offset: 0x000106AC
		public static string StringFromBase64Url(string base64Url)
		{
			return Encoding.GetString(Encoding.BytesFromBase64Url(base64Url));
		}

		// Token: 0x060003DE RID: 990 RVA: 0x000124BC File Offset: 0x000106BC
		public static byte[] FromHexString(string str)
		{
			str = str.Replace(" ", string.Empty);
			if ((str.Length & 1) != 0)
			{
				throw new Exception("str must be even length");
			}
			int num = str.Length / 2;
			byte[] array = new byte[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = Convert.ToByte(str.Substring(i * 2, 2), 16);
			}
			return array;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0001252C File Offset: 0x0001072C
		public static string ToHexString(byte[] bytes, int spacing = 0)
		{
			return Encoding.ToHexString(bytes, 0, bytes.Length, spacing);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0001253C File Offset: 0x0001073C
		public static string ToHexString(byte[] bytes, int offset, int count, int spacing = 0)
		{
			StringBuilder stringBuilder = new StringBuilder(count * 2);
			string text = string.Empty;
			for (int i = 0; i < spacing; i++)
			{
				text += " ";
			}
			for (int j = 0; j < count; j++)
			{
				stringBuilder.AppendFormat("{0:X2}", bytes[offset + j]);
				stringBuilder.Append(text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000209 RID: 521
		private static Encoding _encoding = Encoding.UTF8;
	}
}
