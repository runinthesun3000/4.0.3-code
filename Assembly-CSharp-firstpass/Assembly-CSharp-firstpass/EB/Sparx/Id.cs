using System;

namespace EB.Sparx
{
	// Token: 0x020001A8 RID: 424
	public class Id
	{
		// Token: 0x06000CCB RID: 3275 RVA: 0x00036E50 File Offset: 0x00035050
		public Id()
		{
			this._value = 0L;
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x00036E60 File Offset: 0x00035060
		public Id(object value)
		{
			string text = ((value == null) ? string.Empty : value.ToString());
			if (!long.TryParse(text, out this._value))
			{
				this._value = 0L;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x00036ED4 File Offset: 0x000350D4
		public long Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x00036EDC File Offset: 0x000350DC
		public bool Valid
		{
			get
			{
				return this._value != 0L;
			}
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x00036EEC File Offset: 0x000350EC
		public override bool Equals(object obj)
		{
			if (obj != null)
			{
				Id id = new Id(obj);
				return id._value == this._value;
			}
			return false;
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x00036F18 File Offset: 0x00035118
		public override int GetHashCode()
		{
			return Hash.StringHash(this.ToString());
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x00036F28 File Offset: 0x00035128
		public override string ToString()
		{
			return this._value.ToString();
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x00036F38 File Offset: 0x00035138
		public static bool operator ==(Id a, Id b)
		{
			Id id = a ?? Id.Null;
			Id id2 = b ?? Id.Null;
			return id._value == id2._value;
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x00036F70 File Offset: 0x00035170
		public static bool operator !=(Id a, Id b)
		{
			return !(a == b);
		}

		// Token: 0x04000737 RID: 1847
		public static Id Null = new Id(0);

		// Token: 0x04000738 RID: 1848
		public static Id Offline = new Id(-1);

		// Token: 0x04000739 RID: 1849
		private long _value;
	}
}
