using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001AD RID: 429
	public static class Nonce
	{
		// Token: 0x06000D23 RID: 3363 RVA: 0x00037564 File Offset: 0x00035764
		public static string Generate()
		{
			Buffer buffer = new Buffer(12);
			buffer.WriteInt32BE(Time.Now);
			if (Nonce.device == 0)
			{
				Nonce.device = Hash.FNV32(Device.UniqueIdentifier);
			}
			buffer.WriteInt32BE(Nonce.device);
			if (Nonce.pid == 0)
			{
				Nonce.pid = (short)global::UnityEngine.Random.Range(1, 32767);
			}
			buffer.WriteInt16BE(Nonce.pid);
			Buffer buffer2 = buffer;
			short num = Nonce.inc;
			Nonce.inc = num + 1;
			buffer2.WriteInt16BE(num);
			return buffer.ToHexString().ToLower();
		}

		// Token: 0x04000759 RID: 1881
		private static short inc;

		// Token: 0x0400075A RID: 1882
		private static short pid;

		// Token: 0x0400075B RID: 1883
		private static int device;
	}
}
