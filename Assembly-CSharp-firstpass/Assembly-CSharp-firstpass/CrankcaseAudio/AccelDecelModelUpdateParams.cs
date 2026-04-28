using System;

namespace CrankcaseAudio
{
	// Token: 0x020002A3 RID: 675
	public struct AccelDecelModelUpdateParams
	{
		// Token: 0x170002ED RID: 749
		// (get) Token: 0x060013C1 RID: 5057 RVA: 0x0005D350 File Offset: 0x0005B550
		public static AccelDecelModelUpdateParams Default
		{
			get
			{
				return new AccelDecelModelUpdateParams
				{
					Load = 1f,
					Volume = 1f
				};
			}
		}

		// Token: 0x04000D23 RID: 3363
		public float Frequency;

		// Token: 0x04000D24 RID: 3364
		public float Time;

		// Token: 0x04000D25 RID: 3365
		public float Load;

		// Token: 0x04000D26 RID: 3366
		public float Volume;

		// Token: 0x04000D27 RID: 3367
		public bool DisableSmoothness;

		// Token: 0x04000D28 RID: 3368
		public bool PopsShouldPlay;
	}
}
