using System;
using System.Net;
using System.Text;

namespace tar_cs
{
	// Token: 0x020002D1 RID: 721
	internal class UsTarHeader : TarHeader
	{
		// Token: 0x17000314 RID: 788
		// (get) Token: 0x0600147E RID: 5246 RVA: 0x00061D6C File Offset: 0x0005FF6C
		// (set) Token: 0x0600147F RID: 5247 RVA: 0x00061D84 File Offset: 0x0005FF84
		public override string UserName
		{
			get
			{
				return this.userName.Replace("\0", string.Empty);
			}
			set
			{
				if (value.Length > 32)
				{
					throw new TarException("user name can not be longer than 32 chars");
				}
				this.userName = value;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06001480 RID: 5248 RVA: 0x00061DA8 File Offset: 0x0005FFA8
		// (set) Token: 0x06001481 RID: 5249 RVA: 0x00061DC0 File Offset: 0x0005FFC0
		public override string GroupName
		{
			get
			{
				return this.groupName.Replace("\0", string.Empty);
			}
			set
			{
				if (value.Length > 32)
				{
					throw new TarException("group name can not be longer than 32 chars");
				}
				this.groupName = value;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06001482 RID: 5250 RVA: 0x00061DE4 File Offset: 0x0005FFE4
		// (set) Token: 0x06001483 RID: 5251 RVA: 0x00061E20 File Offset: 0x00060020
		public override string FileName
		{
			get
			{
				return this.namePrefix.Replace("\0", string.Empty) + base.FileName.Replace("\0", string.Empty);
			}
			set
			{
				if (value.Length > 100)
				{
					if (value.Length > 255)
					{
						throw new TarException("UsTar fileName can not be longer thatn 255 chars");
					}
					int num = value.Length - 100;
					while (!UsTarHeader.IsPathSeparator(value[num]))
					{
						num++;
						if (num == value.Length)
						{
							break;
						}
					}
					if (num == value.Length)
					{
						num = value.Length - 100;
					}
					this.namePrefix = value.Substring(0, num);
					base.FileName = value.Substring(num, value.Length - num);
				}
				else
				{
					base.FileName = value;
				}
			}
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x00061ED0 File Offset: 0x000600D0
		public override bool UpdateHeaderFromBytes()
		{
			byte[] bytes = base.GetBytes();
			this.UserName = Encoding.ASCII.GetString(bytes, 265, 32);
			this.GroupName = Encoding.ASCII.GetString(bytes, 297, 32);
			this.namePrefix = Encoding.ASCII.GetString(bytes, 347, 157);
			return base.UpdateHeaderFromBytes();
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x00061F38 File Offset: 0x00060138
		private static bool IsPathSeparator(char ch)
		{
			return ch == '\\' || ch == '/' || ch == '|';
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x00061F54 File Offset: 0x00060154
		public override byte[] GetHeaderValue()
		{
			byte[] headerValue = base.GetHeaderValue();
			Encoding.ASCII.GetBytes("ustar").CopyTo(headerValue, 257);
			Encoding.ASCII.GetBytes("  ").CopyTo(headerValue, 262);
			Encoding.ASCII.GetBytes(this.UserName).CopyTo(headerValue, 265);
			Encoding.ASCII.GetBytes(this.GroupName).CopyTo(headerValue, 297);
			Encoding.ASCII.GetBytes(this.namePrefix).CopyTo(headerValue, 347);
			if (this.SizeInBytes >= 8589934591L)
			{
				byte[] bytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(this.SizeInBytes));
				UsTarHeader.SetMarker(UsTarHeader.AlignTo12(bytes)).CopyTo(headerValue, 124);
			}
			this.RecalculateChecksum(headerValue);
			Encoding.ASCII.GetBytes(base.HeaderChecksumString).CopyTo(headerValue, 148);
			return headerValue;
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x00062048 File Offset: 0x00060248
		private static byte[] SetMarker(byte[] bytes)
		{
			int num = 0;
			bytes[num] |= 128;
			return bytes;
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x0006205C File Offset: 0x0006025C
		private static byte[] AlignTo12(byte[] bytes)
		{
			byte[] array = new byte[12];
			bytes.CopyTo(array, 12 - bytes.Length);
			return array;
		}

		// Token: 0x04000DFE RID: 3582
		private const string magic = "ustar";

		// Token: 0x04000DFF RID: 3583
		private const string version = "  ";

		// Token: 0x04000E00 RID: 3584
		private string groupName;

		// Token: 0x04000E01 RID: 3585
		private string namePrefix = string.Empty;

		// Token: 0x04000E02 RID: 3586
		private string userName;
	}
}
