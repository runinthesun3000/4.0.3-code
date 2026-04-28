using System;

namespace CrankcaseAudio
{
	// Token: 0x020002C1 RID: 705
	public static class Curve
	{
		// Token: 0x06001417 RID: 5143 RVA: 0x0006081C File Offset: 0x0005EA1C
		public static float Convert(float input, Curve.eCurveType curve)
		{
			switch (curve)
			{
			default:
				return input;
			case Curve.eCurveType.CURVE_TYPE_S_CURVE:
				return (float)(2.0 - (Math.Cos((double)input * 3.1415926535897931) + 1.0)) / 2f;
			case Curve.eCurveType.CURVE_TYPE_SINE:
				return (float)Math.Sin((double)input * 3.1415926535897931 / 2.0);
			}
		}

		// Token: 0x020002C2 RID: 706
		public enum eCurveType
		{
			// Token: 0x04000DD6 RID: 3542
			CURVE_TYPE_LINEAR,
			// Token: 0x04000DD7 RID: 3543
			CURVE_TYPE_S_CURVE,
			// Token: 0x04000DD8 RID: 3544
			CURVE_TYPE_SINE
		}
	}
}
