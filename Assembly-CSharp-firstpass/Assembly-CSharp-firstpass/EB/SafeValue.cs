using System;

namespace EB
{
	// Token: 0x02000083 RID: 131
	public class SafeValue
	{
		// Token: 0x0600048C RID: 1164 RVA: 0x00016DD8 File Offset: 0x00014FD8
		public SafeValue(byte[] v)
		{
			this._v = v;
			this._r = DateTime.Now.Ticks;
			this._h = Hash.FNV64(this._v, this._r);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00016E20 File Offset: 0x00015020
		public byte[] Get()
		{
			long num = Hash.FNV64(this._v, this._r);
			if (num != this._h)
			{
				SafeValue.Breach = true;
				return new byte[this._v.Length];
			}
			return this._v;
		}

		// Token: 0x040002A2 RID: 674
		private byte[] _v;

		// Token: 0x040002A3 RID: 675
		private long _h;

		// Token: 0x040002A4 RID: 676
		private long _r;

		// Token: 0x040002A5 RID: 677
		public static bool Breach;
	}
}
