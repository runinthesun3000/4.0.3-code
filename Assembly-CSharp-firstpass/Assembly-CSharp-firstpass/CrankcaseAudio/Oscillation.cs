using System;

namespace CrankcaseAudio
{
	// Token: 0x020002C5 RID: 709
	public class Oscillation
	{
		// Token: 0x06001420 RID: 5152 RVA: 0x00060A30 File Offset: 0x0005EC30
		public Oscillation()
		{
			this.Amp = 0f;
			this.Freq = 0f;
			this.Phase = 0f;
			this.ConstantOffset = 0f;
			this.elapsed = 0f;
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x00060A70 File Offset: 0x0005EC70
		public bool IsFinished()
		{
			return this.elapsed >= this.FadeDuration;
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x00060A88 File Offset: 0x0005EC88
		public float Percentage()
		{
			float num = this.elapsed / this.FadeDuration;
			if (num > 1f)
			{
				num = 1f;
			}
			return num;
		}

		// Token: 0x06001423 RID: 5155 RVA: 0x00060AB8 File Offset: 0x0005ECB8
		public float Update(float deltaTime)
		{
			this.elapsed += deltaTime;
			if (this.FadeDuration >= 0f && this.elapsed > this.FadeDuration)
			{
				this.elapsed = this.FadeDuration;
			}
			float num = 6.28318548f * this.Phase + this.elapsed * 2f * 3.14159274f * this.Freq;
			float num2 = this.Amp * (float)Math.Cos((double)num);
			if (this.FadeDuration >= 0f)
			{
				float num3 = 1f - this.Percentage();
				num2 *= num3;
			}
			return this.ConstantOffset + num2;
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x00060B60 File Offset: 0x0005ED60
		public void Init(float _Amp, float _Freq, float _Duration = -1f, float _Phase = 0f, float _ConstantOffset = 0f)
		{
			this.Amp = _Amp;
			this.Freq = _Freq;
			this.Phase = _Phase;
			this.ConstantOffset = _ConstantOffset;
			this.FadeDuration = _Duration;
			this.elapsed = 0f;
		}

		// Token: 0x04000DDE RID: 3550
		private float Amp;

		// Token: 0x04000DDF RID: 3551
		private float Freq;

		// Token: 0x04000DE0 RID: 3552
		private float Phase;

		// Token: 0x04000DE1 RID: 3553
		private float ConstantOffset;

		// Token: 0x04000DE2 RID: 3554
		private float FadeDuration;

		// Token: 0x04000DE3 RID: 3555
		private float elapsed;
	}
}
