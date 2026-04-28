using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;

namespace EB
{
	// Token: 0x0200005C RID: 92
	public class Digest
	{
		// Token: 0x0600039C RID: 924 RVA: 0x000114A0 File Offset: 0x0000F6A0
		public Digest(IDigest digest)
		{
			this._digest = digest;
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600039D RID: 925 RVA: 0x000114B0 File Offset: 0x0000F6B0
		public IDigest Implementation
		{
			get
			{
				return this._digest;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600039E RID: 926 RVA: 0x000114B8 File Offset: 0x0000F6B8
		public int DigestSize
		{
			get
			{
				return this._digest.GetDigestSize();
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x000114C8 File Offset: 0x0000F6C8
		public Digest Reset()
		{
			this._digest.Reset();
			return this;
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x000114D8 File Offset: 0x0000F6D8
		public Digest Update(byte[] data)
		{
			this.Update(data, 0, data.Length);
			return this;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x000114E8 File Offset: 0x0000F6E8
		public Digest Update(byte[] data, int offset, int length)
		{
			this._digest.BlockUpdate(data, offset, length);
			return this;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x000114FC File Offset: 0x0000F6FC
		public byte[] Final()
		{
			byte[] array = new byte[this.DigestSize];
			this._digest.DoFinal(array, 0);
			return array;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00011524 File Offset: 0x0000F724
		public byte[] Hash(byte[] data)
		{
			this.Update(data);
			return this.Final();
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00011534 File Offset: 0x0000F734
		public static Digest Sha1()
		{
			return new Digest(new Sha1Digest());
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00011540 File Offset: 0x0000F740
		public static Digest MD5()
		{
			return new Digest(new MD5Digest());
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0001154C File Offset: 0x0000F74C
		public static Digest FNV32()
		{
			return new Digest(new FNV32_Digest());
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00011558 File Offset: 0x0000F758
		public static Digest FNV64()
		{
			return new Digest(new FNV64_Digest());
		}

		// Token: 0x040001F6 RID: 502
		private IDigest _digest;
	}
}
