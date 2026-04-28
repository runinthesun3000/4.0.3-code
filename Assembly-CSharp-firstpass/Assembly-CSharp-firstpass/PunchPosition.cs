using System;
using EB;
using UnityEngine;

// Token: 0x02000017 RID: 23
public class PunchPosition : EZAnimation
{
	// Token: 0x060000FE RID: 254 RVA: 0x000061EC File Offset: 0x000043EC
	public PunchPosition()
	{
		this.type = EZAnimation.ANIM_TYPE.PunchPosition;
	}

	// Token: 0x060000FF RID: 255 RVA: 0x000061FC File Offset: 0x000043FC
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06000100 RID: 256 RVA: 0x00006204 File Offset: 0x00004404
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localPosition = this.start;
		}
		base._end();
	}

	// Token: 0x06000101 RID: 257 RVA: 0x0000623C File Offset: 0x0000443C
	protected override void DoAnim()
	{
		if (this.subTrans == null)
		{
			base._stop();
		}
		this.factor = this.timeElapsed / this.interval;
		this.temp.x = this.start.x + EZAnimation.punch(this.magnitude.x, this.factor);
		this.temp.y = this.start.y + EZAnimation.punch(this.magnitude.y, this.factor);
		this.temp.z = this.start.z + EZAnimation.punch(this.magnitude.z, this.factor);
		this.subTrans.localPosition = this.temp;
	}

	// Token: 0x06000102 RID: 258 RVA: 0x0000630C File Offset: 0x0000450C
	public static PunchPosition Do(GameObject sub, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		PunchPosition punchPosition = (PunchPosition)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.PunchPosition);
		punchPosition.Start(sub, mag, dur, delay, startDel, del);
		return punchPosition;
	}

	// Token: 0x06000103 RID: 259 RVA: 0x0000633C File Offset: 0x0000453C
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localPosition, parms.vec, parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x06000104 RID: 260 RVA: 0x000063A4 File Offset: 0x000045A4
	public void Start(GameObject sub, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localPosition, mag, dur, delay, startDel, del);
	}

	// Token: 0x06000105 RID: 261 RVA: 0x000063CC File Offset: 0x000045CC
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

	// Token: 0x0400009B RID: 155
	protected Vector3 start;

	// Token: 0x0400009C RID: 156
	protected Vector3 magnitude;

	// Token: 0x0400009D RID: 157
	protected GameObject subject;

	// Token: 0x0400009E RID: 158
	protected Transform subTrans;

	// Token: 0x0400009F RID: 159
	protected Vector3 temp;

	// Token: 0x040000A0 RID: 160
	protected float factor;
}
