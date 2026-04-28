using System;

namespace CrankcaseAudio
{
	// Token: 0x020002B4 RID: 692
	public struct GrainReadAction
	{
		// Token: 0x060013EA RID: 5098 RVA: 0x0005FAC0 File Offset: 0x0005DCC0
		public float UnpitchedSize()
		{
			return this.EndSample - this.StartSample;
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x0005FAD0 File Offset: 0x0005DCD0
		public float PitchedSize()
		{
			return this.NumberToRead;
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x0005FAD8 File Offset: 0x0005DCD8
		public override string ToString()
		{
			return string.Format("[GrainReadAction: StartSample:{0}, EndSample:{1} NumberToRead:{2} GrainCentreFrequency:{3} StartingCrossfadeProgress:{4} wasCapped:{5} State:{6} Cutoff:{7} ]", new object[] { this.StartSample, this.EndSample, this.NumberToRead, this.GrainCentreFrequency, this.StartingCrossfadeProgress, this.wasCapped, this.State, this.Cutoff });
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060013ED RID: 5101 RVA: 0x0005FB68 File Offset: 0x0005DD68
		public static GrainReadAction Default
		{
			get
			{
				return new GrainReadAction
				{
					StartSample = -1f,
					EndSample = -1f,
					NumberToRead = -1f,
					Cutoff = 22000f
				};
			}
		}

		// Token: 0x04000D93 RID: 3475
		public float StartSample;

		// Token: 0x04000D94 RID: 3476
		public float EndSample;

		// Token: 0x04000D95 RID: 3477
		public float NumberToRead;

		// Token: 0x04000D96 RID: 3478
		public float GrainCentreFrequency;

		// Token: 0x04000D97 RID: 3479
		public float StartingCrossfadeProgress;

		// Token: 0x04000D98 RID: 3480
		public bool wasCapped;

		// Token: 0x04000D99 RID: 3481
		public GrainReadAction.GrainReadState State;

		// Token: 0x04000D9A RID: 3482
		public float Cutoff;

		// Token: 0x020002B5 RID: 693
		public enum GrainReadState
		{
			// Token: 0x04000D9C RID: 3484
			ePlaying,
			// Token: 0x04000D9D RID: 3485
			eFadingIn,
			// Token: 0x04000D9E RID: 3486
			eFadingOut
		}
	}
}
