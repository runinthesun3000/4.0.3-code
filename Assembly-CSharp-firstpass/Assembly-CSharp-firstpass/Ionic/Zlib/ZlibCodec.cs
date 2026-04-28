using System;
using System.Runtime.InteropServices;

namespace Ionic.Zlib
{
	// Token: 0x020002EE RID: 750
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000D")]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	public sealed class ZlibCodec
	{
		// Token: 0x0600156A RID: 5482 RVA: 0x0006AE60 File Offset: 0x00069060
		public ZlibCodec()
		{
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x0006AE78 File Offset: 0x00069078
		public ZlibCodec(CompressionMode mode)
		{
			if (mode == CompressionMode.Compress)
			{
				int num = this.InitializeDeflate();
				if (num != 0)
				{
					throw new ZlibException("Cannot initialize for deflate.");
				}
			}
			else
			{
				if (mode != CompressionMode.Decompress)
				{
					throw new ZlibException("Invalid ZlibStreamFlavor.");
				}
				int num2 = this.InitializeInflate();
				if (num2 != 0)
				{
					throw new ZlibException("Cannot initialize for inflate.");
				}
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x0600156C RID: 5484 RVA: 0x0006AEEC File Offset: 0x000690EC
		public int Adler32
		{
			get
			{
				return (int)this._Adler32;
			}
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x0006AEF4 File Offset: 0x000690F4
		public int InitializeInflate()
		{
			return this.InitializeInflate(this.WindowBits);
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x0006AF04 File Offset: 0x00069104
		public int InitializeInflate(bool expectRfc1950Header)
		{
			return this.InitializeInflate(this.WindowBits, expectRfc1950Header);
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x0006AF14 File Offset: 0x00069114
		public int InitializeInflate(int windowBits)
		{
			this.WindowBits = windowBits;
			return this.InitializeInflate(windowBits, true);
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x0006AF28 File Offset: 0x00069128
		public int InitializeInflate(int windowBits, bool expectRfc1950Header)
		{
			this.WindowBits = windowBits;
			if (this.dstate != null)
			{
				throw new ZlibException("You may not call InitializeInflate() after calling InitializeDeflate().");
			}
			this.istate = new InflateManager(expectRfc1950Header);
			return this.istate.Initialize(this, windowBits);
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x0006AF6C File Offset: 0x0006916C
		public int Inflate(FlushType flush)
		{
			if (this.istate == null)
			{
				throw new ZlibException("No Inflate State!");
			}
			return this.istate.Inflate(flush);
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x0006AF9C File Offset: 0x0006919C
		public int EndInflate()
		{
			if (this.istate == null)
			{
				throw new ZlibException("No Inflate State!");
			}
			int num = this.istate.End();
			this.istate = null;
			return num;
		}

		// Token: 0x06001573 RID: 5491 RVA: 0x0006AFD4 File Offset: 0x000691D4
		public int SyncInflate()
		{
			if (this.istate == null)
			{
				throw new ZlibException("No Inflate State!");
			}
			return this.istate.Sync();
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x0006AFF8 File Offset: 0x000691F8
		public int InitializeDeflate()
		{
			return this._InternalInitializeDeflate(true);
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x0006B004 File Offset: 0x00069204
		public int InitializeDeflate(CompressionLevel level)
		{
			this.CompressLevel = level;
			return this._InternalInitializeDeflate(true);
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x0006B014 File Offset: 0x00069214
		public int InitializeDeflate(CompressionLevel level, bool wantRfc1950Header)
		{
			this.CompressLevel = level;
			return this._InternalInitializeDeflate(wantRfc1950Header);
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x0006B024 File Offset: 0x00069224
		public int InitializeDeflate(CompressionLevel level, int bits)
		{
			this.CompressLevel = level;
			this.WindowBits = bits;
			return this._InternalInitializeDeflate(true);
		}

		// Token: 0x06001578 RID: 5496 RVA: 0x0006B03C File Offset: 0x0006923C
		public int InitializeDeflate(CompressionLevel level, int bits, bool wantRfc1950Header)
		{
			this.CompressLevel = level;
			this.WindowBits = bits;
			return this._InternalInitializeDeflate(wantRfc1950Header);
		}

		// Token: 0x06001579 RID: 5497 RVA: 0x0006B054 File Offset: 0x00069254
		private int _InternalInitializeDeflate(bool wantRfc1950Header)
		{
			if (this.istate != null)
			{
				throw new ZlibException("You may not call InitializeDeflate() after calling InitializeInflate().");
			}
			this.dstate = new DeflateManager();
			this.dstate.WantRfc1950HeaderBytes = wantRfc1950Header;
			return this.dstate.Initialize(this, this.CompressLevel, this.WindowBits, this.Strategy);
		}

		// Token: 0x0600157A RID: 5498 RVA: 0x0006B0AC File Offset: 0x000692AC
		public int Deflate(FlushType flush)
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			return this.dstate.Deflate(flush);
		}

		// Token: 0x0600157B RID: 5499 RVA: 0x0006B0DC File Offset: 0x000692DC
		public int EndDeflate()
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			this.dstate = null;
			return 0;
		}

		// Token: 0x0600157C RID: 5500 RVA: 0x0006B0FC File Offset: 0x000692FC
		public void ResetDeflate()
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			this.dstate.Reset();
		}

		// Token: 0x0600157D RID: 5501 RVA: 0x0006B120 File Offset: 0x00069320
		public int SetDeflateParams(CompressionLevel level, CompressionStrategy strategy)
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			return this.dstate.SetParams(level, strategy);
		}

		// Token: 0x0600157E RID: 5502 RVA: 0x0006B148 File Offset: 0x00069348
		public int SetDictionary(byte[] dictionary)
		{
			if (this.istate != null)
			{
				return this.istate.SetDictionary(dictionary);
			}
			if (this.dstate != null)
			{
				return this.dstate.SetDictionary(dictionary);
			}
			throw new ZlibException("No Inflate or Deflate state!");
		}

		// Token: 0x0600157F RID: 5503 RVA: 0x0006B190 File Offset: 0x00069390
		internal void flush_pending()
		{
			int num = this.dstate.pendingCount;
			if (num > this.AvailableBytesOut)
			{
				num = this.AvailableBytesOut;
			}
			if (num == 0)
			{
				return;
			}
			if (this.dstate.pending.Length <= this.dstate.nextPending || this.OutputBuffer.Length <= this.NextOut || this.dstate.pending.Length < this.dstate.nextPending + num || this.OutputBuffer.Length < this.NextOut + num)
			{
				throw new ZlibException(string.Format("Invalid State. (pending.Length={0}, pendingCount={1})", this.dstate.pending.Length, this.dstate.pendingCount));
			}
			Array.Copy(this.dstate.pending, this.dstate.nextPending, this.OutputBuffer, this.NextOut, num);
			this.NextOut += num;
			this.dstate.nextPending += num;
			this.TotalBytesOut += (long)num;
			this.AvailableBytesOut -= num;
			this.dstate.pendingCount -= num;
			if (this.dstate.pendingCount == 0)
			{
				this.dstate.nextPending = 0;
			}
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x0006B2F0 File Offset: 0x000694F0
		internal int read_buf(byte[] buf, int start, int size)
		{
			int num = this.AvailableBytesIn;
			if (num > size)
			{
				num = size;
			}
			if (num == 0)
			{
				return 0;
			}
			this.AvailableBytesIn -= num;
			if (this.dstate.WantRfc1950HeaderBytes)
			{
				this._Adler32 = Adler.Adler32(this._Adler32, this.InputBuffer, this.NextIn, num);
			}
			Array.Copy(this.InputBuffer, this.NextIn, buf, start, num);
			this.NextIn += num;
			this.TotalBytesIn += (long)num;
			return num;
		}

		// Token: 0x04000F3B RID: 3899
		public byte[] InputBuffer;

		// Token: 0x04000F3C RID: 3900
		public int NextIn;

		// Token: 0x04000F3D RID: 3901
		public int AvailableBytesIn;

		// Token: 0x04000F3E RID: 3902
		public long TotalBytesIn;

		// Token: 0x04000F3F RID: 3903
		public byte[] OutputBuffer;

		// Token: 0x04000F40 RID: 3904
		public int NextOut;

		// Token: 0x04000F41 RID: 3905
		public int AvailableBytesOut;

		// Token: 0x04000F42 RID: 3906
		public long TotalBytesOut;

		// Token: 0x04000F43 RID: 3907
		public string Message;

		// Token: 0x04000F44 RID: 3908
		internal DeflateManager dstate;

		// Token: 0x04000F45 RID: 3909
		internal InflateManager istate;

		// Token: 0x04000F46 RID: 3910
		internal uint _Adler32;

		// Token: 0x04000F47 RID: 3911
		public CompressionLevel CompressLevel = CompressionLevel.Default;

		// Token: 0x04000F48 RID: 3912
		public int WindowBits = 15;

		// Token: 0x04000F49 RID: 3913
		public CompressionStrategy Strategy;
	}
}
