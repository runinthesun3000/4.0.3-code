using System;

namespace CrankcaseAudio.IO
{
	// Token: 0x0200028A RID: 650
	public class AccelDecelModelControlData : GranularModelControlData
	{
		// Token: 0x06001357 RID: 4951 RVA: 0x0005B9E4 File Offset: 0x00059BE4
		public new uint GetSize()
		{
			return 36U;
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x0005B9E8 File Offset: 0x00059BE8
		public new void Deserialize(BinaryReader reader)
		{
			base.Deserialize(reader);
			this.DecelVolume_Off = reader.ReadSingle();
			this.DecelVolume_On = reader.ReadSingle();
			this.PopsEnabled = reader.ReadBoolean(3);
			this.PopsVolumeMax = reader.ReadSingle();
			this.PopsVolumeMin = reader.ReadSingle();
			this.PopsFreqMin = reader.ReadSingle();
			this.PopsFreqMax = reader.ReadSingle();
			this.PopsEngineDuck = reader.ReadSingle();
			this.PopRange = reader.ReadInt32();
			this.PopDuration = reader.ReadSingle();
			this.IdleVolume = reader.ReadSingle();
			this.IdleTechnique = reader.ReadInt32();
			this.IdleRampIn = reader.ReadSingle();
		}

		// Token: 0x04000C68 RID: 3176
		public const int IDLE_TECHNIQUE_COVERUP = 0;

		// Token: 0x04000C69 RID: 3177
		public const int IDLE_TECHNIQUE_RAMPIN = 1;

		// Token: 0x04000C6A RID: 3178
		public float DecelVolume_Off;

		// Token: 0x04000C6B RID: 3179
		public float DecelVolume_On;

		// Token: 0x04000C6C RID: 3180
		public bool PopsEnabled;

		// Token: 0x04000C6D RID: 3181
		public float PopsVolumeMax;

		// Token: 0x04000C6E RID: 3182
		public float PopsVolumeMin;

		// Token: 0x04000C6F RID: 3183
		public float PopsFreqMin;

		// Token: 0x04000C70 RID: 3184
		public float PopsFreqMax;

		// Token: 0x04000C71 RID: 3185
		public float PopsEngineDuck;

		// Token: 0x04000C72 RID: 3186
		public int PopRange;

		// Token: 0x04000C73 RID: 3187
		public float PopDuration;

		// Token: 0x04000C74 RID: 3188
		public float IdleVolume;

		// Token: 0x04000C75 RID: 3189
		public int IdleTechnique;

		// Token: 0x04000C76 RID: 3190
		public float IdleRampIn;
	}
}
