using System;
using System.Collections;
using System.Collections.Generic;

namespace EB
{
	// Token: 0x02000079 RID: 121
	public class LocFile
	{
		// Token: 0x06000445 RID: 1093 RVA: 0x000152D8 File Offset: 0x000134D8
		public LocFile()
		{
			this._strings = new Dictionary<string, string>();
			this._status = new Dictionary<string, LocStatus>();
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x000152F8 File Offset: 0x000134F8
		public LocFile(Dictionary<string, string> values)
		{
			this._strings = values;
			this._status = new Dictionary<string, LocStatus>();
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x00015314 File Offset: 0x00013514
		public LocFile(Dictionary<string, string> values, Dictionary<string, LocStatus> status)
		{
			this._strings = values;
			this._status = status;
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0001532C File Offset: 0x0001352C
		public string NextId(string prefix)
		{
			int num = 1;
			string text;
			for (;;)
			{
				text = string.Format("ID_{0}_{1}", prefix, num).ToUpper();
				if (!this._strings.ContainsKey(text))
				{
					break;
				}
				num++;
			}
			return text;
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00015370 File Offset: 0x00013570
		public void Add(string id, string value)
		{
			this._strings[id] = value;
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00015380 File Offset: 0x00013580
		public LocStatus GetStatus(string id)
		{
			LocStatus locStatus;
			if (this._status.TryGetValue(id, out locStatus))
			{
				return locStatus;
			}
			return LocStatus.Missing;
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x000153A4 File Offset: 0x000135A4
		public bool Get(string id, out string result)
		{
			if (!this._strings.TryGetValue(id, out result))
			{
				result = string.Empty;
				return false;
			}
			return true;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x000153C4 File Offset: 0x000135C4
		public Hashtable Read(string data)
		{
			Hashtable hashtable = new Hashtable();
			data = data.Replace("\r\n", "\n");
			string[] array = data.Split(new char[] { '\n' });
			foreach (string text in array)
			{
				if (text.Length <= 0 || text[0] != '#')
				{
					int num = text.IndexOf(',');
					if (num > 0)
					{
						string text2 = text.Substring(0, num);
						string text3 = text.Substring(num + 1);
						if (text2.StartsWith("ID_"))
						{
							string[] array3 = text2.Split(new char[] { '|' });
							text2 = array3[0];
							if (array3.Length > 1)
							{
								this._status[text2] = (LocStatus)((int)Enum.Parse(typeof(LocStatus), array3[1], true));
							}
							else
							{
								this._status[text2] = LocStatus.Source;
							}
							text3 = text3.Replace("\\n", "\n").Replace("\\t", "\t");
							this.Add(text2, text3);
							hashtable[text2] = text3;
						}
					}
				}
			}
			return hashtable;
		}

		// Token: 0x04000288 RID: 648
		private Dictionary<string, string> _strings;

		// Token: 0x04000289 RID: 649
		private Dictionary<string, LocStatus> _status;
	}
}
