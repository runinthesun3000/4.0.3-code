using System;

namespace CrankcaseAudio
{
	// Token: 0x020002C7 RID: 711
	public class SlopeData
	{
		// Token: 0x06001426 RID: 5158 RVA: 0x00060BC4 File Offset: 0x0005EDC4
		public SlopeData(float MinX, float MinY, float MaxX, float MaxY)
		{
			this.Min[0] = MinX;
			this.Min[1] = MinY;
			this.Max[0] = MaxX;
			this.Max[1] = MaxY;
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x00060C14 File Offset: 0x0005EE14
		public SlopeData()
		{
			this.Min[0] = 0f;
			this.Min[1] = 0f;
			this.Max[0] = 0f;
			this.Max[1] = 0f;
		}

		// Token: 0x04000DE6 RID: 3558
		public float[] Min = new float[2];

		// Token: 0x04000DE7 RID: 3559
		public float[] Max = new float[2];
	}
}
