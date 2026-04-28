using System;
using CrankcaseAudio.IO;
using EB;

namespace CrankcaseAudio
{
	// Token: 0x020002B6 RID: 694
	public struct GrainPlayerState
	{
		// Token: 0x060013EF RID: 5103 RVA: 0x0005FBD0 File Offset: 0x0005DDD0
		public void Init(GrainHeader _pGrain, GrainFileHeader _pData, GranularModelControlData pControlData)
		{
			Debug.Log("Init: " + _pGrain.ToString(), new object[0]);
			this.PatternGenerator = new PatternGenerator();
			this.pData = _pData;
			this.pGrain = _pGrain;
			this.NumberOfSamples = (float)this.pGrain.SizeOfGrain;
			this.mpControlData = pControlData;
			this.SampleRate = this.pData.SamplingRate;
			this.CentreIndex = (int)this.pGrain.Index;
			this.GrainIndex = (int)this.pGrain.Index;
			this.TargetNumberOfSamples = (float)this.pGrain.SizeOfGrain;
			this.CentreFrequency = this.pGrain.Frequency;
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x0005FC80 File Offset: 0x0005DE80
		public void Shift(int centre, GrainPlayerState.WalkState walkState, int width, float centreFrequency, float targetNumberOfSamples)
		{
			this.CentreIndex = centre;
			if (walkState != GrainPlayerState.WalkState.eUp)
			{
				if (walkState == GrainPlayerState.WalkState.eDown)
				{
					this.PreviousOffset = -width;
				}
			}
			else
			{
				this.PreviousOffset = width;
			}
			if (centre + this.PreviousOffset > this.pData.NumberOfGrains - 1)
			{
				this.PreviousOffset = 0;
			}
			else if (centre + this.PreviousOffset < 1)
			{
				this.PreviousOffset = 0;
			}
			this.TargetNumberOfSamples = targetNumberOfSamples;
			this.CentreFrequency = centreFrequency;
			this.GrainIndex = centre + this.PreviousOffset;
			this.pGrain = this.pData.pGrains[this.GrainIndex];
			this.NumberOfSamples = (float)this.pGrain.SizeOfGrain;
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x0005FD4C File Offset: 0x0005DF4C
		public void PlayAdjacentGrain(float centreFrequency, float targetNumberOfSamples)
		{
			int num = this.pData.NumberOfGrains - 1 - this.mpControlData.GrainWidth;
			int num2 = this.mpControlData.GrainWidth + 1;
			if (this.CentreIndex > num)
			{
				this.CentreIndex = num;
			}
			if (this.CentreIndex < num2)
			{
				this.CentreIndex = num2;
			}
			int num3 = 65535;
			switch (this.mpControlData.RandomizationType)
			{
			default:
				do
				{
					float num4 = Utils.Rand();
					num3 = (int)((float)(this.mpControlData.GrainWidth * 2 + 1) * num4) - this.mpControlData.GrainWidth;
				}
				while ((num3 == this.PreviousOffset && this.mpControlData.GrainWidth != 0) || this.CentreIndex + num3 < 0 || this.CentreIndex + num3 >= this.pData.NumberOfGrains);
				break;
			case 1:
				GrainPlayerState.nextRandom++;
				GrainPlayerState.nextRandom %= GrainPlayerState.randoms.Length;
				num3 = GrainPlayerState.randoms[GrainPlayerState.nextRandom];
				break;
			case 2:
				num3 = this.PatternGenerator.ReadNextOffset(this.mpControlData);
				break;
			case 3:
				break;
			}
			this.GrainIndex = this.CentreIndex + num3;
			this.pGrain = this.pData.pGrains[this.GrainIndex];
			this.NumberOfSamples = (float)this.pGrain.SizeOfGrain;
			this.TargetNumberOfSamples = targetNumberOfSamples;
			this.CentreFrequency = centreFrequency;
			this.PreviousOffset = num3;
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x0005FEE4 File Offset: 0x0005E0E4
		public GrainReadAction GetReadUntilCrossfade(float maxPlayable)
		{
			GrainReadAction @default = GrainReadAction.Default;
			@default.GrainCentreFrequency = this.CentreFrequency;
			@default.NumberToRead = this.TargetNumberOfSamples - (float)this.mpControlData.CrossfadeDuration - this.CurrentSample;
			if (@default.NumberToRead >= maxPlayable)
			{
				@default.wasCapped = true;
				@default.NumberToRead = maxPlayable;
			}
			float num = this.ConvertPitchedToUnpitched(this.CurrentSample);
			@default.StartSample = num + this.pGrain.OffsetIntoWav;
			@default.EndSample = @default.StartSample + this.ConvertPitchedToUnpitched(@default.NumberToRead);
			@default.State = GrainReadAction.GrainReadState.ePlaying;
			this.CurrentSample += @default.NumberToRead;
			if (this.mpControlData.LowPassEnabled)
			{
				@default.Cutoff = this.GetCentreFrequency() * (float)this.mpControlData.HarmonicToTrack;
			}
			return @default;
		}

		// Token: 0x060013F3 RID: 5107 RVA: 0x0005FFC8 File Offset: 0x0005E1C8
		public GrainReadAction GetReadUntilEndOfGrain(float maxPlayable)
		{
			GrainReadAction @default = GrainReadAction.Default;
			@default.GrainCentreFrequency = this.CentreFrequency;
			@default.NumberToRead = this.TargetNumberOfSamples - this.CurrentSample;
			if (@default.NumberToRead > maxPlayable)
			{
				@default.wasCapped = true;
				@default.NumberToRead = maxPlayable;
			}
			float num = this.ConvertPitchedToUnpitched(this.CurrentSample);
			@default.StartSample = num + this.pGrain.OffsetIntoWav;
			@default.EndSample = @default.StartSample + this.ConvertPitchedToUnpitched(@default.NumberToRead);
			@default.State = GrainReadAction.GrainReadState.ePlaying;
			this.CurrentSample += @default.NumberToRead;
			if (this.mpControlData.LowPassEnabled)
			{
				@default.Cutoff = this.GetCentreFrequency() * (float)this.mpControlData.HarmonicToTrack;
			}
			return @default;
		}

		// Token: 0x060013F4 RID: 5108 RVA: 0x000600A0 File Offset: 0x0005E2A0
		private float ConvertPitchedToUnpitched(float pitchedSampleCount)
		{
			float num = this.NumberOfSamples / this.TargetNumberOfSamples;
			return pitchedSampleCount * num;
		}

		// Token: 0x060013F5 RID: 5109 RVA: 0x000600C0 File Offset: 0x0005E2C0
		private float ConvertUnpitchedToPitched(float unPitchedSampleCount)
		{
			float num = this.NumberOfSamples / this.TargetNumberOfSamples;
			return unPitchedSampleCount / num;
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x000600E0 File Offset: 0x0005E2E0
		public float GetSizeFrequency()
		{
			return this.SampleRate / (float)this.pGrain.SizeOfGrain;
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x000600F8 File Offset: 0x0005E2F8
		public void PreCrossfadeSetup()
		{
			this.GrainIndex = (int)(this.pGrain.Index - 1);
			this.pGrain = this.pData.pGrains[this.GrainIndex];
			this.NumberOfSamples = (float)this.pGrain.SizeOfGrain;
			this.CurrentSample = this.TargetNumberOfSamples - (float)this.mpControlData.CrossfadeDuration;
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x0006015C File Offset: 0x0005E35C
		public void PostCrossfadeSetup()
		{
			this.GrainIndex = (int)(this.pGrain.Index + 1);
			this.pGrain = this.pData.pGrains[this.GrainIndex];
			this.NumberOfSamples = (float)this.pGrain.SizeOfGrain;
			this.CurrentSample = 0f;
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060013F9 RID: 5113 RVA: 0x000601B4 File Offset: 0x0005E3B4
		public static GrainPlayerState Default
		{
			get
			{
				return new GrainPlayerState
				{
					pGrain = new GrainHeader(),
					pData = new GrainFileHeader(),
					mpControlData = new GranularModelControlData(),
					GrainIndex = -1,
					CentreIndex = -1,
					PreviousOffset = -1
				};
			}
		}

		// Token: 0x060013FA RID: 5114 RVA: 0x00060208 File Offset: 0x0005E408
		public float GetCentreFrequency()
		{
			return this.CentreFrequency;
		}

		// Token: 0x060013FB RID: 5115 RVA: 0x00060210 File Offset: 0x0005E410
		public float GetNumberOfSamples()
		{
			return this.NumberOfSamples;
		}

		// Token: 0x060013FC RID: 5116 RVA: 0x00060218 File Offset: 0x0005E418
		public float GetTargetNumberOfSamples()
		{
			return this.TargetNumberOfSamples;
		}

		// Token: 0x060013FD RID: 5117 RVA: 0x00060220 File Offset: 0x0005E420
		public GrainHeader GetGrain()
		{
			return this.pGrain;
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x00060228 File Offset: 0x0005E428
		public int GetCentreIndex()
		{
			return this.CentreIndex;
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060013FF RID: 5119 RVA: 0x00060230 File Offset: 0x0005E430
		// (set) Token: 0x06001400 RID: 5120 RVA: 0x00060238 File Offset: 0x0005E438
		public PatternGenerator PatternGenerator { get; private set; }

		// Token: 0x04000D9F RID: 3487
		private static int[] randoms = new int[] { -2, 1, 0, -2, 2, 0, -1, 2 };

		// Token: 0x04000DA0 RID: 3488
		private static int nextRandom = 0;

		// Token: 0x04000DA1 RID: 3489
		private GrainHeader pGrain;

		// Token: 0x04000DA2 RID: 3490
		private GrainFileHeader pData;

		// Token: 0x04000DA3 RID: 3491
		private GranularModelControlData mpControlData;

		// Token: 0x04000DA4 RID: 3492
		private int GrainIndex;

		// Token: 0x04000DA5 RID: 3493
		private int CentreIndex;

		// Token: 0x04000DA6 RID: 3494
		private int PreviousOffset;

		// Token: 0x04000DA7 RID: 3495
		private float SampleRate;

		// Token: 0x04000DA8 RID: 3496
		private float NumberOfSamples;

		// Token: 0x04000DA9 RID: 3497
		private float CentreFrequency;

		// Token: 0x04000DAA RID: 3498
		private float TargetNumberOfSamples;

		// Token: 0x04000DAB RID: 3499
		private float CurrentSample;

		// Token: 0x020002B7 RID: 695
		public enum GrainState
		{
			// Token: 0x04000DAE RID: 3502
			Playing,
			// Token: 0x04000DAF RID: 3503
			Crossfading
		}

		// Token: 0x020002B8 RID: 696
		public enum WalkState
		{
			// Token: 0x04000DB1 RID: 3505
			eUp,
			// Token: 0x04000DB2 RID: 3506
			eDown,
			// Token: 0x04000DB3 RID: 3507
			eStay
		}
	}
}
