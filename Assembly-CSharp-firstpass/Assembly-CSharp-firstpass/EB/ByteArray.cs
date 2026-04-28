using System;
using System.Collections;

namespace EB
{
	// Token: 0x0200006D RID: 109
	internal class ByteArray
	{
		// Token: 0x0600040B RID: 1035 RVA: 0x00012E98 File Offset: 0x00011098
		public ByteArray()
		{
			this._bytes = new ArrayList(40960);
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00012EB0 File Offset: 0x000110B0
		public void writeByte(byte value)
		{
			this._bytes.Add(value);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00012EC4 File Offset: 0x000110C4
		public byte[] GetAllBytes()
		{
			byte[] array = new byte[this._bytes.Count];
			for (int i = 0; i < this._bytes.Count; i++)
			{
				array[i] = (byte)this._bytes[i];
			}
			return array;
		}

		// Token: 0x04000213 RID: 531
		private ArrayList _bytes;
	}
}
