using System;
using System.IO;
using System.Threading;

namespace tar_cs
{
	// Token: 0x020002CC RID: 716
	public class LegacyTarWriter : IDisposable
	{
		// Token: 0x06001446 RID: 5190 RVA: 0x00060EE8 File Offset: 0x0005F0E8
		public LegacyTarWriter(Stream writeStream)
		{
			this.outStream = writeStream;
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06001447 RID: 5191 RVA: 0x00060F1C File Offset: 0x0005F11C
		protected virtual Stream OutStream
		{
			get
			{
				return this.outStream;
			}
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x00060F24 File Offset: 0x0005F124
		public void Dispose()
		{
			this.Close();
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x00060F2C File Offset: 0x0005F12C
		public void Write(string fileName)
		{
			using (FileStream fileStream = File.OpenRead(fileName))
			{
				this.Write(fileStream, fileStream.Length, fileName, 61, 61, 511, File.GetLastWriteTime(fileStream.Name));
			}
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x00060F90 File Offset: 0x0005F190
		public void Write(FileStream file)
		{
			string text = Path.GetFullPath(file.Name).Replace(Path.GetPathRoot(file.Name), string.Empty);
			text = text.Replace(Path.DirectorySeparatorChar, '/');
			this.Write(file, file.Length, text, 61, 61, 511, File.GetLastWriteTime(file.Name));
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x00060FF0 File Offset: 0x0005F1F0
		public void Write(Stream data, long dataSizeInBytes, string name)
		{
			this.Write(data, dataSizeInBytes, name, 61, 61, 511, DateTime.Now);
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x00061014 File Offset: 0x0005F214
		public virtual void Write(string name, long dataSizeInBytes, int userId, int groupId, int mode, DateTime lastModificationTime, WriteDataDelegate writeDelegate)
		{
			IArchiveDataWriter archiveDataWriter = new DataWriter(this.OutStream, dataSizeInBytes);
			this.WriteHeader(name, lastModificationTime, dataSizeInBytes, userId, groupId, mode);
			while (archiveDataWriter.CanWrite)
			{
				writeDelegate(archiveDataWriter);
			}
			this.AlignTo512(dataSizeInBytes, false);
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x00061060 File Offset: 0x0005F260
		public virtual void Write(Stream data, long dataSizeInBytes, string name, int userId, int groupId, int mode, DateTime lastModificationTime)
		{
			if (this.isClosed)
			{
				throw new TarException("Can not write to the closed writer");
			}
			this.WriteHeader(name, lastModificationTime, dataSizeInBytes, userId, groupId, mode);
			this.WriteContent(dataSizeInBytes, data);
			this.AlignTo512(dataSizeInBytes, false);
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x000610A4 File Offset: 0x0005F2A4
		protected void WriteContent(long count, Stream data)
		{
			while (count > 0L && count > (long)this.buffer.Length)
			{
				int num = data.Read(this.buffer, 0, this.buffer.Length);
				if (num < 0)
				{
					throw new IOException("LegacyTarWriter unable to read from provided stream");
				}
				if (num == 0)
				{
					if (!this.ReadOnZero)
					{
						break;
					}
					Thread.Sleep(100);
				}
				this.OutStream.Write(this.buffer, 0, num);
				count -= (long)num;
			}
			if (count > 0L)
			{
				int num2 = data.Read(this.buffer, 0, (int)count);
				if (num2 < 0)
				{
					throw new IOException("LegacyTarWriter unable to read from provided stream");
				}
				if (num2 == 0)
				{
					while (count > 0L)
					{
						this.OutStream.WriteByte(0);
						count -= 1L;
					}
				}
				else
				{
					this.OutStream.Write(this.buffer, 0, num2);
				}
			}
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x00061198 File Offset: 0x0005F398
		protected virtual void WriteHeader(string name, DateTime lastModificationTime, long count, int userId, int groupId, int mode)
		{
			TarHeader tarHeader = new TarHeader
			{
				FileName = name,
				LastModification = lastModificationTime,
				SizeInBytes = count,
				UserId = userId,
				GroupId = groupId,
				Mode = mode
			};
			this.OutStream.Write(tarHeader.GetHeaderValue(), 0, tarHeader.HeaderSize);
		}

		// Token: 0x06001450 RID: 5200 RVA: 0x000611F4 File Offset: 0x0005F3F4
		public void AlignTo512(long size, bool acceptZero)
		{
			size %= 512L;
			if (size == 0L && !acceptZero)
			{
				return;
			}
			while (size < 512L)
			{
				this.OutStream.WriteByte(0);
				size += 1L;
			}
		}

		// Token: 0x06001451 RID: 5201 RVA: 0x0006123C File Offset: 0x0005F43C
		public virtual void Close()
		{
			if (this.isClosed)
			{
				return;
			}
			this.AlignTo512(0L, true);
			this.AlignTo512(0L, true);
			this.isClosed = true;
		}

		// Token: 0x04000DED RID: 3565
		private readonly Stream outStream;

		// Token: 0x04000DEE RID: 3566
		protected byte[] buffer = new byte[1024];

		// Token: 0x04000DEF RID: 3567
		private bool isClosed;

		// Token: 0x04000DF0 RID: 3568
		public bool ReadOnZero = true;
	}
}
