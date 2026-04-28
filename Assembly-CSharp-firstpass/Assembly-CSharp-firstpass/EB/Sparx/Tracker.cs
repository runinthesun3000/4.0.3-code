using System;

namespace EB.Sparx
{
	// Token: 0x02000199 RID: 409
	public struct Tracker
	{
		// Token: 0x06000C3B RID: 3131 RVA: 0x00035CFC File Offset: 0x00033EFC
		public void Add(int v)
		{
			this.counter += v;
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x00035D0C File Offset: 0x00033F0C
		public void Update(float dT)
		{
			this.interval += dT;
			if (this.interval > 1f)
			{
				this.rate = (float)this.counter / this.interval;
				this.counter = 0;
				this.interval = 0f;
			}
		}

		// Token: 0x040006F7 RID: 1783
		public int counter;

		// Token: 0x040006F8 RID: 1784
		public int total;

		// Token: 0x040006F9 RID: 1785
		public float interval;

		// Token: 0x040006FA RID: 1786
		public float rate;
	}
}
