using System;
using EB;
using UnityEngine;

// Token: 0x02000010 RID: 16
public abstract class EZAnimation : IEZLinkedListItem<EZAnimation>
{
	// Token: 0x1700000E RID: 14
	// (get) Token: 0x0600008C RID: 140 RVA: 0x00004124 File Offset: 0x00002324
	// (set) Token: 0x0600008D RID: 141 RVA: 0x0000412C File Offset: 0x0000232C
	public object Data
	{
		get
		{
			return this.data;
		}
		set
		{
			this.data = value;
		}
	}

	// Token: 0x1700000F RID: 15
	// (get) Token: 0x0600008E RID: 142 RVA: 0x00004138 File Offset: 0x00002338
	public float Duration
	{
		get
		{
			return this.duration;
		}
	}

	// Token: 0x17000010 RID: 16
	// (get) Token: 0x0600008F RID: 143 RVA: 0x00004140 File Offset: 0x00002340
	public float Wait
	{
		get
		{
			return this.wait;
		}
	}

	// Token: 0x17000011 RID: 17
	// (get) Token: 0x06000090 RID: 144 RVA: 0x00004148 File Offset: 0x00002348
	public EZAnimation.ANIM_MODE Mode
	{
		get
		{
			return this.m_mode;
		}
	}

	// Token: 0x17000012 RID: 18
	// (get) Token: 0x06000091 RID: 145 RVA: 0x00004150 File Offset: 0x00002350
	// (set) Token: 0x06000092 RID: 146 RVA: 0x00004158 File Offset: 0x00002358
	public global::EB.Action<EZAnimation> CompletedDelegate
	{
		get
		{
			return this.completedDelegate;
		}
		set
		{
			this.completedDelegate = value;
		}
	}

	// Token: 0x17000013 RID: 19
	// (get) Token: 0x06000093 RID: 147 RVA: 0x00004164 File Offset: 0x00002364
	// (set) Token: 0x06000094 RID: 148 RVA: 0x0000416C File Offset: 0x0000236C
	public global::EB.Action<EZAnimation> StartDelegate
	{
		get
		{
			return this.startDelegate;
		}
		set
		{
			this.startDelegate = value;
		}
	}

	// Token: 0x06000095 RID: 149 RVA: 0x00004178 File Offset: 0x00002378
	public void Clear()
	{
		this.completedDelegate = null;
		this.startDelegate = null;
		this.data = null;
	}

	// Token: 0x06000096 RID: 150
	public abstract bool Start(GameObject sub, AnimParams parms);

	// Token: 0x06000097 RID: 151
	protected abstract void DoAnim();

	// Token: 0x06000098 RID: 152 RVA: 0x00004190 File Offset: 0x00002390
	public virtual bool Step(float timeDelta)
	{
		if (this.paused)
		{
			return true;
		}
		if (this.wait > 0f)
		{
			this.wait -= timeDelta;
			if (this.wait >= 0f)
			{
				return true;
			}
			if (this.startDelegate != null)
			{
				this.startDelegate(this);
			}
			timeDelta -= timeDelta + this.wait;
		}
		this.timeElapsed += timeDelta * this.direction;
		if (this.timeElapsed >= this.interval || this.timeElapsed < 0f)
		{
			if (this.duration >= 0f)
			{
				this._end();
				return false;
			}
			if (this.pingPong)
			{
				if (this.timeElapsed >= this.interval)
				{
					this.direction = -1f;
				}
				else
				{
					if (this.repeatDelay)
					{
						this.wait = this.m_wait;
					}
					else if (this.startDelegate != null)
					{
						this.startDelegate(this);
					}
					this.direction = 1f;
				}
			}
			else
			{
				if (this.repeatDelay)
				{
					this.wait = this.m_wait;
				}
				else if (this.startDelegate != null)
				{
					this.startDelegate(this);
				}
				this.LoopReset();
				this.timeElapsed -= this.interval;
			}
		}
		this.DoAnim();
		return true;
	}

