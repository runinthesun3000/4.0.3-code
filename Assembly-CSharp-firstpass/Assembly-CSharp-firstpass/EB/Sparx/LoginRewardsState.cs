using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000169 RID: 361
	public class LoginRewardsState
	{
		// Token: 0x06000A67 RID: 2663 RVA: 0x000303FC File Offset: 0x0002E5FC
		public LoginRewardsState(Hashtable data = null)
		{
			this.Consecutive = 0;
			this.Nonconsecutive = 0;
			if (data != null)
			{
				this.Consecutive = Dot.Integer("consecutive", data, 0);
				this.Nonconsecutive = Dot.Integer("nonconsecutive", data, 0);
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x00030448 File Offset: 0x0002E648
		// (set) Token: 0x06000A69 RID: 2665 RVA: 0x00030450 File Offset: 0x0002E650
		public int Consecutive { get; private set; }

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x0003045C File Offset: 0x0002E65C
		// (set) Token: 0x06000A6B RID: 2667 RVA: 0x00030464 File Offset: 0x0002E664
		public int Nonconsecutive { get; private set; }
	}
}
