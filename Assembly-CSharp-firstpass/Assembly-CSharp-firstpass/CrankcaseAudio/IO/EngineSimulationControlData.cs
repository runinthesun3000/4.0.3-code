using System;

namespace CrankcaseAudio.IO
{
	// Token: 0x0200028E RID: 654
	public class EngineSimulationControlData : ISerializable
	{
		// Token: 0x06001363 RID: 4963 RVA: 0x0005BD14 File Offset: 0x00059F14
		public uint GetSize()
		{
			return 68U;
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x0005BD18 File Offset: 0x00059F18
		public void Deserialize(BinaryReader reader)
		{
			this.EndianStatus = reader.ReadUInt16(2);
			this.UpShiftDuration = reader.ReadSingle();
			this.UpShiftAttackDuration = reader.ReadSingle();
			this.UpShiftAttackVolumeSpike = reader.ReadSingle();
			this.UpShiftAttackRPM = reader.ReadSingle();
			this.UpShiftAttackThrottleTime = reader.ReadSingle();
			this.UpShiftWobbleEnabled = reader.ReadBoolean(3);
			this.UpShiftWobblePitchFreq = reader.ReadSingle();
			this.UpShiftWobblePitchAmp = reader.ReadSingle();
			this.UpShiftWobbleVolFreq = reader.ReadSingle();
			this.UpShiftWobbleVolAmp = reader.ReadSingle();
			this.UpShiftWobbleDuration = reader.ReadSingle();
			this.DownShiftDuration = reader.ReadSingle();
			this.PopDuration = reader.ReadSingle();
			this.ClutchRPMSpike = reader.ReadSingle();
			this.ClutchRPMSpikeDuration = reader.ReadSingle();
			this.ClutchRPMMergeTime = reader.ReadSingle();
		}

		// Token: 0x04000C8D RID: 3213
		public ushort EndianStatus;

		// Token: 0x04000C8E RID: 3214
		public float UpShiftDuration;

		// Token: 0x04000C8F RID: 3215
		public float UpShiftAttackDuration;

		// Token: 0x04000C90 RID: 3216
		public float UpShiftAttackVolumeSpike;

		// Token: 0x04000C91 RID: 3217
		public float UpShiftAttackRPM;

		// Token: 0x04000C92 RID: 3218
		public float UpShiftAttackThrottleTime;

		// Token: 0x04000C93 RID: 3219
		public bool UpShiftWobbleEnabled;

		// Token: 0x04000C94 RID: 3220
		public float UpShiftWobblePitchFreq;

		// Token: 0x04000C95 RID: 3221
		public float UpShiftWobblePitchAmp;

		// Token: 0x04000C96 RID: 3222
		public float UpShiftWobbleVolFreq;

		// Token: 0x04000C97 RID: 3223
		public float UpShiftWobbleVolAmp;

		// Token: 0x04000C98 RID: 3224
		public float UpShiftWobbleDuration;

		// Token: 0x04000C99 RID: 3225
		public float DownShiftDuration;

		// Token: 0x04000C9A RID: 3226
		public float PopDuration;

		// Token: 0x04000C9B RID: 3227
		public float ClutchRPMSpike;

		// Token: 0x04000C9C RID: 3228
		public float ClutchRPMSpikeDuration;

		// Token: 0x04000C9D RID: 3229
		public float ClutchRPMMergeTime;
	}
}