	// Token: 0x06000099 RID: 153 RVA: 0x00004318 File Offset: 0x00002518
	public virtual void Stop()
	{
		EZAnimator.instance.StopAnimation(this);
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00004328 File Offset: 0x00002528
	public void _stop()
	{
		this.running = false;
		if (this.completedDelegate != null)
		{
			global::EB.Action<EZAnimation> action = this.completedDelegate;
			this.completedDelegate = null;
			action(this);
		}
	}

	// Token: 0x0600009B RID: 155 RVA: 0x0000435C File Offset: 0x0000255C
	public void End()
	{
		EZAnimator.instance.StopAnimation(this, true);
	}

	// Token: 0x0600009C RID: 156 RVA: 0x0000436C File Offset: 0x0000256C
	public void _cancel()
	{
		this.running = false;
		this.Clear();
	}

	// Token: 0x0600009D RID: 157 RVA: 0x0000437C File Offset: 0x0000257C
	public virtual void _end()
	{
		this._stop();
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00004384 File Offset: 0x00002584
	protected virtual void LoopReset()
	{
	}

	// Token: 0x0600009F RID: 159
	public abstract object GetSubject();

	// Token: 0x060000A0 RID: 160 RVA: 0x00004388 File Offset: 0x00002588
	protected void StartCommon()
	{
		this.wait = this.m_wait;
		if (this.wait == 0f && this.startDelegate != null)
		{
			this.startDelegate(this);
		}
		this.interval = Mathf.Abs(this.duration);
		this.direction = 1f;
		this.timeElapsed = 0f;
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x000043F0 File Offset: 0x000025F0
	public static float linear(float time, float start, float delta, float duration)
	{
		return delta * time / duration + start;
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x000043FC File Offset: 0x000025FC
	public static float quadraticIn(float time, float start, float delta, float duration)
	{
		time /= duration;
		return delta * time * time + start;
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x0000440C File Offset: 0x0000260C
	public static float quadraticOut(float time, float start, float delta, float duration)
	{
		time /= duration;
		return -delta * time * (time - 2f) + start;
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x00004424 File Offset: 0x00002624
	public static float quadraticInOut(float time, float start, float delta, float duration)
	{
		time /= duration / 2f;
		if (time < duration / 2f)
		{
			return delta / 2f * time * time + start;
		}
		time -= 1f;
		return -delta / 2f * (time * (time - 2f) - 1f) + start;
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x0000447C File Offset: 0x0000267C
	public static float quadraticOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.quadraticOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.quadraticIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x000044CC File Offset: 0x000026CC
	public static float cubicIn(float time, float start, float delta, float duration)
	{
		time /= duration;
		return delta * time * time * time + start;
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x000044DC File Offset: 0x000026DC
	public static float cubicOut(float time, float start, float delta, float duration)
	{
		time /= duration;
		time -= 1f;
		return delta * (time * time * time + 1f) + start;
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x000044FC File Offset: 0x000026FC
	public static float cubicInOut(float time, float start, float delta, float duration)
	{
		time /= duration / 2f;
		if (time < 1f)
		{
			return delta / 2f * time * time * time + start;
		}
		time -= 2f;
		return delta / 2f * (time * time * time + 2f) + start;
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x00004550 File Offset: 0x00002750
	public static float cubicOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.cubicOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.cubicIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x060000AA RID: 170 RVA: 0x000045A0 File Offset: 0x000027A0
	public static float quarticIn(float time, float start, float delta, float duration)
	{
		time /= duration;
		return delta * time * time * time * time + start;
	}

	// Token: 0x060000AB RID: 171 RVA: 0x000045B4 File Offset: 0x000027B4
	public static float quarticOut(float time, float start, float delta, float duration)
	{
		time /= duration;
		time -= 1f;
		return -delta * (time * time * time * time - 1f) + start;
	}

	// Token: 0x060000AC RID: 172 RVA: 0x000045E4 File Offset: 0x000027E4
	public static float quarticInOut(float time, float start, float delta, float duration)
	{
		time /= duration / 2f;
		if (time < 1f)
		{
			return delta / 2f * time * time * time * time + start;
		}
		time -= 2f;
		return -delta / 2f * (time * time * time * time - 2f) + start;
	}

	// Token: 0x060000AD RID: 173 RVA: 0x0000463C File Offset: 0x0000283C
	public static float quarticOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.quarticOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.quarticIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x060000AE RID: 174 RVA: 0x0000468C File Offset: 0x0000288C
	public static float quinticIn(float time, float start, float delta, float duration)
	{
		time /= duration;
		return delta * time * time * time * time * time + start;
	}

	// Token: 0x060000AF RID: 175 RVA: 0x000046A0 File Offset: 0x000028A0
	public static float quinticOut(float time, float start, float delta, float duration)
	{
		time /= duration;
		time -= 1f;
		return delta * (time * time * time * time * time + 1f) + start;
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x000046C4 File Offset: 0x000028C4
	public static float quinticInOut(float time, float start, float delta, float duration)
	{
		time /= duration / 2f;
		if (time < 1f)
		{
			return delta / 2f * time * time * time * time * time + start;
		}
		time -= 2f;
		return delta / 2f * (time * time * time * time * time + 2f) + start;
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x00004720 File Offset: 0x00002920
	public static float quinticOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.quinticOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.quinticIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x00004770 File Offset: 0x00002970
	public static float sinusIn(float time, float start, float delta, float duration)
	{
		return -delta * Mathf.Cos(time / duration * 1.57079637f) + delta + start;
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x00004788 File Offset: 0x00002988
	public static float sinusOut(float time, float start, float delta, float duration)
	{
		return delta * Mathf.Sin(time / duration * 1.57079637f) + start;
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x0000479C File Offset: 0x0000299C
	public static float sinusInOut(float time, float start, float delta, float duration)
	{
		return -delta / 2f * (Mathf.Cos(3.14159274f * time / duration) - 1f) + start;
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x000047C0 File Offset: 0x000029C0
	public static float sinusOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.sinusOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.sinusIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00004810 File Offset: 0x00002A10
	public static float expIn(float time, float start, float delta, float duration)
	{
		return delta * Mathf.Pow(2f, 10f * (time / duration - 1f)) + start;
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00004830 File Offset: 0x00002A30
	public static float expOut(float time, float start, float delta, float duration)
	{
		return delta * (-Mathf.Pow(2f, -10f * time / duration) + 1f) + start;
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00004850 File Offset: 0x00002A50
	public static float expInOut(float time, float start, float delta, float duration)
	{
		time /= duration / 2f;
		if (time < 1f)
		{
			return delta / 2f * Mathf.Pow(2f, 10f * (time - 1f)) + start;
		}
		time -= 1f;
		return delta / 2f * (-Mathf.Pow(2f, -10f * time) + 2f) + start;
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x000048C0 File Offset: 0x00002AC0
	public static float expOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.expOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.expIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00004910 File Offset: 0x00002B10
	public static float circIn(float time, float start, float delta, float duration)
	{
		time /= duration;
		return -delta * (Mathf.Sqrt(1f - time * time) - 1f) + start;
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00004930 File Offset: 0x00002B30
	public static float circOut(float time, float start, float delta, float duration)
	{
		time /= duration;
		time -= 1f;
		return delta * Mathf.Sqrt(1f - time * time) + start;
	}

	// Token: 0x060000BC RID: 188 RVA: 0x00004960 File Offset: 0x00002B60
	public static float circInOut(float time, float start, float delta, float duration)
	{
		time /= duration / 2f;
		if (time < 1f)
		{
			return -delta / 2f * (Mathf.Sqrt(1f - time * time) - 1f) + start;
		}
		time -= 2f;
		return delta / 2f * (Mathf.Sqrt(1f - time * time) + 1f) + start;
	}

	// Token: 0x060000BD RID: 189 RVA: 0x000049CC File Offset: 0x00002BCC
	public static float circOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.circOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.circIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00004A1C File Offset: 0x00002C1C
	public static float punch(float amplitude, float value)
	{
		if (value == 0f)
		{
			return 0f;
		}
		if (value == 1f)
		{
			return 0f;
		}
		float num = 0.3f;
		float num2 = num / 6.28318548f * Mathf.Asin(0f);
		return amplitude * Mathf.Pow(2f, -10f * value) * Mathf.Sin((value * 1f - num2) * 6.28318548f / num);
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00004A94 File Offset: 0x00002C94
	public static float spring(float time, float start, float delta, float duration)
	{
		float num = time / duration;
		num = Mathf.Clamp01(num);
		num = (Mathf.Sin(num * 3.14159274f * (0.2f + 2.5f * num * num * num)) * Mathf.Pow(1f - num, 2.2f) + num) * (1f + 1.2f * (1f - num));
		return start + delta * num;
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00004AF8 File Offset: 0x00002CF8
	public static float elasticIn(float time, float start, float delta, float duration)
	{
		return EZAnimation.elasticIn(time, start, delta, duration, 0f, duration * 0.3f);
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00004B10 File Offset: 0x00002D10
	public static float elasticIn(float time, float start, float delta, float duration, float amplitude, float period)
	{
		if (time == 0f)
		{
			return start;
		}
		if (delta == 0f)
		{
			return start;
		}
		if ((time /= duration) == 1f)
		{
			return start + delta;
		}
		float num;
		if (amplitude < Mathf.Abs(delta))
		{
			amplitude = delta;
			num = period / 4f;
		}
		else
		{
			num = period / 6.28318548f * Mathf.Asin(delta / amplitude);
		}
		return -(amplitude * Mathf.Pow(2f, 10f * (time -= 1f)) * Mathf.Sin((time * duration - num) * 6.28318548f / period)) + start;
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00004BB0 File Offset: 0x00002DB0
	public static float elasticOut(float time, float start, float delta, float duration)
	{
		return EZAnimation.elasticOut(time, start, delta, duration, 0f, duration * 0.3f);
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00004BC8 File Offset: 0x00002DC8
	public static float elasticOut(float time, float start, float delta, float duration, float amplitude, float period)
	{
		if (time == 0f)
		{
			return start;
		}
		if (delta == 0f)
		{
			return start;
		}
		if ((time /= duration) == 1f)
		{
			return start + delta;
		}
		float num;
		if (amplitude < Mathf.Abs(delta))
		{
			amplitude = delta;
			num = period / 4f;
		}
		else
		{
			num = period / 6.28318548f * Mathf.Asin(delta / amplitude);
		}
		return amplitude * Mathf.Pow(2f, -10f * time) * Mathf.Sin((time * duration - num) * 6.28318548f / period) + delta + start;
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x00004C60 File Offset: 0x00002E60
	public static float elasticInOut(float time, float start, float delta, float duration)
	{
		return EZAnimation.elasticInOut(time, start, delta, duration, 0f, duration * 0.3f * 1.5f);
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00004C80 File Offset: 0x00002E80
	public static float elasticInOut(float time, float start, float delta, float duration, float amplitude, float period)
	{
		if (time == 0f)
		{
			return start;
		}
		if (delta == 0f)
		{
			return start;
		}
		if ((time /= duration / 2f) == 2f)
		{
			return start + delta;
		}
		float num;
		if (amplitude < Mathf.Abs(delta))
		{
			amplitude = delta;
			num = period / 4f;
		}
		else
		{
			num = period / 6.28318548f * Mathf.Asin(delta / amplitude);
		}
		if (time < 1f)
		{
			return -0.5f * (amplitude * Mathf.Pow(2f, 10f * (time -= 1f)) * Mathf.Sin((time * duration - num) * 6.28318548f / period)) + start;
		}
		return amplitude * Mathf.Pow(2f, -10f * (time -= 1f)) * Mathf.Sin((time * duration - num) * 6.28318548f / period) * 0.5f + delta + start;
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x00004D74 File Offset: 0x00002F74
	public static float elasticOutIn(float time, float start, float delta, float duration)
	{
		return EZAnimation.elasticOutIn(time, start, delta, duration, 0f, duration * 0.3f);
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00004D8C File Offset: 0x00002F8C
	public static float elasticOutIn(float time, float start, float delta, float duration, float amplitude, float period)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.elasticOut(time * 2f, start, delta / 2f, duration, amplitude, period);
		}
		return EZAnimation.elasticIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration, amplitude, period);
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x00004DE4 File Offset: 0x00002FE4
	public static float backIn(float time, float start, float delta, float duration)
	{
		return EZAnimation.backIn(time, start, delta, duration, 1.70158f);
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x00004DF4 File Offset: 0x00002FF4
	public static float backIn(float time, float start, float delta, float duration, float overshootAmt)
	{
		return delta * (time /= duration) * time * ((overshootAmt + 1f) * time - overshootAmt) + start;
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00004E10 File Offset: 0x00003010
	public static float backOut(float time, float start, float delta, float duration)
	{
		return EZAnimation.backOut(time, start, delta, duration, 1.70158f);
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00004E20 File Offset: 0x00003020
	public static float backOut(float time, float start, float delta, float duration, float overshootAmt)
	{
		return delta * ((time = time / duration - 1f) * time * ((overshootAmt + 1f) * time + overshootAmt) + 1f) + start;
	}

	// Token: 0x060000CC RID: 204 RVA: 0x00004E54 File Offset: 0x00003054
	public static float backInOut(float time, float start, float delta, float duration)
	{
		return EZAnimation.backInOut(time, start, delta, duration, 1.70158f);
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00004E64 File Offset: 0x00003064
	public static float backInOut(float time, float start, float delta, float duration, float overshootAmt)
	{
		if ((time /= duration / 2f) < 1f)
		{
			return delta / 2f * (time * time * (((overshootAmt *= 1.525f) + 1f) * time - overshootAmt)) + start;
		}
		return delta / 2f * ((time -= 2f) * time * (((overshootAmt *= 1.525f) + 1f) * time + overshootAmt) + 2f) + start;
	}

	// Token: 0x060000CE RID: 206 RVA: 0x00004EE0 File Offset: 0x000030E0
	public static float backOutIn(float time, float start, float delta, float duration)
	{
		return EZAnimation.backOutIn(time, start, delta, duration, 1.70158f);
	}

	// Token: 0x060000CF RID: 207 RVA: 0x00004EF0 File Offset: 0x000030F0
	public static float backOutIn(float time, float start, float delta, float duration, float overshootAmt)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.backOut(time * 2f, start, delta / 2f, duration, overshootAmt);
		}
		return EZAnimation.backIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration, overshootAmt);
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00004F44 File Offset: 0x00003144
	public static float bounceIn(float time, float start, float delta, float duration)
	{
		return delta - EZAnimation.bounceOut(duration - time, 0f, delta, duration) + start;
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00004F5C File Offset: 0x0000315C
	public static float bounceOut(float time, float start, float delta, float duration)
	{
		if ((time /= duration) < 0.363636374f)
		{
			return delta * (7.5625f * time * time) + start;
		}
		if (time < 0.727272749f)
		{
			return delta * (7.5625f * (time -= 0.545454562f) * time + 0.75f) + start;
		}
		if (time < 0.909090936f)
		{
			return delta * (7.5625f * (time -= 0.8181818f) * time + 0.9375f) + start;
		}
		return delta * (7.5625f * (time -= 0.954545438f) * time + 0.984375f) + start;
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00004FF4 File Offset: 0x000031F4
	public static float bounceInOut(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.bounceIn(time * 2f, 0f, delta, duration) * 0.5f + start;
		}
		return EZAnimation.bounceOut(time * 2f - duration, 0f, delta, duration) * 0.5f + delta * 0.5f + start;
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00005050 File Offset: 0x00003250
	public static float bounceOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.bounceOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.bounceIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x000050A0 File Offset: 0x000032A0
	public static EZAnimation.Interpolator GetInterpolator(EZAnimation.EASING_TYPE type)
	{
		switch (type)
		{
		case EZAnimation.EASING_TYPE.Linear:
			return new EZAnimation.Interpolator(EZAnimation.linear);
		case EZAnimation.EASING_TYPE.BackIn:
			return new EZAnimation.Interpolator(EZAnimation.backIn);
		case EZAnimation.EASING_TYPE.BackOut:
			return new EZAnimation.Interpolator(EZAnimation.backOut);
		case EZAnimation.EASING_TYPE.BackInOut:
			return new EZAnimation.Interpolator(EZAnimation.backInOut);
		case EZAnimation.EASING_TYPE.BackOutIn:
			return new EZAnimation.Interpolator(EZAnimation.backOutIn);
		case EZAnimation.EASING_TYPE.BounceIn:
			return new EZAnimation.Interpolator(EZAnimation.bounceIn);
		case EZAnimation.EASING_TYPE.BounceOut:
			return new EZAnimation.Interpolator(EZAnimation.bounceOut);
		case EZAnimation.EASING_TYPE.BounceInOut:
			return new EZAnimation.Interpolator(EZAnimation.bounceInOut);
		case EZAnimation.EASING_TYPE.BounceOutIn:
			return new EZAnimation.Interpolator(EZAnimation.bounceOutIn);
		case EZAnimation.EASING_TYPE.CircularIn:
			return new EZAnimation.Interpolator(EZAnimation.circIn);
		case EZAnimation.EASING_TYPE.CircularOut:
			return new EZAnimation.Interpolator(EZAnimation.circOut);
		case EZAnimation.EASING_TYPE.CircularInOut:
			return new EZAnimation.Interpolator(EZAnimation.circInOut);
		case EZAnimation.EASING_TYPE.CircularOutIn:
			return new EZAnimation.Interpolator(EZAnimation.circOutIn);
		case EZAnimation.EASING_TYPE.CubicIn:
			return new EZAnimation.Interpolator(EZAnimation.cubicIn);
		case EZAnimation.EASING_TYPE.CubicOut:
			return new EZAnimation.Interpolator(EZAnimation.cubicOut);
		case EZAnimation.EASING_TYPE.CubicInOut:
			return new EZAnimation.Interpolator(EZAnimation.cubicInOut);
		case EZAnimation.EASING_TYPE.CubicOutIn:
			return new EZAnimation.Interpolator(EZAnimation.cubicOutIn);
		case EZAnimation.EASING_TYPE.ElasticIn:
			return new EZAnimation.Interpolator(EZAnimation.elasticIn);
		case EZAnimation.EASING_TYPE.ElasticOut:
			return new EZAnimation.Interpolator(EZAnimation.elasticOut);
		case EZAnimation.EASING_TYPE.ElasticInOut:
			return new EZAnimation.Interpolator(EZAnimation.elasticInOut);
		case EZAnimation.EASING_TYPE.ElasticOutIn:
			return new EZAnimation.Interpolator(EZAnimation.elasticOutIn);
		case EZAnimation.EASING_TYPE.ExponentialIn:
			return new EZAnimation.Interpolator(EZAnimation.expIn);
		case EZAnimation.EASING_TYPE.ExponentialOut:
			return new EZAnimation.Interpolator(EZAnimation.expOut);
		case EZAnimation.EASING_TYPE.ExponentialInOut:
			return new EZAnimation.Interpolator(EZAnimation.expInOut);
		case EZAnimation.EASING_TYPE.ExponentialOutIn:
			return new EZAnimation.Interpolator(EZAnimation.expOutIn);
		case EZAnimation.EASING_TYPE.QuadraticIn:
			return new EZAnimation.Interpolator(EZAnimation.quadraticIn);
		case EZAnimation.EASING_TYPE.QuadraticOut:
			return new EZAnimation.Interpolator(EZAnimation.quadraticOut);
		case EZAnimation.EASING_TYPE.QuadraticInOut:
			return new EZAnimation.Interpolator(EZAnimation.quadraticInOut);
		case EZAnimation.EASING_TYPE.QuadraticOutIn:
			return new EZAnimation.Interpolator(EZAnimation.quadraticOutIn);
		case EZAnimation.EASING_TYPE.QuarticIn:
			return new EZAnimation.Interpolator(EZAnimation.quarticIn);
		case EZAnimation.EASING_TYPE.QuarticOut:
			return new EZAnimation.Interpolator(EZAnimation.quarticOut);
		case EZAnimation.EASING_TYPE.QuarticInOut:
			return new EZAnimation.Interpolator(EZAnimation.quarticInOut);
		case EZAnimation.EASING_TYPE.QuarticOutIn:
			return new EZAnimation.Interpolator(EZAnimation.quarticOutIn);
		case EZAnimation.EASING_TYPE.QuinticIn:
			return new EZAnimation.Interpolator(EZAnimation.quinticIn);
		case EZAnimation.EASING_TYPE.QuinticOut:
			return new EZAnimation.Interpolator(EZAnimation.quinticOut);
		case EZAnimation.EASING_TYPE.QuinticInOut:
			return new EZAnimation.Interpolator(EZAnimation.quinticInOut);
		case EZAnimation.EASING_TYPE.QuinticOutIn:
			return new EZAnimation.Interpolator(EZAnimation.quinticOutIn);
		case EZAnimation.EASING_TYPE.SinusoidalIn:
			return new EZAnimation.Interpolator(EZAnimation.sinusIn);
		case EZAnimation.EASING_TYPE.SinusoidalOut:
			return new EZAnimation.Interpolator(EZAnimation.sinusOut);
		case EZAnimation.EASING_TYPE.SinusoidalInOut:
			return new EZAnimation.Interpolator(EZAnimation.sinusInOut);
		case EZAnimation.EASING_TYPE.SinusoidalOutIn:
			return new EZAnimation.Interpolator(EZAnimation.sinusOutIn);
		case EZAnimation.EASING_TYPE.Spring:
			return new EZAnimation.Interpolator(EZAnimation.spring);
		default:
			return new EZAnimation.Interpolator(EZAnimation.linear);
		}
	}

	// Token: 0x17000014 RID: 20
	// (get) Token: 0x060000D5 RID: 213 RVA: 0x00005390 File Offset: 0x00003590
	// (set) Token: 0x060000D6 RID: 214 RVA: 0x00005398 File Offset: 0x00003598
	public EZAnimation prev
	{
		get
		{
			return this.m_prev;
		}
		set
		{
			this.m_prev = value;
		}
	}

	// Token: 0x17000015 RID: 21
	// (get) Token: 0x060000D7 RID: 215 RVA: 0x000053A4 File Offset: 0x000035A4
	// (set) Token: 0x060000D8 RID: 216 RVA: 0x000053AC File Offset: 0x000035AC
	public EZAnimation next
	{
		get
		{
			return this.m_next;
		}
		set
		{
			this.m_next = value;
		}
	}

	// Token: 0x04000033 RID: 51
	public EZAnimation.ANIM_TYPE type;

	// Token: 0x04000034 RID: 52
	public bool pingPong = true;

	// Token: 0x04000035 RID: 53
	public bool repeatDelay;

	// Token: 0x04000036 RID: 54
	public bool restartOnRepeat;

	// Token: 0x04000037 RID: 55
	public bool running;

	// Token: 0x04000038 RID: 56
	public bool paused;

	// Token: 0x04000039 RID: 57
	protected object data;

	// Token: 0x0400003A RID: 58
	protected EZAnimation.ANIM_MODE m_mode;

	// Token: 0x0400003B RID: 59
	protected float direction = 1f;

	// Token: 0x0400003C RID: 60
	protected float timeElapsed;

	// Token: 0x0400003D RID: 61
	protected float wait;

	// Token: 0x0400003E RID: 62
	protected float m_wait;

	// Token: 0x0400003F RID: 63
	protected float duration;

	// Token: 0x04000040 RID: 64
	protected float interval;

	// Token: 0x04000041 RID: 65
	protected global::EB.Action<EZAnimation> completedDelegate;

	// Token: 0x04000042 RID: 66
	protected global::EB.Action<EZAnimation> startDelegate;

	// Token: 0x04000043 RID: 67
	protected EZAnimation.Interpolator interpolator;

	// Token: 0x04000044 RID: 68
	protected EZAnimation m_prev;

	// Token: 0x04000045 RID: 69
	protected EZAnimation m_next;

	// Token: 0x02000011 RID: 17
	public enum ANIM_TYPE
	{
		// Token: 0x04000047 RID: 71
		AnimClip,
		// Token: 0x04000048 RID: 72
		FadeSprite,
		// Token: 0x04000049 RID: 73
		FadeMaterial,
		// Token: 0x0400004A RID: 74
		FadeText,
		// Token: 0x0400004B RID: 75
		Translate,
		// Token: 0x0400004C RID: 76
		PunchPosition,
		// Token: 0x0400004D RID: 77
		Crash,
		// Token: 0x0400004E RID: 78
		SmoothCrash,
		// Token: 0x0400004F RID: 79
		Shake,
		// Token: 0x04000050 RID: 80
		Scale,
		// Token: 0x04000051 RID: 81
		PunchScale,
		// Token: 0x04000052 RID: 82
		Rotate,
		// Token: 0x04000053 RID: 83
		PunchRotation,
		// Token: 0x04000054 RID: 84
		ShakeRotation,
		// Token: 0x04000055 RID: 85
		CrashRotation,
		// Token: 0x04000056 RID: 86
		FadeAudio,
		// Token: 0x04000057 RID: 87
		TuneAudio
	}

	// Token: 0x02000012 RID: 18
	public enum ANIM_MODE
	{
		// Token: 0x04000059 RID: 89
		By,
		// Token: 0x0400005A RID: 90
		To,
		// Token: 0x0400005B RID: 91
		FromTo
	}

	// Token: 0x02000013 RID: 19
	public enum EASING_TYPE
	{
		// Token: 0x0400005D RID: 93
		Linear,
		// Token: 0x0400005E RID: 94
		BackIn,
		// Token: 0x0400005F RID: 95
		BackOut,
		// Token: 0x04000060 RID: 96
		BackInOut,
		// Token: 0x04000061 RID: 97
		BackOutIn,
		// Token: 0x04000062 RID: 98
		BounceIn,
		// Token: 0x04000063 RID: 99
		BounceOut,
		// Token: 0x04000064 RID: 100
		BounceInOut,
		// Token: 0x04000065 RID: 101
		BounceOutIn,
		// Token: 0x04000066 RID: 102
		CircularIn,
		// Token: 0x04000067 RID: 103
		CircularOut,
		// Token: 0x04000068 RID: 104
		CircularInOut,
		// Token: 0x04000069 RID: 105
		CircularOutIn,
		// Token: 0x0400006A RID: 106
		CubicIn,
		// Token: 0x0400006B RID: 107
		CubicOut,
		// Token: 0x0400006C RID: 108
		CubicInOut,
		// Token: 0x0400006D RID: 109
		CubicOutIn,
		// Token: 0x0400006E RID: 110
		ElasticIn,
		// Token: 0x0400006F RID: 111
		ElasticOut,
		// Token: 0x04000070 RID: 112
		ElasticInOut,
		// Token: 0x04000071 RID: 113
		ElasticOutIn,
		// Token: 0x04000072 RID: 114
		ExponentialIn,
		// Token: 0x04000073 RID: 115
		ExponentialOut,
		// Token: 0x04000074 RID: 116
		ExponentialInOut,
		// Token: 0x04000075 RID: 117
		ExponentialOutIn,
		// Token: 0x04000076 RID: 118
		QuadraticIn,
		// Token: 0x04000077 RID: 119
		QuadraticOut,
		// Token: 0x04000078 RID: 120
		QuadraticInOut,
		// Token: 0x04000079 RID: 121
		QuadraticOutIn,
		// Token: 0x0400007A RID: 122
		QuarticIn,
		// Token: 0x0400007B RID: 123
		QuarticOut,
		// Token: 0x0400007C RID: 124
		QuarticInOut,
		// Token: 0x0400007D RID: 125
		QuarticOutIn,
		// Token: 0x0400007E RID: 126
		QuinticIn,
		// Token: 0x0400007F RID: 127
		QuinticOut,
		// Token: 0x04000080 RID: 128
		QuinticInOut,
		// Token: 0x04000081 RID: 129
		QuinticOutIn,
		// Token: 0x04000082 RID: 130
		SinusoidalIn,
		// Token: 0x04000083 RID: 131
		SinusoidalOut,
		// Token: 0x04000084 RID: 132
		SinusoidalInOut,
		// Token: 0x04000085 RID: 133
		SinusoidalOutIn,
		// Token: 0x04000086 RID: 134
		Spring
	}

	// Token: 0x02000301 RID: 769
	// (Invoke) Token: 0x060015E2 RID: 5602
	public delegate float Interpolator(float time, float start, float delta, float duration);
}
