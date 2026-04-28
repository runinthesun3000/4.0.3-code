using System;

namespace CrankcaseAudio
{
	// Token: 0x020002BC RID: 700
	public struct ReadAction
	{
		// Token: 0x04000DC3 RID: 3523
		public float StartSample;

		// Token: 0x04000DC4 RID: 3524
		public float EndSample;

		// Token: 0x04000DC5 RID: 3525
		public float StartVolume;

		// Token: 0x04000DC6 RID: 3526
		public float EndVolume;

		// Token: 0x04000DC7 RID: 3527
		public int NumberToRead;

		// Token: 0x04000DC8 RID: 3528
		public int BufferWriteIndex;

		// Token: 0x04000DC9 RID: 3529
		public SamplePlayer pSamplePlayer;
	}
}
