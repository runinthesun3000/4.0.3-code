using System;

namespace CrankcaseAudio
{
	// Token: 0x020002A6 RID: 678
	public class EngineSimulationControlData
	{
		// Token: 0x04000D45 RID: 3397
		public float UpShiftDuration = 0.2f;

		// Token: 0x04000D46 RID: 3398
		public float UpShiftAttackDuration = 0.05f;

		// Token: 0x04000D47 RID: 3399
		public float UpShiftAttackVolumeSpike = 1.5f;

		// Token: 0x04000D48 RID: 3400
		public float UpShiftAttackRPM = 0.25f;

		// Token: 0x04000D49 RID: 3401
		public float UpShiftAttackThrottleTime = 0.02f;

		// Token: 0x04000D4A RID: 3402
		public bool UpShiftWobbleEnabled = true;

		// Token: 0x04000D4B RID: 3403
		public float UpShiftWobblePitchFreq = 8f;

		// Token: 0x04000D4C RID: 3404
		public float UpShiftWobblePitchAmp;

		// Token: 0x04000D4D RID: 3405
		public float UpShiftWobbleVolFreq = 12f;

		// Token: 0x04000D4E RID: 3406
		public float UpShiftWobbleVolAmp;

		// Token: 0x04000D4F RID: 3407
		public float UpShiftWobbleDuration = 0.3f;

		// Token: 0x04000D50 RID: 3408
		public float DownShiftDuration = 0.3f;

		// Token: 0x04000D51 RID: 3409
		public float PopDuration = 0.7f;

		// Token: 0x04000D52 RID: 3410
		public float ClutchRPMSpike = 0.6f;

		// Token: 0x04000D53 RID: 3411
		public float ClutchRPMSpikeDuration = 0.5f;

		// Token: 0x04000D54 RID: 3412
		public float ClutchRPMMergeTime = 0.6f;
	}
}
