using System;

namespace EB
{
	// Token: 0x0200008E RID: 142
	public static class SignedRequest
	{
		// Token: 0x060004DB RID: 1243 RVA: 0x00018204 File Offset: 0x00016404
		public static byte[] Parse(string contents, Hmac hmac)
		{
			string[] array = contents.Split(new char[] { '.' });
			if (array.Length != 2)
			{
				return null;
			}
			string text = array[0];
			string text2 = array[1];
			hmac.Update(Encoding.GetBytes(text2));
			string text3 = Encoding.ToBase64Url(hmac.Final());
			if (text3 != text)
			{
				return null;
			}
			return Encoding.BytesFromBase64Url(text2);
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00018264 File Offset: 0x00016464
		public static string Stringify(byte[] payload, Hmac hmac)
		{
			string text = Encoding.ToBase64Url(payload);
			hmac.Update(Encoding.GetBytes(text));
			byte[] array = hmac.Final();
			return Encoding.ToBase64Url(array) + "." + text;
		}
	}
}
