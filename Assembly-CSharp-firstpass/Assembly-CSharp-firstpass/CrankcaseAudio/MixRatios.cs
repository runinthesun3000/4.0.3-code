using System;

namespace CrankcaseAudio
{
	// Token: 0x020002A4 RID: 676
	public struct MixRatios
	{
		// Token: 0x170002EE RID: 750
		// (get) Token: 0x060013C2 RID: 5058 RVA: 0x0005D380 File Offset: 0x0005B580
		public static MixRatios Default
		{
			get
			{
				return new MixRatios
				{
					IdlePitch = 1f
				};
			}
		}

		// Token: 0x04000D29 RID: 3369
		public float AccelRatio;

		// Token: 0x04000D2A RID: 3370
		public float FilteredAccelRatio;

		// Token: 0x04000D2B RID: 3371
		public float DecelRampRatio;

		// Token: 0x04000D2C RID: 3372
		public float IdleRatio;

		// Token: 0x04000D2D RID: 3373
		public float IdlePitch;
	}
}
