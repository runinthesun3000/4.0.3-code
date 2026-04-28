using System;

namespace EB
{
	// Token: 0x02000085 RID: 133
	public struct SafeInt
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00016F9C File Offset: 0x0001519C
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x00016FCC File Offset: 0x000151CC
		public int Value
		{
			get
			{
				return (this._v == null) ? 0 : BitConverter.ToInt32(this._v.Get(), 0);
			}
			set
			{
				this._v = new SafeValue(BitConverter.GetBytes(value));
			}
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00016FE0 File Offset: 0x000151E0
		public override bool Equals(object obj)
		{
			if (obj is int)
			{
				return this.Value == (int)obj;
			}
			if (obj is SafeInt)
			{
				return this.Value == ((SafeInt)obj).Value;
			}
			return obj.Equals(this.Value);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0001703C File Offset: 0x0001523C
		public override int GetHashCode()
		{
			return this.Value.GetHashCode();
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00017058 File Offset: 0x00015258
		public override string ToString()
		{
			return this.Value.ToString();
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00017074 File Offset: 0x00015274
		public object Serialize()
		{
			return this.Value;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00017084 File Offset: 0x00015284
		private void Deserialize(object src)
		{
			int num = 0;
			if (int.TryParse(src.ToString(), out num))
			{
				this.Value = num;
			}
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x000170AC File Offset: 0x000152AC
		public static implicit operator SafeInt(int value)
		{
			return new SafeInt
			{
				Value = value
			};
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x000170CC File Offset: 0x000152CC
		public static implicit operator int(SafeInt rhs)
		{
			return rhs.Value;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x000170D8 File Offset: 0x000152D8
		public static SafeInt operator +(SafeInt a, SafeInt b)
		{
			return a.Value + b.Value;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x000170F0 File Offset: 0x000152F0
		public static SafeInt operator -(SafeInt a, SafeInt b)
		{
			return a.Value - b.Value;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00017108 File Offset: 0x00015308
		public static SafeInt operator --(SafeInt a)
		{
			return a.Value - 1;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00017118 File Offset: 0x00015318
		public static SafeInt operator ++(SafeInt a)
		{
			return a.Value + 1;
		}

		// Token: 0x040002A7 RID: 679
		private SafeValue _v;
	}
}
