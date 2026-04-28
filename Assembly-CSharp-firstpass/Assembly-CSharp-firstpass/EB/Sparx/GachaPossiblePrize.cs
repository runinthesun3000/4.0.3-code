using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200014E RID: 334
	public class GachaPossiblePrize
	{
		// Token: 0x06000985 RID: 2437 RVA: 0x0002D190 File Offset: 0x0002B390
		public GachaPossiblePrize(Hashtable data = null)
		{
			this.Type = string.Empty;
			this.Data = string.Empty;
			if (data != null)
			{
				this.Type = Dot.String("type", data, string.Empty);
				this.Data = Dot.String("data", data, string.Empty);
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x0002D1EC File Offset: 0x0002B3EC
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Type);
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x0002D1FC File Offset: 0x0002B3FC
		// (set) Token: 0x06000988 RID: 2440 RVA: 0x0002D204 File Offset: 0x0002B404
		public string Type { get; private set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x0002D210 File Offset: 0x0002B410
		// (set) Token: 0x0600098A RID: 2442 RVA: 0x0002D218 File Offset: 0x0002B418
		public string Data { get; private set; }
	}
}
