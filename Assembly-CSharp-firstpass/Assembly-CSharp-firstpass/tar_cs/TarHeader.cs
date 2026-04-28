using System;
using System.Net;
using System.Text;

namespace tar_cs
{
	// Token: 0x020002CE RID: 718
	internal class TarHeader : ITarHeader
	{
		// Token: 0x06001453 RID: 5203 RVA: 0x00061270 File Offset: 0x0005F470
		public TarHeader()
		{
			this.Mode = 511;
			this.UserId = 61;
			this.GroupId = 61;
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06001454 RID: 5204 RVA: 0x000612C4 File Offset: 0x0005F4C4
		// (set) Token: 0x06001455 RID: 5205 RVA: 0x000612DC File Offset: 0x0005F4DC
		public virtual string FileName
		{
			get
			{
				return this.fileName.Replace("\0", string.Empty);
			}
			set
			{
				if (value.Length > 100)
				{
					throw new TarException("A file name can not be more than 100 chars long");
				}
				this.fileName = value;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06001456 RID: 5206 RVA: 0x00061300 File Offset: 0x0005F500
		// (set) Token: 0x06001457 RID: 5207 RVA: 0x00061308 File Offset: 0x0005F508
		public int Mode { get; set; }

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06001458 RID: 5208 RVA: 0x00061314 File Offset: 0x0005F514
		public string ModeString
		{
			get
			{
				return TarHeader.AddChars(Convert.ToString(this.Mode, 8), 7, '0', true);
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06001459 RID: 5209 RVA: 0x0006132C File Offset: 0x0005F52C
		// (set) Token: 0x0600145A RID: 5210 RVA: 0x00061334 File Offset: 0x0005F534
		public int UserId { get; set; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x0600145B RID: 5211 RVA: 0x00061340 File Offset: 0x0005F540
		// (set) Token: 0x0600145C RID: 5212 RVA: 0x0006135C File Offset: 0x0005F55C
		public virtual string UserName
		{
			get
			{
				return this.UserId.ToString();
			}
			set
			{
				this.UserId = int.Parse(value);
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x0600145D RID: 5213 RVA: 0x0006136C File Offset: 0x0005F56C
		public string UserIdString
		{
			get
			{
				return TarHeader.AddChars(Convert.ToString(this.UserId, 8), 7, '0', true);
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x0600145E RID: 5214 RVA: 0x00061384 File Offset: 0x0005F584
		// (set) Token: 0x0600145F RID: 5215 RVA: 0x0006138C File Offset: 0x0005F58C
		public int GroupId { get; set; }

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06001460 RID: 5216 RVA: 0x00061398 File Offset: 0x0005F598
		// (set) Token: 0x06001461 RID: 5217 RVA: 0x000613B4 File Offset: 0x0005F5B4
		public virtual string GroupName
		{
			get
			{
				return this.GroupId.ToString();
			}
			set
			{
				this.GroupId = int.Parse(value);
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06001462 RID: 5218 RVA: 0x000613C4 File Offset: 0x0005F5C4
		public string GroupIdString
		{
			get
			{
				return TarHeader.AddChars(Convert.ToString(this.GroupId, 8), 7, '0', true);
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06001463 RID: 5219 RVA: 0x000613DC File Offset: 0x0005F5DC
		// (set) Token: 0x06001464 RID: 5220 RVA: 0x000613E4 File Offset: 0x0005F5E4
		public long SizeInBytes { get; set; }

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06001465 RID: 5221 RVA: 0x000613F0 File Offset: 0x0005F5F0
		public string SizeString
		{
			get
			{
				return TarHeader.AddChars(Convert.ToString(this.SizeInBytes, 8), 11, '0', true);
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06001466 RID: 5222 RVA: 0x00061408 File Offset: 0x0005F608
		// (set) Token: 0x06001467 RID: 5223 RVA: 0x00061410 File Offset: 0x0005F610
		public DateTime LastModification { get; set; }

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06001468 RID: 5224 RVA: 0x0006141C File Offset: 0x0005F61C
		public string LastModificationString
		{
			get
			{
				long num = (long)(this.LastModification - this.TheEpoch).TotalSeconds;
				return TarHeader.AddChars(Convert.ToString(num, 8), 11, '0', true);
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06001469 RID: 5225 RVA: 0x00061458 File Offset: 0x0005F658
		public string HeaderChecksumString
		{
			get
			{
				return TarHeader.AddChars(Convert.ToString(this.headerChecksum, 8), 6, '0', true);
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x0600146A RID: 5226 RVA: 0x00061470 File Offset: 0x0005F670
		public virtual int HeaderSize
		{
			get
			{
				return 512;
			}
		}

		// Token: 0x0600146B RID: 5227 RVA: 0x00061478 File Offset: 0x0005F678
		private static string AddChars(string str, int num, char ch, bool isLeading)
		{
			for (int i = num - str.Length; i > 0; i--)
			{
				if (isLeading)
				{
					str = ch + str;
				}
				else
				{
					str += ch;
				}
			}
			return str;
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x000614C8 File Offset: 0x0005F6C8
		public byte[] GetBytes()
		{
			return this.buffer;
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x000614D0 File Offset: 0x0005F6D0
		public virtual bool UpdateHeaderFromBytes()
		{
			this.FileName = Encoding.ASCII.GetString(this.buffer, 0, 100);
			this.Mode = Convert.ToInt32(Encoding.ASCII.GetString(this.buffer, 100, 7), 8);
			this.UserId = Convert.ToInt32(Encoding.ASCII.GetString(this.buffer, 108, 7), 8);
			this.GroupId = Convert.ToInt32(Encoding.ASCII.GetString(this.buffer, 116, 7), 8);
			if ((this.buffer[124] & 128) == 128)
			{
				long num = BitConverter.ToInt64(this.buffer, 128);
				this.SizeInBytes = IPAddress.NetworkToHostOrder(num);
			}
			else
			{
				this.SizeInBytes = Convert.ToInt64(Encoding.ASCII.GetString(this.buffer, 124, 11), 8);
			}
			long num2 = Convert.ToInt64(Encoding.ASCII.GetString(this.buffer, 136, 11));
			this.LastModification = this.TheEpoch.AddSeconds((double)num2);
			int num3 = Convert.ToInt32(Encoding.ASCII.GetString(this.buffer, 148, 6));
			this.RecalculateChecksum(this.buffer);
			if ((long)num3 == this.headerChecksum)
			{
				return true;
			}
			this.RecalculateAltChecksum(this.buffer);
			return (long)num3 == this.headerChecksum;
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x00061630 File Offset: 0x0005F830
		private void RecalculateAltChecksum(byte[] buf)
		{
			Encoding.ASCII.GetBytes("        ").CopyTo(buf, 148);
			this.headerChecksum = 0L;
			foreach (byte b in buf)
			{
				if ((b & 128) == 128)
				{
					this.headerChecksum -= (long)(b ^ 128);
				}
				else
				{
					this.headerChecksum += (long)b;
				}
			}
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x000616B4 File Offset: 0x0005F8B4
		public virtual byte[] GetHeaderValue()
		{
			for (int i = 0; i < 512; i++)
			{
				this.buffer[i] = 0;
			}
			if (string.IsNullOrEmpty(this.FileName))
			{
				throw new TarException("FileName can not be empty.");
			}
			if (this.FileName.Length >= 100)
			{
				throw new TarException("FileName is too long. It must be less than 100 bytes. filename: " + this.FileName);
			}
			Encoding.ASCII.GetBytes(TarHeader.AddChars(this.FileName, 100, '\0', false)).CopyTo(this.buffer, 0);
			Encoding.ASCII.GetBytes(this.ModeString).CopyTo(this.buffer, 100);
			Encoding.ASCII.GetBytes(this.UserIdString).CopyTo(this.buffer, 108);
			Encoding.ASCII.GetBytes(this.GroupIdString).CopyTo(this.buffer, 116);
			Encoding.ASCII.GetBytes(this.SizeString).CopyTo(this.buffer, 124);
			Encoding.ASCII.GetBytes(this.LastModificationString).CopyTo(this.buffer, 136);
			this.RecalculateChecksum(this.buffer);
			Encoding.ASCII.GetBytes(this.HeaderChecksumString).CopyTo(this.buffer, 148);
			return this.buffer;
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x00061810 File Offset: 0x0005FA10
		protected virtual void RecalculateChecksum(byte[] buf)
		{
			Encoding.ASCII.GetBytes("        ").CopyTo(buf, 148);
			this.headerChecksum = 0L;
			foreach (byte b in buf)
			{
				this.headerChecksum += (long)b;
			}
		}

		// Token: 0x04000DF1 RID: 3569
		private readonly byte[] buffer = new byte[512];

		// Token: 0x04000DF2 RID: 3570
		private long headerChecksum;

		// Token: 0x04000DF3 RID: 3571
		private string fileName;

		// Token: 0x04000DF4 RID: 3572
		protected readonly DateTime TheEpoch = new DateTime(1970, 1, 1, 0, 0, 0);
	}
}
