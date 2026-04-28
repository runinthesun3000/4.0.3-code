using System;
using System.IO;

namespace CrankcaseAudio.IO
{
	// Token: 0x0200028D RID: 653
	public class BinaryReader : BinaryReader
	{
		// Token: 0x0600135C RID: 4956 RVA: 0x0005BC74 File Offset: 0x00059E74
		public BinaryReader(Stream input)
			: base(input)
		{
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x0005BC80 File Offset: 0x00059E80
		public bool ReadBoolean(int skip = 3)
		{
			bool flag = base.ReadBoolean();
			if (skip > 0)
			{
				base.ReadBytes(skip);
			}
			return flag;
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x0005BCA4 File Offset: 0x00059EA4
		public override bool ReadBoolean()
		{
			return this.ReadBoolean(3);
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x0005BCB0 File Offset: 0x00059EB0
		public ushort ReadUInt16(int skip = 2)
		{
			ushort num = base.ReadUInt16();
			if (skip > 0)
			{
				base.ReadBytes(skip);
			}
			return num;
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x0005BCD4 File Offset: 0x00059ED4
		public override ushort ReadUInt16()
		{
			return this.ReadUInt16(2);
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x0005BCE0 File Offset: 0x00059EE0
		public char[] ReadID(int skip = 3)
		{
			char[] array = new char[5];
			array = base.ReadChars(5);
			if (skip > 0)
			{
				base.ReadBytes(skip);
			}
			return array;
		}

		// Token: 0x04000C8C RID: 3212
		public const int ID_DATA_SIZE = 5;
	}
}
