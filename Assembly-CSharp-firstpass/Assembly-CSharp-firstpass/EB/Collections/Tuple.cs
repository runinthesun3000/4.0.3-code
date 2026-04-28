using System;

namespace EB.Collections
{
	// Token: 0x02000055 RID: 85
	public class Tuple<T1, T2>
	{
		// Token: 0x06000373 RID: 883 RVA: 0x00010F78 File Offset: 0x0000F178
		public Tuple(T1 item1, T2 item2)
		{
			this.Item1 = item1;
			this.Item2 = item2;
		}

		// Token: 0x040001EC RID: 492
		public T1 Item1;

		// Token: 0x040001ED RID: 493
		public T2 Item2;
	}
}
