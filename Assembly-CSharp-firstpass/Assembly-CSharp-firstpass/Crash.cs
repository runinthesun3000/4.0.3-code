using System;
using EB;
using UnityEngine;

// Token: 0x0200001A RID: 26
public class Crash : EZAnimation
{
	// Token: 0x06000116 RID: 278 RVA: 0x00006A84 File Offset: 0x00004C84
	public Crash()
	{
		this.type = EZAnimation.ANIM_TYPE.Crash;
		this.pingPong = false;
	}

	// Token: 0x06000117 RID: 279 RVA: 0x00006A9C File Offset: 0x00004C9C
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06000118 RID: 280 RVA: 0x00006AA4 File Offset: 0x00004CA4
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localPosition = this.start;
		}
		base._end();
	}

	// Token: 0x06000119 RID: 281 RVA: 0x00006ADC File Offset: 0x00004CDC
	protected override void DoAnim()
	{
		if (this.subTrans == null)
		{
			base._stop();
		}
		this.factor = this.timeElapsed / this.interval;
		this.tempMag.x = this.magnitude.x - this.factor * this.magnitude.x;
		this.tempMag.y = this.magnitude.y - this.factor * this.magnitude.y;
		this.tempMag.z = this.magnitude.z - this.factor * this.magnitude.z;
		this.temp.x = this.start.x + global::UnityEngine.Random.Range(-this.tempMag.x, this.tempMag.x);
		this.temp.y = this.start.y + global::UnityEngine.Random.Range(-this.tempMag.y, this.tempMag.y);
		this.temp.z = this.start.z + global::UnityEngine.Random.Range(-this.tempMag.z, this.tempMag.z);
		this.subTrans.localPosition = this.temp;
	}

	// Token: 0x0600011A RID: 282 RVA: 0x00006C38 File Offset: 0x00004E38
	public static Crash Do(GameObject sub, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		Crash crash = (Crash)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Crash);
		crash.Start(sub, mag, dur, delay, startDel, del);
		return crash;
	}

	// Token: 0x0600011B RID: 283 RVA: 0x00006C68 File Offset: 0x00004E68
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localPosition, parms.vec, parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x0600011C RID: 284 RVA: 0x00006CD0 File Offset: 0x00004ED0
	public void Start(GameObject sub, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localPosition, mag, dur, delay, startDel, del);
	}

	// Token: 0x0600011D RID: 285 RVA: 0x00006CF8 File Offset: 0x00004EF8
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.subject = sub;
		this.subTrans = this.subject.transform;
		this.start = begin;
		this.subTrans.localPosition = this.start;
		if (mag.x < 0f)
		{
			mag.x = global::UnityEngine.Random.Range(1f, -mag.x);
		}
		if (mag.y < 0f)
		{
			mag.y = global::UnityEngine.Random.Range(1f, -mag.y);
		}
		if (mag.z < 0f)
		{
			mag.z = global::UnityEngine.Random.Range(1f, -mag.z);
		}
		this.magnitude = mag;
		this.m_mode = EZAnimation.ANIM_MODE.By;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.AddAnimation(this);
	}

	// Token: 0x040000AD RID: 173
	protected Vector3 start;

	// Token: 0x040000AE RID: 174
	protected Vector3 magnitude;

	// Token: 0x040000AF RID: 175
	protected GameObject subject;

	// Token: 0x040000B0 RID: 176
	protected Transform subTrans;

	// Token: 0x040000B1 RID: 177
	protected Vector3 tempMag;

	// Token: 0x040000B2 RID: 178
	protected Vector3 temp;

	// Token: 0x040000B3 RID: 179
	protected float factor;
}
