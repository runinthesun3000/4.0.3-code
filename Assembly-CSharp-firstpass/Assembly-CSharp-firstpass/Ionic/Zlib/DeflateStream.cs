using System;
using System.IO;

namespace Ionic.Zlib
{
	// Token: 0x020002D8 RID: 728
	public class DeflateStream : Stream
	{
		// Token: 0x060014E0 RID: 5344 RVA: 0x000650A0 File Offset: 0x000632A0
		public DeflateStream(Stream stream, CompressionMode mode)
			: this(stream, mode, CompressionLevel.Default, false)
		{
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x000650AC File Offset: 0x000632AC
		public DeflateStream(Stream stream, CompressionMode mode, CompressionLevel level)
			: this(stream, mode, level, false)
		{
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x000650B8 File Offset: 0x000632B8
		public DeflateStream(Stream stream, CompressionMode mode, bool leaveOpen)
			: this(stream, mode, CompressionLevel.Default, leaveOpen)
		{
		}

		// Token: 0x060014E3 RID: 5347 RVA: 0x000650C4 File Offset: 0x000632C4
		public DeflateStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen)
		{
			this._innerStream = stream;
			this._baseStream = new ZlibBaseStream(stream, mode, level, ZlibStreamFlavor.DEFLATE, leaveOpen);
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060014E4 RID: 5348 RVA: 0x000650F4 File Offset: 0x000632F4
		// (set) Token: 0x060014E5 RID: 5349 RVA: 0x00065104 File Offset: 0x00063304
		public virtual FlushType FlushMode
		{
			get
			{
				return this._baseStream._flushMode;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				this._baseStream._flushMode = value;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060014E6 RID: 5350 RVA: 0x00065134 File Offset: 0x00063334
		// (set) Token: 0x060014E7 RID: 5351 RVA: 0x00065144 File Offset: 0x00063344
		public int BufferSize
		{
			get
			{
				return this._baseStream._bufferSize;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				if (this._baseStream._workingBuffer != null)
				{
					throw new ZlibException("The working buffer is already set.");
				}
				if (value < 1024)
				{
					throw new ZlibException(string.Format("Don't be silly. {0} bytes?? Use a bigger buffer, at least {1}.", value, 1024));
				}
				this._baseStream._bufferSize = value;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x060014E8 RID: 5352 RVA: 0x000651BC File Offset: 0x000633BC
		// (set) Token: 0x060014E9 RID: 5353 RVA: 0x000651CC File Offset: 0x000633CC
		public CompressionStrategy Strategy
		{
			get
			{
				return this._baseStream.Strategy;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				this._baseStream.Strategy = value;
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x060014EA RID: 5354 RVA: 0x000651FC File Offset: 0x000633FC
		public virtual long TotalIn
		{
			get
			{
				return this._baseStream._z.TotalBytesIn;
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x060014EB RID: 5355 RVA: 0x00065210 File Offset: 0x00063410
		public virtual long TotalOut
		{
			get
			{
				return this._baseStream._z.TotalBytesOut;
			}
		}

		// Token: 0x060014EC RID: 5356 RVA: 0x00065224 File Offset: 0x00063424
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (!this._disposed)
				{
					if (disposing && this._baseStream != null)
					{
						this._baseStream.Close();
					}
					this._disposed = true;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x060014ED RID: 5357 RVA: 0x00065288 File Offset: 0x00063488
		public override bool CanRead
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				return this._baseStream._stream.CanRead;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x060014EE RID: 5358 RVA: 0x000652BC File Offset: 0x000634BC
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x060014EF RID: 5359 RVA: 0x000652C0 File Offset: 0x000634C0
		public override bool CanWrite
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				return this._baseStream._stream.CanWrite;
			}
		}

		// Token: 0x060014F0 RID: 5360 RVA: 0x000652F4 File Offset: 0x000634F4
		public override void Flush()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("DeflateStream");
			}
			this._baseStream.Flush();
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x060014F1 RID: 5361 RVA: 0x00065318 File Offset: 0x00063518
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x060014F2 RID: 5362 RVA: 0x00065320 File Offset: 0x00063520
		// (set) Token: 0x060014F3 RID: 5363 RVA: 0x00065374 File Offset: 0x00063574
		public override long Position
		{
			get
			{
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Writer)
				{
					return this._baseStream._z.TotalBytesOut;
				}
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Reader)
				{
					return this._baseStream._z.TotalBytesIn;
				}
				return 0L;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x0006537C File Offset: 0x0006357C
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("DeflateStream");
			}
			return this._baseStream.Read(buffer, offset, count);
		}

		// Token: 0x060014F5 RID: 5365 RVA: 0x000653B0 File Offset: 0x000635B0
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060014F6 RID: 5366 RVA: 0x000653B8 File Offset: 0x000635B8
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060014F7 RID: 5367 RVA: 0x000653C0 File Offset: 0x000635C0
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("DeflateStream");
			}
			this._baseStream.Write(buffer, offset, count);
		}

		// Token: 0x060014F8 RID: 5368 RVA: 0x000653F4 File Offset: 0x000635F4
		public static byte[] CompressString(string s)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new DeflateStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressString(s, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x060014F9 RID: 5369 RVA: 0x00065454 File Offset: 0x00063654
		public static byte[] CompressBuffer(byte[] b)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new DeflateStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressBuffer(b, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x060014FA RID: 5370 RVA: 0x000654B4 File Offset: 0x000636B4
		public static string UncompressString(byte[] compressed)
		{
			string text;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new DeflateStream(memoryStream, CompressionMode.Decompress);
				text = ZlibBaseStream.UncompressString(compressed, stream);
			}
			return text;
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x0006550C File Offset: 0x0006370C
		public static byte[] UncompressBuffer(byte[] compressed)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new DeflateStream(memoryStream, CompressionMode.Decompress);
				array = ZlibBaseStream.UncompressBuffer(compressed, stream);
			}
			return array;
		}

		// Token: 0x04000E67 RID: 3687
		internal ZlibBaseStream _baseStream;

		// Token: 0x04000E68 RID: 3688
		internal Stream _innerStream;

		// Token: 0x04000E69 RID: 3689
		private bool _disposed;
	}
}
