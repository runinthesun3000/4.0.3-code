using System;

namespace CrankcaseAudio
{
	// Token: 0x020002AF RID: 687
	public class States
	{
		// Token: 0x060013DE RID: 5086 RVA: 0x0005F648 File Offset: 0x0005D848
		public States(EngineSimulator sim)
		{
			this.mDrivingState = new DrivingState(sim);
			this.mShiftingState = new ShiftingState(sim);
			this.mGearClutchState = new FirstGearClutch(sim);
		}

		// Token: 0x04000D7A RID: 3450
		public DrivingState mDrivingState;

		// Token: 0x04000D7B RID: 3451
		public ShiftingState mShiftingState;

		// Token: 0x04000D7C RID: 3452
		public FirstGearClutch mGearClutchState;
	}
}
