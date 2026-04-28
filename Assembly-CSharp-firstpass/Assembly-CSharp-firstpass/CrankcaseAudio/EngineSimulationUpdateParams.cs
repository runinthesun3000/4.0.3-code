using System;

namespace CrankcaseAudio
{
	// Token: 0x020002A8 RID: 680
	public struct EngineSimulationUpdateParams
	{
		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060013D3 RID: 5075 RVA: 0x0005EAB8 File Offset: 0x0005CCB8
		public static EngineSimulationUpdateParams Default
		{
			get
			{
				return new EngineSimulationUpdateParams
				{
					Volume = 1f,
					Gear = 1
				};
			}
		}

		// Token: 0x04000D5A RID: 3418
		public float Volume;

		// Token: 0x04000D5B RID: 3419
		public float Rpm;

		// Token: 0x04000D5C RID: 3420
		public float Throttle;

		// Token: 0x04000D5D RID: 3421
		public int Gear;

		// Token: 0x04000D5E RID: 3422
		public float Velocity;
	}
}
