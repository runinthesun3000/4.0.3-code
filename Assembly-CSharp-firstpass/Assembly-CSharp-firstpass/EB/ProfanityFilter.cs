using System;
using System.Collections.Generic;

namespace EB
{
	// Token: 0x02000081 RID: 129
	public static class ProfanityFilter
	{
		// Token: 0x06000485 RID: 1157 RVA: 0x000168D0 File Offset: 0x00014AD0
		public static void Init(string words)
		{
			foreach (string text in words.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
			{
				ProfanityFilter._naughtyList.Add(text);
			}
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00016918 File Offset: 0x00014B18
		public static bool IsOk(string text)
		{
			foreach (string text2 in ProfanityFilter._naughtyList)
			{
				string text3 = text2.Replace(" ", string.Empty);
				if (text.IndexOf(text2, StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf(text3, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x000169B0 File Offset: 0x00014BB0
		public static string Filter(string text)
		{
			string text2 = text;
			foreach (string text3 in ProfanityFilter._naughtyList)
			{
				string text4 = new string('*', text3.Length);
				int num;
				while ((num = text2.IndexOf(text3, StringComparison.OrdinalIgnoreCase)) >= 0)
				{
					text2 = text2.Substring(0, num) + text4 + text2.Substring(num + text4.Length);
				}
			}
			return text2;
		}

		// Token: 0x040002A1 RID: 673
		private static List<string> _naughtyList = new List<string>();
	}
}
