using System;
using EB;
using UnityEngine;

// Token: 0x0200001C RID: 28
public class Shake : EZAnimation
{
	// Token: 0x06000126 RID: 294 RVA: 0x000071C8 File Offset: 0x000053C8
	public Shake()
	{
		this.type = EZAnimation.ANIM_TYPE.Shake;
		this.pingPong = false;
	}

	// Token: 0x06000127 RID: 295 RVA: 0x000071E0 File Offset: 0x000053E0
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06000128 RID: 296 RVA: 0x000071E8 File Offset: 0x000053E8
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localPosition = this.start;
		}
		base._end();
	}

	// Token: 0x06000129 RID: 297 RVA: 0x00007220 File Offset: 0x00005420
	protected override void DoAnim()
	{
		if (this.subTrans == null)
		{
			base._stop();
		}
		this.factor = Mathf.Sin(this.timeElapsed / this.interval * 6.28318548f * this.oscillations);
		this.temp.x = this.start.x + this.factor * this.magnitude.x;
		this.temp.y = this.start.y + this.factor * this.magnitude.y;
		this.temp.z = this.start.z + this.factor * this.magnitude.z;
		this.subTrans.localPosition = this.temp;
	}

	// Token: 0x0600012A RID: 298 RVA: 0x000072F8 File Offset: 0x000054F8
	public static Shake Do(GameObject sub, Vector3 mag, float oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		Shake shake = (Shake)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Shake);
		shake.Start(sub, mag, oscill, dur, delay, startDel, del);
		return shake;
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00007328 File Offset: 0x00005528
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localPosition, parms.vec, parms.floatVal, parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x0600012C RID: 300 RVA: 0x00007398 File Offset: 0x00005598
	public void Start(GameObject sub, Vector3 mag, float oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localPosition, mag, oscill, dur, delay, startDel, del);
	}

	// Token: 0x0600012D RID: 301 RVA: 0x000073C4 File Offset: 0x000055C4
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, float oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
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
		if (oscill < 0f)
		{
			oscill = global::UnityEngine.Random.Range(1f, -oscill);
		}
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

	// Token: 0x040000BD RID: 189
	protected const float PIx2 = 6.28318548f;

	// Token: 0x040000BE RID: 190
	protected Vector3 start;

	// Token: 0x040000BF RID: 191
	protected Vector3 magnitude;

	// Token: 0x040000C0 RID: 192
	protected float oscillations;

	// Token: 0x040000C1 RID: 193
	protected GameObject subject;

	// Token: 0x040000C2 RID: 194
	protected Transform subTrans;

	// Token: 0x040000C3 RID: 195
	protected Vector3 temp;

	// Token: 0x040000C4 RID: 196
	protected float factor;
}
