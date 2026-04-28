using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200014F RID: 335
	public class GachaBoxSpendInfo
	{
		// Token: 0x0600098B RID: 2443 RVA: 0x0002D224 File Offset: 0x0002B424
		public GachaBoxSpendInfo(Hashtable data = null)
		{
			this.Cost = 0;
			this.Xp = 0;
			if (data != null)
			{
				this.Cost = Dot.Integer("cost", data, 0);
				this.Xp = Dot.Integer("xp", data, 0);
			}
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x0002D270 File Offset: 0x0002B470
		public override string ToString()
		{
			return string.Format("Cost:{0} Xp:{1}", this.Cost, this.Xp);
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x0002D2A0 File Offset: 0x0002B4A0
		// (set) Token: 0x0600098E RID: 2446 RVA: 0x0002D2A8 File Offset: 0x0002B4A8
		public int Cost { get; private set; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x0002D2B4 File Offset: 0x0002B4B4
		// (set) Token: 0x06000990 RID: 2448 RVA: 0x0002D2BC File Offset: 0x0002B4BC
		public int Xp { get; private set; }
	}
}
