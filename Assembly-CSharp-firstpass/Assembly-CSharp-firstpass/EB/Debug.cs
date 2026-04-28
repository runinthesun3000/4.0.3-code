using System;
using System.Collections;
using EB.Collections;

namespace EB
{
	// Token: 0x0200005F RID: 95
	public static class Debug
	{
		// Token: 0x060003B5 RID: 949 RVA: 0x000116A8 File Offset: 0x0000F8A8
		public static string Format(object message, params object[] args)
		{
			if (args.Length == 0)
			{
				return message.ToString();
			}
			return string.Format(Debug._provider, message.ToString(), args);
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x000116D8 File Offset: 0x0000F8D8
		public static void LogIf(bool condition, object message, params object[] args)
		{
			if (condition)
			{
				Debug.Log(message, args);
			}
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x000116E8 File Offset: 0x0000F8E8
		public static void Log(object message, params object[] args)
		{
			CircularBuffer buffer = Debug._buffer;
			lock (buffer)
			{
				Debug._buffer.Push(DateTime.UtcNow.ToString() + " I:" + Debug.Format(message, args));
			}
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00011754 File Offset: 0x0000F954
		public static void LogWarning(object message, params object[] args)
		{
			CircularBuffer buffer = Debug._buffer;
			lock (buffer)
			{
				Debug._buffer.Push(DateTime.UtcNow.ToString() + " W:" + Debug.Format(message, args));
			}
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x000117C0 File Offset: 0x0000F9C0
		public static void LogError(object message, params object[] args)
		{
			CircularBuffer buffer = Debug._buffer;
			lock (buffer)
			{
				Debug._buffer.Push(DateTime.UtcNow.ToString() + " E:" + Debug.Format(message, args));
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0001182C File Offset: 0x0000FA2C
		public static void Dump(Hashtable table)
		{
			ArrayList arrayList = new ArrayList();
			CircularBuffer buffer = Debug._buffer;
			lock (buffer)
			{
				foreach (object obj in Debug._buffer)
				{
					string text = (string)obj;
					arrayList.Add(text);
				}
			}
			table["log"] = arrayList;
		}

		// Token: 0x040001FA RID: 506
		private static CircularBuffer _buffer = new CircularBuffer(256);

		// Token: 0x040001FB RID: 507
		private static Debug.FormatProvider _provider = new Debug.FormatProvider();

		// Token: 0x02000060 RID: 96
		private class FormatProvider : IFormatProvider, ICustomFormatter
		{
			// Token: 0x060003BC RID: 956 RVA: 0x000118E8 File Offset: 0x0000FAE8
			public object GetFormat(Type formatType)
			{
				return this;
			}

			// Token: 0x060003BD RID: 957 RVA: 0x000118EC File Offset: 0x0000FAEC
			public string Format(string format, object arg, IFormatProvider formatProvider)
			{
				string text = string.Empty;
				if (arg != null)
				{
					text = arg.ToString();
					if (arg is ICollection)
					{
						text = JSON.Stringify(arg) ?? text;
					}
				}
				else
				{
					text = "null";
				}
				return text;
			}
		}
	}
}
