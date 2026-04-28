using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace EB
{
	// Token: 0x02000082 RID: 130
	public static class QueryString
	{
		// Token: 0x06000488 RID: 1160 RVA: 0x00016A58 File Offset: 0x00014C58
		public static Hashtable Parse(string query)
		{
			Hashtable hashtable = new Hashtable();
			int num = query.IndexOf('?');
			if (num >= 0)
			{
				query = query.Substring(num + 1);
			}
			foreach (string text in query.Split(new char[] { '&' }, StringSplitOptions.RemoveEmptyEntries))
			{
				string[] array2 = text.Split(new char[] { '=' });
				string text2 = WWW.UnEscapeURL(array2[0]);
				if (array2.Length == 1)
				{
					hashtable[text2] = string.Empty;
				}
				else if (array2.Length == 2)
				{
					hashtable[text2] = WWW.UnEscapeURL(array2[1]);
				}
			}
			return hashtable;
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00016B0C File Offset: 0x00014D0C
		public static string Escape(string str)
		{
			string text = string.Empty;
			foreach (char c in str)
			{
				if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '-' || c == '_' || c == '.' || c == '!' || c == '~' || c == '*' || c == '\'' || c == '(' || c == ')')
				{
					text += c;
				}
				else
				{
					text += string.Format("%{0:X2}", (int)c);
				}
			}
			return text;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00016BE0 File Offset: 0x00014DE0
		public static string Stringify(Hashtable data)
		{
			StringBuilder stringBuilder = new StringBuilder(2048);
			bool flag = true;
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = QueryString.Escape(dictionaryEntry.Key.ToString()) + '=' + QueryString.Escape(dictionaryEntry.Value.ToString());
				if (!flag)
				{
					stringBuilder.Append('&');
				}
				flag = false;
				stringBuilder.Append(text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00016CA4 File Offset: 0x00014EA4
		public static string StringifySorted(Hashtable data)
		{
			StringBuilder stringBuilder = new StringBuilder(2048);
			bool flag = true;
			List<string> list = new List<string>(data.Keys.Count);
			foreach (object obj in data.Keys)
			{
				list.Add(obj.ToString());
			}
			list.Sort();
			foreach (string text in list)
			{
				string text2 = data[text].ToString();
				string text3 = QueryString.Escape(text) + '=' + QueryString.Escape(text2);
				if (!flag)
				{
					stringBuilder.Append('&');
				}
				flag = false;
				stringBuilder.Append(text3);
			}
			return stringBuilder.ToString();
		}
	}
}
