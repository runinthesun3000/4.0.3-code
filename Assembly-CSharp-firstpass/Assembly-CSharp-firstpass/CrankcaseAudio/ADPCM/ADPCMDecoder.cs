using System;

namespace CrankcaseAudio.ADPCM
{
	// Token: 0x020002A0 RID: 672
	internal class ADPCMDecoder
	{
		// Token: 0x060013B8 RID: 5048 RVA: 0x0005CFC0 File Offset: 0x0005B1C0
		public ADPCMDecoder()
		{
			this.Init();
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x0005D018 File Offset: 0x0005B218
		public void Init()
		{
			this.currentFrameIndex = -1;
			for (int i = 0; i < this.SampleBuffer.Length; i++)
			{
				this.SampleBuffer[i] = 0f;
			}
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x0005D054 File Offset: 0x0005B254
		public float Read(int sampleIndex, byte[] data)
		{
			int num = sampleIndex / 64;
			if (num != this.currentFrameIndex && num * 34 < data.Length)
			{
				ArraySegment<byte> arraySegment = new ArraySegment<byte>(data, num * 34, 34);
				this.DecodeFrame(arraySegment, this.SampleBuffer, 0);
			}
			int num2 = sampleIndex % 64;
			return this.SampleBuffer[num2];
		}

		// Token: 0x060013BC RID: 5052 RVA: 0x0005D0A8 File Offset: 0x0005B2A8
		public float[] ReadAll(byte[] data, int numSamples)
		{
			int num = numSamples / 64;
			int num2 = num * 64;
			float[] array = new float[numSamples + 16];
			for (int i = 0; i < num; i++)
			{
				if (i * 34 < data.Length)
				{
					ArraySegment<byte> arraySegment = new ArraySegment<byte>(data, i * 34, 34);
					this.DecodeFrame(arraySegment, array, i * 64);
				}
			}
			for (int j = num2; j < numSamples; j++)
			{
				array[j] = this.Read(j, data);
			}
			return array;
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x0005D128 File Offset: 0x0005B328
		public void ReadFrame(int frameIndex, byte[] data, float[] outBuffer, int outBufferOffset)
		{
			ArraySegment<byte> arraySegment = new ArraySegment<byte>(data, frameIndex * 34, 34);
			this.DecodeFrame(arraySegment, outBuffer, outBufferOffset);
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x0005D150 File Offset: 0x0005B350
		private void DecodeFrame(ArraySegment<byte> inputCompressedData, float[] outBuffer, int outBufferOffset)
		{
			ADPCMDecoder.Reader reader = new ADPCMDecoder.Reader
			{
				segment = inputCompressedData
			};
			ADPCMDecoder.EncodingStructure encodingStructure = default(ADPCMDecoder.EncodingStructure);
			byte b = reader.Next();
			byte b2 = reader.Next();
			ushort num = (ushort)(((int)b << 8) | (int)b2);
			ushort num2 = num & 65408;
			if ((num2 & 32768) != 0)
			{
				encodingStructure.predictedSample = -65536 | (int)num2;
			}
			else
			{
				encodingStructure.predictedSample = (int)num2;
			}
			encodingStructure.stepIndex = (int)(num & 127);
			for (int i = 0; i < 64; i += 2)
			{
				byte b3 = reader.Next();
				byte b4 = b3 & 15;
				byte b5 = (byte)(b3 >> 4);
				short num3 = this.DecodeSample(ref encodingStructure, b4);
				short num4 = this.DecodeSample(ref encodingStructure, b5);
				outBuffer[outBufferOffset++] = (float)num3 / 32767f;
				outBuffer[outBufferOffset++] = (float)num4 / 32767f;
			}
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x0005D240 File Offset: 0x0005B440
		private short DecodeSample(ref ADPCMDecoder.EncodingStructure encoder, byte nibble)
		{
			int num = (int)(nibble & 7);
			int num2 = ADPCMDecoder.stepsizeTable[encoder.stepIndex];
			if ((nibble & 4) != 0)
			{
				num += num2;
			}
			if ((nibble & 2) != 0)
			{
				num += num2 >> 1;
			}
			if ((nibble & 1) != 0)
			{
				num += num2 >> 2;
			}
			num += num2 >> 3;
			if ((nibble & 8) != 0)
			{
				num = -num;
			}
			int num3 = encoder.predictedSample;
			num3 += num;
			if (num3 > 32767)
			{
				num3 = 32767;
			}
			else if (num3 < -32768)
			{
				num3 = -32768;
			}
			encoder.predictedSample = num3;
			encoder.stepIndex += ADPCMDecoder.indexTable[(int)nibble];
			if (encoder.stepIndex < 0)
			{
				encoder.stepIndex = 0;
			}
			else if (encoder.stepIndex > 88)
			{
				encoder.stepIndex = 88;
			}
			return (short)num3;
		}

		// Token: 0x04000D19 RID: 3353
		public const int FRAME_SIZE = 34;

		// Token: 0x04000D1A RID: 3354
		public const int SAMPLE_PER_FRAME = 64;

		// Token: 0x04000D1B RID: 3355
		private static int[] indexTable = new int[]
		{
			-1, -1, -1, -1, 2, 4, 6, 8, -1, -1,
			-1, -1, 2, 4, 6, 8
		};

		// Token: 0x04000D1C RID: 3356
		private static int[] stepsizeTable = new int[]
		{
			7, 8, 9, 10, 11, 12, 13, 14, 16, 17,
			19, 21, 23, 25, 28, 31, 34, 37, 41, 45,
			50, 55, 60, 66, 73, 80, 88, 97, 107, 118,
			130, 143, 157, 173, 190, 209, 230, 253, 279, 307,
			337, 371, 408, 449, 494, 544, 598, 658, 724, 796,
			876, 963, 1060, 1166, 1282, 1411, 1552, 1707, 1878, 2066,
			2272, 2499, 2749, 3024, 3327, 3660, 4026, 4428, 4871, 5358,
			5894, 6484, 7132, 7845, 8630, 9493, 10442, 11487, 12635, 13899,
			15289, 16818, 18500, 20350, 22385, 24623, 27086, 29794, 32767
		};

		// Token: 0x04000D1D RID: 3357
		private float[] SampleBuffer = new float[64];

		// Token: 0x04000D1E RID: 3358
		private int currentFrameIndex;

		// Token: 0x020002A1 RID: 673
		private struct EncodingStructure
		{
			// Token: 0x04000D1F RID: 3359
			public int stepIndex;

			// Token: 0x04000D20 RID: 3360
			public int predictedSample;
		}

		// Token: 0x020002A2 RID: 674
		private struct Reader
		{
			// Token: 0x060013C0 RID: 5056 RVA: 0x0005D314 File Offset: 0x0005B514
			public byte Next()
			{
				byte b = this.segment.Array[this.segment.Offset + this.index];
				this.index++;
				return b;
			}

			// Token: 0x04000D21 RID: 3361
			public ArraySegment<byte> segment;

			// Token: 0x04000D22 RID: 3362
			public int index;
		}
	}
}
