using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200014C RID: 332
	public class GachaPickItem
	{
		// Token: 0x06000975 RID: 2421 RVA: 0x0002CF18 File Offset: 0x0002B118
		public GachaPickItem(Hashtable data = null)
		{
			if (data != null)
			{
				this.RewardType = Dot.String("type", data, string.Empty);
				this.RewardData = Dot.String("data", data, string.Empty);
				this.RewardCount = Dot.Integer("quantity", data, 0);
				if (this.RewardCount == 0)
				{
					this.RewardCount = Dot.Integer("count", data, 0);
				}
			}
			else
			{
				this.RewardType = string.Empty;
				this.RewardData = string.Empty;
				this.RewardCount = 0;
			}
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x0002CFB0 File Offset: 0x0002B1B0
		public override string ToString()
		{
			return string.Format("RewardType:{0} RewardData:{1} RewardCount:{2}", this.RewardType, this.RewardData, this.RewardCount);
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000977 RID: 2423 RVA: 0x0002CFE0 File Offset: 0x0002B1E0
		// (set) Token: 0x06000978 RID: 2424 RVA: 0x0002CFE8 File Offset: 0x0002B1E8
		public string RewardType { get; private set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000979 RID: 2425 RVA: 0x0002CFF4 File Offset: 0x0002B1F4
		// (set) Token: 0x0600097A RID: 2426 RVA: 0x0002CFFC File Offset: 0x0002B1FC
		public string RewardData { get; private set; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600097B RID: 2427 RVA: 0x0002D008 File Offset: 0x0002B208
		// (set) Token: 0x0600097C RID: 2428 RVA: 0x0002D010 File Offset: 0x0002B210
		public int RewardCount { get; private set; }
	}
}
