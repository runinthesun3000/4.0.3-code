using System;

namespace CrankcaseAudio
{
	// Token: 0x020002C3 RID: 707
	public static class Clamp
	{
		// Token: 0x06001418 RID: 5144 RVA: 0x00060890 File Offset: 0x0005EA90
		public static void Restrict(ref float value, float target, float maxUp, float maxDown)
		{
			float num = target - value;
			float num2 = num;
			if (num > maxUp)
			{
				num2 = maxUp;
			}
			if (num < maxDown)
			{
				num2 = maxDown;
			}
			value += num2;
		}
	}
}
