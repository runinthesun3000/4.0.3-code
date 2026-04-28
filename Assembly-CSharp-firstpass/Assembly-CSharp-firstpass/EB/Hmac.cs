using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;

namespace EB
{
	// Token: 0x0200005D RID: 93
	public class Hmac
	{
		// Token: 0x060003A8 RID: 936 RVA: 0x00011564 File Offset: 0x0000F764
		public Hmac(Digest digest, byte[] key)
		{
			this._digest = digest;
			this._key = new KeyParameter(key);
			this._mac = new HMac(this._digest.Implementation);
			this._mac.Init(this._key);
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x000115B4 File Offset: 0x0000F7B4
		public int DigestSize
		{
			get
			{
				return this._digest.DigestSize;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060003AA RID: 938 RVA: 0x000115C4 File Offset: 0x0000F7C4
		public byte[] Key
		{
			get
			{
				return this._key.GetKey();
			}
		}

		// Token: 0x060003AB RID: 939 RVA: 0x000115D4 File Offset: 0x0000F7D4
		public void Reset()
		{
			this._mac.Reset();
		}

		// Token: 0x060003AC RID: 940 RVA: 0x000115E4 File Offset: 0x0000F7E4
		public void Update(byte[] data)
		{
			this.Update(data, 0, data.Length);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x000115F4 File Offset: 0x0000F7F4
		public void Update(byte[] data, int offset, int length)
		{
			this._mac.BlockUpdate(data, offset, length);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00011604 File Offset: 0x0000F804
		public byte[] Final()
		{
			byte[] array = new byte[this.DigestSize];
			this._mac.DoFinal(array, 0);
			return array;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0001162C File Offset: 0x0000F82C
		public byte[] Hash(byte[] data)
		{
			this.Update(data);
			return this.Final();
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0001163C File Offset: 0x0000F83C
		public static Hmac Sha1(byte[] key)
		{
			return new Hmac(Digest.Sha1(), key);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0001164C File Offset: 0x0000F84C
		public static Hmac MD5(byte[] key)
		{
			return new Hmac(Digest.MD5(), key);
		}

		// Token: 0x040001F7 RID: 503
		private KeyParameter _key;

		// Token: 0x040001F8 RID: 504
		private Digest _digest;

		// Token: 0x040001F9 RID: 505
		private IMac _mac;
	}
}
