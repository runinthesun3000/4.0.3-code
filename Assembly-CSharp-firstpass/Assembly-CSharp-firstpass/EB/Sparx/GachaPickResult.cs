using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200014D RID: 333
	public class GachaPickResult
	{
		// Token: 0x0600097D RID: 2429 RVA: 0x0002D01C File Offset: 0x0002B21C
		public GachaPickResult(Hashtable data = null)
		{
			if (data != null)
			{
				this.SoftCurrentToPay = Dot.Integer("softToPay", data, 0);
				this.XpToGive = Dot.Integer("xpToGive", data, 0);
				ArrayList arrayList = Dot.Array("items", data, null);
				if (arrayList != null)
				{
					List<GachaPickItem> list = new List<GachaPickItem>();
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = (Hashtable)obj;
						GachaPickItem gachaPickItem = new GachaPickItem(hashtable);
						list.Add(gachaPickItem);
					}
					this.Items = list.ToArray();
				}
				else
				{
					this.Items = new GachaPickItem[0];
				}
			}
			else
			{
				this.SoftCurrentToPay = 0;
				this.XpToGive = 0;
				this.Items = new GachaPickItem[0];
			}
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x0002D118 File Offset: 0x0002B318
		public override string ToString()
		{
			return string.Format("SoftCurrentToPay:{0} XpToGive:{1} Items #:{2}", this.SoftCurrentToPay, this.XpToGive, this.Items.Length);
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600097F RID: 2431 RVA: 0x0002D154 File Offset: 0x0002B354
		// (set) Token: 0x06000980 RID: 2432 RVA: 0x0002D15C File Offset: 0x0002B35C
		public int SoftCurrentToPay { get; private set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000981 RID: 2433 RVA: 0x0002D168 File Offset: 0x0002B368
		// (set) Token: 0x06000982 RID: 2434 RVA: 0x0002D170 File Offset: 0x0002B370
		public int XpToGive { get; private set; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000983 RID: 2435 RVA: 0x0002D17C File Offset: 0x0002B37C
		// (set) Token: 0x06000984 RID: 2436 RVA: 0x0002D184 File Offset: 0x0002B384
		public GachaPickItem[] Items { get; private set; }
	}
}
