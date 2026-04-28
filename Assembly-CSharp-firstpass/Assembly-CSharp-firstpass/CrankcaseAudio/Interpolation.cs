using System;

namespace CrankcaseAudio
{
	// Token: 0x020002C4 RID: 708
	public class Interpolation
	{
		// Token: 0x06001419 RID: 5145 RVA: 0x000608BC File Offset: 0x0005EABC
		public Interpolation()
		{
			this.Init(0f, 0f, 1f, Curve.eCurveType.CURVE_TYPE_LINEAR);
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x000608DC File Offset: 0x0005EADC
		public void Init(float start, float end, float duration, Curve.eCurveType curveType = Curve.eCurveType.CURVE_TYPE_LINEAR)
		{
			this.mStart = start;
			this.mEnd = end;
			this.mDuration = duration;
			this.mCurveType = curveType;
			this.mElapsedTime = 0f;
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x00060914 File Offset: 0x0005EB14
		public float Update(float deltaTime)
		{
			this.mElapsedTime += deltaTime;
			return this.GetValue();
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x0006092C File Offset: 0x0005EB2C
		public float Update(float deltaTime, float newTarget)
		{
			this.mElapsedTime += deltaTime;
			this.mEnd = newTarget;
			return this.GetValue();
		}

		// Token: 0x0600141D RID: 5149 RVA: 0x0006094C File Offset: 0x0005EB4C
		public float GetValue()
		{
			float num = this.Percentage();
			float num2 = 0f;
			switch (this.mCurveType)
			{
			case Curve.eCurveType.CURVE_TYPE_LINEAR:
				num2 = (this.mEnd - this.mStart) * num + this.mStart;
				break;
			case Curve.eCurveType.CURVE_TYPE_S_CURVE:
				num = (2f - ((float)Math.Cos((double)num * 3.1415926535897931) + 1f)) / 2f;
				num2 = (this.mEnd - this.mStart) * num + this.mStart;
				break;
			case Curve.eCurveType.CURVE_TYPE_SINE:
				throw new Exception("Not implemented");
			}
			return num2;
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x000609F0 File Offset: 0x0005EBF0
		public float Percentage()
		{
			float num = this.mElapsedTime / this.mDuration;
			if (num > 1f)
			{
				num = 1f;
			}
			return num;
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x00060A20 File Offset: 0x0005EC20
		public bool IsFinished()
		{
			return this.mElapsedTime > this.mDuration;
		}

		// Token: 0x04000DD9 RID: 3545
		private float mStart;

		// Token: 0x04000DDA RID: 3546
		private float mEnd;

		// Token: 0x04000DDB RID: 3547
		private float mDuration;

		// Token: 0x04000DDC RID: 3548
		private Curve.eCurveType mCurveType;

		// Token: 0x04000DDD RID: 3549
		private float mElapsedTime;
	}
}
