using System;

namespace CrankcaseAudio.IO
{
	// Token: 0x0200028F RID: 655
	public class GrainFileHeader : Container, ISerializable
	{
		// Token: 0x06001366 RID: 4966 RVA: 0x0005BE40 File Offset: 0x0005A040
		public uint GetSize()
		{
			return 144U;
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x0005BE48 File Offset: 0x0005A048
		public void Deserialize(BinaryReader reader)
		{
			this.ID = reader.ReadID(1);
			this.EndianStatus = reader.ReadUInt16(0);
			this.Version = reader.ReadUInt32();
			this.MetaDataSize = reader.ReadUInt32();
			this.NumberOfGrains = reader.ReadInt32();
			this.RampType = (GrainFileHeader.eRampType)reader.ReadUInt32();
			this.MinFrequency = reader.ReadSingle();
			this.MaxFrequency = reader.ReadSingle();
			this.Duration = reader.ReadSingle();
			this.SamplingRate = reader.ReadSingle();
			this.ControlData.Deserialize(reader);
			this.pGrainsOffset = reader.ReadUInt32();
			this.pSampleFileOffset = reader.ReadUInt32();
			this.pGrains = new GrainHeader[this.NumberOfGrains];
			uint num = this.pGrainsOffset;
			for (int i = 0; i < this.NumberOfGrains; i++)
			{
				this.pGrains[i] = new GrainHeader();
				base.DeserializeChild(reader, num, this.pGrains[i]);
				num += this.pGrains[i].GetSize();
			}
			base.DeserializeChild(reader, this.pSampleFileOffset, this.pSampleFile);
			this.pad1 = reader.ReadBoolean(3);
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x0005BF70 File Offset: 0x0005A170
		public GrainHeader BinarySearchForGrainAccel(float freq, int grainWidth)
		{
			int i = grainWidth + 1;
			int num = this.NumberOfGrains - 1 - grainWidth;
			while (i <= num)
			{
				int num2 = (i + num) / 2;
				float frequency = this.pGrains[num2].Frequency;
				if (freq >= frequency)
				{
					if (num2 == num)
					{
						return this.pGrains[num];
					}
					float frequency2 = this.pGrains[num2 + 1].Frequency;
					if (frequency2 > freq)
					{
						return this.pGrains[num2];
					}
					i = num2 + 1;
				}
				else if (freq < frequency)
				{
					num = num2 - 1;
				}
			}
			return this.pGrains[i];
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x0005C004 File Offset: 0x0005A204
		public GrainHeader BinarySearchForGrainDecel(float freq, int grainWidth)
		{
			int i = grainWidth + 1;
			int num = this.NumberOfGrains - 1 - grainWidth;
			while (i <= num)
			{
				int num2 = (i + num) / 2;
				float frequency = this.pGrains[num2].Frequency;
				if (freq >= frequency)
				{
					if (num2 == num)
					{
						return this.pGrains[i];
					}
					float frequency2 = this.pGrains[num2 - 1].Frequency;
					if (frequency2 > freq)
					{
						return this.pGrains[num2];
					}
					num = num2 - 1;
				}
				else if (freq < frequency)
				{
					i = num2 + 1;
				}
			}
			return this.pGrains[num];
		}

		// Token: 0x04000C9E RID: 3230
		public const int MAX_CROSSFADE_SIZE = 40;

		// Token: 0x04000C9F RID: 3231
		private const uint VERSION = 65536U;

		// Token: 0x04000CA0 RID: 3232
		public char[] ID = new char[] { '0', '1', '2', '3', '4' };

		// Token: 0x04000CA1 RID: 3233
		public ushort EndianStatus;

		// Token: 0x04000CA2 RID: 3234
		public uint Version;

		// Token: 0x04000CA3 RID: 3235
		public uint MetaDataSize;

		// Token: 0x04000CA4 RID: 3236
		public int NumberOfGrains;

		// Token: 0x04000CA5 RID: 3237
		public GrainFileHeader.eRampType RampType;

		// Token: 0x04000CA6 RID: 3238
		public float MinFrequency;

		// Token: 0x04000CA7 RID: 3239
		public float MaxFrequency;

		// Token: 0x04000CA8 RID: 3240
		public float Duration;

		// Token: 0x04000CA9 RID: 3241
		public float SamplingRate;

		// Token: 0x04000CAA RID: 3242
		public GranularModelControlData ControlData = new GranularModelControlData();

		// Token: 0x04000CAB RID: 3243
		public uint pGrainsOffset;

		// Token: 0x04000CAC RID: 3244
		public uint pSampleFileOffset;

		// Token: 0x04000CAD RID: 3245
		public GrainHeader[] pGrains = new GrainHeader[0];

		// Token: 0x04000CAE RID: 3246
		public SampleFile pSampleFile = new SampleFile();

		// Token: 0x04000CAF RID: 3247
		public bool pad1;

		// Token: 0x02000290 RID: 656
		public enum eRampType
		{
			// Token: 0x04000CB1 RID: 3249
			eRampTypeAcceleration,
			// Token: 0x04000CB2 RID: 3250
			eRampTypeDeceleration,
			// Token: 0x04000CB3 RID: 3251
			eRampTypeTimeOffset
		}
	}
}
