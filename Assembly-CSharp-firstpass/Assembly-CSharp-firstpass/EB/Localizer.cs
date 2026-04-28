using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace EB
{
	// Token: 0x0200007A RID: 122
	public static class Localizer
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x0001554C File Offset: 0x0001374C
		public static Dictionary<string, string> Strings
		{
			get
			{
				return Localizer._strings;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x00015554 File Offset: 0x00013754
		// (set) Token: 0x06000450 RID: 1104 RVA: 0x0001555C File Offset: 0x0001375C
		public static Language Current { get; private set; }

		// Token: 0x06000451 RID: 1105 RVA: 0x00015564 File Offset: 0x00013764
		public static void Clear()
		{
			Localizer._status.Clear();
			Localizer._strings.Clear();
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0001557C File Offset: 0x0001377C
		public static IDictionary LoadAllFromResources(Language locale, bool loadCommon)
		{
			if (Localizer.ShowLongestStrings)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				Dictionary<string, LocStatus> dictionary2 = new Dictionary<string, LocStatus>();
				foreach (Language language in Symbols.LanguageCode.Values)
				{
					Localizer.InternalLoadAllFromResources(language, false);
					foreach (string text in Localizer._strings.Keys)
					{
						string text2 = Localizer._strings[text];
						if (Localizer._status[text] == LocStatus.Translated || Localizer._status[text] == LocStatus.Source || Localizer._status[text] == LocStatus.Placeholder)
						{
							if (!dictionary.ContainsKey(text))
							{
								dictionary.Add(text, text2);
								dictionary2.Add(text, Localizer._status[text]);
							}
							else if (dictionary[text].Length < text2.Length)
							{
								dictionary[text] = text2;
								dictionary2[text] = Localizer._status[text];
							}
						}
					}
					Localizer.Clear();
				}
				Localizer._strings = dictionary;
				Localizer._status = dictionary2;
				return Localizer._strings;
			}
			return Localizer.InternalLoadAllFromResources(locale, loadCommon);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0001571C File Offset: 0x0001391C
		private static IDictionary InternalLoadAllFromResources(Language locale, bool loadCommon)
		{
			string oldLanguageCode = Localizer.GetOldLanguageCode(locale);
			Localizer.Current = locale;
			if (loadCommon)
			{
				foreach (TextAsset textAsset in Assets.LoadAll("Languages/common", typeof(TextAsset)))
				{
					string @string = Encoding.GetString(textAsset.bytes);
					Localizer.LoadStringsInternal(@string);
					Assets.Unload(textAsset);
				}
			}
			foreach (TextAsset textAsset2 in Assets.LoadAll("Languages/" + oldLanguageCode, typeof(TextAsset)))
			{
				string string2 = Encoding.GetString(textAsset2.bytes);
				Localizer.LoadStringsInternal(string2);
				Assets.Unload(textAsset2);
			}
			return Localizer._strings;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x000157F0 File Offset: 0x000139F0
		public static void Dump()
		{
			foreach (string text in Localizer._strings.Keys)
			{
				Debug.Log(string.Concat(new string[]
				{
					"String (",
					text,
					") ",
					Encoding.ToHexString(Encoding.GetBytes(text), 0),
					" ",
					Localizer._strings[text]
				}), new object[0]);
			}
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x000158A4 File Offset: 0x00013AA4
		public static string GetLanguageCode(Language locale)
		{
			foreach (KeyValuePair<string, Language> keyValuePair in Symbols.LanguageCode)
			{
				if (keyValuePair.Value == locale)
				{
					return keyValuePair.Key;
				}
			}
			return locale.ToString().ToLower();
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00015930 File Offset: 0x00013B30
		public static string GetSparxLanguageCode(Language locale)
		{
			return Localizer.GetOldLanguageCode(locale);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00015938 File Offset: 0x00013B38
		public static string GetOldLanguageCode(Language locale)
		{
			foreach (KeyValuePair<string, Language> keyValuePair in Symbols.OldLanguageCode)
			{
				if (keyValuePair.Value == locale)
				{
					return keyValuePair.Key;
				}
			}
			return locale.ToString().ToLower();
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x000159C4 File Offset: 0x00013BC4
		public static Language GetLanguageFromFBLocale(string fbLocale)
		{
			Language language = Language.English;
			if (!Symbols.FacebookLocaleCode.TryGetValue(fbLocale, out language))
			{
				return Language.English;
			}
			return language;
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x000159E8 File Offset: 0x00013BE8
		public static Country GetCountryFromFBLocale(string fbLocale)
		{
			Country country = Country.USA;
			if (!Symbols.CountryCode.TryGetValue(fbLocale, out country))
			{
				return Country.USA;
			}
			return country;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00015A10 File Offset: 0x00013C10
		public static Hashtable LoadStrings(Language locale, string database)
		{
			Localizer.Current = locale;
			string oldLanguageCode = Localizer.GetOldLanguageCode(locale);
			string text = "Languages/" + oldLanguageCode + "/" + database;
			TextAsset textAsset = (TextAsset)Assets.Load(text, typeof(TextAsset));
			if (textAsset != null)
			{
				string @string = Encoding.GetString(textAsset.bytes);
				Hashtable hashtable = Localizer.LoadStringsInternal(@string);
				Debug.Log(string.Concat(new object[] { "Localizer loaded ", hashtable.Count, " strings for database ", database }), new object[0]);
				Assets.Unload(textAsset);
				return hashtable;
			}
			Debug.LogWarning(string.Concat(new object[] { "Failed to load local: ", locale, " for database ", database }), new object[0]);
			return null;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00015AEC File Offset: 0x00013CEC
		public static bool HasString(string id)
		{
			Dictionary<string, string> strings = Localizer._strings;
			bool flag;
			lock (strings)
			{
				flag = Localizer._strings.ContainsKey(id);
			}
			return flag;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00015B40 File Offset: 0x00013D40
		public static bool GetString(string id, out string value)
		{
			if (string.IsNullOrEmpty(id))
			{
				Debug.LogError("empty or null string id", new object[0]);
				value = "MS_NULL";
				return false;
			}
			if (Localizer.ShowStringIds)
			{
				value = id;
				return true;
			}
			Dictionary<string, string> strings = Localizer._strings;
			lock (strings)
			{
				if (Localizer._strings.TryGetValue(id, out value))
				{
					return true;
				}
			}
			Debug.LogWarning("Missing String (" + id + ") ", new object[0]);
			value = "MS_" + id;
			return false;
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00015BF8 File Offset: 0x00013DF8
		public static string GetString(string id)
		{
			string text;
			Localizer.GetString(id, out text);
			return text;
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00015C10 File Offset: 0x00013E10
		public static LocStatus GetStatus(string id)
		{
			Dictionary<string, string> strings = Localizer._strings;
			lock (strings)
			{
				LocStatus locStatus;
				if (Localizer._status.TryGetValue(id, out locStatus))
				{
					return locStatus;
				}
			}
			return LocStatus.Missing;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00015C70 File Offset: 0x00013E70
		public static Color GetColor(string id)
		{
			switch (Localizer.GetStatus(id))
			{
			case LocStatus.Missing:
				return Color.red;
			case LocStatus.Placeholder:
				return Color.yellow;
			case LocStatus.For_Translation:
				return Color.yellow;
			case LocStatus.Translated:
				return Color.blue;
			}
			return Color.white;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00015CC4 File Offset: 0x00013EC4
		public static string Format(string id, params object[] args)
		{
			if (Localizer.ShowStringIds)
			{
				return Localizer.GetString(id);
			}
			return string.Format(Localizer._provider, Localizer.GetString(id), args);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00015CF4 File Offset: 0x00013EF4
		private static Hashtable LoadStringsInternal(string data)
		{
			LocFile locFile = new LocFile(Localizer._strings, Localizer._status);
			return locFile.Read(data);
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00015D18 File Offset: 0x00013F18
		public static string FormatTimeHundredthsSeconds(int totalHundredthsSeconds)
		{
			int num = Mathf.FloorToInt((float)(totalHundredthsSeconds / 100));
			int num2 = totalHundredthsSeconds - totalHundredthsSeconds * 100;
			int num3 = Mathf.FloorToInt((float)(num / 60));
			return string.Concat(new string[]
			{
				(num3 >= 10 || num3 < 0) ? string.Empty : "0",
				(num3 <= 0) ? string.Empty : (num3.ToString() + "+"),
				(num >= 10 || num < 0 || num3 <= 0) ? string.Empty : "0",
				num.ToString(),
				":",
				((totalHundredthsSeconds % 100 >= 10) ? (string.Empty + totalHundredthsSeconds % 100) : "0").ToString()
			});
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00015E04 File Offset: 0x00014004
		public static string FormatTime(int totalSeconds, bool showSeconds)
		{
			int num = Mathf.FloorToInt((float)(totalSeconds / 3600));
			int num2 = totalSeconds - num * 3600;
			int num3 = Mathf.FloorToInt((float)(num2 / 60));
			string text = ((num <= 0) ? string.Empty : (num.ToString() + ":")) + ((num3 >= 10 || num3 < 0 || num <= 0) ? string.Empty : "0") + num3.ToString();
			if (showSeconds)
			{
				text = text + ":" + ((totalSeconds % 60 >= 10) ? string.Empty : "0") + (totalSeconds % 60).ToString();
			}
			return text;
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00015EC4 File Offset: 0x000140C4
		public static string FormatNumber(float value, bool removeDecimal)
		{
			if (Localizer._culture == null)
			{
				Localizer._culture = new CultureInfo("en-US");
			}
			string text = string.Format(Localizer._culture, "{0:N}", new object[] { value });
			if (removeDecimal)
			{
				int num = text.IndexOf('.');
				if (num >= 0)
				{
					return text.Substring(0, num);
				}
			}
			return text;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00015F2C File Offset: 0x0001412C
		public static string FormatDuration(int seconds, bool showSeconds)
		{
			string text = string.Empty;
			showSeconds = showSeconds || seconds < 60;
			if (seconds >= 86400)
			{
				int num = seconds / 86400;
				if (num > 1)
				{
					text += string.Format("{0} days ", num);
				}
				else
				{
					text += "1 day ";
				}
				seconds %= 86400;
			}
			if (seconds >= 3600)
			{
				int num2 = seconds / 3600;
				if (num2 > 1)
				{
					text += string.Format("{0} hours ", num2);
				}
				else
				{
					text += "1 hour ";
				}
				seconds %= 3600;
			}
			if (seconds >= 60)
			{
				int num3 = seconds / 60;
				if (num3 > 1)
				{
					text += string.Format("{0} minutes ", num3);
				}
				else
				{
					text += "1 minute ";
				}
				seconds %= 60;
			}
			if (seconds > 0 && showSeconds)
			{
				if (seconds > 1)
				{
					text += string.Format("{0} seconds ", seconds);
				}
				else
				{
					text += "1 second";
				}
			}
			return text.Trim();
		}

		// Token: 0x0400028A RID: 650
		private const int SecondsInMin = 60;

		// Token: 0x0400028B RID: 651
		private const int SecondsInHour = 3600;

		// Token: 0x0400028C RID: 652
		private const int SecondsInDay = 86400;

		// Token: 0x0400028D RID: 653
		public static bool ShowStatuses = false;

		// Token: 0x0400028E RID: 654
		public static bool ShowStringIds = false;

		// Token: 0x0400028F RID: 655
		public static bool ShowLongestStrings = false;

		// Token: 0x04000290 RID: 656
		private static Dictionary<string, string> _strings = new Dictionary<string, string>();

		// Token: 0x04000291 RID: 657
		public static Dictionary<string, LocStatus> _status = new Dictionary<string, LocStatus>();

		// Token: 0x04000292 RID: 658
		private static Localizer.FormatProvider _provider = new Localizer.FormatProvider();

		// Token: 0x04000293 RID: 659
		private static CultureInfo _culture = null;

		// Token: 0x0200007B RID: 123
		private class FormatProvider : IFormatProvider, ICustomFormatter
		{
			// Token: 0x06000467 RID: 1127 RVA: 0x00016074 File Offset: 0x00014274
			public object GetFormat(Type formatType)
			{
				return this;
			}

			// Token: 0x06000468 RID: 1128 RVA: 0x00016078 File Offset: 0x00014278
			public string Format(string format, object arg, IFormatProvider formatProvider)
			{
				string text = string.Empty;
				if (arg != null)
				{
					text = arg.ToString();
				}
				else
				{
					text = "null";
				}
				if (text.StartsWith("ID_"))
				{
					text = Localizer.GetString(text);
				}
				return text;
			}
		}
	}
}
