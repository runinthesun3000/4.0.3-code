using System;

namespace CrankcaseAudio
{
	// Token: 0x020002C6 RID: 710
	public struct MinMax
	{
		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06001425 RID: 5157 RVA: 0x00060BA0 File Offset: 0x0005EDA0
		public static MinMax Default
		{
			get
			{
				return new MinMax
				{
					Max = 1f
				};
			}
		}

		// Token: 0x04000DE4 RID: 3556
		public float Max;

		// Token: 0x04000DE5 RID: 3557
		public float Min;
	}
}
