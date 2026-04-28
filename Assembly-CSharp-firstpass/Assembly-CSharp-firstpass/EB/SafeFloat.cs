using System;

namespace EB
{
	// Token: 0x02000086 RID: 134
	public struct SafeFloat
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x00017128 File Offset: 0x00015328
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x0001715C File Offset: 0x0001535C
		public float Value
		{
			get
			{
				return (this._v == null) ? 0f : BitConverter.ToSingle(this._v.Get(), 0);
			}
			set
			{
				this._v = new SafeValue(BitConverter.GetBytes(value));
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00017170 File Offset: 0x00015370
		public object Serialize()
		{
			return this.Value;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00017180 File Offset: 0x00015380
		private void Deserialize(object src)
		{
			float num = 0f;
			if (float.TryParse(src.ToString(), out num))
			{
				this.Value = num;
			}
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x000171AC File Offset: 0x000153AC
		public override bool Equals(object obj)
		{
			if (obj is float)
			{
				return this.Value == (float)obj;
			}
			if (obj is SafeFloat)
			{
				return this.Value == ((SafeFloat)obj).Value;
			}
			return obj.Equals(this.Value);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00017208 File Offset: 0x00015408
		public override int GetHashCode()
		{
			return this.Value.GetHashCode();
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00017224 File Offset: 0x00015424
		public override string ToString()
		{
			return this.Value.ToString();
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00017240 File Offset: 0x00015440
		public static implicit operator SafeFloat(float value)
		{
			return new SafeFloat
			{
				Value = value
			};
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00017260 File Offset: 0x00015460
		public static implicit operator float(SafeFloat rhs)
		{
			return rhs.Value;
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0001726C File Offset: 0x0001546C
		public static SafeFloat operator +(SafeFloat a, SafeFloat b)
		{
			return a.Value + b.Value;
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00017284 File Offset: 0x00015484
		public static SafeFloat operator -(SafeFloat a, SafeFloat b)
		{
			return a.Value - b.Value;
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0001729C File Offset: 0x0001549C
		public static SafeFloat operator --(SafeFloat a)
		{
			return a.Value - 1f;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x000172B0 File Offset: 0x000154B0
		public static SafeFloat operator ++(SafeFloat a)
		{
			return a.Value + 1f;
		}

		// Token: 0x040002A8 RID: 680
		private SafeValue _v;
	}
}
