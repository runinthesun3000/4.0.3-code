using System;

namespace CrankcaseAudio
{
	// Token: 0x020002C8 RID: 712
	public class Slope
	{
		// Token: 0x06001428 RID: 5160 RVA: 0x00060C74 File Offset: 0x0005EE74
		public Slope()
		{
			this.mData = new SlopeData();
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x00060C88 File Offset: 0x0005EE88
		public Slope(SlopeData _data)
		{
			this.Init(_data);
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x00060C98 File Offset: 0x0005EE98
		public Slope(MinMax minMax)
		{
			this.Init(minMax);
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x00060CA8 File Offset: 0x0005EEA8
		private void Init(SlopeData _data)
		{
			this.mData = _data;
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x00060CB4 File Offset: 0x0005EEB4
		private void Init(float MinX, float MinY, float MaxX, float MaxY)
		{
			this.mData = new SlopeData();
			this.mData.Min[0] = MinX;
			this.mData.Min[1] = MinY;
			this.mData.Max[0] = MaxX;
			this.mData.Max[1] = MaxY;
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x00060D08 File Offset: 0x0005EF08
		private void Init(MinMax minMax)
		{
			this.Init(0f, minMax.Min, 1f, minMax.Max);
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x00060D28 File Offset: 0x0005EF28
		private float GetValue(float xCoord)
		{
			if (xCoord > this.mData.Max[0])
			{
				return this.mData.Max[1];
			}
			if (xCoord < this.mData.Min[0])
			{
				return this.mData.Min[1];
			}
			float num = (xCoord - this.mData.Min[0]) / (this.mData.Max[0] - this.mData.Min[0]);
			return (this.mData.Max[1] - this.mData.Min[1]) * num + this.mData.Min[1];
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x00060DD0 File Offset: 0x0005EFD0
		private float GetValue(float xCoord, Curve.eCurveType curveType)
		{
			if (xCoord > this.mData.Max[0])
			{
				return this.mData.Max[1];
			}
			if (xCoord < this.mData.Min[0])
			{
				return this.mData.Min[1];
			}
			float num = (xCoord - this.mData.Min[0]) / (this.mData.Max[0] - this.mData.Min[0]);
			return Curve.Convert(num, curveType);
		}

		// Token: 0x04000DE8 RID: 3560
		private SlopeData mData;
	}
}
