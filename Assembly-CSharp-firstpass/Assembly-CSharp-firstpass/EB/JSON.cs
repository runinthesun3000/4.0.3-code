using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace EB
{
	// Token: 0x02000071 RID: 113
	public static class JSON
	{
		// Token: 0x06000426 RID: 1062 RVA: 0x00014098 File Offset: 0x00012298
		public static object Parse(string json)
		{
			if (json != null)
			{
				char[] array = json.ToCharArray();
				int num = 0;
				bool flag = true;
				object obj = JSON.ParseValue(array, ref num, ref flag);
				return (!flag) ? null : obj;
			}
			return null;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x000140D0 File Offset: 0x000122D0
		public static string Stringify(object json)
		{
			StringBuilder stringBuilder = new StringBuilder(2048);
			bool flag = JSON.SerializeValue(json, stringBuilder);
			return (!flag) ? null : stringBuilder.ToString();
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00014104 File Offset: 0x00012304
		private static Hashtable ParseObject(char[] json, ref int index)
		{
			Hashtable hashtable = new Hashtable();
			JSON.NextToken(json, ref index);
			bool flag = false;
			while (!flag)
			{
				JSON.Token token = JSON.LookAhead(json, index);
				JSON.Token token2 = token;
				if (token2 == JSON.Token.None)
				{
					return null;
				}
				if (token == JSON.Token.None)
				{
					return null;
				}
				if (token == JSON.Token.Comma)
				{
					JSON.NextToken(json, ref index);
				}
				else
				{
					if (token == JSON.Token.CurlyClose)
					{
						JSON.NextToken(json, ref index);
						return hashtable;
					}
					string text = JSON.ParseString(json, ref index);
					if (text == null)
					{
						return null;
					}
					token = JSON.NextToken(json, ref index);
					if (token != JSON.Token.Colon)
					{
						return null;
					}
					bool flag2 = true;
					object obj = JSON.ParseValue(json, ref index, ref flag2);
					if (!flag2)
					{
						return null;
					}
					hashtable[text] = obj;
				}
			}
			return hashtable;
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x000141B8 File Offset: 0x000123B8
		private static ArrayList ParseArray(char[] json, ref int index)
		{
			ArrayList arrayList = new ArrayList();
			JSON.NextToken(json, ref index);
			bool flag = false;
			while (!flag)
			{
				JSON.Token token = JSON.LookAhead(json, index);
				if (token == JSON.Token.None)
				{
					return null;
				}
				if (token == JSON.Token.Comma)
				{
					JSON.NextToken(json, ref index);
				}
				else
				{
					if (token == JSON.Token.SquaredClose)
					{
						JSON.NextToken(json, ref index);
						break;
					}
					bool flag2 = true;
					object obj = JSON.ParseValue(json, ref index, ref flag2);
					if (!flag2)
					{
						return null;
					}
					arrayList.Add(obj);
				}
			}
			return arrayList;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00014238 File Offset: 0x00012438
		private static object ParseValue(char[] json, ref int index, ref bool success)
		{
			switch (JSON.LookAhead(json, index))
			{
			case JSON.Token.CurlyOpen:
				return JSON.ParseObject(json, ref index);
			case JSON.Token.SquaredOpen:
				return JSON.ParseArray(json, ref index);
			case JSON.Token.String:
				return JSON.ParseString(json, ref index);
			case JSON.Token.Number:
				return JSON.ParseNumber(json, ref index);
			case JSON.Token.True:
				JSON.NextToken(json, ref index);
				return true;
			case JSON.Token.False:
				JSON.NextToken(json, ref index);
				return false;
			case JSON.Token.Null:
				JSON.NextToken(json, ref index);
				return null;
			}
			success = false;
			return null;
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x000142E0 File Offset: 0x000124E0
		private static string ParseString(char[] json, ref int index)
		{
			JSON.EatWhitespace(json, ref index);
			char c = json[index];
			index++;
			List<char> list = new List<char>();
			int num = 0;
			bool flag = false;
			while (!flag)
			{
				if (index == json.Length)
				{
					break;
				}
				c = json[index];
				index++;
				if (c == '"')
				{
					flag = true;
					break;
				}
				if (c == '\\')
				{
					if (index == json.Length)
					{
						break;
					}
					c = json[index];
					index++;
					if (c == '"')
					{
						list.Add('"');
					}
					else if (c == '\\')
					{
						list.Add('\\');
					}
					else if (c == '/')
					{
						list.Add('/');
					}
					else if (c == 'b')
					{
						list.Add('\b');
					}
					else if (c == 'f')
					{
						list.Add('\f');
					}
					else if (c == 'n')
					{
						list.Add('\n');
					}
					else if (c == 'r')
					{
						list.Add('\r');
					}
					else if (c == 't')
					{
						list.Add('\t');
					}
					else if (c == 'u')
					{
						int num2 = json.Length - index;
						if (num2 < 4)
						{
							break;
						}
						char[] array = new char[4];
						Array.Copy(json, index, array, 0, 4);
						int num3 = 0;
						for (int i = 0; i < array.Length; i++)
						{
							num3 *= 16;
							char c2 = array[i];
							if (c2 >= 'A' && c2 <= 'F')
							{
								num3 += (int)('\n' + (c2 - 'A'));
							}
							else if (c2 >= 'a' && c2 <= 'f')
							{
								num3 += (int)('\n' + (c2 - 'a'));
							}
							else if (c2 >= '0' && c2 <= '9')
							{
								num3 += (int)(c2 - '0');
							}
						}
						if (num3 < 55295 || num3 >= 57344)
						{
							list.Add((char)num3);
							num = 0;
						}
						else if (num != 0 && char.IsLowSurrogate((char)num3))
						{
							list.Add((char)num);
							list.Add((char)num3);
							num = 0;
						}
						else if (char.IsHighSurrogate((char)num3))
						{
							num = num3;
						}
						else
						{
							num = 0;
						}
						index += 4;
					}
				}
				else
				{
					list.Add(c);
				}
			}
			if (!flag)
			{
				return null;
			}
			return new string(list.ToArray());
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0001455C File Offset: 0x0001275C
		private static double ParseNumber(char[] json, ref int index)
		{
			JSON.EatWhitespace(json, ref index);
			int lastIndexOfNumber = JSON.GetLastIndexOfNumber(json, index);
			int num = index;
			index = lastIndexOfNumber + 1;
			string text = new string(json, num, lastIndexOfNumber - num + 1);
			return double.Parse(text);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00014594 File Offset: 0x00012794
		private static int GetLastIndexOfNumber(char[] json, int index)
		{
			int i;
			for (i = index; i < json.Length; i++)
			{
				if ("0123456789+-.eE".IndexOf(json[i]) == -1)
				{
					break;
				}
			}
			return i - 1;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x000145D0 File Offset: 0x000127D0
		private static void EatWhitespace(char[] json, ref int index)
		{
			while (index < json.Length)
			{
				if (" \t\n\r".IndexOf(json[index]) == -1)
				{
					break;
				}
				index++;
			}
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0001460C File Offset: 0x0001280C
		private static JSON.Token LookAhead(char[] json, int index)
		{
			int num = index;
			return JSON.NextToken(json, ref num);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00014624 File Offset: 0x00012824
		private static JSON.Token NextToken(char[] json, ref int index)
		{
			JSON.EatWhitespace(json, ref index);
			if (index == json.Length)
			{
				return JSON.Token.None;
			}
			char c = json[index];
			index++;
			char c2 = c;
			switch (c2)
			{
			case '"':
				return JSON.Token.String;
			default:
				switch (c2)
				{
				case '[':
					return JSON.Token.SquaredOpen;
				default:
				{
					switch (c2)
					{
					case '{':
						return JSON.Token.CurlyOpen;
					case '}':
						return JSON.Token.CurlyClose;
					}
					index--;
					int num = json.Length - index;
					if (num >= 5 && json[index] == 'f' && json[index + 1] == 'a' && json[index + 2] == 'l' && json[index + 3] == 's' && json[index + 4] == 'e')
					{
						index += 5;
						return JSON.Token.False;
					}
					if (num >= 4 && json[index] == 't' && json[index + 1] == 'r' && json[index + 2] == 'u' && json[index + 3] == 'e')
					{
						index += 4;
						return JSON.Token.True;
					}
					if (num >= 4 && json[index] == 'n' && json[index + 1] == 'u' && json[index + 2] == 'l' && json[index + 3] == 'l')
					{
						index += 4;
						return JSON.Token.Null;
					}
					return JSON.Token.None;
				}
				case ']':
					return JSON.Token.SquaredClose;
				}
				break;
			case ',':
				return JSON.Token.Comma;
			case '-':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
				return JSON.Token.Number;
			case ':':
				return JSON.Token.Colon;
			}
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x000147E0 File Offset: 0x000129E0
		private static bool SerializeObject(object obj, StringBuilder builder)
		{
			IDictionaryEnumerator dictionaryEnumerator = AOT.GetDictionaryEnumerator(obj);
			if (dictionaryEnumerator == null)
			{
				Debug.LogError("Object does not implement IDictionaryEnumerator interface: " + obj.GetType(), new object[0]);
				return false;
			}
			builder.Append("{");
			bool flag = true;
			bool flag2 = true;
			while (dictionaryEnumerator.MoveNext())
			{
				string text = dictionaryEnumerator.Key.ToString();
				object value = dictionaryEnumerator.Value;
				if (!flag)
				{
					builder.Append(",");
				}
				JSON.SerializeString(text, builder);
				builder.Append(":");
				if (!JSON.SerializeValue(value, builder))
				{
					builder.Append("null");
					flag2 = false;
				}
				flag = false;
			}
			if (dictionaryEnumerator is IDisposable)
			{
				IDisposable disposable = (IDisposable)dictionaryEnumerator;
				disposable.Dispose();
			}
			builder.Append("}");
			return flag2;
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x000148B4 File Offset: 0x00012AB4
		private static bool SerializeArray(object arr, StringBuilder builder)
		{
			IEnumerator enumerator = AOT.GetEnumerator(arr);
			if (enumerator == null)
			{
				Debug.LogError("Object does not implement IEnumerable interface: " + arr.GetType(), new object[0]);
				return false;
			}
			builder.Append("[");
			bool flag = true;
			bool flag2 = true;
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				if (!flag2)
				{
					builder.Append(",");
				}
				if (!JSON.SerializeValue(obj, builder))
				{
					builder.Append("null");
					flag = false;
				}
				flag2 = false;
			}
			if (enumerator is IDisposable)
			{
				IDisposable disposable = (IDisposable)enumerator;
				disposable.Dispose();
			}
			builder.Append("]");
			return flag;
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00014968 File Offset: 0x00012B68
		private static bool SerializeValue(object value, StringBuilder builder)
		{
			if (value == null)
			{
				builder.Append("null");
				return true;
			}
			if (value is JSON.Fragment)
			{
				JSON.Fragment fragment = (JSON.Fragment)value;
				builder.Append(fragment.JsonString);
				return true;
			}
			if (value is string)
			{
				JSON.SerializeString((string)value, builder);
				return true;
			}
			if (value is IDictionary)
			{
				return JSON.SerializeObject(value, builder);
			}
			if (value is ICollection)
			{
				return JSON.SerializeArray(value, builder);
			}
			if (value is Enum)
			{
				object obj = Convert.ChangeType(value, typeof(int));
				JSON.SerializeNumber(obj.ToString(), builder);
				return true;
			}
			if (value is bool)
			{
				bool flag = (bool)value;
				builder.Append((!flag) ? "false" : "true");
				return true;
			}
			if (JSON.IsNumeric(value))
			{
				JSON.SerializeNumber(value.ToString(), builder);
				return true;
			}
			Debug.LogError("Failed to serialize type: " + value.GetType(), new object[0]);
			return false;
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00014A78 File Offset: 0x00012C78
		private static void SerializeString(string aString, StringBuilder builder)
		{
			builder.Append("\"");
			foreach (char c in aString.ToCharArray())
			{
				if (c == '"')
				{
					builder.Append("\\\"");
				}
				else if (c == '\\')
				{
					builder.Append("\\\\");
				}
				else if (c == '\b')
				{
					builder.Append("\\b");
				}
				else if (c == '\f')
				{
					builder.Append("\\f");
				}
				else if (c == '\n')
				{
					builder.Append("\\n");
				}
				else if (c == '\r')
				{
					builder.Append("\\r");
				}
				else if (c == '\t')
				{
					builder.Append("\\t");
				}
				else
				{
					int num = (int)c;
					if (num >= 32 && num <= 126)
					{
						builder.Append(c);
					}
					else
					{
						builder.AppendFormat("\\u{0:X4}", num);
					}
				}
			}
			builder.Append("\"");
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00014B9C File Offset: 0x00012D9C
		private static void SerializeNumber(string number, StringBuilder builder)
		{
			builder.Append(number);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00014BA8 File Offset: 0x00012DA8
		private static bool IsNumeric(object o)
		{
			double num;
			return o != null && double.TryParse(o.ToString(), out num);
		}

		// Token: 0x04000239 RID: 569
		private const int BUILDER_CAPACITY = 2048;

		// Token: 0x02000072 RID: 114
		public class Fragment
		{
			// Token: 0x06000437 RID: 1079 RVA: 0x00014BCC File Offset: 0x00012DCC
			public Fragment(string json)
			{
				this.JsonString = json;
			}

			// Token: 0x17000047 RID: 71
			// (get) Token: 0x06000438 RID: 1080 RVA: 0x00014BDC File Offset: 0x00012DDC
			// (set) Token: 0x06000439 RID: 1081 RVA: 0x00014BE4 File Offset: 0x00012DE4
			public string JsonString { get; private set; }
		}

		// Token: 0x02000073 RID: 115
		private enum Token
		{
			// Token: 0x0400023C RID: 572
			None,
			// Token: 0x0400023D RID: 573
			CurlyOpen,
			// Token: 0x0400023E RID: 574
			CurlyClose,
			// Token: 0x0400023F RID: 575
			SquaredOpen,
			// Token: 0x04000240 RID: 576
			SquaredClose,
			// Token: 0x04000241 RID: 577
			Colon,
			// Token: 0x04000242 RID: 578
			Comma,
			// Token: 0x04000243 RID: 579
			String,
			// Token: 0x04000244 RID: 580
			Number,
			// Token: 0x04000245 RID: 581
			True,
			// Token: 0x04000246 RID: 582
			False,
			// Token: 0x04000247 RID: 583
			Null
		}
	}
}
