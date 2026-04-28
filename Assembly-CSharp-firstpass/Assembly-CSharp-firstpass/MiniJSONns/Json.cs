using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace MiniJSONns
{
	// Token: 0x020001CD RID: 461
	public static class Json
	{
		// Token: 0x06000E1A RID: 3610 RVA: 0x0003A2A8 File Offset: 0x000384A8
		public static object Deserialize(string json)
		{
			if (json == null)
			{
				return null;
			}
			return Json.Parser.Parse(json);
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x0003A2B8 File Offset: 0x000384B8
		public static string Serialize(object obj)
		{
			return Json.Serializer.Serialize(obj);
		}

		// Token: 0x020001CE RID: 462
		private sealed class Parser : IDisposable
		{
			// Token: 0x06000E1C RID: 3612 RVA: 0x0003A2C0 File Offset: 0x000384C0
			private Parser(string jsonString)
			{
				this.json = new StringReader(jsonString);
			}

			// Token: 0x06000E1D RID: 3613 RVA: 0x0003A2D4 File Offset: 0x000384D4
			public static object Parse(string jsonString)
			{
				object obj;
				using (Json.Parser parser = new Json.Parser(jsonString))
				{
					obj = parser.ParseValue();
				}
				return obj;
			}

			// Token: 0x06000E1E RID: 3614 RVA: 0x0003A324 File Offset: 0x00038524
			public void Dispose()
			{
				this.json.Dispose();
				this.json = null;
			}

			// Token: 0x06000E1F RID: 3615 RVA: 0x0003A338 File Offset: 0x00038538
			private Dictionary<string, object> ParseObject()
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				this.json.Read();
				for (;;)
				{
					Json.Parser.TOKEN nextToken = this.NextToken;
					switch (nextToken)
					{
					case Json.Parser.TOKEN.NONE:
						goto IL_0037;
					default:
						if (nextToken != Json.Parser.TOKEN.COMMA)
						{
							string text = this.ParseString();
							if (text == null)
							{
								goto Block_2;
							}
							if (this.NextToken != Json.Parser.TOKEN.COLON)
							{
								goto Block_3;
							}
							this.json.Read();
							dictionary[text] = this.ParseValue();
						}
						break;
					case Json.Parser.TOKEN.CURLY_CLOSE:
						return dictionary;
					}
				}
				IL_0037:
				return null;
				Block_2:
				return null;
				Block_3:
				return null;
			}

			// Token: 0x06000E20 RID: 3616 RVA: 0x0003A3C4 File Offset: 0x000385C4
			private List<object> ParseArray()
			{
				List<object> list = new List<object>();
				this.json.Read();
				bool flag = true;
				while (flag)
				{
					Json.Parser.TOKEN nextToken = this.NextToken;
					Json.Parser.TOKEN token = nextToken;
					switch (token)
					{
					case Json.Parser.TOKEN.SQUARED_CLOSE:
						flag = false;
						break;
					default:
					{
						if (token == Json.Parser.TOKEN.NONE)
						{
							return null;
						}
						object obj = this.ParseByToken(nextToken);
						list.Add(obj);
						break;
					}
					case Json.Parser.TOKEN.COMMA:
						break;
					}
				}
				return list;
			}

			// Token: 0x06000E21 RID: 3617 RVA: 0x0003A440 File Offset: 0x00038640
			private object ParseValue()
			{
				Json.Parser.TOKEN nextToken = this.NextToken;
				return this.ParseByToken(nextToken);
			}

			// Token: 0x06000E22 RID: 3618 RVA: 0x0003A45C File Offset: 0x0003865C
			private object ParseByToken(Json.Parser.TOKEN token)
			{
				switch (token)
				{
				case Json.Parser.TOKEN.CURLY_OPEN:
					return this.ParseObject();
				case Json.Parser.TOKEN.SQUARED_OPEN:
					return this.ParseArray();
				case Json.Parser.TOKEN.STRING:
					return this.ParseString();
				case Json.Parser.TOKEN.NUMBER:
					return this.ParseNumber();
				case Json.Parser.TOKEN.TRUE:
					return true;
				case Json.Parser.TOKEN.FALSE:
					return false;
				case Json.Parser.TOKEN.NULL:
					return null;
				}
				return null;
			}

			// Token: 0x06000E23 RID: 3619 RVA: 0x0003A4D4 File Offset: 0x000386D4
			private string ParseString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				this.json.Read();
				bool flag = true;
				while (flag)
				{
					if (this.json.Peek() == -1)
					{
						break;
					}
					char c = this.NextChar;
					char c2 = c;
					if (c2 != '"')
					{
						if (c2 != '\\')
						{
							stringBuilder.Append(c);
						}
						else if (this.json.Peek() == -1)
						{
							flag = false;
						}
						else
						{
							c = this.NextChar;
							char c3 = c;
							switch (c3)
							{
							case 'n':
								stringBuilder.Append('\n');
								break;
							default:
								if (c3 != '"' && c3 != '/' && c3 != '\\')
								{
									if (c3 != 'b')
									{
										if (c3 == 'f')
										{
											stringBuilder.Append('\f');
										}
									}
									else
									{
										stringBuilder.Append('\b');
									}
								}
								else
								{
									stringBuilder.Append(c);
								}
								break;
							case 'r':
								stringBuilder.Append('\r');
								break;
							case 't':
								stringBuilder.Append('\t');
								break;
							case 'u':
							{
								StringBuilder stringBuilder2 = new StringBuilder();
								for (int i = 0; i < 4; i++)
								{
									stringBuilder2.Append(this.NextChar);
								}
								stringBuilder.Append((char)Convert.ToInt32(stringBuilder2.ToString(), 16));
								break;
							}
							}
						}
					}
					else
					{
						flag = false;
					}
				}
				return stringBuilder.ToString();
			}

			// Token: 0x06000E24 RID: 3620 RVA: 0x0003A66C File Offset: 0x0003886C
			private object ParseNumber()
			{
				string nextWord = this.NextWord;
				if (nextWord.IndexOf('.') == -1)
				{
					long num;
					long.TryParse(nextWord, out num);
					return num;
				}
				double num2;
				double.TryParse(nextWord, out num2);
				return num2;
			}

			// Token: 0x06000E25 RID: 3621 RVA: 0x0003A6B0 File Offset: 0x000388B0
			private void EatWhitespace()
			{
				while (" \t\n\r".IndexOf(this.PeekChar) != -1)
				{
					this.json.Read();
					if (this.json.Peek() == -1)
					{
						break;
					}
				}
			}

			// Token: 0x1700020E RID: 526
			// (get) Token: 0x06000E26 RID: 3622 RVA: 0x0003A6FC File Offset: 0x000388FC
			private char PeekChar
			{
				get
				{
					return Convert.ToChar(this.json.Peek());
				}
			}

			// Token: 0x1700020F RID: 527
			// (get) Token: 0x06000E27 RID: 3623 RVA: 0x0003A710 File Offset: 0x00038910
			private char NextChar
			{
				get
				{
					return Convert.ToChar(this.json.Read());
				}
			}

			// Token: 0x17000210 RID: 528
			// (get) Token: 0x06000E28 RID: 3624 RVA: 0x0003A724 File Offset: 0x00038924
			private string NextWord
			{
				get
				{
					StringBuilder stringBuilder = new StringBuilder();
					while (" \t\n\r{}[],:\"".IndexOf(this.PeekChar) == -1)
					{
						stringBuilder.Append(this.NextChar);
						if (this.json.Peek() == -1)
						{
							break;
						}
					}
					return stringBuilder.ToString();
				}
			}

			// Token: 0x17000211 RID: 529
			// (get) Token: 0x06000E29 RID: 3625 RVA: 0x0003A77C File Offset: 0x0003897C
			private Json.Parser.TOKEN NextToken
			{
				get
				{
					this.EatWhitespace();
					if (this.json.Peek() == -1)
					{
						return Json.Parser.TOKEN.NONE;
					}
					char peekChar = this.PeekChar;
					char c = peekChar;
					switch (c)
					{
					case '"':
						return Json.Parser.TOKEN.STRING;
					default:
						switch (c)
						{
						case '[':
							return Json.Parser.TOKEN.SQUARED_OPEN;
						default:
						{
							switch (c)
							{
							case '{':
								return Json.Parser.TOKEN.CURLY_OPEN;
							case '}':
								this.json.Read();
								return Json.Parser.TOKEN.CURLY_CLOSE;
							}
							string nextWord = this.NextWord;
							string text = nextWord;
							switch (text)
							{
							case "false":
								return Json.Parser.TOKEN.FALSE;
							case "true":
								return Json.Parser.TOKEN.TRUE;
							case "null":
								return Json.Parser.TOKEN.NULL;
							}
							return Json.Parser.TOKEN.NONE;
						}
						case ']':
							this.json.Read();
							return Json.Parser.TOKEN.SQUARED_CLOSE;
						}
						break;
					case ',':
						this.json.Read();
						return Json.Parser.TOKEN.COMMA;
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
						return Json.Parser.TOKEN.NUMBER;
					case ':':
						return Json.Parser.TOKEN.COLON;
					}
				}
			}

			// Token: 0x040007AE RID: 1966
			private const string WHITE_SPACE = " \t\n\r";

			// Token: 0x040007AF RID: 1967
			private const string WORD_BREAK = " \t\n\r{}[],:\"";

			// Token: 0x040007B0 RID: 1968
			private StringReader json;

			// Token: 0x020001CF RID: 463
			private enum TOKEN
			{
				// Token: 0x040007B3 RID: 1971
				NONE,
				// Token: 0x040007B4 RID: 1972
				CURLY_OPEN,
				// Token: 0x040007B5 RID: 1973
				CURLY_CLOSE,
				// Token: 0x040007B6 RID: 1974
				SQUARED_OPEN,
				// Token: 0x040007B7 RID: 1975
				SQUARED_CLOSE,
				// Token: 0x040007B8 RID: 1976
				COLON,
				// Token: 0x040007B9 RID: 1977
				COMMA,
				// Token: 0x040007BA RID: 1978
				STRING,
				// Token: 0x040007BB RID: 1979
				NUMBER,
				// Token: 0x040007BC RID: 1980
				TRUE,
				// Token: 0x040007BD RID: 1981
				FALSE,
				// Token: 0x040007BE RID: 1982
				NULL
			}
		}

		// Token: 0x020001D0 RID: 464
		private sealed class Serializer
		{
			// Token: 0x06000E2A RID: 3626 RVA: 0x0003A900 File Offset: 0x00038B00
			private Serializer()
			{
				this.builder = new StringBuilder();
			}

			// Token: 0x06000E2B RID: 3627 RVA: 0x0003A914 File Offset: 0x00038B14
			public static string Serialize(object obj)
			{
				Json.Serializer serializer = new Json.Serializer();
				serializer.SerializeValue(obj);
				return serializer.builder.ToString();
			}

			// Token: 0x06000E2C RID: 3628 RVA: 0x0003A93C File Offset: 0x00038B3C
			private void SerializeValue(object value)
			{
				string text;
				IList list;
				IDictionary dictionary;
				if (value == null)
				{
					this.builder.Append("null");
				}
				else if ((text = value as string) != null)
				{
					this.SerializeString(text);
				}
				else if (value is bool)
				{
					this.builder.Append(value.ToString().ToLower());
				}
				else if ((list = value as IList) != null)
				{
					this.SerializeArray(list);
				}
				else if ((dictionary = value as IDictionary) != null)
				{
					this.SerializeObject(dictionary);
				}
				else if (value is char)
				{
					this.SerializeString(value.ToString());
				}
				else
				{
					this.SerializeOther(value);
				}
			}

			// Token: 0x06000E2D RID: 3629 RVA: 0x0003A9FC File Offset: 0x00038BFC
			private void SerializeObject(IDictionary obj)
			{
				bool flag = true;
				this.builder.Append('{');
				foreach (object obj2 in obj.Keys)
				{
					if (!flag)
					{
						this.builder.Append(',');
					}
					this.SerializeString(obj2.ToString());
					this.builder.Append(':');
					this.SerializeValue(obj[obj2]);
					flag = false;
				}
				this.builder.Append('}');
			}

			// Token: 0x06000E2E RID: 3630 RVA: 0x0003AABC File Offset: 0x00038CBC
			private void SerializeArray(IList anArray)
			{
				this.builder.Append('[');
				bool flag = true;
				foreach (object obj in anArray)
				{
					if (!flag)
					{
						this.builder.Append(',');
					}
					this.SerializeValue(obj);
					flag = false;
				}
				this.builder.Append(']');
			}

			// Token: 0x06000E2F RID: 3631 RVA: 0x0003AB58 File Offset: 0x00038D58
			private void SerializeString(string str)
			{
				this.builder.Append('"');
				char[] array = str.ToCharArray();
				foreach (char c in array)
				{
					char c2 = c;
					switch (c2)
					{
					case '\b':
						this.builder.Append("\\b");
						break;
					case '\t':
						this.builder.Append("\\t");
						break;
					case '\n':
						this.builder.Append("\\n");
						break;
					default:
						if (c2 != '"')
						{
							if (c2 != '\\')
							{
								int num = Convert.ToInt32(c);
								if (num >= 32 && num <= 126)
								{
									this.builder.Append(c);
								}
								else
								{
									this.builder.Append("\\u" + Convert.ToString(num, 16).PadLeft(4, '0'));
								}
							}
							else
							{
								this.builder.Append("\\\\");
							}
						}
						else
						{
							this.builder.Append("\\\"");
						}
						break;
					case '\f':
						this.builder.Append("\\f");
						break;
					case '\r':
						this.builder.Append("\\r");
						break;
					}
				}
				this.builder.Append('"');
			}

			// Token: 0x06000E30 RID: 3632 RVA: 0x0003ACD0 File Offset: 0x00038ED0
			private void SerializeOther(object value)
			{
				if (value is float || value is int || value is uint || value is long || value is double || value is sbyte || value is byte || value is short || value is ushort || value is ulong || value is decimal)
				{
					this.builder.Append(value.ToString());
				}
				else
				{
					this.SerializeString(value.ToString());
				}
			}

			// Token: 0x040007BF RID: 1983
			private StringBuilder builder;
		}
	}
}
