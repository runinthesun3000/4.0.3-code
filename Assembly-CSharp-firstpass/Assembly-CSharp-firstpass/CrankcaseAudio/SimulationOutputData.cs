using System;

namespace CrankcaseAudio
{
	// Token: 0x020002A7 RID: 679
	public struct SimulationOutputData
	{
		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060013D2 RID: 5074 RVA: 0x0005EA94 File Offset: 0x0005CC94
		public static SimulationOutputData Default
		{
			get
			{
				return new SimulationOutputData
				{
					VolumeScale = 1f
				};
			}
		}

		// Token: 0x04000D55 RID: 3413
		public float Rpm;

		// Token: 0x04000D56 RID: 3414
		public float Load;

		// Token: 0x04000D57 RID: 3415
		public float VolumeScale;

		// Token: 0x04000D58 RID: 3416
		public bool DisableSmoothness;

		// Token: 0x04000D59 RID: 3417
		public float VisualRPM;
	}
}
