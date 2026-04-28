using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Net
{
	// Token: 0x020000CC RID: 204
	public static class TcpClientFactory
	{
		// Token: 0x06000648 RID: 1608 RVA: 0x0001F654 File Offset: 0x0001D854
		public static ITcpClient Create(bool secure)
		{
			return new TcpClientBouncy(secure);
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0001F65C File Offset: 0x0001D85C
		public static void AddCertificate(byte[] data)
		{
			TcpClientBouncy.AddCertificate(data);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0001F664 File Offset: 0x0001D864
		public static void LoadCertStore(string path)
		{
			foreach (TextAsset textAsset in Assets.LoadAll(path, typeof(TextAsset)))
			{
				string[] array2 = textAsset.text.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
				List<byte> list = new List<byte>();
				foreach (string text in array2)
				{
					if (!text.StartsWith("-----"))
					{
						list.AddRange(Encoding.FromBase64String(text.Trim()));
					}
				}
				TcpClientFactory.AddCertificate(list.ToArray());
				Assets.Unload(textAsset);
			}
		}
	}
}
