using System;
using System.Collections;
using UnityEngine;

namespace EB
{
	// Token: 0x02000065 RID: 101
	public static class Dot
	{
		// Token: 0x060003C6 RID: 966 RVA: 0x00011D38 File Offset: 0x0000FF38
		public static object Find(string name, object obj)
		{
			if (string.IsNullOrEmpty(name) || obj == null)
			{
				return obj;
			}
			string text = name;
			string text2 = string.Empty;
			int num = name.IndexOf('.');
			if (num != -1)
			{
				text = name.Substring(0, num);
				text2 = name.Substring(num + 1);
			}
			int num2 = -1;
			int num3 = text.IndexOf('[');
			if (num3 != -1)
			{
				int num4 = text.IndexOf(']', num3 + 1);
				if (num4 != -1)
				{
					string text3 = text.Substring(num3 + 1, num4 - num3 - 1);
					if (!int.TryParse(text3, out num2))
					{
						num2 = -1;
						Debug.LogError("invalid index: " + text3, new object[0]);
						return null;
					}
					text = text.Substring(0, num3);
				}
				if (!string.IsNullOrEmpty(text) && obj is Hashtable)
				{
					Hashtable hashtable = (Hashtable)obj;
					obj = hashtable[text];
				}
				if (num2 >= 0 && obj is ArrayList)
				{
					ArrayList arrayList = (ArrayList)obj;
					if (num2 < arrayList.Count)
					{
						obj = arrayList[num2];
					}
					else
					{
						obj = null;
					}
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				if (obj is Hashtable)
				{
					Hashtable hashtable2 = (Hashtable)obj;
					obj = hashtable2[text];
				}
				else if (obj is ArrayList && int.TryParse(text, out num2))
				{
					ArrayList arrayList2 = (ArrayList)obj;
					if (num2 >= 0 && num2 < arrayList2.Count)
					{
						obj = arrayList2[num2];
					}
				}
			}
			return Dot.Find(text2, obj);
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00011EC8 File Offset: 0x000100C8
		public static object DeepCopy(object source, object dest)
		{
			if (source is Hashtable)
			{
				Hashtable hashtable = (Hashtable)source;
				Hashtable hashtable2 = (Hashtable)dest;
				foreach (object obj in hashtable)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					object value = dictionaryEntry.Value;
					if (hashtable2.ContainsKey(dictionaryEntry.Key))
					{
						hashtable2[dictionaryEntry.Key] = Dot.DeepCopy(value, hashtable2[dictionaryEntry.Key]);
					}
					else
					{
						hashtable2.Add(dictionaryEntry.Key, dictionaryEntry.Value);
					}
				}
			}
			else
			{
				dest = source;
			}
			return dest;
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00011FA8 File Offset: 0x000101A8
		public static ArrayList Array(string name, object obj, ArrayList defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null && obj2 is ArrayList)
			{
				return (ArrayList)obj2;
			}
			return defaultValue;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00011FD8 File Offset: 0x000101D8
		public static Hashtable Object(string name, object obj, Hashtable defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null && obj2 is Hashtable)
			{
				return (Hashtable)obj2;
			}
			return defaultValue;
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00012008 File Offset: 0x00010208
		public static string String(string name, object obj, string defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				return obj2.ToString();
			}
			return defaultValue;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0001202C File Offset: 0x0001022C
		public static T Enum<T>(string name, object obj, T defaultValue) where T : struct, IConvertible
		{
			if (!typeof(T).IsEnum)
			{
				throw new ArgumentException("T must be an enumerated type");
			}
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				try
				{
					return (T)((object)global::System.Enum.Parse(typeof(T), obj2.ToString(), true));
				}
				catch
				{
					return defaultValue;
				}
				return defaultValue;
			}
			return defaultValue;
		}

		// Token: 0x060003CC RID: 972 RVA: 0x000120B8 File Offset: 0x000102B8
		public static int Integer(string name, object obj, int defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				int num = 0;
				if (int.TryParse(obj2.ToString(), out num))
				{
					return num;
				}
			}
			return defaultValue;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x000120EC File Offset: 0x000102EC
		public static uint UInteger(string name, object obj, uint defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				uint num = 0U;
				if (uint.TryParse(obj2.ToString(), out num))
				{
					return num;
				}
			}
			return defaultValue;
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00012120 File Offset: 0x00010320
		public static long Long(string name, object obj, long defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				long num = 0L;
				if (long.TryParse(obj2.ToString(), out num))
				{
					return num;
				}
			}
			return defaultValue;
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00012154 File Offset: 0x00010354
		public static float Single(string name, object obj, float defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				float num = 0f;
				if (float.TryParse(obj2.ToString(), out num))
				{
					return num;
				}
			}
			return defaultValue;
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0001218C File Offset: 0x0001038C
		public static double Double(string name, object obj, float defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				double num = 0.0;
				if (double.TryParse(obj2.ToString(), out num))
				{
					return num;
				}
			}
			return (double)defaultValue;
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x000121C8 File Offset: 0x000103C8
		public static bool Bool(string name, object obj, bool defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				bool flag = false;
				if (bool.TryParse(obj2.ToString(), out flag))
				{
					return flag;
				}
			}
			return defaultValue;
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x000121FC File Offset: 0x000103FC
		public static Color Colour(string name, object obj, Color defaultValue)
		{
			Hashtable hashtable = Dot.Object(name, obj, null);
			if (hashtable != null)
			{
				Color white = Color.white;
				white.r = (float)Dot.Integer("r", hashtable, 255) / 255f;
				white.g = (float)Dot.Integer("g", hashtable, 255) / 255f;
				white.b = (float)Dot.Integer("b", hashtable, 255) / 255f;
				white.a = Dot.Single("a", hashtable, 1f);
				return white;
			}
			string text = Dot.String(name, obj, null);
			if (text != null && text.StartsWith("rgba(") && text.EndsWith(")"))
			{
				string text2 = text.Substring(5, text.Length - 6);
				string[] array = text2.Split(new char[] { ',' });
				int num;
				int num2;
				int num3;
				float num4;
				if (array.Length == 4 && int.TryParse(array[0], out num) && int.TryParse(array[1], out num2) && int.TryParse(array[2], out num3) && float.TryParse(array[3], out num4))
				{
					Color white2 = Color.white;
					white2.r = (float)num / 255f;
					white2.g = (float)num2 / 255f;
					white2.b = (float)num3 / 255f;
					white2.a = num4;
					return white2;
				}
			}
			return defaultValue;
		}
	}
}
