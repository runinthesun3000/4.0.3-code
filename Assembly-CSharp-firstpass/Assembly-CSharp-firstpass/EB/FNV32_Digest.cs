using System;
using Org.BouncyCastle.Crypto;

namespace EB
{
	// Token: 0x0200005B RID: 91
	public class FNV32_Digest : IDigest
	{
		// Token: 0x06000395 RID: 917 RVA: 0x000113E0 File Offset: 0x0000F5E0
		public int GetDigestSize()
		{
			return 4;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x000113E4 File Offset: 0x0000F5E4
		public int GetByteLength()
		{
			return 1;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x000113E8 File Offset: 0x0000F5E8
		public void Update(byte b)
		{
			this._hash *= Hash.HASH_PRIME_32;
			this._hash ^= (uint)b;
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00011418 File Offset: 0x0000F618
		public void BlockUpdate(byte[] input, int inOff, int length)
		{
			for (int i = 0; i < length; i++)
			{
				this._hash *= Hash.HASH_PRIME_32;
				this._hash ^= (uint)input[i + inOff];
			}
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0001145C File Offset: 0x0000F65C
		public int DoFinal(byte[] output, int outOff)
		{
			byte[] bytes = BitConverter.GetBytes(this._hash);
			Array.Copy(bytes, 0, output, outOff, bytes.Length);
			return this.GetDigestSize();
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00011488 File Offset: 0x0000F688
		public void Reset()
		{
			this._hash = Hash.HASH_INIT_32;
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00011498 File Offset: 0x0000F698
		public string AlgorithmName
		{
			get
			{
				return "FVN32";
			}
		}

		// Token: 0x040001F5 RID: 501
		private uint _hash = Hash.HASH_INIT_32;
	}
}
