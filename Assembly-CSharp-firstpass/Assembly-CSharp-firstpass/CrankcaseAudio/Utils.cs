using System;

namespace CrankcaseAudio
{
	// Token: 0x020002BF RID: 703
	public static class Utils
	{
		// Token: 0x06001411 RID: 5137 RVA: 0x000607A4 File Offset: 0x0005E9A4
		public static float Rand()
		{
			return (float)Utils._random.NextDouble();
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x000607B4 File Offset: 0x0005E9B4
		public static float Smooth(float lTarget, float lCurrent, float lSmoothness)
		{
			return (lTarget - lCurrent) / lSmoothness + lCurrent;
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x000607CC File Offset: 0x0005E9CC
		public static float Lerp(float TZero, float TOne, float T)
		{
			return (TOne - TZero) * T + TZero;
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x000607E4 File Offset: 0x0005E9E4
		public static int Clamp(int value, int Max, int Min)
		{
			if (value > Max)
			{
				return Max;
			}
			if (value < Min)
			{
				return Min;
			}
			return value;
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x000607FC File Offset: 0x0005E9FC
		public static float Clamp(float value, float Max, float Min)
		{
			if (value > Max)
			{
				return Max;
			}
			if (value < Min)
			{
				return Min;
			}
			return value;
		}

		// Token: 0x04000DD4 RID: 3540
		private static Random _random = new Random();
	}
}
