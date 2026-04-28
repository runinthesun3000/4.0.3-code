using System;
using System.Collections.Generic;
using System.IO;

namespace tar_cs
{
	// Token: 0x020002CF RID: 719
	public class TarReader
	{
		// Token: 0x06001471 RID: 5233 RVA: 0x00061868 File Offset: 0x0005FA68
		public TarReader(Stream tarredData)
		{
			this.inStream = tarredData;
			this.header = new UsTarHeader();
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06001472 RID: 5234 RVA: 0x000618A0 File Offset: 0x0005FAA0
		public ITarHeader FileInfo
		{
			get
			{
				return this.header;
			}
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x000618A8 File Offset: 0x0005FAA8
		public void ReadToEnd(string destDirectory)
		{
			while (this.MoveNext(false))
			{
				string text = destDirectory + Path.DirectorySeparatorChar + this.FileInfo.FileName;
				string fileName = Path.GetFileName(text);
				string text2 = text.Remove(text.Length - fileName.Length);
				Directory.CreateDirectory(text2);
				using (FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write))
				{
					this.Read(fileStream);
				}
			}
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x00061944 File Offset: 0x0005FB44
		public void Read(Stream dataDestanation)
		{
			byte[] array;
			int num;
			while ((num = this.Read(out array)) != -1)
			{
				dataDestanation.Write(array, 0, num);
			}
		}

		// Token: 0x06001475 RID: 5237 RVA: 0x00061970 File Offset: 0x0005FB70
		protected int Read(out byte[] buffer)
		{
			if (this.remainingBytesInFile == 0L)
			{
				buffer = null;
				return -1;
			}
			int i = -1;
			long num = this.remainingBytesInFile - 512L;
			if (num > 0L)
			{
				num = 512L;
			}
			else
			{
				i = 512 - (int)this.remainingBytesInFile;
				num = this.remainingBytesInFile;
			}
			int num2 = this.inStream.Read(this.dataBuffer, 0, (int)num);
			this.remainingBytesInFile -= (long)num2;
			if (this.inStream.CanSeek && i > 0)
			{
				this.inStream.Seek((long)i, SeekOrigin.Current);
			}
			else
			{
				while (i > 0)
				{
					this.inStream.ReadByte();
					i--;
				}
			}
			buffer = this.dataBuffer;
			return num2;
		}

		// Token: 0x06001476 RID: 5238 RVA: 0x00061A3C File Offset: 0x0005FC3C
		private static bool IsEmpty(IEnumerable<byte> buffer)
		{
			foreach (byte b in buffer)
			{
				if (b != 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001477 RID: 5239 RVA: 0x00061AA4 File Offset: 0x0005FCA4
		public bool MoveNext(bool skipData)
		{
			if (this.remainingBytesInFile > 0L)
			{
				if (!skipData)
				{
					throw new TarException("You are trying to change file while not all the data from the previous one was read. If you do want to skip files use skipData parameter set to true.");
				}
				if (this.inStream.CanSeek)
				{
					long num = this.remainingBytesInFile % 512L;
					this.inStream.Seek(this.remainingBytesInFile + (512L - ((num != 0L) ? num : 512L)), SeekOrigin.Current);
				}
				else
				{
					byte[] array;
					while (this.Read(out array) != -1)
					{
					}
				}
			}
			byte[] bytes = this.header.GetBytes();
			int num2 = this.inStream.Read(bytes, 0, this.header.HeaderSize);
			if (num2 < 512)
			{
				throw new TarException("Can not read header");
			}
			if (TarReader.IsEmpty(bytes))
			{
				num2 = this.inStream.Read(bytes, 0, this.header.HeaderSize);
				if (num2 == 512 && TarReader.IsEmpty(bytes))
				{
					return false;
				}
				throw new TarException("Broken archive");
			}
			else
			{
				if (this.header.UpdateHeaderFromBytes())
				{
					throw new TarException("Checksum check failed");
				}
				this.remainingBytesInFile = this.header.SizeInBytes;
				return true;
			}
		}

		// Token: 0x04000DFA RID: 3578
		private readonly byte[] dataBuffer = new byte[512];

		// Token: 0x04000DFB RID: 3579
		private readonly UsTarHeader header;

		// Token: 0x04000DFC RID: 3580
		private readonly Stream inStream;

		// Token: 0x04000DFD RID: 3581
		private long remainingBytesInFile;
	}
}
