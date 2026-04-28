using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000107 RID: 263
	public class Trigger
	{
		// Token: 0x1400001A RID: 26
		// (add) Token: 0x0600079C RID: 1948 RVA: 0x00025EB4 File Offset: 0x000240B4
		// (remove) Token: 0x0600079D RID: 1949 RVA: 0x00025ED0 File Offset: 0x000240D0
		public event Action trigger;

		// Token: 0x0600079E RID: 1950 RVA: 0x00025EEC File Offset: 0x000240EC
		public bool IsValid()
		{
			return this.trigger != null;
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00025EFC File Offset: 0x000240FC
		public void Invoke()
		{
			if (this.trigger != null)
			{
				this.trigger();
			}
		}
	}
}
