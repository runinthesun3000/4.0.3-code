using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Ionic.Crc;

namespace Ionic.Zlib
{
	// Token: 0x020002EC RID: 748
	internal class ZlibBaseStream : Stream
	{
		// Token: 0x06001551 RID: 5457 RVA: 0x00069FC8 File Offset: 0x000681C8
		public ZlibBaseStream(Stream stream, CompressionMode compressionMode, CompressionLevel level, ZlibStreamFlavor flavor, bool leaveOpen)
		{
			this._flushMode = FlushType.None;
			this._stream = stream;
			this._leaveOpen = leaveOpen;
			this._compressionMode = compressionMode;
			this._flavor = flavor;
			this._level = level;
			if (flavor == ZlibStreamFlavor.GZIP)
			{
				this.crc = new CRC32();
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06001552 RID: 5458 RVA: 0x0006A03C File Offset: 0x0006823C
		internal int Crc32
		{
			get
			{
				if (this.crc == null)
				{
					return 0;
				}
				return this.crc.Crc32Result;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06001553 RID: 5459 RVA: 0x0006A058 File Offset: 0x00068258
		protected internal bool _wantCompress
		{
			get
			{
				return this._compressionMode == CompressionMode.Compress;
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06001554 RID: 5460 RVA: 0x0006A064 File Offset: 0x00068264
		private ZlibCodec z
		{
			get
			{
				if (this._z == null)
				{
					bool flag = this._flavor == ZlibStreamFlavor.ZLIB;
					this._z = new ZlibCodec();
					if (this._compressionMode == CompressionMode.Decompress)
					{
						this._z.InitializeInflate(flag);
					}
					else
					{
						this._z.Strategy = this.Strategy;
						this._z.InitializeDeflate(this._level, flag);
					}
				}
				return this._z;
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06001555 RID: 5461 RVA: 0x0006A0E0 File Offset: 0x000682E0
		private byte[] workingBuffer
		{
			get
			{
				if (this._workingBuffer == null)
				{
					this._workingBuffer = new byte[this._bufferSize];
				}
				return this._workingBuffer;
			}
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x0006A110 File Offset: 0x00068310
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this.crc != null)
			{
				this.crc.SlurpBlock(buffer, offset, count);
			}
			if (this._streamMode == ZlibBaseStream.StreamMode.Undefined)
			{
				this._streamMode = ZlibBaseStream.StreamMode.Writer;
			}
			else if (this._streamMode != ZlibBaseStream.StreamMode.Writer)
			{
				throw new ZlibException("Cannot Write after Reading.");
			}
			if (count == 0)
			{
				return;
			}
			this.z.InputBuffer = buffer;
			this._z.NextIn = offset;
			this._z.AvailableBytesIn = count;
			for (;;)
			{
				this._z.OutputBuffer = this.workingBuffer;
				this._z.NextOut = 0;
				this._z.AvailableBytesOut = this._workingBuffer.Length;
				int num = ((!this._wantCompress) ? this._z.Inflate(this._flushMode) : this._z.Deflate(this._flushMode));
				if (num != 0 && num != 1)
				{
					break;
				}
				this._stream.Write(this._workingBuffer, 0, this._workingBuffer.Length - this._z.AvailableBytesOut);
				bool flag = this._z.AvailableBytesIn == 0 && this._z.AvailableBytesOut != 0;
				if (this._flavor == ZlibStreamFlavor.GZIP && !this._wantCompress)
				{
					flag = this._z.AvailableBytesIn == 8 && this._z.AvailableBytesOut != 0;
				}
				if (flag)
				{
					return;
				}
			}
			throw new ZlibException(((!this._wantCompress) ? "in" : "de") + "flating: " + this._z.Message);
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x0006A2C8 File Offset: 0x000684C8
		private void finish()
		{
			if (this._z == null)
			{
				return;
			}
			if (this._streamMode == ZlibBaseStream.StreamMode.Writer)
			{
				int num;
				for (;;)
				{
					this._z.OutputBuffer = this.workingBuffer;
					this._z.NextOut = 0;
					this._z.AvailableBytesOut = this._workingBuffer.Length;
					num = ((!this._wantCompress) ? this._z.Inflate(FlushType.Finish) : this._z.Deflate(FlushType.Finish));
					if (num != 1 && num != 0)
					{
						break;
					}
					if (this._workingBuffer.Length - this._z.AvailableBytesOut > 0)
					{
						this._stream.Write(this._workingBuffer, 0, this._workingBuffer.Length - this._z.AvailableBytesOut);
					}
					bool flag = this._z.AvailableBytesIn == 0 && this._z.AvailableBytesOut != 0;
					if (this._flavor == ZlibStreamFlavor.GZIP && !this._wantCompress)
					{
						flag = this._z.AvailableBytesIn == 8 && this._z.AvailableBytesOut != 0;
					}
					if (flag)
					{
						goto Block_12;
					}
				}
				string text = ((!this._wantCompress) ? "in" : "de") + "flating";
				if (this._z.Message == null)
				{
					throw new ZlibException(string.Format("{0}: (rc = {1})", text, num));
				}
				throw new ZlibException(text + ": " + this._z.Message);
				Block_12:
				this.Flush();
				if (this._flavor == ZlibStreamFlavor.GZIP)
				{
					if (!this._wantCompress)
					{
						throw new ZlibException("Writing with decompression is not supported.");
					}
					int crc32Result = this.crc.Crc32Result;
					this._stream.Write(BitConverter.GetBytes(crc32Result), 0, 4);
					int num2 = (int)(this.crc.TotalBytesRead & (long)((ulong)(-1)));
					this._stream.Write(BitConverter.GetBytes(num2), 0, 4);
				}
			}
			else if (this._streamMode == ZlibBaseStream.StreamMode.Reader && this._flavor == ZlibStreamFlavor.GZIP)
			{
				if (this._wantCompress)
				{
					throw new ZlibException("Reading with compression is not supported.");
				}
				if (this._z.TotalBytesOut == 0L)
				{
					return;
				}
				byte[] array = new byte[8];
				if (this._z.AvailableBytesIn < 8)
				{
					Array.Copy(this._z.InputBuffer, this._z.NextIn, array, 0, this._z.AvailableBytesIn);
					int num3 = 8 - this._z.AvailableBytesIn;
					int num4 = this._stream.Read(array, this._z.AvailableBytesIn, num3);
					if (num3 != num4)
					{
						throw new ZlibException(string.Format("Missing or incomplete GZIP trailer. Expected 8 bytes, got {0}.", this._z.AvailableBytesIn + num4));
					}
				}
				else
				{
					Array.Copy(this._z.InputBuffer, this._z.NextIn, array, 0, array.Length);
				}
				int num5 = BitConverter.ToInt32(array, 0);
				int crc32Result2 = this.crc.Crc32Result;
				int num6 = BitConverter.ToInt32(array, 4);
				int num7 = (int)(this._z.TotalBytesOut & (long)((ulong)(-1)));
				if (crc32Result2 != num5)
				{
					throw new ZlibException(string.Format("Bad CRC32 in GZIP trailer. (actual({0:X8})!=expected({1:X8}))", crc32Result2, num5));
				}
				if (num7 != num6)
				{
					throw new ZlibException(string.Format("Bad size in GZIP trailer. (actual({0})!=expected({1}))", num7, num6));
				}
			}
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x0006A66C File Offset: 0x0006886C
		private void end()
		{
			if (this.z == null)
			{
				return;
			}
			if (this._wantCompress)
			{
				this._z.EndDeflate();
			}
			else
			{
				this._z.EndInflate();
			}
			this._z = null;
		}

		// Token: 0x06001559 RID: 5465 RVA: 0x0006A6B4 File Offset: 0x000688B4
		public override void Close()
		{
			if (this._stream == null)
			{
				return;
			}
			try
			{
				this.finish();
			}
			finally
			{
				this.end();
				if (!this._leaveOpen)
				{
					this._stream.Close();
				}
				this._stream = null;
			}
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x0006A718 File Offset: 0x00068918
		public override void Flush()
		{
			this._stream.Flush();
		}

		// Token: 0x0600155B RID: 5467 RVA: 0x0006A728 File Offset: 0x00068928
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x0006A730 File Offset: 0x00068930
		public override void SetLength(long value)
		{
			this._stream.SetLength(value);
		}

		// Token: 0x0600155D RID: 5469 RVA: 0x0006A740 File Offset: 0x00068940
		private string ReadZeroTerminatedString()
		{
			List<byte> list = new List<byte>();
			bool flag = false;
			for (;;)
			{
				int num = this._stream.Read(this._buf1, 0, 1);
				if (num != 1)
				{
					break;
				}
				if (this._buf1[0] == 0)
				{
					flag = true;
				}
				else
				{
					list.Add(this._buf1[0]);
				}
				if (flag)
				{
					goto Block_3;
				}
			}
			throw new ZlibException("Unexpected EOF reading GZIP header.");
			Block_3:
			byte[] array = list.ToArray();
			return GZipStream.iso8859dash1.GetString(array, 0, array.Length);
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x0006A7BC File Offset: 0x000689BC
		private int _ReadAndValidateGzipHeader()
		{
			int num = 0;
			byte[] array = new byte[10];
			int num2 = this._stream.Read(array, 0, array.Length);
			if (num2 == 0)
			{
				return 0;
			}
			if (num2 != 10)
			{
				throw new ZlibException("Not a valid GZIP stream.");
			}
			if (array[0] != 31 || array[1] != 139 || array[2] != 8)
			{
				throw new ZlibException("Bad GZIP header.");
			}
			int num3 = BitConverter.ToInt32(array, 4);
			this._GzipMtime = GZipStream._unixEpoch.AddSeconds((double)num3);
			num += num2;
			if ((array[3] & 4) == 4)
			{
				num2 = this._stream.Read(array, 0, 2);
				num += num2;
				short num4 = (short)((int)array[0] + (int)array[1] * 256);
				byte[] array2 = new byte[(int)num4];
				num2 = this._stream.Read(array2, 0, array2.Length);
				if (num2 != (int)num4)
				{
					throw new ZlibException("Unexpected end-of-file reading GZIP header.");
				}
				num += num2;
			}
			if ((array[3] & 8) == 8)
			{
				this._GzipFileName = this.ReadZeroTerminatedString();
			}
			if ((array[3] & 16) == 16)
			{
				this._GzipComment = this.ReadZeroTerminatedString();
			}
			if ((array[3] & 2) == 2)
			{
				this.Read(this._buf1, 0, 1);
			}
			return num;
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x0006A8F8 File Offset: 0x00068AF8
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._streamMode == ZlibBaseStream.StreamMode.Undefined)
			{
				if (!this._stream.CanRead)
				{
					throw new ZlibException("The stream is not readable.");
				}
				this._streamMode = ZlibBaseStream.StreamMode.Reader;
				this.z.AvailableBytesIn = 0;
				if (this._flavor == ZlibStreamFlavor.GZIP)
				{
					this._gzipHeaderByteCount = this._ReadAndValidateGzipHeader();
					if (this._gzipHeaderByteCount == 0)
					{
						return 0;
					}
				}
			}
			if (this._streamMode != ZlibBaseStream.StreamMode.Reader)
			{
				throw new ZlibException("Cannot Read after Writing.");
			}
			if (count == 0)
			{
				return 0;
			}
			if (this.nomoreinput && this._wantCompress)
			{
				return 0;
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (offset < buffer.GetLowerBound(0))
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (offset + count > buffer.GetLength(0))
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this._z.OutputBuffer = buffer;
			this._z.NextOut = offset;
			this._z.AvailableBytesOut = count;
			this._z.InputBuffer = this.workingBuffer;
			int num;
			for (;;)
			{
				if (this._z.AvailableBytesIn == 0 && !this.nomoreinput)
				{
					this._z.NextIn = 0;
					this._z.AvailableBytesIn = this._stream.Read(this._workingBuffer, 0, this._workingBuffer.Length);
					if (this._z.AvailableBytesIn == 0)
					{
						this.nomoreinput = true;
					}
				}
				num = ((!this._wantCompress) ? this._z.Inflate(this._flushMode) : this._z.Deflate(this._flushMode));
				if (this.nomoreinput && num == -5)
				{
					break;
				}
				if (num != 0 && num != 1)
				{
					goto Block_20;
				}
				if ((this.nomoreinput || num == 1) && this._z.AvailableBytesOut == count)
				{
					goto Block_23;
				}
				if (this._z.AvailableBytesOut <= 0 || this.nomoreinput || num != 0)
				{
					goto IL_0263;
				}
			}
			return 0;
			Block_20:
			throw new ZlibException(string.Format("{0}flating:  rc={1}  msg={2}", (!this._wantCompress) ? "in" : "de", num, this._z.Message));
			Block_23:
			IL_0263:
			if (this._z.AvailableBytesOut > 0)
			{
				if (num != 0 || this._z.AvailableBytesIn == 0)
				{
				}
				if (this.nomoreinput && this._wantCompress)
				{
					num = this._z.Deflate(FlushType.Finish);
					if (num != 0 && num != 1)
					{
						throw new ZlibException(string.Format("Deflating:  rc={0}  msg={1}", num, this._z.Message));
					}
				}
			}
			num = count - this._z.AvailableBytesOut;
			if (this.crc != null)
			{
				this.crc.SlurpBlock(buffer, offset, num);
			}
			return num;
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06001560 RID: 5472 RVA: 0x0006AC08 File Offset: 0x00068E08
		public override bool CanRead
		{
			get
			{
				return this._stream.CanRead;
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06001561 RID: 5473 RVA: 0x0006AC18 File Offset: 0x00068E18
		public override bool CanSeek
		{
			get
			{
				return this._stream.CanSeek;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06001562 RID: 5474 RVA: 0x0006AC28 File Offset: 0x00068E28
		public override bool CanWrite
		{
			get
			{
				return this._stream.CanWrite;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06001563 RID: 5475 RVA: 0x0006AC38 File Offset: 0x00068E38
		public override long Length
		{
			get
			{
				return this._stream.Length;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06001564 RID: 5476 RVA: 0x0006AC48 File Offset: 0x00068E48
		// (set) Token: 0x06001565 RID: 5477 RVA: 0x0006AC50 File Offset: 0x00068E50
		public override long Position
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x0006AC58 File Offset: 0x00068E58
		public static void CompressString(string s, Stream compressor)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			try
			{
				compressor.Write(bytes, 0, bytes.Length);
			}
			finally
			{
				if (compressor != null)
				{
					((IDisposable)compressor).Dispose();
				}
			}
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x0006ACAC File Offset: 0x00068EAC
		public static void CompressBuffer(byte[] b, Stream compressor)
		{
			try
			{
				compressor.Write(b, 0, b.Length);
			}
			finally
			{
				if (compressor != null)
				{
					((IDisposable)compressor).Dispose();
				}
			}
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x0006ACF4 File Offset: 0x00068EF4
		public static string UncompressString(byte[] compressed, Stream decompressor)
		{
			byte[] array = new byte[1024];
			Encoding utf = Encoding.UTF8;
			string text;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				try
				{
					int num;
					while ((num = decompressor.Read(array, 0, array.Length)) != 0)
					{
						memoryStream.Write(array, 0, num);
					}
				}
				finally
				{
					if (decompressor != null)
					{
						((IDisposable)decompressor).Dispose();
					}
				}
				memoryStream.Seek(0L, SeekOrigin.Begin);
				StreamReader streamReader = new StreamReader(memoryStream, utf);
				text = streamReader.ReadToEnd();
			}
			return text;
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x0006ADB8 File Offset: 0x00068FB8
		public static byte[] UncompressBuffer(byte[] compressed, Stream decompressor)
		{
			byte[] array = new byte[1024];
			byte[] array2;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				try
				{
					int num;
					while ((num = decompressor.Read(array, 0, array.Length)) != 0)
					{
						memoryStream.Write(array, 0, num);
					}
				}
				finally
				{
					if (decompressor != null)
					{
						((IDisposable)decompressor).Dispose();
					}
				}
				array2 = memoryStream.ToArray();
			}
			return array2;
		}

		// Token: 0x04000F25 RID: 3877
		protected internal ZlibCodec _z;

		// Token: 0x04000F26 RID: 3878
		protected internal ZlibBaseStream.StreamMode _streamMode = ZlibBaseStream.StreamMode.Undefined;

		// Token: 0x04000F27 RID: 3879
		protected internal FlushType _flushMode;

		// Token: 0x04000F28 RID: 3880
		protected internal ZlibStreamFlavor _flavor;

		// Token: 0x04000F29 RID: 3881
		protected internal CompressionMode _compressionMode;

		// Token: 0x04000F2A RID: 3882
		protected internal CompressionLevel _level;

		// Token: 0x04000F2B RID: 3883
		protected internal bool _leaveOpen;

		// Token: 0x04000F2C RID: 3884
		protected internal byte[] _workingBuffer;

		// Token: 0x04000F2D RID: 3885
		protected internal int _bufferSize = 16384;

		// Token: 0x04000F2E RID: 3886
		protected internal byte[] _buf1 = new byte[1];

		// Token: 0x04000F2F RID: 3887
		protected internal Stream _stream;

		// Token: 0x04000F30 RID: 3888
		protected internal CompressionStrategy Strategy;

		// Token: 0x04000F31 RID: 3889
		private CRC32 crc;

		// Token: 0x04000F32 RID: 3890
		protected internal string _GzipFileName;

		// Token: 0x04000F33 RID: 3891
		protected internal string _GzipComment;

		// Token: 0x04000F34 RID: 3892
		protected internal DateTime _GzipMtime;

		// Token: 0x04000F35 RID: 3893
		protected internal int _gzipHeaderByteCount;

		// Token: 0x04000F36 RID: 3894
		private bool nomoreinput;

		// Token: 0x020002ED RID: 749
		internal enum StreamMode
		{
			// Token: 0x04000F38 RID: 3896
			Writer,
			// Token: 0x04000F39 RID: 3897
			Reader,
			// Token: 0x04000F3A RID: 3898
			Undefined
		}
	}
}
