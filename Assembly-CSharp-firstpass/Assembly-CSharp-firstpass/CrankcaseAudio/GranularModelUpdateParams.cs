using System;

namespace CrankcaseAudio
{
	// Token: 0x020002B1 RID: 689
	public struct GranularModelUpdateParams
	{
		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060013E3 RID: 5091 RVA: 0x0005F828 File Offset: 0x0005DA28
		public static GranularModelUpdateParams Default
		{
			get
			{
				return new GranularModelUpdateParams
				{
					Load = 1f,
					Volume = 1f
				};
			}
		}

		// Token: 0x04000D87 RID: 3463
		public float Frequency;

		// Token: 0x04000D88 RID: 3464
		public float Time;

		// Token: 0x04000D89 RID: 3465
		public float Load;

		// Token: 0x04000D8A RID: 3466
		public float Volume;

		// Token: 0x04000D8B RID: 3467
		public bool DisableSmoothness;
	}
}
