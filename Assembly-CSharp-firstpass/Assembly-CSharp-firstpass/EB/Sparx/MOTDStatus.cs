using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200016E RID: 366
	public class MOTDStatus
	{
		// Token: 0x06000AA7 RID: 2727 RVA: 0x00030F4C File Offset: 0x0002F14C
		public MOTDStatus(Hashtable data = null)
		{
			this.NumMOTDs = 0;
			this.Url = string.Empty;
			this.Templates = new List<MOTDTemplate>();
			if (data != null)
			{
				this.NumMOTDs = Dot.Integer("count", data, 0);
				this.Url = Dot.String("url", data, string.Empty);
				ArrayList arrayList = Dot.Array("templates", data, new ArrayList());
				foreach (object obj in arrayList)
				{
					Hashtable hashtable = (Hashtable)obj;
					if (hashtable != null)
					{
						this.Templates.Add(new MOTDTemplate(hashtable));
					}
				}
			}
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00031028 File Offset: 0x0002F228
		public override string ToString()
		{
			return string.Format("Active:{0} Url:{1} Templates:{2}", this.Active, this.Url, this.Templates.Count);
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x00031060 File Offset: 0x0002F260
		public bool Active
		{
			get
			{
				return !string.IsNullOrEmpty(this.Url);
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x00031080 File Offset: 0x0002F280
		// (set) Token: 0x06000AAB RID: 2731 RVA: 0x00031088 File Offset: 0x0002F288
		public int NumMOTDs { get; private set; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000AAC RID: 2732 RVA: 0x00031094 File Offset: 0x0002F294
		// (set) Token: 0x06000AAD RID: 2733 RVA: 0x0003109C File Offset: 0x0002F29C
		public string Url { get; private set; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000AAE RID: 2734 RVA: 0x000310A8 File Offset: 0x0002F2A8
		// (set) Token: 0x06000AAF RID: 2735 RVA: 0x000310B0 File Offset: 0x0002F2B0
		public List<MOTDTemplate> Templates { get; private set; }
	}
}
