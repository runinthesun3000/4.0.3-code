using System;
using CrankcaseAudio.ADPCM;

namespace CrankcaseAudio.IO
{
	// Token: 0x02000298 RID: 664
	public class SampleFile : Container, ISerializable
	{
		// Token: 0x0600137A RID: 4986 RVA: 0x0005C2EC File Offset: 0x0005A4EC
		public uint GetSize()
		{
			return 32U;
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x0005C2F0 File Offset: 0x0005A4F0
		public void Deserialize(BinaryReader reader)
		{
			this.ID = reader.ReadID(1);
			this.EndianStatus = reader.ReadUInt16(0);
			this.SampleRate = reader.ReadInt32();
			this.DataLength = reader.ReadInt32();
			this.CompressedDataLength = reader.ReadInt32();
			this.pCompressedDataOffset = reader.ReadUInt32();
			byte[] data = base.GetData(reader, this.pCompressedDataOffset, this.CompressedDataLength);
			if (data.Length > 0)
			{
				ADPCMDecoder adpcmdecoder = new ADPCMDecoder();
				this.pSamples = adpcmdecoder.ReadAll(data, this.DataLength);
			}
		}

		// Token: 0x04000CD9 RID: 3289
		public char[] ID = new char[] { '0', '1', '2', '3', '4' };

		// Token: 0x04000CDA RID: 3290
		private ushort EndianStatus;

		// Token: 0x04000CDB RID: 3291
		public int SampleRate;

		// Token: 0x04000CDC RID: 3292
		public int DataLength;

		// Token: 0x04000CDD RID: 3293
		public float[] pSamples;

		// Token: 0x04000CDE RID: 3294
		private int CompressedDataLength;

		// Token: 0x04000CDF RID: 3295
		private uint pCompressedDataOffset;
	}
}
