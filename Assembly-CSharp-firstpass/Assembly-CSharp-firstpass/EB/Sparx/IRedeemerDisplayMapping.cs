using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000178 RID: 376
	public abstract class IRedeemerDisplayMapping
	{
		// Token: 0x06000B2C RID: 2860 RVA: 0x00032164 File Offset: 0x00030364
		public IRedeemerDisplayMapping(string type, string data)
		{
			this.Type = type;
			this.Data = data;
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x0003217C File Offset: 0x0003037C
		// (set) Token: 0x06000B2E RID: 2862 RVA: 0x00032184 File Offset: 0x00030384
		public string Type { get; protected set; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x00032190 File Offset: 0x00030390
		// (set) Token: 0x06000B30 RID: 2864 RVA: 0x00032198 File Offset: 0x00030398
		public string Data { get; protected set; }

		// Token: 0x06000B31 RID: 2865
		public abstract string GetTexture(RedeemerItem item);

		// Token: 0x06000B32 RID: 2866
		public abstract Color GetQuantityColour(RedeemerItem item);

		// Token: 0x06000B33 RID: 2867
		public abstract Color GetBackgroundColour(RedeemerItem item);

		// Token: 0x06000B34 RID: 2868
		public abstract string GetLabel(RedeemerItem item);

		// Token: 0x06000B35 RID: 2869
		public abstract string GetDescription(RedeemerItem item);

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000B36 RID: 2870
		public abstract bool IsValid { get; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x000321A4 File Offset: 0x000303A4
		public bool UseForAllData
		{
			get
			{
				return this.Data == "*";
			}
		}
	}
}
