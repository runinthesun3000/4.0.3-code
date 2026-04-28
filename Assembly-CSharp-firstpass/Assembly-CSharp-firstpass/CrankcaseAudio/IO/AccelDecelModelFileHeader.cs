using System;

namespace CrankcaseAudio.IO
{
	// Token: 0x0200028B RID: 651
	public class AccelDecelModelFileHeader : Container, ISerializable
	{
		// Token: 0x06001359 RID: 4953 RVA: 0x0005BA9C File Offset: 0x00059C9C
		public AccelDecelModelFileHeader()
		{
			this.AccelRampOffset = 0U;
			this.DecelRampOffset = 0U;
			this.IdleSampleFileOffset = 0U;
			this.PopsSampleBankOffset = 0U;
			this.MetaDataSize = 0U;
			this.EndianStatus = 1;
			this.Version = 0U;
		}

		// Token: 0x0600135A RID: 4954 RVA: 0x0005BB18 File Offset: 0x00059D18
		public uint GetSize()
		{
			return 304U;
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x0005BB20 File Offset: 0x00059D20
		public void Deserialize(BinaryReader reader)
		{
			long position = reader.BaseStream.Position;
			this.ID = reader.ReadID(3);
			this.Version = reader.ReadUInt32();
			this.MetaDataSize = reader.ReadUInt32();
			this.mVehiclePhysicsControlData.Deserialize(reader);
			this.mEngineSimulationControlData.Deserialize(reader);
			this.mModelControlData.Deserialize(reader);
			this.EndianStatus = reader.ReadUInt16(2);
			this.AccelRampOffset = reader.ReadUInt32();
			this.DecelRampOffset = reader.ReadUInt32();
			this.IdleSampleFileOffset = reader.ReadUInt32();
			this.PopsSampleBankOffset = reader.ReadUInt32();
			if (this.AccelRampOffset > 0U)
			{
				this.AccelRamp = new GrainFileHeader();
				base.DeserializeChild(reader, this.AccelRampOffset, this.AccelRamp);
			}
			if (this.DecelRampOffset > 0U)
			{
				this.DecelRamp = new GrainFileHeader();
				base.DeserializeChild(reader, this.DecelRampOffset, this.DecelRamp);
			}
			if (this.IdleSampleFileOffset > 0U)
			{
				this.IdleSampleFile = new SampleFile();
				base.DeserializeChild(reader, this.IdleSampleFileOffset, this.IdleSampleFile);
			}
			if (this.PopsSampleBankOffset > 0U)
			{
				this.PopsSampleBank = new SampleBank();
				base.DeserializeChild(reader, this.PopsSampleBankOffset, this.PopsSampleBank);
			}
			this.pad1 = reader.ReadBoolean(3);
		}

		// Token: 0x04000C77 RID: 3191
		private const uint VERSION = 65536U;

		// Token: 0x04000C78 RID: 3192
		public char[] ID = new char[] { '0', '1', '2', '3', '4' };

		// Token: 0x04000C79 RID: 3193
		public uint Version;

		// Token: 0x04000C7A RID: 3194
		public uint MetaDataSize;

		// Token: 0x04000C7B RID: 3195
		public VehiclePhysicsControlData mVehiclePhysicsControlData = new VehiclePhysicsControlData();

		// Token: 0x04000C7C RID: 3196
		public EngineSimulationControlData mEngineSimulationControlData = new EngineSimulationControlData();

		// Token: 0x04000C7D RID: 3197
		public AccelDecelModelControlData mModelControlData = new AccelDecelModelControlData();

		// Token: 0x04000C7E RID: 3198
		public ushort EndianStatus;

		// Token: 0x04000C7F RID: 3199
		public uint AccelRampOffset;

		// Token: 0x04000C80 RID: 3200
		public uint DecelRampOffset;

		// Token: 0x04000C81 RID: 3201
		public uint IdleSampleFileOffset;

		// Token: 0x04000C82 RID: 3202
		public uint PopsSampleBankOffset;

		// Token: 0x04000C83 RID: 3203
		public bool pad1;

		// Token: 0x04000C84 RID: 3204
		public GrainFileHeader AccelRamp;

		// Token: 0x04000C85 RID: 3205
		public GrainFileHeader DecelRamp;

		// Token: 0x04000C86 RID: 3206
		public SampleFile IdleSampleFile;

		// Token: 0x04000C87 RID: 3207
		public SampleBank PopsSampleBank;

		// Token: 0x0200028C RID: 652
		private enum AccelDecelFileContents
		{
			// Token: 0x04000C89 RID: 3209
			AccelDecelFileContents_Decel = 1,
			// Token: 0x04000C8A RID: 3210
			AccelDecelFileContents_Idle,
			// Token: 0x04000C8B RID: 3211
			AccelDecelFileContents_Pops = 4
		}
	}
}
