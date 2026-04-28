using System;
using EB;

namespace GooglePlayGames.OurUtils
{
	// Token: 0x02000018 RID: 24
	public class Logger
	{
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x0000321C File Offset: 0x0000141C
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00003224 File Offset: 0x00001424
		public static bool DebugLogEnabled
		{
			get
			{
				return Logger.debugLogEnabled;
			}
			set
			{
				Logger.debugLogEnabled = value;
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000322C File Offset: 0x0000142C
		public static void d(string msg)
		{
			if (Logger.debugLogEnabled)
			{
				Debug.Log(Logger.LOG_PREF + msg, new object[0]);
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000325C File Offset: 0x0000145C
		public static void w(string msg)
		{
			Debug.LogWarning("!!! " + Logger.LOG_PREF + " WARNING: " + msg, new object[0]);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000328C File Offset: 0x0000148C
		public static void e(string msg)
		{
			Debug.LogWarning("*** " + Logger.LOG_PREF + " ERROR: " + msg, new object[0]);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000032BC File Offset: 0x000014BC
		public static string describe(byte[] b)
		{
			return (b != null) ? ("byte[" + b.Length + "]") : "(null)";
		}

		// Token: 0x0400004E RID: 78
		private static string LOG_PREF = "[Play Games Plugin DLL] ";

		// Token: 0x0400004F RID: 79
		private static bool debugLogEnabled;
	}
}
