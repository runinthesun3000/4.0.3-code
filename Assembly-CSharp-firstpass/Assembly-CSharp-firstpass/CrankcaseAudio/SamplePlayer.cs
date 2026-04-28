using System;
using CrankcaseAudio.IO;

namespace CrankcaseAudio
{
	// Token: 0x020002BD RID: 701
	public class SamplePlayer
	{
		// Token: 0x06001407 RID: 5127 RVA: 0x00060520 File Offset: 0x0005E720
		public void Init(SampleFile file, SamplePlayerUpdateParameters updateParams, bool loop)
		{
			this.pSampleFile = file;
			this.UpdateParams = updateParams;
			this.CurrentVolume = updateParams.Volume;
			this.CurrentSample = 0f;
			this.State = SamplePlayer.eSamplePlayerState.Playing;
		}

		// Token: 0x06001408 RID: 5128 RVA: 0x00060550 File Offset: 0x0005E750
		public void Play()
		{
			this.State = SamplePlayer.eSamplePlayerState.Playing;
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x0006055C File Offset: 0x0005E75C
		public void Pause()
		{
			this.State = SamplePlayer.eSamplePlayerState.Paused;
			this.CurrentVolume = 0f;
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x00060570 File Offset: 0x0005E770
		public bool IsFinished()
		{
			return this.State == SamplePlayer.eSamplePlayerState.Invalid || this.State == SamplePlayer.eSamplePlayerState.Finished;
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x0006058C File Offset: 0x0005E78C
		public bool IsPlaying()
		{
			return this.State == SamplePlayer.eSamplePlayerState.Playing;
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x00060598 File Offset: 0x0005E798
		public void Update(SamplePlayerUpdateParameters updateParams)
		{
			this.UpdateParams = updateParams;
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x000605A4 File Offset: 0x0005E7A4
		public void SetCurrentVolume(float currentVolume)
		{
			this.CurrentVolume = currentVolume;
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x000605B0 File Offset: 0x0005E7B0
		public ReadAction PreProcess(int bufferSize)
		{
			float num = (float)(this.pSampleFile.DataLength - 1);
			float num2 = (float)bufferSize;
			float num3 = this.UpdateParams.Pitch * num2;
			float num4 = this.CurrentSample + num3;
			ReadAction readAction = default(ReadAction);
			readAction.StartSample = this.CurrentSample;
			readAction.StartVolume = this.CurrentVolume;
			readAction.EndVolume = this.UpdateParams.Volume;
			readAction.pSamplePlayer = this;
			this.CurrentVolume = this.UpdateParams.Volume;
			if (num4 > num)
			{
				readAction.EndSample = num;
				this.CurrentSample = 0f;
				readAction.NumberToRead = (int)((readAction.EndSample - readAction.StartSample) / this.UpdateParams.Pitch);
				bufferSize -= readAction.NumberToRead;
				return readAction;
			}
			readAction.EndSample = num4;
			readAction.NumberToRead = bufferSize;
			this.CurrentSample = num4;
			bufferSize = 0;
			return readAction;
		}

		// Token: 0x0600140F RID: 5135 RVA: 0x0006069C File Offset: 0x0005E89C
		public void PostProcess(ReadAction entry, float[] outBuffer)
		{
			float num = (float)entry.NumberToRead;
			float num2 = 1f / num;
			if (this.State == SamplePlayer.eSamplePlayerState.Playing)
			{
				float num3 = entry.StartSample;
				float num4 = entry.StartVolume;
				float num5 = entry.EndSample - entry.StartSample;
				float num6 = (entry.EndVolume - entry.StartVolume) * num2;
				float num7 = 0f;
				float[] pSamples = this.pSampleFile.pSamples;
				int num8 = entry.BufferWriteIndex;
				for (int i = 0; i < entry.NumberToRead; i++)
				{
					float num9 = num3 + num5 * num7;
					int num10 = (int)num9;
					float num11 = pSamples[num10];
					float num12 = pSamples[num10 + 1];
					float num13 = num9 - (float)num10;
					float num14 = Utils.Lerp(num11, num12, num13);
					num14 *= num4;
					outBuffer[num8] = outBuffer[num8] * this.UpdateParams.DuckScale + num14;
					num8++;
					num7 += num2;
					num4 += num6;
				}
			}
		}

		// Token: 0x04000DCA RID: 3530
		private SampleFile pSampleFile;

		// Token: 0x04000DCB RID: 3531
		private SamplePlayerUpdateParameters UpdateParams;

		// Token: 0x04000DCC RID: 3532
		private float CurrentSample;

		// Token: 0x04000DCD RID: 3533
		private float CurrentVolume;

		// Token: 0x04000DCE RID: 3534
		private SamplePlayer.eSamplePlayerState State;

		// Token: 0x020002BE RID: 702
		private enum eSamplePlayerState
		{
			// Token: 0x04000DD0 RID: 3536
			Invalid,
			// Token: 0x04000DD1 RID: 3537
			Playing,
			// Token: 0x04000DD2 RID: 3538
			Paused,
			// Token: 0x04000DD3 RID: 3539
			Finished
		}
	}
}
