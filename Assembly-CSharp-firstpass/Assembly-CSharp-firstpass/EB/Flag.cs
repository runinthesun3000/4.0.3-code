using System;

namespace EB
{
	// Token: 0x0200006B RID: 107
	public static class Flag
	{
		// Token: 0x060003FD RID: 1021 RVA: 0x00012CB8 File Offset: 0x00010EB8
		public static bool IsSet<EnumType>(EnumType val, EnumType flag)
		{
			return (Convert.ToInt32(val) & Convert.ToInt32(flag)) != 0;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00012CD8 File Offset: 0x00010ED8
		public static EnumType Set<EnumType>(ref EnumType val, EnumType flag)
		{
			val = Flag.Set<EnumType>(val, flag);
			return val;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00012CF4 File Offset: 0x00010EF4
		public static EnumType Set<EnumType>(EnumType val, EnumType flag)
		{
			val = (EnumType)((object)(Convert.ToInt32(val) | Convert.ToInt32(flag)));
			return val;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00012D28 File Offset: 0x00010F28
		public static EnumType Unset<EnumType>(ref EnumType val, EnumType flag)
		{
			val = Flag.Unset<EnumType>(val, flag);
			return val;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00012D44 File Offset: 0x00010F44
		public static EnumType Unset<EnumType>(EnumType val, EnumType flag)
		{
			val = (EnumType)((object)(Convert.ToInt32(val) & ~Convert.ToInt32(flag)));
			return val;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00012D6C File Offset: 0x00010F6C
		public static EnumType Set<EnumType>(ref EnumType val, EnumType flag, bool set)
		{
			val = ((!set) ? Flag.Unset<EnumType>(ref val, flag) : Flag.Set<EnumType>(ref val, flag));
			return val;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00012D94 File Offset: 0x00010F94
		public static EnumType Set<EnumType>(EnumType val, EnumType flag, bool set)
		{
			val = ((!set) ? Flag.Unset<EnumType>(ref val, flag) : Flag.Set<EnumType>(ref val, flag));
			return val;
		}
	}
}
