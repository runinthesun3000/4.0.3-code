using System;
using System.IO;
using System.Text;

namespace Ionic.Zlib
{
	// Token: 0x020002D9 RID: 729
	public class GZipStream : Stream
	{
		// Token: 0x060014FC RID: 5372 RVA: 0x00065564 File Offset: 0x00063764
		public GZipStream(Stream stream, CompressionMode mode)
			: this(stream, mode, CompressionLevel.Default, false)
		{
		}

		// Token: 0x060014FD RID: 5373 RVA: 0x00065570 File Offset: 0x00063770
		public GZipStream(Stream stream, CompressionMode mode, CompressionLevel level)
			: this(stream, mode, level, false)
		{
		}

		// Token: 0x060014FE RID: 5374 RVA: 0x0006557C File Offset: 0x0006377C
		public GZipStream(Stream stream, CompressionMode mode, bool leaveOpen)
			: this(stream, mode, CompressionLevel.Default, leaveOpen)
		{
		}

		// Token: 0x060014FF RID: 5375 RVA: 0x00065588 File Offset: 0x00063788
		public GZipStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen)
		{
			this._baseStream = new ZlibBaseStream(stream, mode, level, ZlibStreamFlavor.GZIP, leaveOpen);
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06001501 RID: 5377 RVA: 0x000655E4 File Offset: 0x000637E4
		// (set) Token: 0x06001502 RID: 5378 RVA: 0x000655EC File Offset: 0x000637EC
		public string Comment
		{
			get
			{
				return this._Comment;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				this._Comment = value;
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06001503 RID: 5379 RVA: 0x0006560C File Offset: 0x0006380C
		// (set) Token: 0x06001504 RID: 5380 RVA: 0x00065614 File Offset: 0x00063814
		public string FileName
		{
			get
			{
				return this._FileName;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				this._FileName = value;
				if (this._FileName == null)
				{
					return;
				}
				if (this._FileName.IndexOf("/") != -1)
				{
					this._FileName = this._FileName.Replace("/", "\\");
				}
				if (this._FileName.EndsWith("\\"))
				{
					throw new Exception("Illegal filename");
				}
				if (this._FileName.IndexOf("\\") != -1)
				{
					this._FileName = Path.GetFileName(this._FileName);
				}
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06001505 RID: 5381 RVA: 0x000656C4 File Offset: 0x000638C4
		public int Crc32
		{
			get
			{
				return this._Crc32;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06001506 RID: 5382 RVA: 0x000656CC File Offset: 0x000638CC
		// (set) Token: 0x06001507 RID: 5383 RVA: 0x000656DC File Offset: 0x000638DC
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
					throw new ObjectDisposedException("GZipStream");
				}
				this._baseStream._flushMode = value;
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06001508 RID: 5384 RVA: 0x0006570C File Offset: 0x0006390C
		// (set) Token: 0x06001509 RID: 5385 RVA: 0x0006571C File Offset: 0x0006391C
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
					throw new ObjectDisposedException("GZipStream");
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

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x0600150A RID: 5386 RVA: 0x00065794 File Offset: 0x00063994
		public virtual long TotalIn
		{
			get
			{
				return this._baseStream._z.TotalBytesIn;
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x0600150B RID: 5387 RVA: 0x000657A8 File Offset: 0x000639A8
		public virtual long TotalOut
		{
			get
			{
				return this._baseStream._z.TotalBytesOut;
			}
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x000657BC File Offset: 0x000639BC
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (!this._disposed)
				{
					if (disposing && this._baseStream != null)
					{
						this._baseStream.Close();
						this._Crc32 = this._baseStream.Crc32;
					}
					this._disposed = true;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x0600150D RID: 5389 RVA: 0x00065834 File Offset: 0x00063A34
		public override bool CanRead
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				return this._baseStream._stream.CanRead;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x0600150E RID: 5390 RVA: 0x00065868 File Offset: 0x00063A68
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x0600150F RID: 5391 RVA: 0x0006586C File Offset: 0x00063A6C
		public override bool CanWrite
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				return this._baseStream._stream.CanWrite;
			}
		}

		// Token: 0x06001510 RID: 5392 RVA: 0x000658A0 File Offset: 0x00063AA0
		public override void Flush()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			this._baseStream.Flush();
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06001511 RID: 5393 RVA: 0x000658C4 File Offset: 0x00063AC4
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06001512 RID: 5394 RVA: 0x000658CC File Offset: 0x00063ACC
		// (set) Token: 0x06001513 RID: 5395 RVA: 0x00065934 File Offset: 0x00063B34
		public override long Position
		{
			get
			{
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Writer)
				{
					return this._baseStream._z.TotalBytesOut + (long)this._headerByteCount;
				}
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Reader)
				{
					return this._baseStream._z.TotalBytesIn + (long)this._baseStream._gzipHeaderByteCount;
				}
				return 0L;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x0006593C File Offset: 0x00063B3C
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			int num = this._baseStream.Read(buffer, offset, count);
			if (!this._firstReadDone)
			{
				this._firstReadDone = true;
				this.FileName = this._baseStream._GzipFileName;
				this.Comment = this._baseStream._GzipComment;
			}
			return num;
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x000659A4 File Offset: 0x00063BA4
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001516 RID: 5398 RVA: 0x000659AC File Offset: 0x00063BAC
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001517 RID: 5399 RVA: 0x000659B4 File Offset: 0x00063BB4
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Undefined)
			{
				if (!this._baseStream._wantCompress)
				{
					throw new InvalidOperationException();
				}
				this._headerByteCount = this.EmitHeader();
			}
			this._baseStream.Write(buffer, offset, count);
		}

		// Token: 0x06001518 RID: 5400 RVA: 0x00065A20 File Offset: 0x00063C20
		private int EmitHeader()
		{
			byte[] array = ((this.Comment != null) ? GZipStream.iso8859dash1.GetBytes(this.Comment) : null);
			byte[] array2 = ((this.FileName != null) ? GZipStream.iso8859dash1.GetBytes(this.FileName) : null);
			int num = ((this.Comment != null) ? (array.Length + 1) : 0);
			int num2 = ((this.FileName != null) ? (array2.Length + 1) : 0);
			int num3 = 10 + num + num2;
			byte[] array3 = new byte[num3];
			int num4 = 0;
			array3[num4++] = 31;
			array3[num4++] = 139;
			array3[num4++] = 8;
			byte b = 0;
			if (this.Comment != null)
			{
				b ^= 16;
			}
			if (this.FileName != null)
			{
				b ^= 8;
			}
			array3[num4++] = b;
			if (this.LastModified == null)
			{
				this.LastModified = new DateTime?(DateTime.Now);
			}
			int num5 = (int)(this.LastModified.Value - GZipStream._unixEpoch).TotalSeconds;
			Array.Copy(BitConverter.GetBytes(num5), 0, array3, num4, 4);
			num4 += 4;
			array3[num4++] = 0;
			array3[num4++] = byte.MaxValue;
			if (num2 != 0)
			{
				Array.Copy(array2, 0, array3, num4, num2 - 1);
				num4 += num2 - 1;
				array3[num4++] = 0;
			}
			if (num != 0)
			{
				Array.Copy(array, 0, array3, num4, num - 1);
				num4 += num - 1;
				array3[num4++] = 0;
			}
			this._baseStream._stream.Write(array3, 0, array3.Length);
			return array3.Length;
		}

		// Token: 0x06001519 RID: 5401 RVA: 0x00065BEC File Offset: 0x00063DEC
		public static byte[] CompressString(string s)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new GZipStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressString(s, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x0600151A RID: 5402 RVA: 0x00065C4C File Offset: 0x00063E4C
		public static byte[] CompressBuffer(byte[] b)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new GZipStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressBuffer(b, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x00065CAC File Offset: 0x00063EAC
		public static string UncompressString(byte[] compressed)
		{
			string text;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new GZipStream(memoryStream, CompressionMode.Decompress);
				text = ZlibBaseStream.UncompressString(compressed, stream);
			}
			return text;
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x00065D04 File Offset: 0x00063F04
		public static byte[] UncompressBuffer(byte[] compressed)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new GZipStream(memoryStream, CompressionMode.Decompress);
				array = ZlibBaseStream.UncompressBuffer(compressed, stream);
			}
			return array;
		}

		// Token: 0x04000E6A RID: 3690
		public DateTime? LastModified;

		// Token: 0x04000E6B RID: 3691
		private int _headerByteCount;

		// Token: 0x04000E6C RID: 3692
		internal ZlibBaseStream _baseStream;

		// Token: 0x04000E6D RID: 3693
		private bool _disposed;

		// Token: 0x04000E6E RID: 3694
		private bool _firstReadDone;

		// Token: 0x04000E6F RID: 3695
		private string _FileName;

		// Token: 0x04000E70 RID: 3696
		private string _Comment;

		// Token: 0x04000E71 RID: 3697
		private int _Crc32;

		// Token: 0x04000E72 RID: 3698
		internal static readonly DateTime _unixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

		// Token: 0x04000E73 RID: 3699
		internal static readonly Encoding iso8859dash1 = Encoding.GetEncoding("iso-8859-1");
	}
}
