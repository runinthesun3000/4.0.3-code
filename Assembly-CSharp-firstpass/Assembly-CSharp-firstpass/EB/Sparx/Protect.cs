using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001AE RID: 430
	public static class Protect
	{
		// Token: 0x06000D25 RID: 3365 RVA: 0x000375FC File Offset: 0x000357FC
		public static IEnumerator CalculateSha1(Action<string> cb)
		{
			if (!string.IsNullOrEmpty(Protect._sha1))
			{
				cb(Protect._sha1);
				yield break;
			}
			string jarPath = Application.dataPath.Replace("jar:file://", string.Empty).Split(new char[] { '!' })[0];
			yield return Coroutines.Run(APKSignature.SyncGenerateSHA1SignatureFromAPK(jarPath, delegate(string sha1)
			{
				Protect._sha1 = sha1;
			}));
			cb(Protect._sha1);
			yield break;
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x00037620 File Offset: 0x00035820
		public static IEnumerator CalculateHmac(string salt, Action<string> cb)
		{
			string chal = string.Empty;
			string jarPath = Application.dataPath.Replace("jar:file://", string.Empty).Split(new char[] { '!' })[0];
			yield return Coroutines.Run(APKSignature.SyncGenerateHMACSignatureFromAPK(jarPath, salt, delegate(string hmac)
			{
				chal = hmac;
			}));
			cb(chal);
			yield break;
		}

		// Token: 0x0400075C RID: 1884
		private static string _sha1 = string.Empty;
	}
}
