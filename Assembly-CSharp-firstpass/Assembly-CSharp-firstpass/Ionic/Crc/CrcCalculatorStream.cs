using System;
using System.IO;

namespace Ionic.Crc
{
	// Token: 0x020002D3 RID: 723
	public class CrcCalculatorStream : Stream, IDisposable
	{
		// Token: 0x0600149C RID: 5276 RVA: 0x000625C4 File Offset: 0x000607C4
		public CrcCalculatorStream(Stream stream)
			: this(true, CrcCalculatorStream.UnsetLengthLimit, stream, null)
		{
		}

		// Token: 0x0600149D RID: 5277 RVA: 0x000625D4 File Offset: 0x000607D4
		public CrcCalculatorStream(Stream stream, bool leaveOpen)
			: this(leaveOpen, CrcCalculatorStream.UnsetLengthLimit, stream, null)
		{
		}

		// Token: 0x0600149E RID: 5278 RVA: 0x000625E4 File Offset: 0x000607E4
		public CrcCalculatorStream(Stream stream, long length)
			: this(true, length, stream, null)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		// Token: 0x0600149F RID: 5279 RVA: 0x00062604 File Offset: 0x00060804
		public CrcCalculatorStream(Stream stream, long length, bool leaveOpen)
			: this(leaveOpen, length, stream, null)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		// Token: 0x060014A0 RID: 5280 RVA: 0x00062624 File Offset: 0x00060824
		public CrcCalculatorStream(Stream stream, long length, bool leaveOpen, CRC32 crc32)
			: this(leaveOpen, length, stream, crc32)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		// Token: 0x060014A1 RID: 5281 RVA: 0x00062644 File Offset: 0x00060844
		private CrcCalculatorStream(bool leaveOpen, long length, Stream stream, CRC32 crc32)
		{
			this._innerStream = stream;
			this._Crc32 = crc32 ?? new CRC32();
			this._lengthLimit = length;
			this._leaveOpen = leaveOpen;
		}

		// Token: 0x060014A3 RID: 5283 RVA: 0x00062698 File Offset: 0x00060898
		void IDisposable.Dispose()
		{
			this.Close();
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060014A4 RID: 5284 RVA: 0x000626A0 File Offset: 0x000608A0
		public long TotalBytesSlurped
		{
			get
			{
				return this._Crc32.TotalBytesRead;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060014A5 RID: 5285 RVA: 0x000626B0 File Offset: 0x000608B0
		public int Crc
		{
			get
			{
				return this._Crc32.Crc32Result;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060014A6 RID: 5286 RVA: 0x000626C0 File Offset: 0x000608C0
		// (set) Token: 0x060014A7 RID: 5287 RVA: 0x000626C8 File Offset: 0x000608C8
		public bool LeaveOpen
		{
			get
			{
				return this._leaveOpen;
			}
			set
			{
				this._leaveOpen = value;
			}
		}

		// Token: 0x060014A8 RID: 5288 RVA: 0x000626D4 File Offset: 0x000608D4
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = count;
			if (this._lengthLimit != CrcCalculatorStream.UnsetLengthLimit)
			{
				if (this._Crc32.TotalBytesRead >= this._lengthLimit)
				{
					return 0;
				}
				long num2 = this._lengthLimit - this._Crc32.TotalBytesRead;
				if (num2 < (long)count)
				{
					num = (int)num2;
				}
			}
			int num3 = this._innerStream.Read(buffer, offset, num);
			if (num3 > 0)
			{
				this._Crc32.SlurpBlock(buffer, offset, num3);
			}
			return num3;
		}

		// Token: 0x060014A9 RID: 5289 RVA: 0x00062750 File Offset: 0x00060950
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (count > 0)
			{
				this._Crc32.SlurpBlock(buffer, offset, count);
			}
			this._innerStream.Write(buffer, offset, count);
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060014AA RID: 5290 RVA: 0x00062778 File Offset: 0x00060978
		public override bool CanRead
		{
			get
			{
				return this._innerStream.CanRead;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060014AB RID: 5291 RVA: 0x00062788 File Offset: 0x00060988
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060014AC RID: 5292 RVA: 0x0006278C File Offset: 0x0006098C
		public override bool CanWrite
		{
			get
			{
				return this._innerStream.CanWrite;
			}
		}

		// Token: 0x060014AD RID: 5293 RVA: 0x0006279C File Offset: 0x0006099C
		public override void Flush()
		{
			this._innerStream.Flush();
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060014AE RID: 5294 RVA: 0x000627AC File Offset: 0x000609AC
		public override long Length
		{
			get
			{
				if (this._lengthLimit == CrcCalculatorStream.UnsetLengthLimit)
				{
					return this._innerStream.Length;
				}
				return this._lengthLimit;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060014AF RID: 5295 RVA: 0x000627DC File Offset: 0x000609DC
		// (set) Token: 0x060014B0 RID: 5296 RVA: 0x000627EC File Offset: 0x000609EC
		public override long Position
		{
			get
			{
				return this._Crc32.TotalBytesRead;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x060014B1 RID: 5297 RVA: 0x000627F4 File Offset: 0x000609F4
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060014B2 RID: 5298 RVA: 0x000627FC File Offset: 0x000609FC
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060014B3 RID: 5299 RVA: 0x00062804 File Offset: 0x00060A04
		public override void Close()
		{
			base.Close();
			if (!this._leaveOpen)
			{
				this._innerStream.Close();
			}
		}

		// Token: 0x04000E09 RID: 3593
		private static readonly long UnsetLengthLimit = -99L;

		// Token: 0x04000E0A RID: 3594
		internal Stream _innerStream;

		// Token: 0x04000E0B RID: 3595
		private CRC32 _Crc32;

		// Token: 0x04000E0C RID: 3596
		private long _lengthLimit = -99L;

		// Token: 0x04000E0D RID: 3597
		private bool _leaveOpen;
	}
}
