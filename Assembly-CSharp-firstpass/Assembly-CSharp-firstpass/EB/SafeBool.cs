using System;

namespace EB
{
	// Token: 0x02000084 RID: 132
	public struct SafeBool
	{
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x00016E68 File Offset: 0x00015068
		// (set) Token: 0x06000490 RID: 1168 RVA: 0x00016E98 File Offset: 0x00015098
		public bool Value
		{
			get
			{
				return this._v != null && BitConverter.ToBoolean(this._v.Get(), 0);
			}
			set
			{
				this._v = new SafeValue(BitConverter.GetBytes(value));
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00016EAC File Offset: 0x000150AC
		public object Serialize()
		{
			return this.Value;
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00016EBC File Offset: 0x000150BC
		private void Deserialize(object src)
		{
			bool flag = false;
			if (bool.TryParse(src.ToString(), out flag))
			{
				this.Value = flag;
			}
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00016EE4 File Offset: 0x000150E4
		public override bool Equals(object obj)
		{
			if (obj is bool)
			{
				return this.Value == (bool)obj;
			}
			if (obj is SafeBool)
			{
				return this.Value == ((SafeBool)obj).Value;
			}
			return obj.Equals(this.Value);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00016F40 File Offset: 0x00015140
		public override int GetHashCode()
		{
			return (!this.Value) ? 0 : 1;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00016F54 File Offset: 0x00015154
		public override string ToString()
		{
			return this.Value.ToString();
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00016F70 File Offset: 0x00015170
		public static implicit operator SafeBool(bool value)
		{
			return new SafeBool
			{
				Value = value
			};
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00016F90 File Offset: 0x00015190
		public static implicit operator bool(SafeBool rhs)
		{
			return rhs.Value;
		}

		// Token: 0x040002A6 RID: 678
		private SafeValue _v;
	}
}
