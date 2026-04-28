using System;
using System.IO;

namespace Ionic.Zlib
{
	// Token: 0x020002F0 RID: 752
	public class ZlibStream : Stream
	{
		// Token: 0x06001581 RID: 5505 RVA: 0x0006B384 File Offset: 0x00069584
		public ZlibStream(Stream stream, CompressionMode mode)
			: this(stream, mode, CompressionLevel.Default, false)
		{
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x0006B390 File Offset: 0x00069590
		public ZlibStream(Stream stream, CompressionMode mode, CompressionLevel level)
			: this(stream, mode, level, false)
		{
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x0006B39C File Offset: 0x0006959C
		public ZlibStream(Stream stream, CompressionMode mode, bool leaveOpen)
			: this(stream, mode, CompressionLevel.Default, leaveOpen)
		{
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x0006B3A8 File Offset: 0x000695A8
		public ZlibStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen)
		{
			this._baseStream = new ZlibBaseStream(stream, mode, level, ZlibStreamFlavor.ZLIB, leaveOpen);
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06001585 RID: 5509 RVA: 0x0006B3D0 File Offset: 0x000695D0
		// (set) Token: 0x06001586 RID: 5510 RVA: 0x0006B3E0 File Offset: 0x000695E0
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
					throw new ObjectDisposedException("ZlibStream");
				}
				this._baseStream._flushMode = value;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06001587 RID: 5511 RVA: 0x0006B410 File Offset: 0x00069610
		// (set) Token: 0x06001588 RID: 5512 RVA: 0x0006B420 File Offset: 0x00069620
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
					throw new ObjectDisposedException("ZlibStream");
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

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06001589 RID: 5513 RVA: 0x0006B498 File Offset: 0x00069698
		public virtual long TotalIn
		{
			get
			{
				return this._baseStream._z.TotalBytesIn;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x0600158A RID: 5514 RVA: 0x0006B4AC File Offset: 0x000696AC
		public virtual long TotalOut
		{
			get
			{
				return this._baseStream._z.TotalBytesOut;
			}
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x0006B4C0 File Offset: 0x000696C0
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

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x0600158C RID: 5516 RVA: 0x0006B524 File Offset: 0x00069724
		public override bool CanRead
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("ZlibStream");
				}
				return this._baseStream._stream.CanRead;
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x0600158D RID: 5517 RVA: 0x0006B558 File Offset: 0x00069758
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x0600158E RID: 5518 RVA: 0x0006B55C File Offset: 0x0006975C
		public override bool CanWrite
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("ZlibStream");
				}
				return this._baseStream._stream.CanWrite;
			}
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x0006B590 File Offset: 0x00069790
		public override void Flush()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			this._baseStream.Flush();
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06001590 RID: 5520 RVA: 0x0006B5B4 File Offset: 0x000697B4
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06001591 RID: 5521 RVA: 0x0006B5BC File Offset: 0x000697BC
		// (set) Token: 0x06001592 RID: 5522 RVA: 0x0006B610 File Offset: 0x00069810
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
				throw new NotSupportedException();
			}
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x0006B618 File Offset: 0x00069818
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			return this._baseStream.Read(buffer, offset, count);
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x0006B64C File Offset: 0x0006984C
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001595 RID: 5525 RVA: 0x0006B654 File Offset: 0x00069854
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x0006B65C File Offset: 0x0006985C
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			this._baseStream.Write(buffer, offset, count);
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x0006B690 File Offset: 0x00069890
		public static byte[] CompressString(string s)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new ZlibStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressString(s, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x0006B6F0 File Offset: 0x000698F0
		public static byte[] CompressBuffer(byte[] b)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new ZlibStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressBuffer(b, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x06001599 RID: 5529 RVA: 0x0006B750 File Offset: 0x00069950
		public static string UncompressString(byte[] compressed)
		{
			string text;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new ZlibStream(memoryStream, CompressionMode.Decompress);
				text = ZlibBaseStream.UncompressString(compressed, stream);
			}
			return text;
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x0006B7A8 File Offset: 0x000699A8
		public static byte[] UncompressBuffer(byte[] compressed)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new ZlibStream(memoryStream, CompressionMode.Decompress);
				array = ZlibBaseStream.UncompressBuffer(compressed, stream);
			}
			return array;
		}

		// Token: 0x04000F54 RID: 3924
		internal ZlibBaseStream _baseStream;

		// Token: 0x04000F55 RID: 3925
		private bool _disposed;
	}
}
