using System;
using CrankcaseAudio.IO;

namespace CrankcaseAudio
{
	// Token: 0x020002B2 RID: 690
	public class PatternGenerator
	{
		// Token: 0x060013E5 RID: 5093 RVA: 0x0005F86C File Offset: 0x0005DA6C
		public void Init(GranularModelControlData pControlData)
		{
			this.mActivePattern = 0;
			this.mOscillator = 0;
			this.mPatterns[0].Init(pControlData);
			this.mPatterns[1].Init(pControlData);
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x0005F8A4 File Offset: 0x0005DAA4
		public int ReadNextOffset(GranularModelControlData pControlData)
		{
			this.mOscillator++;
			if (this.mOscillator > pControlData.PatternOscilation)
			{
				PatternGenerator.Pattern pattern = this.mPatterns[this.mActivePattern];
				this.mOscillator = 0;
				this.mActivePattern++;
				this.mActivePattern %= 2;
				pattern.Init(pControlData);
			}
			float num = (float)this.mOscillator / (float)pControlData.PatternOscilation;
			num = (float)Math.Cos((double)(1f - num) * 3.1415926535897931) / 2f + 0.5f;
			float num2 = 1f - num;
			float num3 = Utils.Rand();
			PatternGenerator.Pattern pattern2 = this.mPatterns[(num3 >= num2) ? ((this.mActivePattern + 1) % 2) : this.mActivePattern];
			PatternGenerator.Pattern pattern3 = this.mPatterns[(num3 <= num2) ? ((this.mActivePattern + 1) % 2) : this.mActivePattern];
			int num4 = pattern2.Increment();
			pattern3.Increment();
			return num4;
		}

		// Token: 0x04000D8C RID: 3468
		private const int MaxPossibleLength = 70;

		// Token: 0x04000D8D RID: 3469
		private PatternGenerator.Pattern[] mPatterns = new PatternGenerator.Pattern[2];

		// Token: 0x04000D8E RID: 3470
		private int mActivePattern;

		// Token: 0x04000D8F RID: 3471
		private int mOscillator;

		// Token: 0x020002B3 RID: 691
		private class Pattern
		{
			// Token: 0x060013E7 RID: 5095 RVA: 0x0005F9A8 File Offset: 0x0005DBA8
			public Pattern()
			{
				this.Size = 0;
				this.Next = 0;
				for (int i = 0; i < 70; i++)
				{
					this.Offset[i] = 65535;
				}
			}

			// Token: 0x060013E8 RID: 5096 RVA: 0x0005F9F8 File Offset: 0x0005DBF8
			public void Init(GranularModelControlData pControlData)
			{
				float num = Utils.Rand();
				this.Size = (int)(num * (float)(pControlData.MaxPatternLength - pControlData.MinPatternLength) + (float)pControlData.MinPatternLength);
				int num2 = 268435455;
				for (int i = 0; i < this.Size; i++)
				{
					int num3;
					do
					{
						num = Utils.Rand();
						num3 = (int)((float)(pControlData.GrainWidth * 2 + 1) * num) - pControlData.GrainWidth;
					}
					while (num3 == num2);
					this.Offset[i] = num3;
					num2 = num3;
				}
				this.Next = 0;
			}

			// Token: 0x060013E9 RID: 5097 RVA: 0x0005FA80 File Offset: 0x0005DC80
			public int Increment()
			{
				int num = this.Offset[this.Next];
				this.Next++;
				this.Next %= this.Size;
				return num;
			}

			// Token: 0x04000D90 RID: 3472
			private int[] Offset = new int[70];

			// Token: 0x04000D91 RID: 3473
			private int Size;

			// Token: 0x04000D92 RID: 3474
			private int Next;
		}
	}
}
