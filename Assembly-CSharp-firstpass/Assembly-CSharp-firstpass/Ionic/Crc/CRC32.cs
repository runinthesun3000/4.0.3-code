using System;
using System.IO;

namespace Ionic.Crc
{
	// Token: 0x020002D2 RID: 722
	public class CRC32
	{
		// Token: 0x06001489 RID: 5257 RVA: 0x00062080 File Offset: 0x00060280
		public CRC32()
			: this(false)
		{
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x0006208C File Offset: 0x0006028C
		public CRC32(bool reverseBits)
			: this(-306674912, reverseBits)
		{
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x0006209C File Offset: 0x0006029C
		public CRC32(int polynomial, bool reverseBits)
		{
			this.reverseBits = reverseBits;
			this.dwPolynomial = (uint)polynomial;
			this.GenerateLookupTable();
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x0600148C RID: 5260 RVA: 0x000620C0 File Offset: 0x000602C0
		public long TotalBytesRead
		{
			get
			{
				return this._TotalBytesRead;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x0600148D RID: 5261 RVA: 0x000620C8 File Offset: 0x000602C8
		public int Crc32Result
		{
			get
			{
				return (int)(~(int)this._register);
			}
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x000620D4 File Offset: 0x000602D4
		public int GetCrc32(Stream input)
		{
			return this.GetCrc32AndCopy(input, null);
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x000620E0 File Offset: 0x000602E0
		public int GetCrc32AndCopy(Stream input, Stream output)
		{
			if (input == null)
			{
				throw new Exception("The input stream must not be null.");
			}
			byte[] array = new byte[8192];
			int num = 8192;
			this._TotalBytesRead = 0L;
			int i = input.Read(array, 0, num);
			if (output != null)
			{
				output.Write(array, 0, i);
			}
			this._TotalBytesRead += (long)i;
			while (i > 0)
			{
				this.SlurpBlock(array, 0, i);
				i = input.Read(array, 0, num);
				if (output != null)
				{
					output.Write(array, 0, i);
				}
				this._TotalBytesRead += (long)i;
			}
			return (int)(~(int)this._register);
		}

		// Token: 0x06001490 RID: 5264 RVA: 0x00062184 File Offset: 0x00060384
		public int ComputeCrc32(int W, byte B)
		{
			return this._InternalComputeCrc32((uint)W, B);
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x00062190 File Offset: 0x00060390
		internal int _InternalComputeCrc32(uint W, byte B)
		{
			return (int)(this.crc32Table[(int)((UIntPtr)((W ^ (uint)B) & 255U))] ^ (W >> 8));
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x000621A8 File Offset: 0x000603A8
		public void SlurpBlock(byte[] block, int offset, int count)
		{
			if (block == null)
			{
				throw new Exception("The data buffer must not be null.");
			}
			for (int i = 0; i < count; i++)
			{
				int num = offset + i;
				byte b = block[num];
				if (this.reverseBits)
				{
					uint num2 = (this._register >> 24) ^ (uint)b;
					this._register = (this._register << 8) ^ this.crc32Table[(int)((UIntPtr)num2)];
				}
				else
				{
					uint num3 = (this._register & 255U) ^ (uint)b;
					this._register = (this._register >> 8) ^ this.crc32Table[(int)((UIntPtr)num3)];
				}
			}
			this._TotalBytesRead += (long)count;
		}

		// Token: 0x06001493 RID: 5267 RVA: 0x0006224C File Offset: 0x0006044C
		public void UpdateCRC(byte b)
		{
			if (this.reverseBits)
			{
				uint num = (this._register >> 24) ^ (uint)b;
				this._register = (this._register << 8) ^ this.crc32Table[(int)((UIntPtr)num)];
			}
			else
			{
				uint num2 = (this._register & 255U) ^ (uint)b;
				this._register = (this._register >> 8) ^ this.crc32Table[(int)((UIntPtr)num2)];
			}
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x000622B4 File Offset: 0x000604B4
		public void UpdateCRC(byte b, int n)
		{
			while (n-- > 0)
			{
				if (this.reverseBits)
				{
					uint num = (this._register >> 24) ^ (uint)b;
					this._register = (this._register << 8) ^ this.crc32Table[(int)((UIntPtr)((num < 0U) ? (num + 256U) : num))];
				}
				else
				{
					uint num2 = (this._register & 255U) ^ (uint)b;
					this._register = (this._register >> 8) ^ this.crc32Table[(int)((UIntPtr)((num2 < 0U) ? (num2 + 256U) : num2))];
				}
			}
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x00062354 File Offset: 0x00060554
		private static uint ReverseBits(uint data)
		{
			uint num = ((data & 1431655765U) << 1) | ((data >> 1) & 1431655765U);
			num = ((num & 858993459U) << 2) | ((num >> 2) & 858993459U);
			num = ((num & 252645135U) << 4) | ((num >> 4) & 252645135U);
			return (num << 24) | ((num & 65280U) << 8) | ((num >> 8) & 65280U) | (num >> 24);
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x000623C0 File Offset: 0x000605C0
		private static byte ReverseBits(byte data)
		{
			uint num = (uint)data * 131586U;
			uint num2 = 17055760U;
			uint num3 = num & num2;
			uint num4 = (num << 2) & (num2 << 1);
			return (byte)(16781313U * (num3 + num4) >> 24);
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x000623F4 File Offset: 0x000605F4
		private void GenerateLookupTable()
		{
			this.crc32Table = new uint[256];
			byte b = 0;
			do
			{
				uint num = (uint)b;
				for (byte b2 = 8; b2 > 0; b2 -= 1)
				{
					if ((num & 1U) == 1U)
					{
						num = (num >> 1) ^ this.dwPolynomial;
					}
					else
					{
						num >>= 1;
					}
				}
				if (this.reverseBits)
				{
					this.crc32Table[(int)CRC32.ReverseBits(b)] = CRC32.ReverseBits(num);
				}
				else
				{
					this.crc32Table[(int)b] = num;
				}
				b += 1;
			}
			while (b != 0);
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x0006247C File Offset: 0x0006067C
		private uint gf2_matrix_times(uint[] matrix, uint vec)
		{
			uint num = 0U;
			int num2 = 0;
			while (vec != 0U)
			{
				if ((vec & 1U) == 1U)
				{
					num ^= matrix[num2];
				}
				vec >>= 1;
				num2++;
			}
			return num;
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x000624B4 File Offset: 0x000606B4
		private void gf2_matrix_square(uint[] square, uint[] mat)
		{
			for (int i = 0; i < 32; i++)
			{
				square[i] = this.gf2_matrix_times(mat, mat[i]);
			}
		}

		// Token: 0x0600149A RID: 5274 RVA: 0x000624E4 File Offset: 0x000606E4
		public void Combine(int crc, int length)
		{
			uint[] array = new uint[32];
			uint[] array2 = new uint[32];
			if (length == 0)
			{
				return;
			}
			uint num = ~this._register;
			array2[0] = this.dwPolynomial;
			uint num2 = 1U;
			for (int i = 1; i < 32; i++)
			{
				array2[i] = num2;
				num2 <<= 1;
			}
			this.gf2_matrix_square(array, array2);
			this.gf2_matrix_square(array2, array);
			uint num3 = (uint)length;
			do
			{
				this.gf2_matrix_square(array, array2);
				if ((num3 & 1U) == 1U)
				{
					num = this.gf2_matrix_times(array, num);
				}
				num3 >>= 1;
				if (num3 == 0U)
				{
					break;
				}
				this.gf2_matrix_square(array2, array);
				if ((num3 & 1U) == 1U)
				{
					num = this.gf2_matrix_times(array2, num);
				}
				num3 >>= 1;
			}
			while (num3 != 0U);
			num ^= (uint)crc;
			this._register = ~num;
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x000625B8 File Offset: 0x000607B8
		public void Reset()
		{
			this._register = uint.MaxValue;
		}

		// Token: 0x04000E03 RID: 3587
		private const int BUFFER_SIZE = 8192;

		// Token: 0x04000E04 RID: 3588
		private uint dwPolynomial;

		// Token: 0x04000E05 RID: 3589
		private long _TotalBytesRead;

		// Token: 0x04000E06 RID: 3590
		private bool reverseBits;

		// Token: 0x04000E07 RID: 3591
		private uint[] crc32Table;

		// Token: 0x04000E08 RID: 3592
		private uint _register = uint.MaxValue;
	}
}
