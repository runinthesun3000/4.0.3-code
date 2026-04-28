using System;
using EB;
using UnityEngine;

// Token: 0x0200001E RID: 30
public class ShakeRotation : EZAnimation
{
	// Token: 0x06000136 RID: 310 RVA: 0x000078BC File Offset: 0x00005ABC
	public ShakeRotation()
	{
		this.type = EZAnimation.ANIM_TYPE.ShakeRotation;
		this.pingPong = false;
	}

	// Token: 0x06000137 RID: 311 RVA: 0x000078D4 File Offset: 0x00005AD4
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06000138 RID: 312 RVA: 0x000078DC File Offset: 0x00005ADC
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localEulerAngles = this.start;
		}
		base._end();
	}

	// Token: 0x06000139 RID: 313 RVA: 0x00007914 File Offset: 0x00005B14
	protected override void DoAnim()
	{
		if (this.subTrans == null)
		{
			base._stop();
			return;
		}
		this.factor = Mathf.Sin(this.timeElapsed / this.interval * 6.28318548f * this.oscillations);
		this.temp.x = this.start.x + this.factor * this.magnitude.x;
		this.temp.y = this.start.y + this.factor * this.magnitude.y;
		this.temp.z = this.start.z + this.factor * this.magnitude.z;
		this.subTrans.localRotation = Quaternion.Euler(this.temp);
	}

	// Token: 0x0600013A RID: 314 RVA: 0x000079F0 File Offset: 0x00005BF0
	public static ShakeRotation Do(GameObject sub, Vector3 mag, float oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		ShakeRotation shakeRotation = (ShakeRotation)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.ShakeRotation);
		shakeRotation.Start(sub, mag, oscill, dur, delay, startDel, del);
		return shakeRotation;
	}

	// Token: 0x0600013B RID: 315 RVA: 0x00007A20 File Offset: 0x00005C20
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localEulerAngles, parms.vec, parms.floatVal, parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x0600013C RID: 316 RVA: 0x00007A90 File Offset: 0x00005C90
	public void Start(GameObject sub, Vector3 mag, float oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localEulerAngles, mag, oscill, dur, delay, startDel, del);
	}

	// Token: 0x0600013D RID: 317 RVA: 0x00007ABC File Offset: 0x00005CBC
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, float oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.subject = sub;
		this.subTrans = this.subject.transform;
		this.start = begin;
		this.subTrans.localEulerAngles = this.start;
		this.magnitude = mag;
		this.oscillations = oscill;
		this.m_mode = EZAnimation.ANIM_MODE.By;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.AddAnimation(this);
	}

	// Token: 0x040000CE RID: 206
	protected const float PIx2 = 6.28318548f;

	// Token: 0x040000CF RID: 207
	protected Vector3 start;

	// Token: 0x040000D0 RID: 208
	protected Vector3 magnitude;

	// Token: 0x040000D1 RID: 209
	protected float oscillations;

	// Token: 0x040000D2 RID: 210
	protected GameObject subject;

	// Token: 0x040000D3 RID: 211
	protected Transform subTrans;

	// Token: 0x040000D4 RID: 212
	protected Vector3 temp;

	// Token: 0x040000D5 RID: 213
	protected float factor;
}
