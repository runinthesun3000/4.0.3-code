using System;

namespace CrankcaseAudio.IO
{
	// Token: 0x02000291 RID: 657
	public class GrainHeader : ISerializable
	{
		// Token: 0x0600136B RID: 4971 RVA: 0x0005C0A0 File Offset: 0x0005A2A0
		public uint GetSize()
		{
			return 12U;
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x0005C0A4 File Offset: 0x0005A2A4
		public void Deserialize(BinaryReader reader)
		{
			this.Index = reader.ReadUInt16(0);
			this.SizeOfGrain = reader.ReadUInt16(0);
			this.Frequency = reader.ReadSingle();
			this.OffsetIntoWav = reader.ReadSingle();
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x0005C0E4 File Offset: 0x0005A2E4
		public override string ToString()
		{
			return string.Format("[GrainHeader Index:{0}, SizeOfGrain:{1}, Frequency:{2}, OffsetIntoWav:{3}]", new object[] { this.Index, this.SizeOfGrain, this.Frequency, this.OffsetIntoWav });
		}

		// Token: 0x04000CB4 RID: 3252
		public ushort Index;

		// Token: 0x04000CB5 RID: 3253
		public ushort SizeOfGrain;

		// Token: 0x04000CB6 RID: 3254
		public float Frequency;

		// Token: 0x04000CB7 RID: 3255
		public float OffsetIntoWav;
	}
}
