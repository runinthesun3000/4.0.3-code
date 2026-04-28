using System;

namespace CrankcaseAudio.IO
{
	// Token: 0x02000292 RID: 658
	public class GranularModelControlData : ISerializable
	{
		// Token: 0x0600136F RID: 4975 RVA: 0x0005C144 File Offset: 0x0005A344
		public uint GetSize()
		{
			return 72U;
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x0005C148 File Offset: 0x0005A348
		public void Deserialize(BinaryReader reader)
		{
			this.EndianStatus = reader.ReadUInt16(2);
			this.MasterVolume = reader.ReadSingle();
			this.AccelVolume_Off = reader.ReadSingle();
			this.AccelVolume_On = reader.ReadSingle();
			this.GrainWidth = reader.ReadInt32();
			this.RPMSmoothness = reader.ReadSingle();
			this.VolumeSmoothness = reader.ReadSingle();
			this.CrossfadeDuration = reader.ReadInt32();
			this.RandomizationType = reader.ReadInt32();
			this.MaxPatternLength = reader.ReadInt32();
			this.MinPatternLength = reader.ReadInt32();
			this.PatternOscilation = reader.ReadInt32();
			this.LowPassEnabled = reader.ReadBoolean(3);
			this.HarmonicToTrack = reader.ReadInt32();
			this.QFactor = reader.ReadSingle();
			this.FilterDepth = reader.ReadSingle();
			this.CombFilterDepth = reader.ReadSingle();
			this.CombFilterOctave = reader.ReadSingle();
		}

		// Token: 0x04000CB8 RID: 3256
		public ushort EndianStatus;

		// Token: 0x04000CB9 RID: 3257
		public float MasterVolume;

		// Token: 0x04000CBA RID: 3258
		public float AccelVolume_Off;

		// Token: 0x04000CBB RID: 3259
		public float AccelVolume_On;

		// Token: 0x04000CBC RID: 3260
		public int GrainWidth;

		// Token: 0x04000CBD RID: 3261
		public float RPMSmoothness;

		// Token: 0x04000CBE RID: 3262
		public float VolumeSmoothness;

		// Token: 0x04000CBF RID: 3263
		public int CrossfadeDuration;

		// Token: 0x04000CC0 RID: 3264
		public int RandomizationType;

		// Token: 0x04000CC1 RID: 3265
		public int MaxPatternLength;

		// Token: 0x04000CC2 RID: 3266
		public int MinPatternLength;

		// Token: 0x04000CC3 RID: 3267
		public int PatternOscilation;

		// Token: 0x04000CC4 RID: 3268
		public bool LowPassEnabled;

		// Token: 0x04000CC5 RID: 3269
		public int HarmonicToTrack;

		// Token: 0x04000CC6 RID: 3270
		public float QFactor;

		// Token: 0x04000CC7 RID: 3271
		public float FilterDepth;

		// Token: 0x04000CC8 RID: 3272
		public float CombFilterDepth;

		// Token: 0x04000CC9 RID: 3273
		public float CombFilterOctave;
	}
}
