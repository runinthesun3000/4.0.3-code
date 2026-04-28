using System;

namespace EB
{
	// Token: 0x02000080 RID: 128
	public static class Options
	{
		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000478 RID: 1144 RVA: 0x000167A4 File Offset: 0x000149A4
		// (remove) Token: 0x06000479 RID: 1145 RVA: 0x000167BC File Offset: 0x000149BC
		public static event Action SettingsChanged;

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x000167D4 File Offset: 0x000149D4
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x000167E8 File Offset: 0x000149E8
		public static float SFX
		{
			get
			{
				return Options.GetOption("sfx", 1f);
			}
			set
			{
				Options.SetOption("sfx", value);
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x000167F8 File Offset: 0x000149F8
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x0001680C File Offset: 0x00014A0C
		public static float Music
		{
			get
			{
				return Options.GetOption("music", 1f);
			}
			set
			{
				Options.SetOption("music", value);
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x0001681C File Offset: 0x00014A1C
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x00016830 File Offset: 0x00014A30
		public static bool UseImperial
		{
			get
			{
				return Options.GetOption("units", Options.defaultUnit) == 1;
			}
			set
			{
				Options.SetOption("units", (!value) ? 0 : 1);
			}
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0001684C File Offset: 0x00014A4C
		public static int GetOption(string name, int def)
		{
			return SecurePrefs.GetInt(name, def);
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00016858 File Offset: 0x00014A58
		public static void SetOption(string name, int value)
		{
			SecurePrefs.SetInt(name, value);
			SecurePrefs.Save();
			if (Options.SettingsChanged != null)
			{
				Options.SettingsChanged();
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00016888 File Offset: 0x00014A88
		public static float GetOption(string name, float def)
		{
			return SecurePrefs.GetFloat(name, def);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00016894 File Offset: 0x00014A94
		public static void SetOption(string name, float value)
		{
			SecurePrefs.SetFloat(name, value);
			SecurePrefs.Save();
			if (Options.SettingsChanged != null)
			{
				Options.SettingsChanged();
			}
		}

		// Token: 0x0400029F RID: 671
		public static int defaultUnit;
	}
}
