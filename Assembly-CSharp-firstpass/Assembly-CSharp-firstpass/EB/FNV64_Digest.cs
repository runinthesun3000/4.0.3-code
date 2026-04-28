using System;
using Org.BouncyCastle.Crypto;

namespace EB
{
	// Token: 0x0200005A RID: 90
	public class FNV64_Digest : IDigest
	{
		// Token: 0x0600038D RID: 909 RVA: 0x00011318 File Offset: 0x0000F518
		public int GetDigestSize()
		{
			return 8;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0001131C File Offset: 0x0000F51C
		public int GetByteLength()
		{
			return 1;
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00011320 File Offset: 0x0000F520
		public void Update(byte b)
		{
			this._hash *= Hash.HASH_PRIME_64;
			this._hash ^= (ulong)b;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00011344 File Offset: 0x0000F544
		public void BlockUpdate(byte[] input, int inOff, int length)
		{
			for (int i = 0; i < length; i++)
			{
				this._hash *= Hash.HASH_PRIME_64;
				this._hash ^= (ulong)input[i + inOff];
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00011388 File Offset: 0x0000F588
		public int DoFinal(byte[] output, int outOff)
		{
			byte[] bytes = BitConverter.GetBytes(this._hash);
			Array.Copy(bytes, 0, output, outOff, bytes.Length);
			return this.GetDigestSize();
		}

		// Token: 0x06000392 RID: 914 RVA: 0x000113B4 File Offset: 0x0000F5B4
		public void Reset()
		{
			this._hash = Hash.HASH_INIT_64;
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000393 RID: 915 RVA: 0x000113C4 File Offset: 0x0000F5C4
		public string AlgorithmName
		{
			get
			{
				return "FVN64";
			}
		}

		// Token: 0x040001F4 RID: 500
		private ulong _hash = Hash.HASH_INIT_64;
	}
}
